Option Strict On
Option Explicit On
Option Infer On

Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.Drawing
Imports System.Globalization
Imports System.IO
Imports System.Linq
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Windows.Forms

''' <summary>
''' PFcheck - Pre-flight checker / editor for WENZEL WMAccept .check archives.
''' Self-contained UserControl (no designer). Open with F7 (View Code), not the designer.
''' Edits are staged in memory; nothing is written until "Save changes..." is confirmed.
''' </summary>
Public Class PFcheckControl
    Inherits UserControl

    ' ======================= Constants =======================
    Public Const MaxFiles As Integer = 10
    Public Const OpenLines As Integer = 412          ' editable check
    Public Const ClosedLines As Integer = 386        ' etalon reference removed -> closed, not editable
    Public Const PmLineNo As Integer = 5
    Public Const ModelLineNo As Integer = 19
    Public Const IdLineNo As Integer = 20
    Public Const YearLineNo As Integer = 21
    Public Const SignatureText As String = "Res. für Erweiterungen"
    Public Const SignatureCount As Integer = 9       ' last 9 lines of every file
    Public Shared DefaultArchive As String = "C:\Users\Public\Documents\WENZEL\WMAccept\WMAcceptData\KMG_Archive"
    Public Shared BackupRoot As String = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PFcheck", "Backup")

    Public Shared DbPath As String = Path.Combine(AppContext.BaseDirectory, "PFcheck_machines.txt")

    ' Default machine DB, written to DbPath on first run. Format per line: <label with serial>  <PM number>
    ' Prefix letters (RA, RAF, ...) are ignored; lines without a 4+ digit serial (e.g. PRISMO) are skipped.
    Private Const DefaultDb As String = "# PFcheck machine database
# <model/prefix + serial> <TAB or spaces> <PM/QS number, written exactly as it must appear in line 5>
RA 971657	QS/M.M5316
RA 971656	QS/M.M5317
RAF 054320	PM37/25693
RAF 054321	PM37/25694
RAF 147811	PM37/41150
RAF 147812	PM37/41151
RAF 054318	PM37/25689
RAF 054319	PM37/25690
RA 137461	PM37/40057
RA 137460	PM37/40058
RA 137463	PM37/40056
RA 137462	PM37/40055
RA 002742	PM37/21170
RA 002741	PM37/21169
RA 012787	PM37/22445
RA 012786	PM37/22444
RA 002724	PM37/20427
RA 002723	PM37/20428
RA 044247	PM37/25637
RA 044246	PM37/25636
RA 002722	PM37/20430
RA 002721	PM37/20429
RA 096144	PM37/34309
RA 096143	PM37/34308
RA 002720	PM37/20431
RA 002719	PM37/20432
RA 096405	PM37/34300
RA 096404	PM37/34299
RA 096398	PM37/34234
RA 096397	PM37/34233
RA 096400	PM37/34236
RA 096399	PM37/34235
RA 096407	PM37/34302
RA 096406	PM37/34301
RA 992287	PM37/7181
RA 992286	PM37/7182
RA 992238	PM37/7183
RA 992239	PM37/7184
RA 012816	PM37/21088
RA 012815	PM37/21089
RA 096408	PM37/34303
RA 096409	PM37/34304
RA 012818	PM37/21094
RA 012817	PM37/21093
RA 012801	PM37/22439
RA 012800	PM37/22438
RA 012799	PM37/22441
RA 012798	PM37/22440
RA 012878	PM37/22442
RA 012877	PM37/22443
RAF 137407	PM37/40061
RAF 137406	PM37/40062
PRISMO 7	PM37/21453
PRISMO 10	PM37/21454
PRISMO 7	QS/M.M6
"

    Private Shared Db As New Dictionary(Of String, String)(StringComparer.Ordinal)
    Private Shared ReadOnly DbNotes As New List(Of String)

    ''' <summary>(Re)loads machine DB from DbPath; creates it from DefaultDb if missing.</summary>
    Public Shared Sub LoadDb()
        Dim d As New Dictionary(Of String, String)(StringComparer.Ordinal)
        DbNotes.Clear()
        Try
            If Not File.Exists(DbPath) Then File.WriteAllText(DbPath, DefaultDb.Replace(vbLf, vbCrLf).Replace(vbCr & vbCrLf, vbCrLf), New UTF8Encoding(True))
            Dim n As Integer = 0
            For Each raw As String In File.ReadAllLines(DbPath)
                n += 1
                Dim line As String = raw.Trim()
                If line = "" OrElse line.StartsWith("#") Then Continue For
                Dim tokens As String() = line.Split(New Char() {" "c, ControlChars.Tab}, StringSplitOptions.RemoveEmptyEntries)
                If tokens.Length < 2 Then Continue For
                Dim pm As String = tokens.Last()
                Dim serial As String = SerialFrom(String.Join(" ", tokens.Take(tokens.Length - 1)))
                If serial Is Nothing OrElse Not pm.Contains("/") Then Continue For
                If d.ContainsKey(serial) Then
                    If d(serial) <> pm Then DbNotes.Add($"DB line {n}: serial {serial} listed twice ({d(serial)} / {pm}) – first used")
                Else
                    d(serial) = pm
                End If
            Next
        Catch ex As Exception
            DbNotes.Add("Machine DB not loaded: " & ex.Message)
        End Try
        Db = d
    End Sub

    Public Shared Function DbLookup(serial As String) As String
        If serial Is Nothing Then Return Nothing
        Dim v As String = Nothing
        Return If(Db.TryGetValue(serial, v), v, Nothing)
    End Function

    ''' <summary>Duplex ID like H4B_FE_RAF147811_812 (serial followed by _digits).</summary>
    Public Shared Function IsDuplex(id As String) As Boolean
        Dim m As Match = SerialRx.Match(If(id, ""))
        Return m.Success AndAlso Regex.IsMatch(id.Substring(m.Index + m.Length), "^_\d+")
    End Function

    Private Shared ReadOnly CheckDirRx As New Regex("^Check(\d+)$", RegexOptions.IgnoreCase)
    Private Shared ReadOnly SerialRx As New Regex("\d[\d-]{3,}")
    Private Shared ReadOnly Utf8Strict As New UTF8Encoding(False, True)
    Private Shared ReadOnly Utf8Lenient As New UTF8Encoding(False, False)
    Private Shared ReadOnly Cp1252Strict As Encoding = CreateCp1252()
    ' Characters Windows-1252 has in its 0x80-0x9F block
    Private Const Cp1252Extra As String = "€‚ƒ„…†‡ˆ‰Š‹ŒŽ‘’“”•–—˜™š›œžŸ"

    Private Shared ReadOnly ColOk As Color = Color.ForestGreen
    Private Shared ReadOnly ColErr As Color = Color.Firebrick
    Private Shared ReadOnly ColWarn As Color = Color.DarkOrange
    Private Shared ReadOnly ColClosed As Color = Color.Gray
    Private Shared ReadOnly ColEditBack As Color = Color.LightYellow

    ' ======================= Encoding / text helpers =======================
    Private Shared Function CreateCp1252() As Encoding
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance)
        Return Encoding.GetEncoding(1252, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback)
    End Function

    ''' <summary>UTF-8 (no BOM) if valid, otherwise strict Windows-1252. Nothing if neither.</summary>
    Public Shared Function DecodeCheck(bytes As Byte(), ByRef encName As String) As String
        Dim start As Integer = 0
        If bytes.Length >= 3 AndAlso bytes(0) = &HEF AndAlso bytes(1) = &HBB AndAlso bytes(2) = &HBF Then start = 3
        Try
            Dim t As String = Utf8Strict.GetString(bytes, start, bytes.Length - start)
            encName = If(t.Any(Function(ch) AscW(ch) >= &H80), "UTF-8", "ASCII")
            Return t
        Catch ex As DecoderFallbackException
        End Try
        Try
            encName = "cp1252"
            Return Cp1252Strict.GetString(bytes)
        Catch ex As DecoderFallbackException
            encName = "unknown"
            Return Nothing
        End Try
    End Function

    Public Shared Function SplitLines(text As String) As List(Of String)
        Dim l As List(Of String) = Regex.Split(text, "\r\n|\n|\r").ToList()
        If l.Count > 0 AndAlso l.Last() = "" Then l.RemoveAt(l.Count - 1)
        Return l
    End Function

    Public Shared Function InCp1252(ch As Char) As Boolean
        Dim code As Integer = AscW(ch)
        If code < &H80 Then Return True
        If code >= &HA0 AndAlso code <= &HFF Then Return True
        Return Cp1252Extra.IndexOf(ch) >= 0
    End Function

    ''' <summary>Removes CR/LF/control chars; reduces chars outside cp1252 to base letter (č->c).</summary>
    Public Shared Function Sanitize(s As String) As String
        If s Is Nothing Then Return ""
        Dim sb As New StringBuilder()
        For Each ch As Char In s
            If Char.IsControl(ch) Then Continue For
            If InCp1252(ch) Then
                sb.Append(ch)
            Else
                For Each c2 As Char In ch.ToString().Normalize(NormalizationForm.FormD)
                    If CharUnicodeInfo.GetUnicodeCategory(c2) <> UnicodeCategory.NonSpacingMark AndAlso InCp1252(c2) Then sb.Append(c2)
                Next
            End If
        Next
        Return sb.ToString()
    End Function

    ''' <summary>Serial = first run of digits (and '-') with length >= 4 in line 20. Letters (RF, RAF...) ignored.</summary>
    Public Shared Function SerialFrom(id As String) As String
        Dim m As Match = SerialRx.Match(If(id, ""))
        Return If(m.Success, m.Value.TrimEnd("-"c), Nothing)
    End Function

    ''' <summary>First two digits of serial = build year (14 -> 2014, 98 -> 1998). 0 if not derivable.</summary>
    Public Shared Function BuildYearFromSerial(serial As String) As Integer
        If serial Is Nothing OrElse serial.Length < 2 OrElse Not Char.IsDigit(serial(0)) OrElse Not Char.IsDigit(serial(1)) Then Return 0
        Dim yy As Integer = Integer.Parse(serial.Substring(0, 2), CultureInfo.InvariantCulture)
        Return If(yy <= DateTime.Now.Year Mod 100, 2000 + yy, 1900 + yy)
    End Function

    ' ======================= Model =======================
    Public Class CheckEntry
        Public Machine As MachineEntry
        Public DirPath As String
        Public DirName As String
        Public Number As Integer
        Public FilePath As String              ' Nothing if folder does not hold exactly one .check
        Public EncodingName As String
        Public OrigBytes As Byte()
        Public OrigLines As New List(Of String)
        Public Lines As New List(Of String)    ' staged content
        Public IsEdited As Boolean             ' selected as last-N
        Public IsClosed As Boolean             ' 386 lines
        Public ReadOnly FileIssues As New List(Of String)
        Public ReadOnly ContentErrors As New List(Of String)
        Public ReadOnly Warnings As New List(Of String)

        Public ReadOnly Property Errors As IEnumerable(Of String)
            Get
                Return FileIssues.Concat(ContentErrors)
            End Get
        End Property
        Public ReadOnly Property Ok As Boolean
            Get
                Return FileIssues.Count = 0 AndAlso ContentErrors.Count = 0
            End Get
        End Property
        Public ReadOnly Property Editable As Boolean
            Get
                Return IsEdited AndAlso Not IsClosed AndAlso FilePath IsNot Nothing AndAlso FileIssues.Count = 0
            End Get
        End Property
        Public ReadOnly Property Modified As Boolean
            Get
                If Lines.Count <> OrigLines.Count Then Return True
                For i As Integer = 0 To Lines.Count - 1
                    If Lines(i) <> OrigLines(i) Then Return True
                Next
                Return False
            End Get
        End Property
        Public ReadOnly Property Label As String
            Get
                Return Machine.Name & "\" & DirName
            End Get
        End Property
        Public Function GetLine(n As Integer) As String
            If n >= 1 AndAlso n <= Lines.Count Then Return Lines(n - 1)
            Return ""
        End Function
        Public Function ReadOnlyReason() As String
            If FilePath Is Nothing Then Return "no file"
            If IsClosed Then Return "closed check"
            If FileIssues.Count > 0 Then Return "file errors"
            If Not IsEdited Then Return "not selected for editing"
            Return Nothing
        End Function
    End Class

    Public Class MachineEntry
        Public FolderPath As String
        Public Name As String
        Public EditCount As Integer
        Public ReadOnly Checks As New List(Of CheckEntry)
        Public ReadOnly FolderIssues As New List(Of String)
        Public ReadOnly Notes As New List(Of String)
        Public ReadOnly Property Ok As Boolean
            Get
                Return FolderIssues.Count = 0 AndAlso Checks.All(Function(c) c.Ok)
            End Get
        End Property
    End Class

    Public ReadOnly Property Machines As New List(Of MachineEntry)

    Public ReadOnly Property AllChecks As IEnumerable(Of CheckEntry)
        Get
            Return Machines.SelectMany(Function(m) m.Checks)
        End Get
    End Property

    Public ReadOnly Property TotalEditFiles As Integer
        Get
            Return Machines.Sum(Function(m) m.EditCount)
        End Get
    End Property

    Public ReadOnly Property AllOk As Boolean
        Get
            Return Machines.Count > 0 AndAlso Machines.All(Function(m) m.Ok)
        End Get
    End Property

    ' ======================= UI =======================
    Private ReadOnly tree As New TreeView With {
        .Dock = DockStyle.Fill, .HideSelection = False, .Font = New Font("Consolas", 9.75F)}
    Private ReadOnly details As New TextBox With {
        .Dock = DockStyle.Fill, .Multiline = True, .ReadOnly = True, .WordWrap = False,
        .ScrollBars = ScrollBars.Both, .Font = New Font("Consolas", 9.75F), .BackColor = Color.White}
    Private ReadOnly lblSummary As New Label With {.AutoSize = True, .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)}
    Private ReadOnly btnNew As New Button With {.Text = "New job...", .AutoSize = True}
    Private ReadOnly btnAdd As New Button With {.Text = "Add machine...", .AutoSize = True}
    Private ReadOnly btnRecheck As New Button With {.Text = "Re-check", .AutoSize = True}
    Private ReadOnly btnOpen As New Button With {.Text = "Open / Edit", .AutoSize = True}
    Private ReadOnly btnSave As New Button With {.Text = "Save changes...", .AutoSize = True}
    Private ReadOnly btnExplorer As New Button With {.Text = "Show in Explorer", .AutoSize = True}
    Private ReadOnly btnMore As New Button With {.Text = "More ▾", .ForeColor = Color.DimGray}
    Private ReadOnly moreMenu As New ContextMenuStrip()
    Private ReadOnly btnCompany As New Button With {.Text = "Company details...", .AutoSize = True}
    Private ReadOnly btnPartial As New Button With {.Text = "Partial measurement", .AutoSize = True}
    Private ReadOnly btnHead As New Button With {.Text = "Probe head...", .AutoSize = True}
    Private ReadOnly btnRanges As New Button With {.Text = "Ranges...", .AutoSize = True}
    Private ReadOnly btnSerials As New Button With {.Text = "Serial numbers...", .AutoSize = True}
    Private ReadOnly openEditors As New List(Of CheckEditor)

    Public Sub New()
        Dim title As New Label With {
            .Text = "PFcheck – Pre-flight checker", .AutoSize = True,
            .Font = New Font("Segoe UI", 13.0F, FontStyle.Bold), .Margin = New Padding(3, 6, 20, 3)}

        ' Row 1: job + file actions
        Dim row1 As New FlowLayoutPanel With {.AutoSize = True, .WrapContents = True, .Dock = DockStyle.Fill, .Margin = New Padding(0)}
        btnOpen.Margin = New Padding(24, 3, 3, 3)
        row1.Controls.AddRange(New Control() {title, btnNew, btnAdd, btnRecheck, btnOpen, btnExplorer})

        ' Row 2: batch edits (most used first, rare one last and separated)
        Dim lblEdit As New Label With {.Text = "Batch edit:", .AutoSize = True, .ForeColor = Color.Gray, .Margin = New Padding(6, 9, 6, 3)}
        Dim row2 As New FlowLayoutPanel With {.AutoSize = True, .WrapContents = True, .Dock = DockStyle.Fill, .Margin = New Padding(0)}
        btnRanges.Margin = New Padding(24, 3, 3, 3)
        btnRanges.ForeColor = Color.DimGray
        row2.Controls.AddRange(New Control() {lblEdit, btnCompany, btnPartial, btnHead, btnSerials, btnRanges})

        ' Right column: Save (primary) + More menu (rare / destructive)
        btnSave.Size = New Size(150, 34)
        btnSave.AutoSize = False
        btnMore.Size = New Size(150, 26)
        btnMore.AutoSize = False
        btnMore.Margin = New Padding(3, 8, 3, 3)
        Dim rightCol As New FlowLayoutPanel With {.AutoSize = True, .FlowDirection = FlowDirection.TopDown, .WrapContents = False,
                                               .Dock = DockStyle.Fill, .Margin = New Padding(20, 0, 6, 0)}
        rightCol.Controls.AddRange(New Control() {btnSave, btnMore})

        Dim header As New TableLayoutPanel With {.Dock = DockStyle.Top, .AutoSize = True, .ColumnCount = 2, .RowCount = 2,
                                                 .Padding = New Padding(6, 4, 6, 4)}
        header.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        header.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        header.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        header.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        header.Controls.Add(row1, 0, 0)
        header.Controls.Add(row2, 0, 1)
        header.Controls.Add(rightCol, 1, 0)
        header.SetRowSpan(rightCol, 2)

        Dim miDb As New ToolStripMenuItem("Machine DB...")
        Dim miClear As New ToolStripMenuItem("Clear job") With {.ForeColor = ColErr}
        moreMenu.Items.AddRange(New ToolStripItem() {miDb, New ToolStripSeparator(), miClear})
        AddHandler btnMore.Click, Sub() moreMenu.Show(btnMore, New Point(0, btnMore.Height))
        AddHandler miDb.Click, Sub() OpenMachineDb()
        AddHandler miClear.Click, Sub() ClearJob()

        Dim sumPanel As New Panel With {.Dock = DockStyle.Top, .Height = 28, .Padding = New Padding(10, 4, 4, 4)}
        sumPanel.Controls.Add(lblSummary)

        Dim split As New SplitContainer With {.Dock = DockStyle.Fill, .Orientation = Orientation.Vertical}
        split.Panel1.Controls.Add(tree)
        split.Panel2.Controls.Add(details)

        Controls.Add(split)
        Controls.Add(sumPanel)
        Controls.Add(header)
        split.BringToFront()

        AddHandler Load, Sub()
                             split.SplitterDistance = CInt(Width * 0.6)
                             If ParentForm IsNot Nothing Then AddHandler ParentForm.FormClosing, AddressOf ParentClosing
                         End Sub
        AddHandler btnNew.Click, Sub() NewJob()
        AddHandler btnAdd.Click, Sub() RunWizard()
        AddHandler btnRecheck.Click, Sub() Recheck(prompt:=True, askDiscard:=True)
        AddHandler btnOpen.Click, Sub() OpenSelected()
        AddHandler btnSave.Click, Sub() SaveChanges()
        AddHandler btnCompany.Click, Sub() EditCompanyDetails()
        AddHandler btnPartial.Click, Sub() AddPartialNotes()
        AddHandler btnHead.Click, Sub() EditHeads()
        AddHandler btnRanges.Click, Sub() EditRanges()
        AddHandler btnSerials.Click, Sub() EditSerials()
        AddHandler btnExplorer.Click, Sub() ShowSelectedInExplorer()
        AddHandler tree.AfterSelect, Sub(s, e) ShowDetails(e.Node)
        AddHandler tree.NodeMouseDoubleClick, Sub(s, e)
                                                   If TypeOf e.Node.Tag Is CheckEntry Then OpenEditor(DirectCast(e.Node.Tag, CheckEntry))
                                               End Sub
        LoadDb()
        RefreshView()
    End Sub

    Private Sub OpenMachineDb()
        LoadDb()
        Try
            Process.Start(New ProcessStartInfo(DbPath) With {.UseShellExecute = True})
        Catch ex As Exception
            MessageBox.Show(DbPath & vbCrLf & ex.Message, "PFcheck", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        MessageBox.Show($"Machine DB: {Db.Count} machines{vbCrLf}{DbPath}{vbCrLf}{vbCrLf}After editing, save it and press Re-check." &
                        If(DbNotes.Count > 0, vbCrLf & vbCrLf & String.Join(vbCrLf, DbNotes), ""),
                        "PFcheck", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub ClearJob()
        If Machines.Count = 0 Then Return
        Dim unsaved As Integer = AllChecks.Where(Function(c) c.Modified).Count()
        Dim msg As String = $"Clear the whole job ({Machines.Count} machine(s))?" &
                            If(unsaved > 0, $"{vbCrLf}{vbCrLf}{unsaved} file(s) have UNSAVED changes – they will be lost.", "")
        If MessageBox.Show(msg, "PFcheck – clear job", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                           MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return
        CloseEditors()
        Machines.Clear()
        RefreshView()
    End Sub

    Private Sub ParentClosing(sender As Object, e As FormClosingEventArgs)
        If AllChecks.Any(Function(c) c.Modified) AndAlso
           MessageBox.Show("PFcheck has unsaved changes. Close anyway?", "PFcheck",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then e.Cancel = True
    End Sub

    Private Function ConfirmDiscard() As Boolean
        If Not AllChecks.Any(Function(c) c.Modified) Then Return True
        Return MessageBox.Show("Unsaved changes will be lost. Continue?", "PFcheck",
                               MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes
    End Function

    Private Sub CloseEditors()
        For Each ed As CheckEditor In openEditors.ToList()
            ed.Close()
        Next
        openEditors.Clear()
    End Sub

    ' ======================= Wizard =======================
    Private Sub NewJob()
        If Not ConfirmDiscard() Then Return
        CloseEditors()
        Machines.Clear()
        RefreshView()
        RunWizard()
    End Sub

    Private Sub RunWizard()
        LoadDb()
        Do
            Dim remaining As Integer = MaxFiles - TotalEditFiles
            If remaining <= 0 Then
                MessageBox.Show($"Limit of {MaxFiles} files reached.", "PFcheck", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Do
            End If

            Dim folder As String = PickMachineFolder()
            If folder Is Nothing Then Exit Do
            If Machines.Any(Function(x) String.Equals(x.FolderPath, folder, StringComparison.OrdinalIgnoreCase)) Then
                MessageBox.Show("This folder is already in the job.", "PFcheck", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Continue Do
            End If

            Dim m As MachineEntry = ScanMachine(folder)
            If m.Checks.Count = 0 Then
                MessageBox.Show($"No CheckNNN folders found in:{vbCrLf}{folder}", "PFcheck", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Continue Do
            End If

            Dim n As Integer = AskEditCount(m.Name, m.Checks.Count, remaining)
            If n = 0 Then Exit Do
            ApplyEditCount(m, n)
            Machines.Add(m)
            RefreshView()
            PromptFixes(m)
            RefreshView()

            If TotalEditFiles >= MaxFiles Then
                MessageBox.Show($"Limit of {MaxFiles} files reached.", "PFcheck", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Do
            End If
            If MessageBox.Show($"{m.Name}: editing {String.Join(", ", m.Checks.Where(Function(c) c.IsEdited).Select(Function(c) c.DirName))}{vbCrLf}" &
                               $"Files to edit: {TotalEditFiles}/{MaxFiles}.{vbCrLf}{vbCrLf}Edit another machine?", "PFcheck",
                               MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Exit Do
        Loop
    End Sub

    Private Function PickMachineFolder() As String
        Using dlg As New FolderBrowserDialog With {
            .Description = "Select machine folder inside KMG_Archive", .ShowNewFolderButton = False}
            If Machines.Count > 0 Then
                dlg.SelectedPath = Path.GetDirectoryName(Machines.Last().FolderPath)
            ElseIf Directory.Exists(DefaultArchive) Then
                dlg.SelectedPath = DefaultArchive
            End If
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return Nothing

            Dim p As String = dlg.SelectedPath.TrimEnd("\"c)
            Dim parent As String = Path.GetFileName(Path.GetDirectoryName(p))
            If Not String.Equals(parent, "KMG_Archive", StringComparison.OrdinalIgnoreCase) Then
                If MessageBox.Show($"Selected folder is not directly inside KMG_Archive:{vbCrLf}{p}{vbCrLf}{vbCrLf}Use it anyway?",
                                   "PFcheck", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) <> DialogResult.Yes Then Return Nothing
            End If
            Return p
        End Using
    End Function

    Private Function AskEditCount(machineName As String, checkCount As Integer, remaining As Integer) As Integer
        Dim result As Integer = 0
        Using f As New Form With {
            .Text = "PFcheck – " & machineName, .FormBorderStyle = FormBorderStyle.FixedDialog,
            .StartPosition = FormStartPosition.CenterParent, .MinimizeBox = False, .MaximizeBox = False,
            .ShowInTaskbar = False, .ClientSize = New Size(400, 118)}
            Dim lbl As New Label With {
                .Text = $"{machineName}: {checkCount} check folder(s) found.{vbCrLf}Which checks will be edited?",
                .Location = New Point(12, 12), .Size = New Size(376, 44)}
            Dim b1 As New Button With {.Text = "Last 1", .Location = New Point(12, 72), .Size = New Size(118, 32)}
            Dim b2 As New Button With {.Text = "Last 2", .Location = New Point(141, 72), .Size = New Size(118, 32),
                .Enabled = checkCount >= 2 AndAlso remaining >= 2}
            Dim bc As New Button With {.Text = "Cancel", .Location = New Point(270, 72), .Size = New Size(118, 32)}
            AddHandler b1.Click, Sub()
                                     result = 1
                                     f.Close()
                                 End Sub
            AddHandler b2.Click, Sub()
                                     result = 2
                                     f.Close()
                                 End Sub
            AddHandler bc.Click, Sub()
                                     result = 0
                                     f.Close()
                                 End Sub
            f.Controls.AddRange(New Control() {lbl, b1, b2, bc})
            f.AcceptButton = b1
            f.CancelButton = bc
            f.ShowDialog(Me)
        End Using
        Return result
    End Function

    Private Sub Recheck(prompt As Boolean, askDiscard As Boolean)
        If askDiscard AndAlso Not ConfirmDiscard() Then Return
        LoadDb()
        CloseEditors()
        For i As Integer = 0 To Machines.Count - 1
            Dim old As MachineEntry = Machines(i)
            Dim m As MachineEntry = ScanMachine(old.FolderPath)
            ApplyEditCount(m, Math.Min(old.EditCount, m.Checks.Count))
            Machines(i) = m
        Next
        RefreshView()
        If prompt Then
            For Each m As MachineEntry In Machines
                PromptFixes(m)
            Next
            RefreshView()
        End If
    End Sub

    ' ======================= Scanning / validation =======================
    Public Shared Function ScanMachine(folder As String) As MachineEntry
        Dim m As New MachineEntry With {.FolderPath = folder, .Name = Path.GetFileName(folder.TrimEnd("\"c))}
        If Not Directory.Exists(folder) Then
            m.FolderIssues.Add("Folder does not exist")
            Return m
        End If
        For Each d As String In Directory.GetDirectories(folder)
            Dim dn As String = Path.GetFileName(d)
            Dim mt As Match = CheckDirRx.Match(dn)
            If mt.Success Then
                m.Checks.Add(ReadCheck(m, d, dn, Integer.Parse(mt.Groups(1).Value, CultureInfo.InvariantCulture)))
            Else
                m.Notes.Add($"Other subfolder ignored: {dn}")
            End If
        Next
        For Each f As String In Directory.GetFiles(folder)
            m.Notes.Add($"File in machine folder: {Path.GetFileName(f)}")
        Next
        m.Checks.Sort(Function(a, b) a.Number.CompareTo(b.Number))
        For Each g In m.Checks.GroupBy(Function(c) c.Number).Where(Function(x) x.Count() > 1)
            m.FolderIssues.Add($"Duplicate check number {g.Key}: " & String.Join(", ", g.Select(Function(c) c.DirName)))
        Next
        Return m
    End Function

    ''' <summary>Structural checks (file level). Content checks are in Evaluate.</summary>
    Private Shared Function ReadCheck(m As MachineEntry, dirPath As String, dirName As String, number As Integer) As CheckEntry
        Dim c As New CheckEntry With {.Machine = m, .DirPath = dirPath, .DirName = dirName, .Number = number}

        Dim files As String() = Directory.GetFiles(dirPath, "*.check")
        If files.Length = 0 Then
            c.FileIssues.Add("No .check file in folder")
            Return c
        End If
        If files.Length > 1 Then
            c.FileIssues.Add($"{files.Length} .check files (expected 1): " & String.Join(", ", files.Select(Function(f) Path.GetFileName(f))))
            Return c
        End If
        c.FilePath = files(0)

        Dim baseName As String = Path.GetFileNameWithoutExtension(c.FilePath)
        If Not String.Equals(baseName, m.Name, StringComparison.Ordinal) Then
            c.FileIssues.Add($"File name ""{baseName}"" ≠ folder ""{m.Name}""")
        End If

        Try
            c.OrigBytes = File.ReadAllBytes(c.FilePath)
        Catch ex As Exception
            c.FileIssues.Add("Cannot read file: " & ex.Message)
            c.FilePath = Nothing
            Return c
        End Try
        Dim bytes As Byte() = c.OrigBytes

        If bytes.Length >= 3 AndAlso bytes(0) = &HEF AndAlso bytes(1) = &HBB AndAlso bytes(2) = &HBF Then
            c.FileIssues.Add("UTF-8 BOM present")
        End If

        Dim encName As String = Nothing
        Dim text As String = DecodeCheck(bytes, encName)
        c.EncodingName = encName
        If text Is Nothing Then
            c.FileIssues.Add("Encoding is neither UTF-8 nor Windows-1252")
            text = Utf8Lenient.GetString(bytes)
        End If

        Dim bareLf As Integer = Regex.Matches(text, "(?<!\r)\n").Count
        Dim bareCr As Integer = Regex.Matches(text, "\r(?!\n)").Count
        If bareLf > 0 Then c.FileIssues.Add($"{bareLf} LF-only line ending(s), expected CRLF")
        If bareCr > 0 Then c.FileIssues.Add($"{bareCr} CR-only line ending(s), expected CRLF")
        If Not text.EndsWith(vbCrLf) Then c.FileIssues.Add("Missing CRLF at end of file")

        Dim lines As List(Of String) = SplitLines(text)
        c.OrigLines = lines
        c.Lines = New List(Of String)(lines)

        If lines.Count = ClosedLines Then
            c.IsClosed = True
        ElseIf lines.Count <> OpenLines Then
            c.FileIssues.Add($"{lines.Count} lines, expected {OpenLines} (open) or {ClosedLines} (closed)")
        End If

        If lines.Count >= SignatureCount Then
            For i As Integer = lines.Count - SignatureCount To lines.Count - 1
                If lines(i) <> SignatureText Then
                    c.FileIssues.Add($"Signature block mismatch at line {i + 1}: ""{lines(i)}""")
                    Exit For
                End If
            Next
        Else
            c.FileIssues.Add("File too short")
        End If
        Return c
    End Function

    ''' <summary>Content checks on staged lines. Re-run after every change.</summary>
    Private Shared Sub Evaluate(c As CheckEntry)
        c.ContentErrors.Clear()
        c.Warnings.Clear()
        If c.IsEdited AndAlso c.IsClosed Then c.ContentErrors.Add("Closed check (etalon reference removed) – cannot be edited")
        If c.FilePath Is Nothing OrElse c.Lines.Count < YearLineNo Then Return

        Dim id As String = c.GetLine(IdLineNo)
        If Not String.Equals(id, c.Machine.Name, StringComparison.Ordinal) Then
            c.ContentErrors.Add($"Line {IdLineNo} ""{id}"" ≠ folder ""{c.Machine.Name}""")
        End If

        If c.GetLine(ModelLineNo).Trim() = "" Then
            Dim target As List(Of String) = If(c.IsEdited, c.ContentErrors, c.Warnings)
            target.Add($"Line {ModelLineNo} (model) is empty")
        End If

        Dim serial As String = SerialFrom(id)
        Dim expYear As Integer = BuildYearFromSerial(serial)
        If expYear = 0 Then
            c.Warnings.Add($"Line {IdLineNo}: no serial digits – build year not checked")
        ElseIf c.GetLine(YearLineNo).Trim() <> expYear.ToString(CultureInfo.InvariantCulture) Then
            c.Warnings.Add($"Line {YearLineNo} build year ""{c.GetLine(YearLineNo)}"" ≠ {expYear} (serial {serial})")
        End If

        If c.IsEdited AndAlso Not c.IsClosed AndAlso Not HeadValues.Contains(c.GetLine(HeadLineNo)) Then
            c.ContentErrors.Add($"Line {HeadLineNo} probe head ""{c.GetLine(HeadLineNo)}"" invalid – use Probe head...")
        End If

        ' PM number (line 5) vs machine DB + placement – only for checks selected for editing
        If c.IsEdited AndAlso Not c.IsClosed Then
            Dim note As String = Nothing
            Dim f As PmFix = PmProposal(c, note)
            If note IsNot Nothing Then c.Warnings.Add("PM: " & note)
            If f IsNot Nothing Then c.Warnings.Add("PM: " & f.Text)
        End If
    End Sub

    Private Shared Function PmStatus(c As CheckEntry) As String
        Dim note As String = Nothing
        Dim exp As String = ExpectedPm(c.GetLine(IdLineNo), note)
        If exp Is Nothing Then Return If(note, "serial not in DB")
        Return If(c.GetLine(PmLineNo).Trim() = exp, "OK (" & exp & ")", "DB: " & exp)
    End Function

    Private Class PmFix
        Public New5 As String
        Public New6 As String
        Public Text As String
    End Class

    Private Shared ReadOnly PmNumRx As New Regex("(\d+)$")

    ''' <summary>
    ''' Expected line 5 value from DB. Single machine: DB value.
    ''' Duplex (H4B_FE_RAF147811_812): lower PM + "_" + last 3 digits of the other PM -> PM37/41150_151.
    ''' </summary>
    Public Shared Function ExpectedPm(id As String, ByRef note As String) As String
        note = Nothing
        Dim m As Match = SerialRx.Match(If(id, ""))
        If Not m.Success Then Return Nothing
        Dim s1 As String = m.Value.TrimEnd("-"c)
        Dim dm As Match = Regex.Match(id.Substring(m.Index + m.Length), "^_(\d+)")
        If Not dm.Success Then Return DbLookup(s1)

        Dim suf As String = dm.Groups(1).Value
        If suf.Length > s1.Length Then
            note = $"duplex suffix ""{suf}"" longer than serial {s1}"
            Return Nothing
        End If
        Dim s2 As String = s1.Substring(0, s1.Length - suf.Length) & suf
        Dim p1 As String = DbLookup(s1)
        Dim p2 As String = DbLookup(s2)
        If p1 Is Nothing AndAlso p2 Is Nothing Then Return Nothing
        If p1 Is Nothing OrElse p2 Is Nothing Then
            note = $"duplex {s1} + {s2}: {If(p1 Is Nothing, s1, s2)} not in DB"
            Return Nothing
        End If
        Dim n1 As Match = PmNumRx.Match(p1)
        Dim n2 As Match = PmNumRx.Match(p2)
        If Not n1.Success OrElse Not n2.Success Then
            note = $"duplex PM numbers not numeric ({p1} / {p2})"
            Return Nothing
        End If
        Dim firstLower As Boolean = Long.Parse(n1.Value, CultureInfo.InvariantCulture) <= Long.Parse(n2.Value, CultureInfo.InvariantCulture)
        Dim lower As String = If(firstLower, p1, p2)
        Dim otherNum As String = If(firstLower, n2.Value, n1.Value)
        Return lower & "_" & otherNum.Substring(Math.Max(0, otherNum.Length - 3))
    End Function

    ''' <summary>
    ''' Proposed fix for line 5 (PM) and line 6 (misplaced PM). Nothing = already correct.
    ''' In DB: line 5 := DB value, line 6 cleared if it holds a PM-like value.
    ''' Not in DB: line 5 empty + PM-like line 6 -> moved to line 5.
    ''' </summary>
    Private Shared Function PmProposal(c As CheckEntry, ByRef note As String) As PmFix
        Dim expected As String = ExpectedPm(c.GetLine(IdLineNo), note)
        Dim raw5 As String = c.GetLine(PmLineNo)
        Dim raw6 As String = c.GetLine(PmLineNo + 1)
        Dim cur5 As String = raw5.Trim()
        Dim cur6 As String = raw6.Trim()
        Dim l6Pm As Boolean = cur6.Contains("/")
        Dim f As New PmFix With {.New5 = raw5, .New6 = raw6}
        Dim parts As New List(Of String)

        If expected IsNot Nothing Then
            If cur5 <> expected Then
                f.New5 = expected
                parts.Add(If(cur5 = "", $"line 5 empty → {expected}", $"line 5 ""{cur5}"" → {expected}"))
            End If
        ElseIf cur5 = "" AndAlso l6Pm Then
            f.New5 = cur6
            parts.Add($"line 5 empty → ""{cur6}"" (moved from line 6, not in DB)")
        End If
        If l6Pm AndAlso (expected IsNot Nothing OrElse f.New5 = cur6 OrElse cur5 = cur6) Then
            f.New6 = ""
            parts.Add($"line 6 ""{cur6}"" → cleared (PM belongs in line 5)")
        End If

        If parts.Count = 0 Then Return Nothing
        f.Text = String.Join("; ", parts)
        Return f
    End Function

    Private Shared Sub ApplyEditCount(m As MachineEntry, n As Integer)
        m.EditCount = n
        For i As Integer = 0 To m.Checks.Count - 1
            m.Checks(i).IsEdited = i >= m.Checks.Count - n
            Evaluate(m.Checks(i))
        Next
        CrossCheck(m)
    End Sub

    Private Sub EvaluateAll()
        For Each m As MachineEntry In Machines
            For Each c As CheckEntry In m.Checks
                Evaluate(c)
            Next
            CrossCheck(m)
        Next
    End Sub

    ''' <summary>Offers fixes for model (line 19) and build year (line 21) in editable checks of a machine.</summary>
    Private Sub PromptFixes(m As MachineEntry)
        Dim ed As List(Of CheckEntry) = m.Checks.Where(Function(c) c.Editable).ToList()
        If ed.Count = 0 Then Return

        ' --- Model ---
        Dim noModel As List(Of CheckEntry) = ed.Where(Function(c) c.GetLine(ModelLineNo).Trim() = "").ToList()
        If noModel.Count > 0 Then
            Dim suggestion As String = m.Checks.Select(Function(c) c.GetLine(ModelLineNo).Trim()).
                                       LastOrDefault(Function(s) s <> "")
            Dim v As String = Microsoft.VisualBasic.Interaction.InputBox(
                $"Line {ModelLineNo} (model) is empty in:{vbCrLf}" &
                String.Join(vbCrLf, noModel.Select(Function(c) "  " & c.Label)) &
                $"{vbCrLf}{vbCrLf}Enter model:", "PFcheck – model", If(suggestion, ""))
            v = Sanitize(v).Trim()
            If v <> "" Then
                For Each c As CheckEntry In noModel
                    c.Lines(ModelLineNo - 1) = v
                Next
            End If
        End If

        ' --- Build year ---
        Dim wrong As New List(Of Tuple(Of CheckEntry, Integer))
        For Each c As CheckEntry In ed
            Dim y As Integer = BuildYearFromSerial(SerialFrom(c.GetLine(IdLineNo)))
            If y <> 0 AndAlso c.GetLine(YearLineNo).Trim() <> y.ToString(CultureInfo.InvariantCulture) Then
                wrong.Add(Tuple.Create(c, y))
            End If
        Next
        If wrong.Count > 0 Then
            Dim msg As String = $"Line {YearLineNo} (build year) does not match serial:{vbCrLf}{vbCrLf}" &
                String.Join(vbCrLf, wrong.Select(Function(w) $"  {w.Item1.Label}:  ""{w.Item1.GetLine(YearLineNo)}"" → {w.Item2}")) &
                $"{vbCrLf}{vbCrLf}Fix?"
            If MessageBox.Show(msg, "PFcheck – build year", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                For Each w In wrong
                    w.Item1.Lines(YearLineNo - 1) = w.Item2.ToString(CultureInfo.InvariantCulture)
                Next
            End If
        End If

        ' --- PM number (line 5) vs machine DB, misplaced PM in line 6 ---
        Dim pmFix As New List(Of Tuple(Of CheckEntry, PmFix))
        For Each c As CheckEntry In ed
            Dim note As String = Nothing
            Dim f As PmFix = PmProposal(c, note)
            If f IsNot Nothing Then pmFix.Add(Tuple.Create(c, f))
        Next
        If pmFix.Count > 0 Then
            Dim msg As String = $"PM number (line {PmLineNo}):{vbCrLf}{vbCrLf}" &
                String.Join(vbCrLf, pmFix.Select(Function(p) $"  {p.Item1.Label}:{vbCrLf}      {p.Item2.Text}")) &
                $"{vbCrLf}{vbCrLf}Fix?"
            If MessageBox.Show(msg, "PFcheck – PM number", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                For Each p In pmFix
                    p.Item1.Lines(PmLineNo - 1) = p.Item2.New5
                    p.Item1.Lines(PmLineNo) = p.Item2.New6
                Next
            End If
        End If

        For Each c As CheckEntry In m.Checks
            Evaluate(c)
        Next
        CrossCheck(m)
    End Sub

    ' ======================= Editing =======================
    ''' <summary>Called by an editor after a cell edit. Asks for scope, stages the change. False = reverted.</summary>
    Friend Function ApplyChange(src As CheckEntry, lineNo As Integer, newValue As String) As Boolean
        Dim v As String = Sanitize(newValue)
        Dim old As String = src.GetLine(lineNo)
        If v = old Then Return False

        Dim targets As List(Of CheckEntry) = AskScope(src, lineNo, old, v, v <> newValue)
        If targets Is Nothing OrElse targets.Count = 0 Then Return False

        For Each t As CheckEntry In targets
            If lineNo >= 1 AndAlso lineNo <= t.Lines.Count Then t.Lines(lineNo - 1) = v
        Next
        AfterChange()
        Return True
    End Function

    Private Class CheckItem
        Public ReadOnly C As CheckEntry
        Private ReadOnly txt As String
        Public Sub New(c As CheckEntry, lineNo As Integer)
            Me.C = c
            txt = $"{c.Label,-34}  line {lineNo}: ""{c.GetLine(lineNo)}"""
        End Sub
        Public Overrides Function ToString() As String
            Return txt
        End Function
    End Class

    Private Function AskScope(src As CheckEntry, lineNo As Integer, oldVal As String, newVal As String, sanitized As Boolean) As List(Of CheckEntry)
        Dim editable As List(Of CheckEntry) = AllChecks.Where(Function(c) c.Editable).ToList()
        Dim group As List(Of CheckEntry) = src.Machine.Checks.Where(Function(c) c.Editable).ToList()
        Dim note As String = If(sanitized, $"{vbCrLf}(value adjusted to WMAccept charset)", "")

        If editable.Count <= 1 Then
            If sanitized Then MessageBox.Show($"Value adjusted to WMAccept charset:{vbCrLf}""{newVal}""", "PFcheck",
                                              MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return New List(Of CheckEntry) From {src}
        End If

        Using f As New Form With {
            .Text = "PFcheck – apply change to...", .FormBorderStyle = FormBorderStyle.FixedDialog,
            .StartPosition = FormStartPosition.CenterParent, .MinimizeBox = False, .MaximizeBox = False,
            .ShowInTaskbar = False, .ClientSize = New Size(640, 420)}
            Dim lbl As New Label With {
                .Text = $"{src.Label}{vbCrLf}Line {lineNo}:  ""{oldVal}""  →  ""{newVal}""{note}",
                .Location = New Point(12, 10), .Size = New Size(616, 58), .Font = New Font("Consolas", 9.75F)}
            Dim rbThis As New RadioButton With {.Text = "This file only", .Location = New Point(12, 76), .AutoSize = True, .Checked = True}
            Dim rbGroup As New RadioButton With {.Text = $"This machine – all editable checks ({group.Count})",
                .Location = New Point(12, 102), .AutoSize = True, .Enabled = group.Count > 1}
            Dim rbAll As New RadioButton With {.Text = $"All editable files in job ({editable.Count})",
                .Location = New Point(12, 128), .AutoSize = True}
            Dim rbSel As New RadioButton With {.Text = "Selected files:", .Location = New Point(12, 154), .AutoSize = True}
            Dim clb As New CheckedListBox With {.Location = New Point(30, 180), .Size = New Size(598, 190),
                .CheckOnClick = True, .Enabled = False, .Font = New Font("Consolas", 9.0F), .HorizontalScrollbar = True}
            For Each c As CheckEntry In editable
                clb.Items.Add(New CheckItem(c, lineNo), c Is src)
            Next
            AddHandler rbSel.CheckedChanged, Sub() clb.Enabled = rbSel.Checked
            Dim bOk As New Button With {.Text = "Apply", .DialogResult = DialogResult.OK, .Location = New Point(436, 380), .Size = New Size(90, 30)}
            Dim bCancel As New Button With {.Text = "Cancel", .DialogResult = DialogResult.Cancel, .Location = New Point(538, 380), .Size = New Size(90, 30)}
            f.Controls.AddRange(New Control() {lbl, rbThis, rbGroup, rbAll, rbSel, clb, bOk, bCancel})
            f.AcceptButton = bOk
            f.CancelButton = bCancel

            If f.ShowDialog(Me) <> DialogResult.OK Then Return Nothing
            If rbThis.Checked Then Return New List(Of CheckEntry) From {src}
            If rbGroup.Checked Then Return group
            If rbAll.Checked Then Return editable
            Return clb.CheckedItems.Cast(Of CheckItem)().Select(Function(i) i.C).ToList()
        End Using
    End Function

    ' ======================= Quick actions =======================
    Public Const PartialLineNo As Integer = 18
    Private Shared ReadOnly CompanyLineNos As Integer() = {7, 8, 9, 10, 11, 12, 13}
    Private Shared ReadOnly CompanyNames As String() = {"Company", "Department", "Street", "City", "Responsible person", "Building", "Air-conditioned"}

    Private Sub AfterChange()
        EvaluateAll()
        RefreshView()
        For Each ed As CheckEditor In openEditors.ToList()
            Dim e2 As CheckEditor = ed
            e2.BeginInvoke(Sub() e2.RefreshFromModel())
        Next
    End Sub

    Private Shared Function DescribeChanges(changes As List(Of Tuple(Of CheckEntry, Integer, String))) As String
        Dim sb As New StringBuilder()
        For Each g In changes.GroupBy(Function(x) x.Item1)
            sb.AppendLine(g.Key.Label)
            For Each ch In g.OrderBy(Function(x) x.Item2)
                sb.AppendLine($"   L{ch.Item2,-4} ""{ch.Item1.GetLine(ch.Item2)}""  →  ""{ch.Item3}""")
            Next
            sb.AppendLine()
        Next
        Return sb.ToString()
    End Function

    Private Sub StageChanges(changes As List(Of Tuple(Of CheckEntry, Integer, String)))
        For Each ch In changes
            If ch.Item2 >= 1 AndAlso ch.Item2 <= ch.Item1.Lines.Count Then ch.Item1.Lines(ch.Item2 - 1) = ch.Item3
        Next
        AfterChange()
    End Sub

    Private Sub EditCompanyDetails()
        Dim ed As List(Of CheckEntry) = AllChecks.Where(Function(c) c.Editable).ToList()
        If ed.Count = 0 Then
            MessageBox.Show("No editable files in job.", "PFcheck", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim n As Integer = CompanyLineNos.Length
        Dim inputs(n - 1) As Control
        Dim applies(n - 1) As CheckBox
        Dim commons(n - 1) As String

        Using f As New Form With {
            .Text = "PFcheck – company details", .FormBorderStyle = FormBorderStyle.FixedDialog,
            .StartPosition = FormStartPosition.CenterParent, .MinimizeBox = False, .MaximizeBox = False,
            .ShowInTaskbar = False, .ClientSize = New Size(760, 312)}
            Dim tip As New ToolTip()
            Dim hdr As New Label With {.Text = $"Apply   Field                     Value (most common)  →  applied to all {ed.Count} editable file(s)",
                .Location = New Point(8, 8), .AutoSize = True, .ForeColor = Color.Gray}
            f.Controls.Add(hdr)

            For i As Integer = 0 To n - 1
                Dim lineNo As Integer = CompanyLineNos(i)
                Dim values As List(Of String) = ed.Select(Function(c) c.GetLine(lineNo)).ToList()
                Dim distinct As List(Of String) = values.Distinct().ToList()
                Dim common As String = values.GroupBy(Function(v) v).OrderByDescending(Function(g) g.Count()).First().Key
                commons(i) = common
                Dim y As Integer = 32 + i * 32

                Dim chk As New CheckBox With {.Location = New Point(16, y + 3), .AutoSize = True}
                Dim lbl As New Label With {.Text = $"L{lineNo}  {CompanyNames(i)}", .Location = New Point(44, y + 4), .Size = New Size(170, 22)}
                Dim inp As Control
                If lineNo = 13 Then
                    Dim cb As New ComboBox With {.DropDownStyle = ComboBoxStyle.DropDown}
                    Dim items As New List(Of String) From {"Ano", "Nie"}
                    For Each d As String In distinct
                        If d.Trim() <> "" AndAlso Not items.Contains(d) Then items.Add(d)
                    Next
                    cb.Items.AddRange(items.Cast(Of Object)().ToArray())
                    inp = cb
                Else
                    inp = New TextBox()
                End If
                inp.Location = New Point(216, y)
                inp.Size = New Size(300, 24)
                inp.Text = common
                inp.Font = New Font("Consolas", 10.0F)

                Dim info As New Label With {.Location = New Point(526, y + 4), .Size = New Size(226, 22), .AutoEllipsis = True}
                If distinct.Count > 1 Then
                    info.Text = $"differs ({distinct.Count} values)"
                    info.ForeColor = ColWarn
                    tip.SetToolTip(info, String.Join(vbCrLf, distinct.Select(Function(d) $"""{d}""  ×{values.Where(Function(v) v = d).Count()}")))
                Else
                    info.Text = "same in all"
                    info.ForeColor = ColOk
                End If

                Dim idx As Integer = i
                AddHandler inp.TextChanged, Sub() applies(idx).Checked = inputs(idx).Text <> commons(idx) OrElse applies(idx).Checked
                inputs(i) = inp
                applies(i) = chk
                f.Controls.AddRange(New Control() {chk, lbl, inp, info})
            Next

            Dim bOk As New Button With {.Text = "Apply", .DialogResult = DialogResult.OK, .Location = New Point(560, 272), .Size = New Size(90, 30)}
            Dim bCancel As New Button With {.Text = "Cancel", .DialogResult = DialogResult.Cancel, .Location = New Point(662, 272), .Size = New Size(90, 30)}
            f.Controls.AddRange(New Control() {bOk, bCancel})
            f.AcceptButton = bOk
            f.CancelButton = bCancel

            If f.ShowDialog(Me) <> DialogResult.OK Then Return

            Dim targets As List(Of CheckEntry) = ed
            Dim changes As New List(Of Tuple(Of CheckEntry, Integer, String))
            For i As Integer = 0 To n - 1
                If Not applies(i).Checked Then Continue For
                Dim v As String = Sanitize(inputs(i).Text)
                For Each c As CheckEntry In targets
                    If c.GetLine(CompanyLineNos(i)) <> v Then changes.Add(Tuple.Create(c, CompanyLineNos(i), v))
                Next
            Next
            If changes.Count = 0 Then
                MessageBox.Show("Nothing to change.", "PFcheck", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            If Not ShowTextDialog($"PFcheck – company details: {changes.Count} change(s)", DescribeChanges(changes), "Stage changes") Then Return
            StageChanges(changes)
        End Using
    End Sub

    Public Const HeadLineNo As Integer = 36
    Public Shared ReadOnly HeadValues As String() = {
        "PHS1", "PHS2", "PH10", "PH10M", "PH10T", "PH10MQ", "PH20", "PH11", "PH20+", "PH10M+", "PH10T+", "PH10MQ+"}
    Private Shared ReadOnly RangeLineNos As Integer() = {25, 26, 27}
    Private Shared ReadOnly RangeRx As New Regex("^\d+(\.\d+)?$")

    Private Shared Function MakeGrid() As DataGridView
        Return New DataGridView With {
            .Dock = DockStyle.Fill, .AllowUserToAddRows = False, .AllowUserToDeleteRows = False,
            .AllowUserToResizeRows = False, .RowHeadersVisible = False, .SelectionMode = DataGridViewSelectionMode.CellSelect,
            .Font = New Font("Consolas", 10.0F), .BackgroundColor = Color.White,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, .EditMode = DataGridViewEditMode.EditOnEnter}
    End Function

    Private Function MakeGridForm(title As String, grid As DataGridView, status As Label, okText As String) As Form
        Dim f As New Form With {.Text = title, .StartPosition = FormStartPosition.CenterParent,
                                .Size = New Size(760, 460), .MinimizeBox = False, .ShowInTaskbar = False}
        Dim pnl As New FlowLayoutPanel With {.Dock = DockStyle.Bottom, .AutoSize = True,
                                             .FlowDirection = FlowDirection.RightToLeft, .Padding = New Padding(6)}
        Dim bCancel As New Button With {.Text = "Cancel", .DialogResult = DialogResult.Cancel, .AutoSize = True}
        Dim bOk As New Button With {.Text = okText, .DialogResult = DialogResult.OK, .AutoSize = True}
        pnl.Controls.AddRange(New Control() {bCancel, bOk, status})
        status.AutoSize = True
        status.Margin = New Padding(3, 8, 20, 3)
        f.Controls.Add(grid)
        f.Controls.Add(pnl)
        grid.BringToFront()
        f.CancelButton = bCancel
        Return f
    End Function

    ''' <summary>Line 36 probe head per editable file. Dialog cannot be closed while any value is invalid.</summary>
    Private Sub EditHeads()
        Dim ed As List(Of CheckEntry) = AllChecks.Where(Function(c) c.Editable).ToList()
        If ed.Count = 0 Then
            MessageBox.Show("No editable files in job.", "PFcheck", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim grid As DataGridView = MakeGrid()
        Dim colFile As New DataGridViewTextBoxColumn With {.HeaderText = "File", .ReadOnly = True, .FillWeight = 160}
        Dim colCur As New DataGridViewTextBoxColumn With {.HeaderText = $"Current L{HeadLineNo}", .ReadOnly = True, .FillWeight = 80}
        Dim colNew As New DataGridViewComboBoxColumn With {.HeaderText = "Head", .FillWeight = 80,
            .DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton, .FlatStyle = FlatStyle.Flat}
        colNew.Items.AddRange(HeadValues.Cast(Of Object)().ToArray())
        grid.Columns.AddRange(New DataGridViewColumn() {colFile, colCur, colNew})
        For Each c As CheckEntry In ed
            Dim cur As String = c.GetLine(HeadLineNo)
            grid.Rows.Add(c.Label, $"""{cur}""", If(HeadValues.Contains(cur), cur, Nothing))
        Next

        Dim status As New Label()
        Dim invalidCount As Func(Of Integer) =
            Function() grid.Rows.Cast(Of DataGridViewRow)().Where(Function(r) Not HeadValues.Contains(CStr(r.Cells(2).Value))).Count()
        Dim recolor As Action =
            Sub()
                For Each r As DataGridViewRow In grid.Rows
                    Dim v As String = CStr(r.Cells(2).Value)
                    Dim cur As String = ed(r.Index).GetLine(HeadLineNo)
                    r.DefaultCellStyle.BackColor = If(Not HeadValues.Contains(v), Color.MistyRose,
                                                      If(v <> cur, ColEditBack, Color.White))
                Next
                Dim n As Integer = invalidCount()
                status.Text = If(n = 0, "All heads valid", $"{n} invalid head value(s) – select a valid head")
                status.ForeColor = If(n = 0, ColOk, ColErr)
            End Sub

        AddHandler grid.CurrentCellDirtyStateChanged, Sub()
                                                          If grid.IsCurrentCellDirty Then grid.CommitEdit(DataGridViewDataErrorContexts.Commit)
                                                      End Sub
        AddHandler grid.CellValueChanged, Sub(s, e) recolor()
        AddHandler grid.DataError, Sub(s, e) e.ThrowException = False

        Dim changes As New List(Of Tuple(Of CheckEntry, Integer, String))
        Using f As Form = MakeGridForm("PFcheck – probe head (line 36)", grid, status, "Apply")
            AddHandler f.FormClosing,
                Sub(s, e)
                    If e.CloseReason = CloseReason.WindowsShutDown OrElse e.CloseReason = CloseReason.ApplicationExitCall Then Return
                    If invalidCount() > 0 Then
                        MessageBox.Show("Every file must have a valid probe head:" & vbCrLf & vbCrLf & String.Join(", ", HeadValues),
                                        "PFcheck – invalid head", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        e.Cancel = True
                    End If
                End Sub
            AddHandler f.Shown, Sub() recolor()
            If f.ShowDialog(Me) <> DialogResult.OK Then Return

            For i As Integer = 0 To ed.Count - 1
                Dim v As String = CStr(grid.Rows(i).Cells(2).Value)
                If v <> ed(i).GetLine(HeadLineNo) Then changes.Add(Tuple.Create(ed(i), HeadLineNo, v))
            Next
        End Using
        If changes.Count = 0 Then Return
        If Not ShowTextDialog($"PFcheck – probe head: {changes.Count} change(s)", DescribeChanges(changes), "Stage changes") Then Return
        StageChanges(changes)
    End Sub

    ''' <summary>Lines 25/26/27 = X/Y/Z measuring range. Rarely changed.</summary>
    Private Sub EditRanges()
        Dim ed As List(Of CheckEntry) = AllChecks.Where(Function(c) c.Editable).ToList()
        If ed.Count = 0 Then
            MessageBox.Show("No editable files in job.", "PFcheck", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If MessageBox.Show("Machine ranges are almost never edited." & vbCrLf &
                           "They change only when a machine is extended, or shortened by added automation – typically once in a decade." &
                           vbCrLf & vbCrLf & "Continue?",
                           "PFcheck – ranges", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return

        Dim grid As DataGridView = MakeGrid()
        Dim colFile As New DataGridViewTextBoxColumn With {.HeaderText = "File", .ReadOnly = True, .FillWeight = 160}
        grid.Columns.Add(colFile)
        Dim axes As String() = {"X", "Y", "Z"}
        For k As Integer = 0 To 2
            grid.Columns.Add(New DataGridViewTextBoxColumn With {.HeaderText = $"{axes(k)}  (L{RangeLineNos(k)})", .FillWeight = 60})
        Next
        For Each c As CheckEntry In ed
            grid.Rows.Add(c.Label, c.GetLine(RangeLineNos(0)), c.GetLine(RangeLineNos(1)), c.GetLine(RangeLineNos(2)))
        Next

        Dim status As New Label()
        Dim isBad As Func(Of Object, Boolean) = Function(o) Not RangeRx.IsMatch(If(CStr(o), "").Trim())
        Dim recolor As Action =
            Sub()
                Dim bad As Integer = 0
                For Each r As DataGridViewRow In grid.Rows
                    For k As Integer = 0 To 2
                        Dim cell As DataGridViewCell = r.Cells(k + 1)
                        Dim orig As String = ed(r.Index).GetLine(RangeLineNos(k))
                        If isBad(cell.Value) Then
                            cell.Style.BackColor = Color.MistyRose
                            bad += 1
                        ElseIf CStr(cell.Value).Trim() <> orig Then
                            cell.Style.BackColor = ColEditBack
                        Else
                            cell.Style.BackColor = Color.White
                        End If
                        cell.ToolTipText = $"original: ""{orig}"""
                    Next
                Next
                status.Text = If(bad = 0, "Ranges in mm, numbers only", $"{bad} invalid value(s) – numbers only")
                status.ForeColor = If(bad = 0, SystemColors.GrayText, ColErr)
            End Sub
        AddHandler grid.CellValueChanged, Sub(s, e) recolor()

        Dim changes As New List(Of Tuple(Of CheckEntry, Integer, String))
        Using f As Form = MakeGridForm("PFcheck – machine ranges (lines 25–27)", grid, status, "Apply")
            AddHandler f.FormClosing,
                Sub(s, e)
                    If f.DialogResult <> DialogResult.OK Then Return
                    If grid.Rows.Cast(Of DataGridViewRow)().Any(Function(r) Enumerable.Range(1, 3).Any(Function(k) isBad(r.Cells(k).Value))) Then
                        MessageBox.Show("Ranges must be numbers.", "PFcheck", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        e.Cancel = True
                    End If
                End Sub
            AddHandler f.Shown, Sub() recolor()
            If f.ShowDialog(Me) <> DialogResult.OK Then Return

            For i As Integer = 0 To ed.Count - 1
                For k As Integer = 0 To 2
                    Dim v As String = CStr(grid.Rows(i).Cells(k + 1).Value).Trim()
                    If v <> ed(i).GetLine(RangeLineNos(k)) Then changes.Add(Tuple.Create(ed(i), RangeLineNos(k), v))
                Next
            Next
        End Using
        If changes.Count = 0 Then Return
        If Not ShowTextDialog($"PFcheck – ranges: {changes.Count} change(s)", DescribeChanges(changes), "Stage changes") Then Return
        StageChanges(changes)
    End Sub

    ' ======================= Serial numbers (line 39 probe, line 17 module) =======================
    Public Const ProbeSerialLineNo As Integer = 39
    Public Const ModuleLineNo As Integer = 17
    Private Shared ReadOnly ModulePrefix As String = Sanitize("Modul. č.: ")   ' -> "Modul. c.: " (cp1252)
    Private Shared ReadOnly ModulRx As New Regex("^\s*Modul\b\.?\s*[cč]?\s*\.?\s*:?\s*", RegexOptions.IgnoreCase)
    Private Shared ReadOnly SerialTokenRx As New Regex("^[A-Za-z0-9][A-Za-z0-9-]*$")

    Public Shared Function SplitSerials(s As String) As String()
        Return If(s, "").Split(New Char() {","c, ";"c, " "c, ControlChars.Tab}, StringSplitOptions.RemoveEmptyEntries)
    End Function

    ''' <summary>Serial part of line 17: strips any "Modul. c.:" style prefix.</summary>
    Public Shared Function ModuleSerials(line As String) As String
        Dim t As String = If(line, "").Trim()
        Dim m As Match = ModulRx.Match(t)
        If m.Success AndAlso t.StartsWith("Modul", StringComparison.OrdinalIgnoreCase) Then t = t.Substring(m.Length)
        Return String.Join(", ", SplitSerials(t))
    End Function

    Public Shared Function NormSerials(s As String) As String
        Return String.Join(", ", SplitSerials(s))
    End Function

    ''' <summary>Nothing = valid. Single machine: 1 serial; duplex: 2 serials.</summary>
    Public Shared Function SerialProblem(value As String, duplex As Boolean) As String
        Dim tokens As String() = SplitSerials(value)
        Dim need As Integer = If(duplex, 2, 1)
        If tokens.Length = 0 Then Return "empty"
        If tokens.Length <> need Then Return $"{tokens.Length} serial(s), expected {need}{If(duplex, " (duplex)", "")}"
        Dim bad As String = tokens.FirstOrDefault(Function(t) Not SerialTokenRx.IsMatch(t))
        If bad IsNot Nothing Then Return $"invalid serial ""{bad}"""
        Return Nothing
    End Function

    Private Shared Function IsMachineDuplex(m As MachineEntry) As Boolean
        Dim c As CheckEntry = m.Checks.LastOrDefault(Function(x) x.FilePath IsNot Nothing AndAlso x.Lines.Count >= IdLineNo)
        Return c IsNot Nothing AndAlso IsDuplex(c.GetLine(IdLineNo))
    End Function

    ''' <summary>Per-file format warnings + cross-file equality errors for the edited checks of a machine.</summary>
    Private Shared Sub CrossCheck(m As MachineEntry)
        Dim ed As List(Of CheckEntry) = m.Checks.Where(Function(c) c.IsEdited AndAlso Not c.IsClosed AndAlso
                                                                   c.FilePath IsNot Nothing AndAlso c.Lines.Count >= ProbeSerialLineNo).ToList()
        If ed.Count = 0 Then Return
        Dim duplex As Boolean = IsMachineDuplex(m)
        For Each c As CheckEntry In ed
            Dim p39 As String = SerialProblem(c.GetLine(ProbeSerialLineNo), duplex)
            If p39 IsNot Nothing Then c.Warnings.Add($"Line {ProbeSerialLineNo} probe serial: {p39} – use Serial numbers...")
            Dim l17 As String = c.GetLine(ModuleLineNo)
            Dim p17 As String = SerialProblem(ModuleSerials(l17), duplex)
            If p17 IsNot Nothing Then
                c.Warnings.Add($"Line {ModuleLineNo} module serial: {p17} – use Serial numbers...")
            ElseIf l17 <> ModulePrefix & ModuleSerials(l17) Then
                c.Warnings.Add($"Line {ModuleLineNo} format ""{l17}"" ≠ ""{ModulePrefix}{ModuleSerials(l17)}""")
            End If
            If c.GetLine(PartialLineNo).TrimStart().StartsWith("Modul", StringComparison.OrdinalIgnoreCase) Then
                c.Warnings.Add($"Module info in line {PartialLineNo} – belongs in line {ModuleLineNo}")
            End If
        Next
        If ed.Count >= 2 Then
            If ed.Select(Function(c) NormSerials(c.GetLine(ProbeSerialLineNo))).Distinct().Count() > 1 Then
                For Each c As CheckEntry In ed
                    c.ContentErrors.Add($"Line {ProbeSerialLineNo} probe serial differs between edited checks of {m.Name}")
                Next
            End If
            If ed.Select(Function(c) ModuleSerials(c.GetLine(ModuleLineNo))).Distinct().Count() > 1 Then
                For Each c As CheckEntry In ed
                    c.ContentErrors.Add($"Line {ModuleLineNo} module serial differs between edited checks of {m.Name}")
                Next
            End If
        End If
    End Sub

    ''' <summary>One row per machine; values applied to all its editable checks (keeps "last 2" identical).</summary>
    Private Sub EditSerials()
        Dim rowsM As List(Of MachineEntry) = Machines.Where(Function(m) m.Checks.Any(Function(c) c.Editable)).ToList()
        If rowsM.Count = 0 Then
            MessageBox.Show("No editable files in job.", "PFcheck", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim grid As DataGridView = MakeGrid()
        grid.Columns.Add(New DataGridViewTextBoxColumn With {.HeaderText = "Machine", .ReadOnly = True, .FillWeight = 120})
        grid.Columns.Add(New DataGridViewTextBoxColumn With {.HeaderText = "Checks", .ReadOnly = True, .FillWeight = 80})
        grid.Columns.Add(New DataGridViewTextBoxColumn With {.HeaderText = "Type", .ReadOnly = True, .FillWeight = 45})
        grid.Columns.Add(New DataGridViewTextBoxColumn With {.HeaderText = $"Probe serial (L{ProbeSerialLineNo})", .FillWeight = 90})
        grid.Columns.Add(New DataGridViewTextBoxColumn With {.HeaderText = $"Module serial (L{ModuleLineNo})", .FillWeight = 90})
        grid.Columns.Add(New DataGridViewTextBoxColumn With {.HeaderText = "Note", .ReadOnly = True, .FillWeight = 90})

        Dim duplexOf As New List(Of Boolean)
        Dim origP As New List(Of String)
        Dim origM As New List(Of String)
        For Each m As MachineEntry In rowsM
            Dim ed As List(Of CheckEntry) = m.Checks.Where(Function(c) c.Editable).ToList()
            Dim newest As CheckEntry = ed.Last()
            Dim dup As Boolean = IsMachineDuplex(m)
            Dim probes As List(Of String) = ed.Select(Function(c) NormSerials(c.GetLine(ProbeSerialLineNo))).Distinct().ToList()
            Dim mods As List(Of String) = ed.Select(Function(c) ModuleSerials(c.GetLine(ModuleLineNo))).Distinct().ToList()
            Dim modVal As String = ModuleSerials(newest.GetLine(ModuleLineNo))
            Dim notes As New List(Of String)
            If modVal = "" AndAlso newest.GetLine(PartialLineNo).TrimStart().StartsWith("Modul", StringComparison.OrdinalIgnoreCase) Then
                modVal = ModuleSerials(newest.GetLine(PartialLineNo))
                notes.Add("module taken from L18")
            End If
            If probes.Count > 1 Then notes.Add("L39 differs")
            If mods.Count > 1 Then notes.Add("L17 differs")
            Dim probeVal As String = NormSerials(newest.GetLine(ProbeSerialLineNo))
            grid.Rows.Add(m.Name, String.Join(", ", ed.Select(Function(c) c.DirName)), If(dup, "duplex", "single"),
                          probeVal, modVal, String.Join("; ", notes))
            Dim r As DataGridViewRow = grid.Rows(grid.Rows.Count - 1)
            r.Cells(3).ToolTipText = "current: " & String.Join(" | ", ed.Select(Function(c) $"{c.DirName} ""{c.GetLine(ProbeSerialLineNo)}"""))
            r.Cells(4).ToolTipText = "current: " & String.Join(" | ", ed.Select(Function(c) $"{c.DirName} ""{c.GetLine(ModuleLineNo)}"""))
            duplexOf.Add(dup)
            origP.Add(probeVal)
            origM.Add(modVal)
        Next

        Dim status As New Label()
        Dim problemAt As Func(Of Integer, Integer, String) =
            Function(row, col) SerialProblem(CStr(grid.Rows(row).Cells(col).Value), duplexOf(row))
        Dim recolor As Action =
            Sub()
                Dim bad As Integer = 0
                For i As Integer = 0 To grid.Rows.Count - 1
                    For Each col As Integer In {3, 4}
                        Dim cell As DataGridViewCell = grid.Rows(i).Cells(col)
                        Dim prob As String = problemAt(i, col)
                        Dim orig As String = If(col = 3, origP(i), origM(i))
                        If prob IsNot Nothing Then
                            cell.Style.BackColor = Color.MistyRose
                            bad += 1
                        ElseIf NormSerials(CStr(cell.Value)) <> orig Then
                            cell.Style.BackColor = ColEditBack
                        Else
                            cell.Style.BackColor = Color.White
                        End If
                    Next
                Next
                status.Text = If(bad = 0, "Single: 1 serial, duplex: 2 serials (comma separated)", $"{bad} invalid value(s)")
                status.ForeColor = If(bad = 0, SystemColors.GrayText, ColErr)
            End Sub
        AddHandler grid.CellValueChanged, Sub(s, e) recolor()

        Dim changes As New List(Of Tuple(Of CheckEntry, Integer, String))
        Using f As Form = MakeGridForm("PFcheck – serial numbers (probe L39, module L17)", grid, status, "Apply")
            AddHandler f.FormClosing,
                Sub(s, e)
                    If f.DialogResult <> DialogResult.OK Then Return
                    For i As Integer = 0 To grid.Rows.Count - 1
                        For Each col As Integer In {3, 4}
                            Dim prob As String = problemAt(i, col)
                            If prob IsNot Nothing Then
                                MessageBox.Show($"{rowsM(i).Name} – {grid.Columns(col).HeaderText}: {prob}", "PFcheck",
                                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                e.Cancel = True
                                Return
                            End If
                        Next
                    Next
                End Sub
            AddHandler f.Shown, Sub() recolor()
            If f.ShowDialog(Me) <> DialogResult.OK Then Return

            For i As Integer = 0 To rowsM.Count - 1
                Dim probe As String = NormSerials(CStr(grid.Rows(i).Cells(3).Value))
                Dim modLine As String = ModulePrefix & NormSerials(CStr(grid.Rows(i).Cells(4).Value))
                For Each c As CheckEntry In rowsM(i).Checks.Where(Function(x) x.Editable)
                    If c.GetLine(ProbeSerialLineNo) <> probe Then changes.Add(Tuple.Create(c, ProbeSerialLineNo, probe))
                    If c.GetLine(ModuleLineNo) <> modLine Then changes.Add(Tuple.Create(c, ModuleLineNo, modLine))
                    If c.GetLine(PartialLineNo).TrimStart().StartsWith("Modul", StringComparison.OrdinalIgnoreCase) Then
                        changes.Add(Tuple.Create(c, PartialLineNo, ""))
                    End If
                Next
            Next
        End Using
        If changes.Count = 0 Then Return
        If Not ShowTextDialog($"PFcheck – serial numbers: {changes.Count} change(s)", DescribeChanges(changes), "Stage changes") Then Return
        StageChanges(changes)
    End Sub

    Private Sub AddPartialNotes()
        Dim changes As New List(Of Tuple(Of CheckEntry, Integer, String))
        Dim singles As New List(Of String)
        Dim skipped As New List(Of String)

        For Each m As MachineEntry In Machines
            Dim ed As List(Of CheckEntry) = m.Checks.Where(Function(c) c.Editable).OrderBy(Function(c) c.Number).ToList()
            If ed.Count = 0 Then Continue For
            If m.EditCount = 2 Then
                If ed.Count <> 2 Then
                    skipped.Add($"{m.Name}: only {ed.Count} of 2 selected checks editable")
                    Continue For
                End If
                For k As Integer = 0 To 1
                    Dim v As String = Sanitize($"Čiastkové meranie č.{k + 1}")
                    If ed(k).GetLine(PartialLineNo) <> v Then changes.Add(Tuple.Create(ed(k), PartialLineNo, v))
                Next
            Else
                singles.Add(m.Name)
                For Each c As CheckEntry In ed
                    If c.GetLine(PartialLineNo) <> "" Then changes.Add(Tuple.Create(c, PartialLineNo, ""))
                Next
            End If
        Next

        Dim notes As New StringBuilder()
        If singles.Count > 0 Then
            notes.AppendLine("Single protocol (last 1) cannot carry a sector / partial measurement note – line 18 is cleared:")
            For Each s As String In singles : notes.AppendLine("   " & s) : Next
            notes.AppendLine()
        End If
        If skipped.Count > 0 Then
            notes.AppendLine("Skipped:")
            For Each s As String In skipped : notes.AppendLine("   " & s) : Next
            notes.AppendLine()
        End If

        If changes.Count = 0 Then
            MessageBox.Show(If(notes.Length > 0, notes.ToString(), "") & "Nothing to change – line 18 already correct.",
                            "PFcheck", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If Not ShowTextDialog($"PFcheck – partial measurement: {changes.Count} change(s)",
                              notes.ToString() & DescribeChanges(changes), "Stage changes") Then Return
        StageChanges(changes)
    End Sub

    ' ======================= Save =======================
    Private Sub SaveChanges()
        Dim mods As List(Of CheckEntry) = AllChecks.Where(Function(c) c.Modified).ToList()
        If mods.Count = 0 Then
            MessageBox.Show("No changes to save.", "PFcheck", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim blocked As List(Of CheckEntry) = mods.Where(Function(c) Not c.Ok).ToList()
        If blocked.Count > 0 Then
            MessageBox.Show("Fix errors in these modified files first:" & vbCrLf & vbCrLf &
                            String.Join(vbCrLf, blocked.Select(Function(c) $"  {c.Label}: {String.Join("; ", c.Errors)}")),
                            "PFcheck", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim sb As New StringBuilder()
        For Each c As CheckEntry In mods
            sb.AppendLine($"{c.Label}   [{c.EncodingName}]")
            For i As Integer = 0 To c.Lines.Count - 1
                If c.Lines(i) <> c.OrigLines(i) Then sb.AppendLine($"   L{i + 1,-4} ""{c.OrigLines(i)}""  →  ""{c.Lines(i)}""")
            Next
            sb.AppendLine()
        Next
        If Not ShowTextDialog($"PFcheck – save {mods.Count} file(s)", sb.ToString(), "Save") Then Return

        Dim backupDir As String = Path.Combine(BackupRoot, DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture))
        Dim report As New StringBuilder()
        Dim okCount As Integer = 0
        For Each c As CheckEntry In mods
            Try
                Dim cur As Byte() = File.ReadAllBytes(c.FilePath)
                If Not cur.SequenceEqual(c.OrigBytes) Then
                    report.AppendLine($"SKIPPED {c.Label}: file changed on disk since scan")
                    Continue For
                End If
                Dim bdir As String = Path.Combine(backupDir, c.Machine.Name, c.DirName)
                Directory.CreateDirectory(bdir)
                File.WriteAllBytes(Path.Combine(bdir, Path.GetFileName(c.FilePath)), cur)

                Dim text As String = String.Join(vbCrLf, c.Lines) & vbCrLf
                Dim outBytes As Byte() = If(c.EncodingName = "cp1252", Cp1252Strict.GetBytes(text), Utf8Strict.GetBytes(text))
                Dim tmp As String = c.FilePath & ".pftmp"
                File.WriteAllBytes(tmp, outBytes)
                Try
                    File.Replace(tmp, c.FilePath, Nothing)
                Catch ex As IOException
                    File.Copy(tmp, c.FilePath, True)
                    File.Delete(tmp)
                End Try
                okCount += 1
            Catch ex As Exception
                report.AppendLine($"FAILED  {c.Label}: {ex.Message}")
            End Try
        Next

        MessageBox.Show($"Saved {okCount}/{mods.Count} file(s).{vbCrLf}Backup: {backupDir}" &
                        If(report.Length > 0, vbCrLf & vbCrLf & report.ToString(), ""),
                        "PFcheck", MessageBoxButtons.OK, If(report.Length > 0, MessageBoxIcon.Warning, MessageBoxIcon.Information))
        Recheck(prompt:=False, askDiscard:=False)
    End Sub

    Private Function ShowTextDialog(title As String, text As String, okText As String) As Boolean
        Using f As New Form With {.Text = title, .StartPosition = FormStartPosition.CenterParent,
                                  .Size = New Size(900, 560), .MinimizeBox = False, .ShowInTaskbar = False}
            Dim tb As New TextBox With {.Dock = DockStyle.Fill, .Multiline = True, .ReadOnly = True, .WordWrap = False,
                .ScrollBars = ScrollBars.Both, .Font = New Font("Consolas", 9.75F), .Text = text, .BackColor = Color.White}
            Dim pnl As New FlowLayoutPanel With {.Dock = DockStyle.Bottom, .AutoSize = True, .FlowDirection = FlowDirection.RightToLeft, .Padding = New Padding(6)}
            Dim bCancel As New Button With {.Text = "Cancel", .DialogResult = DialogResult.Cancel, .AutoSize = True}
            Dim bOk As New Button With {.Text = okText, .DialogResult = DialogResult.OK, .AutoSize = True}
            pnl.Controls.AddRange(New Control() {bCancel, bOk})
            f.Controls.Add(tb)
            f.Controls.Add(pnl)
            tb.BringToFront()
            f.CancelButton = bCancel
            Return f.ShowDialog(Me) = DialogResult.OK
        End Using
    End Function

    ' ======================= View =======================
    Private Function NodeKey(tag As Object) As String
        If TypeOf tag Is CheckEntry Then Return DirectCast(tag, CheckEntry).DirPath
        If TypeOf tag Is MachineEntry Then Return DirectCast(tag, MachineEntry).FolderPath
        Return Nothing
    End Function

    Private Sub RefreshView()
        Dim selKey As String = If(tree.SelectedNode Is Nothing, Nothing, NodeKey(tree.SelectedNode.Tag))
        Dim toSelect As TreeNode = Nothing

        tree.BeginUpdate()
        tree.Nodes.Clear()
        For Each m As MachineEntry In Machines
            Dim errs As Integer = m.Checks.Where(Function(c) Not c.Ok).Count() + m.FolderIssues.Count
            Dim warns As Integer = m.Checks.Sum(Function(c) c.Warnings.Count)
            Dim mText As String = $"{m.Name}   [edit last {m.EditCount}]   " &
                If(errs = 0, "OK", $"ERROR ({errs})") & If(warns > 0, $"   ⚠ {warns}", "")
            Dim mn As TreeNode = tree.Nodes.Add(mText)
            mn.Tag = m
            mn.ForeColor = If(errs > 0, ColErr, If(warns > 0, ColWarn, ColOk))
            If NodeKey(m) = selKey Then toSelect = mn

            For Each c As CheckEntry In m.Checks
                Dim fileText As String = If(c.FilePath Is Nothing, "(no file)", Path.GetFileName(c.FilePath))
                Dim t As String = $"{If(c.Modified, "● ", "  ")}{c.DirName,-10} {fileText}   [{If(c.EncodingName, "-")}]"
                If c.IsEdited Then t &= "   ◄ EDIT"
                If c.IsClosed Then t &= "   closed"
                If Not c.Ok Then t &= $"   ✖ {c.Errors.Count()}"
                If c.Warnings.Count > 0 Then t &= $"   ⚠ {c.Warnings.Count}"
                Dim cn As TreeNode = mn.Nodes.Add(t)
                cn.Tag = c
                cn.ForeColor = If(Not c.Ok, ColErr, If(c.IsClosed, ColClosed, If(c.Warnings.Count > 0, ColWarn, ColOk)))
                If c.IsEdited Then cn.BackColor = ColEditBack
                If NodeKey(c) = selKey Then toSelect = cn
            Next
            mn.Expand()
        Next
        tree.EndUpdate()

        Dim scanned As Integer = Machines.Sum(Function(m) m.Checks.Count)
        Dim errors As Integer = Machines.Sum(Function(m) m.Checks.Where(Function(c) Not c.Ok).Count() + m.FolderIssues.Count)
        Dim modCount As Integer = AllChecks.Where(Function(c) c.Modified).Count()
        If Machines.Count = 0 Then
            lblSummary.Text = "No job loaded. Click ""New job..."""
            lblSummary.ForeColor = SystemColors.GrayText
        Else
            lblSummary.Text = $"Machines: {Machines.Count}   Files to edit: {TotalEditFiles}/{MaxFiles}   " &
                              $"Checks: {scanned}   Errors: {errors}   Unsaved: {modCount}   DB: {Db.Count}   →   {If(AllOk, "READY", "NOT READY")}"
            lblSummary.ForeColor = If(AllOk, ColOk, ColErr)
        End If
        btnAdd.Enabled = TotalEditFiles < MaxFiles
        btnRecheck.Enabled = Machines.Count > 0
        btnSave.Enabled = modCount > 0
        btnSave.Text = If(modCount > 0, $"Save changes ({modCount})...", "Save changes...")
        btnSave.BackColor = If(modCount > 0, ColEditBack, SystemColors.Control)
        btnSave.UseVisualStyleBackColor = modCount = 0
        Dim anyEditable As Boolean = AllChecks.Any(Function(c) c.Editable)
        btnCompany.Enabled = anyEditable
        btnPartial.Enabled = anyEditable
        btnHead.Enabled = anyEditable
        btnRanges.Enabled = anyEditable
        btnSerials.Enabled = anyEditable
        btnSave.Font = New Font(btnSave.Font, If(modCount > 0, FontStyle.Bold, FontStyle.Regular))

        If toSelect IsNot Nothing Then
            tree.SelectedNode = toSelect
            ShowDetails(toSelect)
        Else
            details.Clear()
        End If
    End Sub

    Private Sub ShowDetails(node As TreeNode)
        Dim sb As New StringBuilder()
        If TypeOf node.Tag Is MachineEntry Then
            Dim m As MachineEntry = DirectCast(node.Tag, MachineEntry)
            sb.AppendLine($"Machine folder : {m.Name}")
            sb.AppendLine($"Path           : {m.FolderPath}")
            sb.AppendLine($"Check folders  : {m.Checks.Count}")
            sb.AppendLine($"Edit           : last {m.EditCount} → " &
                          String.Join(", ", m.Checks.Where(Function(c) c.IsEdited).Select(Function(c) c.DirName)))
            sb.AppendLine($"Status         : {If(m.Ok, "OK", "ERROR")}")
            If m.FolderIssues.Count > 0 Then
                sb.AppendLine().AppendLine("Folder issues:")
                For Each s As String In m.FolderIssues : sb.AppendLine("  ✖ " & s) : Next
            End If
            Dim bad = m.Checks.Where(Function(c) Not c.Ok).ToList()
            If bad.Count > 0 Then
                sb.AppendLine().AppendLine("Failing checks (block the whole machine, edited or not):")
                For Each c As CheckEntry In bad
                    sb.AppendLine($"  {c.DirName}")
                    For Each s As String In c.Errors : sb.AppendLine("    ✖ " & s) : Next
                Next
            End If
            Dim warned = m.Checks.Where(Function(c) c.Warnings.Count > 0).ToList()
            If warned.Count > 0 Then
                sb.AppendLine().AppendLine("Warnings:")
                For Each c As CheckEntry In warned
                    sb.AppendLine($"  {c.DirName}")
                    For Each s As String In c.Warnings : sb.AppendLine("    ⚠ " & s) : Next
                Next
            End If
            If DbNotes.Count > 0 Then
                sb.AppendLine().AppendLine("Machine DB:")
                For Each s As String In DbNotes : sb.AppendLine("  • " & s) : Next
            End If
            If m.Notes.Count > 0 Then
                sb.AppendLine().AppendLine("Notes:")
                For Each s As String In m.Notes : sb.AppendLine("  • " & s) : Next
            End If
        ElseIf TypeOf node.Tag Is CheckEntry Then
            Dim c As CheckEntry = DirectCast(node.Tag, CheckEntry)
            sb.AppendLine($"Check folder : {c.DirName}")
            sb.AppendLine($"Path         : {c.DirPath}")
            sb.AppendLine($"File         : {If(c.FilePath Is Nothing, "-", Path.GetFileName(c.FilePath))}")
            sb.AppendLine($"Encoding     : {If(c.EncodingName, "-")}")
            sb.AppendLine($"Lines        : {c.Lines.Count}{If(c.IsClosed, "  (closed check)", "")}")
            sb.AppendLine($"PM      L{PmLineNo}  : ""{c.GetLine(PmLineNo)}""  → {PmStatus(c)}")
            sb.AppendLine($"Model   L{ModelLineNo} : ""{c.GetLine(ModelLineNo)}""")
            sb.AppendLine($"Serial  L{IdLineNo} : ""{c.GetLine(IdLineNo)}""  → serial {If(SerialFrom(c.GetLine(IdLineNo)), "-")}")
            sb.AppendLine($"Year    L{YearLineNo} : ""{c.GetLine(YearLineNo)}""")
            sb.AppendLine($"Edited       : {If(c.IsEdited, "YES", "no")}   Editable: {If(c.Editable, "YES", "no – " & c.ReadOnlyReason())}")
            sb.AppendLine($"Status       : {If(c.Ok, If(c.IsClosed, "closed", "OK"), "ERROR")}")
            For Each s As String In c.Errors : sb.AppendLine("  ✖ " & s) : Next
            For Each s As String In c.Warnings : sb.AppendLine("  ⚠ " & s) : Next
            If c.Modified Then
                sb.AppendLine().AppendLine("Unsaved changes:")
                For i As Integer = 0 To c.Lines.Count - 1
                    If c.Lines(i) <> c.OrigLines(i) Then sb.AppendLine($"  L{i + 1,-4} ""{c.OrigLines(i)}"" → ""{c.Lines(i)}""")
                Next
            End If
            If c.FilePath IsNot Nothing Then sb.AppendLine().AppendLine("(double-click to open)")
        End If
        details.Text = sb.ToString()
    End Sub

    Private Sub OpenSelected()
        Dim c As CheckEntry = If(tree.SelectedNode Is Nothing, Nothing, TryCast(tree.SelectedNode.Tag, CheckEntry))
        If c Is Nothing Then
            MessageBox.Show("Select a check in the tree first.", "PFcheck", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        OpenEditor(c)
    End Sub

    Private Sub OpenEditor(c As CheckEntry)
        If c.FilePath Is Nothing Then
            MessageBox.Show("No file to open.", "PFcheck", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim existing As CheckEditor = openEditors.FirstOrDefault(Function(x) x.Entry Is c)
        If existing IsNot Nothing Then
            existing.Activate()
            Return
        End If
        Dim ed As New CheckEditor(Me, c)
        openEditors.Add(ed)
        AddHandler ed.FormClosed, Sub() openEditors.Remove(ed)
        ed.Show(Me)
    End Sub

    Private Sub ShowSelectedInExplorer()
        If tree.SelectedNode Is Nothing Then Return
        Dim target As String = Nothing
        If TypeOf tree.SelectedNode.Tag Is CheckEntry Then
            Dim c As CheckEntry = DirectCast(tree.SelectedNode.Tag, CheckEntry)
            target = If(c.FilePath, c.DirPath)
        ElseIf TypeOf tree.SelectedNode.Tag Is MachineEntry Then
            target = DirectCast(tree.SelectedNode.Tag, MachineEntry).FolderPath
        End If
        If target IsNot Nothing Then Process.Start("explorer.exe", $"/select,""{target}""")
    End Sub

    ' ======================= Editor window =======================
    Private Class CheckEditor
        Inherits Form

        Public ReadOnly Entry As CheckEntry
        Private ReadOnly host As PFcheckControl
        Private ReadOnly grid As New DataGridView With {
            .Dock = DockStyle.Fill, .AllowUserToAddRows = False, .AllowUserToDeleteRows = False,
            .AllowUserToResizeRows = False, .RowHeadersVisible = False, .SelectionMode = DataGridViewSelectionMode.CellSelect,
            .Font = New Font("Consolas", 10.0F), .BackgroundColor = Color.White,
            .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None}
        Private ReadOnly rtb As New RichTextBox With {
            .Dock = DockStyle.Fill, .ReadOnly = True, .WordWrap = False, .DetectUrls = False,
            .Font = New Font("Consolas", 10.0F), .BackColor = Color.White}
        Private ReadOnly chkWs As New CheckBox With {.Text = "Show whitespace (· = space, → = tab)", .AutoSize = True}
        Private ReadOnly lblInfo As New Label With {.AutoSize = True, .Padding = New Padding(6, 6, 6, 2)}

        Public Sub New(host As PFcheckControl, entry As CheckEntry)
            Me.host = host
            Me.Entry = entry
            Size = New Size(900, 860)
            StartPosition = FormStartPosition.CenterParent

            Dim colNo As New DataGridViewTextBoxColumn With {.HeaderText = "#", .Width = 55, .ReadOnly = True,
                .SortMode = DataGridViewColumnSortMode.NotSortable}
            colNo.DefaultCellStyle.ForeColor = Color.Gray
            colNo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            Dim colVal As New DataGridViewTextBoxColumn With {.HeaderText = "Value",
                .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, .SortMode = DataGridViewColumnSortMode.NotSortable}
            grid.Columns.AddRange(New DataGridViewColumn() {colNo, colVal})
            For i As Integer = 0 To entry.Lines.Count - 1
                grid.Rows.Add(i + 1, entry.Lines(i))
            Next
            grid.ReadOnly = Not entry.Editable
            colNo.ReadOnly = True

            Dim tabs As New TabControl With {.Dock = DockStyle.Fill}
            Dim tpEdit As New TabPage(If(entry.Editable, "Edit", "Lines (read-only)"))
            tpEdit.Controls.Add(grid)
            Dim tpText As New TabPage("Text")
            Dim topText As New FlowLayoutPanel With {.Dock = DockStyle.Top, .AutoSize = True, .Padding = New Padding(4)}
            topText.Controls.Add(chkWs)
            tpText.Controls.Add(rtb)
            tpText.Controls.Add(topText)
            rtb.BringToFront()
            tabs.TabPages.Add(tpEdit)
            tabs.TabPages.Add(tpText)

            Controls.Add(tabs)
            Controls.Add(lblInfo)
            lblInfo.Dock = DockStyle.Top
            tabs.BringToFront()

            AddHandler grid.CellEndEdit, AddressOf OnCellEndEdit
            AddHandler chkWs.CheckedChanged, Sub() RenderText()
            AddHandler tabs.SelectedIndexChanged, Sub() If tabs.SelectedTab Is tpText Then RenderText()
            RefreshFromModel()
        End Sub

        Private Sub OnCellEndEdit(sender As Object, e As DataGridViewCellEventArgs)
            If e.ColumnIndex <> 1 Then Return
            Dim lineNo As Integer = e.RowIndex + 1
            Dim newVal As String = CStr(grid.Rows(e.RowIndex).Cells(1).Value)
            If newVal Is Nothing Then newVal = ""
            If Not host.ApplyChange(Entry, lineNo, newVal) Then
                Dim r As Integer = e.RowIndex
                BeginInvoke(Sub() grid.Rows(r).Cells(1).Value = Entry.GetLine(r + 1))
            End If
        End Sub

        Public Sub RefreshFromModel()
            Dim ro As String = Entry.ReadOnlyReason()
            Text = $"{If(Entry.Modified, "● ", "")}PFcheck – {Entry.Label}{If(ro Is Nothing, "", "   [read-only: " & ro & "]")}"
            lblInfo.Text = $"{Entry.FilePath}{vbCrLf}{Entry.EncodingName}   {Entry.Lines.Count} lines   " &
                           "yellow = unsaved change   blue = lines 5, 19–21 (PM / model / serial / year)"
            For i As Integer = 0 To Math.Min(grid.Rows.Count, Entry.Lines.Count) - 1
                Dim cell As DataGridViewCell = grid.Rows(i).Cells(1)
                If Not grid.IsCurrentCellInEditMode OrElse grid.CurrentCell IsNot cell Then
                    If CStr(cell.Value) <> Entry.Lines(i) Then cell.Value = Entry.Lines(i)
                End If
                Dim back As Color = Color.White
                If i + 1 = PmLineNo OrElse (i + 1 >= ModelLineNo AndAlso i + 1 <= YearLineNo) Then back = Color.AliceBlue
                If Entry.Lines(i) <> Entry.OrigLines(i) Then back = ColEditBack
                cell.Style.BackColor = back
            Next
            RenderText()
        End Sub

        Private Sub RenderText()
            Dim ws As Boolean = chkWs.Checked
            Dim sb As New StringBuilder()
            Dim marks As New List(Of Tuple(Of Integer, Integer, Color, Boolean)) ' start, len, color, isBack
            For i As Integer = 0 To Entry.Lines.Count - 1
                Dim lineStart As Integer = sb.Length
                sb.Append($"{i + 1,4} │ ")
                For Each ch As Char In Entry.Lines(i)
                    Dim shown As String = ch.ToString()
                    If ws AndAlso ch = " "c Then shown = "·"
                    If ws AndAlso ch = ControlChars.Tab Then shown = "→"
                    If AscW(ch) >= &H80 Then
                        Dim col As Color = If(ch = ChrW(&HFFFD) OrElse Not InCp1252(ch), Color.Red, Color.DarkOrange)
                        marks.Add(Tuple.Create(sb.Length, shown.Length, col, False))
                    End If
                    sb.Append(shown)
                Next
                If Entry.Lines(i) <> Entry.OrigLines(i) Then
                    marks.Add(Tuple.Create(lineStart, sb.Length - lineStart, ColEditBack, True))
                ElseIf i + 1 = IdLineNo Then
                    marks.Add(Tuple.Create(lineStart, sb.Length - lineStart, Color.LightSkyBlue, True))
                End If
                sb.Append(vbLf)
            Next
            rtb.SuspendLayout()
            rtb.Text = sb.ToString()
            For Each mk As Tuple(Of Integer, Integer, Color, Boolean) In marks
                rtb.Select(mk.Item1, mk.Item2)
                If mk.Item4 Then
                    rtb.SelectionBackColor = mk.Item3
                Else
                    rtb.SelectionColor = mk.Item3
                    rtb.SelectionFont = New Font(rtb.Font, FontStyle.Bold)
                End If
            Next
            rtb.Select(0, 0)
            rtb.ResumeLayout()
        End Sub
    End Class
End Class
