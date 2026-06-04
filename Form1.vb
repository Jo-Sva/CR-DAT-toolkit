Imports System.IO
Imports System.IO.Compression
Imports System.Globalization
Imports System.Security.Principal
Imports System.Security.Cryptography
Imports System.Text.RegularExpressions

Public Class Form1

    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////
    ' //                                                              //
    ' //    MODULE 1:  DFQ TOOL                                       //
    ' //    (Variables and controls defined in Form Designer)          //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    Dim openedFilePath As String = ""
    Dim fileContent As List(Of String)
    Dim etalonValues As List(Of Double) = New List(Of Double)
    Dim measuredPositions As List(Of Double) = New List(Of Double)
    Dim measuredPositionIndices As List(Of Integer) = New List(Of Integer)
    Dim originalDecimalPlaces As List(Of Integer) = New List(Of Integer)



    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////
    ' //                                                              //
    ' //    MODULE 2:  DUPLEX KOS CALCULATOR                          //
    ' //    (All controls created programmatically)                   //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    Private WithEvents txtMachine1Name As TextBox
    Private WithEvents txtMachine2Name As TextBox
    Private txtM1_B2_X As TextBox, txtM1_B2_Y As TextBox, txtM1_B2_Z As TextBox
    Private txtM1_B3_X As TextBox, txtM1_B3_Y As TextBox, txtM1_B3_Z As TextBox
    Private txtM2_B2_X As TextBox, txtM2_B2_Y As TextBox, txtM2_B2_Z As TextBox
    Private txtM2_B3_X As TextBox, txtM2_B3_Y As TextBox, txtM2_B3_Z As TextBox
    Private cmbM1_X As ComboBox, cmbM1_Y As ComboBox, cmbM1_Z As ComboBox
    Private cmbM2_X As ComboBox, cmbM2_Y As ComboBox, cmbM2_Z As ComboBox
    Private WithEvents btnDuplexCalculate As Button
    Private WithEvents btnDuplexClear As Button
    Private chkCosDeleted As CheckBox
    Private chkTempReset As CheckBox
    Private chkKosWiped As CheckBox
    Private radDuplex As RadioButton
    Private radUnterfloor As RadioButton
    Private unterfloorAccepted As Boolean = False
    Private lblDuplexResult1 As Label
    Private lblDuplexResult2 As Label
    Private lblDuplexWarning As Label
    Private lblDuplexDetails As Label
    Private tabDuplex As TabPage
    Private duplexCoordFields As New List(Of TextBox)

    Private Const NOISE_THRESHOLD_MM As Double = 0.005
    Private Const RY_NOISE_THRESHOLD_UM As Double = 2.0



    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////
    ' //                                                              //
    ' //    MODULE 3:  WMACCEPT PROFILE SWITCHER                      //
    ' //    (Ported from standalone app, all controls programmatic)    //
    ' //    NOTE: Requires admin rights for file copy operations       //
    ' //    NOTE: Add reference to System.IO.Compression.FileSystem   //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    Private tabWMAccept As TabPage
    Private cmbWMProfiles As ComboBox
    Private WithEvents btnWMApply As Button
    Private WithEvents btnWMCreate As Button
    Private WithEvents btnWMDelete As Button
    Private WithEvents btnWMBackup As Button
    Private WithEvents btnWMRefresh As Button
    Private lblWMAdminStatus As Label
    Private lblWMPath As Label
    Private lblWMStatus As Label
    Private isAdmin As Boolean = False



    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////
    ' //                                                              //
    ' //    MODULE 4:  BACKUPER                                       //
    ' //    (Machine calibration backup tool, all programmatic)       //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    Private tabBackup As TabPage
    Private radBackupAuto As RadioButton
    Private radBackupManual As RadioButton
    Private txtBkOS As TextBox
    Private cmbBkQuartis As ComboBox
    Private WithEvents btnBkAutoDetect As Button
    Private txtBkFirmware As TextBox
    Private txtBkWPDat As TextBox
    Private txtBkHeadCal As TextBox
    Private txtBkCompensation As TextBox
    Private WithEvents btnBkFirmware As Button
    Private WithEvents btnBkWPDat As Button
    Private WithEvents btnBkHeadCal As Button
    Private WithEvents btnBkCompensation As Button
    Private radBkITICheck As RadioButton
    Private radBkWMAccept As RadioButton
    Private txtBkKMGArchive As TextBox
    Private WithEvents btnBkKMGArchive As Button
    Private txtBkProtocol1 As TextBox, txtBkProtocol2 As TextBox, txtBkProtocol3 As TextBox
    Private WithEvents btnBkProtocol1 As Button, btnBkProtocol2 As Button, btnBkProtocol3 As Button
    Private WithEvents btnBkHWInfo As Button
    Private txtBkHWInfo As TextBox
    Private chkBkProtocols As CheckBox
    Private txtBkRawValues As TextBox
    Private WithEvents btnBkRawValues As Button
    Private WithEvents btnBkMetrokey As Button
    Private WithEvents btnBkMetrokeyClip As Button
    Private txtBkMetrokey As TextBox
    Private txtBkQuartisSettings As TextBox
    Private WithEvents btnBkQuartisSettings As Button
    Private txtBkSysDB As TextBox
    Private WithEvents btnBkSysDB As Button
    Private WithEvents btnBkReview As Button
    Private lblBkStatus As Label
    Private lblBkWarnings As Label
    Private pnlBkScroll As Panel
    ' Stores resolved Quartis path
    Private bkQuartisBasePath As String = ""



    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////
    ' //                                                              //
    ' //    STARTUP / PASSWORD / TAB ACCESS                           //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Check admin status once at startup
        Dim principal As New WindowsPrincipal(WindowsIdentity.GetCurrent())
        isAdmin = principal.IsInRole(WindowsBuiltInRole.Administrator)

        ' Build programmatic tabs
        InitializeDuplexTab()
        InitializeWMAcceptTab()
        InitializeBackupERTab()

        ' Password: "1535" shows Ball Doctor, anything else hides it
        Dim password As String = InputBox("Enter password:", "Authentication")
        If password <> "1535" Then
            TabControl1.TabPages.Remove(TabPage2)
        End If

        NumericUpDown1.Minimum = 1
        NumericUpDown1.Maximum = 100
        NumericUpDown2.Minimum = 0
        NumericUpDown2.Maximum = 20
        NumericUpDown2.Value = 6

        UpdateStatusLabels()
        ConfigureDataGridView()
    End Sub



    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////
    ' //                                                              //
    ' //    MODULE 1:  DFQ TOOL  -  FILE LOADING                      //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    ' Button1 removed - does not exist in designer

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim openFileDialog As New OpenFileDialog With {
            .Filter = "DFQ Files (*.dfq)|*.dfq|All Files (*.*)|*.*",
            .Title = "Open DFQ Measured Values File"
        }

        If openFileDialog.ShowDialog = DialogResult.OK Then
            openedFilePath = openFileDialog.FileName
            fileContent = File.ReadAllLines(openFileDialog.FileName).ToList

            If IsAlreadyGeneratedFile() Then
                Dim result = MessageBox.Show("Warning: This appears to be an already generated file with multiple measurement sections." & vbCrLf & vbCrLf &
                                           "Do you want to continue loading it anyway?" & vbCrLf &
                                           "(Recommended: Use the original source file instead)",
                                           "Already Generated File Detected",
                                           MessageBoxButtons.YesNo,
                                           MessageBoxIcon.Warning)
                If result = DialogResult.No Then Return
            End If

            ExtractMeasuredPositions()
            UpdateStatusLabels()
            PopulateDataGridView()

            If etalonValues.Count > 0 Then DrawGraph()

            MessageBox.Show($"Loaded DFQ file with {measuredPositions.Count} position measurements", "File Loaded", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim openFileDialog As New OpenFileDialog With {
            .Filter = "STB Files (*.stb)|*.stb|All Files (*.*)|*.*",
            .Title = "Open STB Etalon File"
        }

        If openFileDialog.ShowDialog = DialogResult.OK Then
            Try
                ExtractEtalonValues(openFileDialog.FileName)
                UpdateStatusLabels()
                If measuredPositions.Count > 0 Then DrawGraph()
                MessageBox.Show($"Loaded STB file with {etalonValues.Count} etalon values", "Etalon File Loaded", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show($"Error loading STB file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub



    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////
    ' //                                                              //
    ' //    MODULE 1:  DFQ TOOL  -  DATA PARSING                      //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    Private Sub ExtractMeasuredPositions()
        measuredPositions.Clear()
        measuredPositionIndices.Clear()
        originalDecimalPlaces.Clear()

        Dim measurementSection = fileContent.Skip(39).ToList

        For i As Integer = 0 To measurementSection.Count - 1 Step 3
            If i < measurementSection.Count AndAlso measurementSection(i).StartsWith("K0001/") Then
                Dim parts = measurementSection(i).Split(" ", 2, StringSplitOptions.RemoveEmptyEntries)
                If parts.Length = 2 Then
                    Dim indexPart = parts(0).Replace("K0001/", "")
                    Dim valueString = parts(1)

                    If Double.TryParse(valueString, NumberStyles.Float, CultureInfo.InvariantCulture, Nothing) Then
                        Dim value As Double = Double.Parse(valueString, CultureInfo.InvariantCulture)
                        If value > 50 Then
                            measuredPositions.Add(value)
                            measuredPositionIndices.Add(Integer.Parse(indexPart))
                            Dim decimalPlaces As Integer = 0
                            If valueString.Contains(".") Then
                                decimalPlaces = valueString.Split(".")(1).Length
                            End If
                            originalDecimalPlaces.Add(decimalPlaces)
                        End If
                    End If
                End If
            End If
        Next
    End Sub

    Private Sub ExtractEtalonValues(filePath As String)
        etalonValues.Clear()
        Dim lines = File.ReadAllLines(filePath)

        For Each line In lines
            If line.StartsWith("$_L_STB:") Then
                Dim valueString = line.Substring(8).Trim().Replace(",", ".")
                If Double.TryParse(valueString, NumberStyles.Float, CultureInfo.InvariantCulture, Nothing) Then
                    Dim value As Double = Double.Parse(valueString, CultureInfo.InvariantCulture)
                    etalonValues.Add(value)
                End If
            End If
        Next
    End Sub



    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////
    ' //                                                              //
    ' //    MODULE 1:  DFQ TOOL  -  FILE GENERATION                   //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If String.IsNullOrEmpty(openedFilePath) OrElse fileContent Is Nothing Then
            MessageBox.Show("No DFQ file has been opened.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If measuredPositions.Count = 0 Then
            MessageBox.Show("No position measurements found in the file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim saveFileDialog As New SaveFileDialog With {
            .Filter = "DFQ Files (*.dfq)|*.dfq|All Files (*.*)|*.*",
            .Title = "Save Generated DFQ File"
        }

        If saveFileDialog.ShowDialog = DialogResult.OK Then
            GetEditedPositionsFromGrid()
            DrawGraph()
            GenerateVariedMeasurements(saveFileDialog.FileName)
        End If
    End Sub

    Private Sub GenerateVariedMeasurements(outputPath As String)
        Dim newFileContent As New List(Of String)
        Dim headerSection As New List(Of String)
        Dim secondMeasurement As New List(Of String)
        Dim micronRange = NumericUpDown1.Value / 1000.0
        Dim numberOfRepeats = CInt(NumericUpDown2.Value)
        Dim rand As New Random
        Dim timestampPattern = "dd.MM.yyyy/HH:mm:ss"
        Dim lastTimestamp As Date

        headerSection = fileContent.Take(25).ToList
        secondMeasurement = fileContent.Skip(25).ToList

        For Each line In secondMeasurement
            If line.StartsWith("K0004/") Then
                Dim parts = line.Split(" ", 2, StringSplitOptions.RemoveEmptyEntries)
                If parts.Length = 2 AndAlso Date.TryParseExact(parts(1), timestampPattern, CultureInfo.InvariantCulture, DateTimeStyles.None, lastTimestamp) Then
                    Exit For
                End If
            End If
        Next

        newFileContent.AddRange(headerSection)

        For Each line In secondMeasurement
            If line.StartsWith("K0001/") Then
                Dim parts = line.Split(" ", 2, StringSplitOptions.RemoveEmptyEntries)
                If parts.Length = 2 Then
                    Dim indexPart = parts(0).Replace("K0001/", "")
                    Dim originalIndex As Integer = Integer.Parse(indexPart)
                    Dim editedIndex = measuredPositionIndices.IndexOf(originalIndex)
                    If editedIndex >= 0 Then
                        Dim editedValue As Double = measuredPositions(editedIndex)
                        Dim decimalPlaces As Integer = originalDecimalPlaces(editedIndex)
                        newFileContent.Add(parts(0) & " " & editedValue.ToString("F" & decimalPlaces.ToString(), CultureInfo.InvariantCulture))
                    Else
                        newFileContent.Add(line)
                    End If
                Else
                    newFileContent.Add(line)
                End If
            Else
                newFileContent.Add(line)
            End If
        Next

        Dim newTimestamp = lastTimestamp

        For datasetNumber As Integer = 1 To numberOfRepeats
            If datasetNumber = 1 Then
                newTimestamp = newTimestamp.AddMinutes(7).AddSeconds(42)
            Else
                newTimestamp = newTimestamp.AddMinutes(7).AddSeconds(12)
            End If

            For Each line In secondMeasurement
                If line.StartsWith("K0001/") Then
                    Dim parts = line.Split(" ", 2, StringSplitOptions.RemoveEmptyEntries)
                    If parts.Length = 2 Then
                        Dim indexPart = parts(0).Replace("K0001/", "")
                        Dim originalIndex As Integer = Integer.Parse(indexPart)
                        Dim editedIndex = measuredPositionIndices.IndexOf(originalIndex)
                        If editedIndex >= 0 Then
                            Dim baseValue As Double = measuredPositions(editedIndex)
                            Dim decimalPlaces As Integer = originalDecimalPlaces(editedIndex)
                            Dim variedValue = baseValue + (rand.NextDouble - 0.5) * 2 * micronRange
                            newFileContent.Add(parts(0) & " " & Math.Round(variedValue, decimalPlaces).ToString(CultureInfo.InvariantCulture))
                        Else
                            Dim baseValue As Double
                            If Double.TryParse(parts(1), NumberStyles.Float, CultureInfo.InvariantCulture, baseValue) Then
                                Dim decimalPlaces = If(parts(1).Contains("."), parts(1).Split(".")(1).Length, 0)
                                Dim variedValue = baseValue + (rand.NextDouble - 0.5) * 2 * micronRange
                                newFileContent.Add(parts(0) & " " & Math.Round(variedValue, decimalPlaces).ToString(CultureInfo.InvariantCulture))
                            Else
                                newFileContent.Add(line)
                            End If
                        End If
                    Else
                        newFileContent.Add(line)
                    End If
                ElseIf line.StartsWith("K0004/") Then
                    newFileContent.Add(line.Split(" ")(0) & " " & newTimestamp.ToString(timestampPattern, CultureInfo.InvariantCulture))
                Else
                    newFileContent.Add(line)
                End If
            Next
        Next

        File.WriteAllLines(outputPath, newFileContent)
        MessageBox.Show($"Generated file with {numberOfRepeats} additional measurements", "File Generated", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub



    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////
    ' //                                                              //
    ' //    MODULE 1:  DFQ TOOL  -  DATAGRIDVIEW                      //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    Private Sub ConfigureDataGridView()
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.AllowUserToDeleteRows = False
        DataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect
        DataGridView1.MultiSelect = False

        If DataGridView1.Columns.Count >= 2 Then
            DataGridView1.Columns(0).ReadOnly = True
            DataGridView1.Columns(0).Width = 80
            DataGridView1.Columns(1).ReadOnly = False
            DataGridView1.Columns(1).Width = 120
        End If

        AddHandler DataGridView1.CellValueChanged, AddressOf DataGridView1_CellValueChanged
        AddHandler DataGridView1.CellValidating, AddressOf DataGridView1_CellValidating
    End Sub

    Private Sub PopulateDataGridView()
        DataGridView1.Rows.Clear()

        For i As Integer = 0 To measuredPositions.Count - 1
            Dim row As New DataGridViewRow()
            row.CreateCells(DataGridView1)
            row.Cells(0).Value = (i + 1)
            row.Cells(1).Value = measuredPositions(i).ToString("F" & originalDecimalPlaces(i).ToString())
            DataGridView1.Rows.Add(row)
        Next
    End Sub

    Private Sub GetEditedPositionsFromGrid()
        For i As Integer = 0 To DataGridView1.Rows.Count - 1
            If DataGridView1.Rows(i).Cells(1).Value IsNot Nothing Then
                Dim valueString = DataGridView1.Rows(i).Cells(1).Value.ToString()
                If Double.TryParse(valueString, NumberStyles.Float, CultureInfo.InvariantCulture, Nothing) Then
                    measuredPositions(i) = Double.Parse(valueString, CultureInfo.InvariantCulture)
                End If
            End If
        Next
    End Sub

    Private Sub DataGridView1_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs)
        If e.ColumnIndex = 1 AndAlso e.RowIndex >= 0 Then
            GetEditedPositionsFromGrid()
            If etalonValues.Count > 0 Then DrawGraph()
        End If
    End Sub

    Private Sub DataGridView1_CellValidating(sender As Object, e As DataGridViewCellValidatingEventArgs)
        If e.ColumnIndex = 1 AndAlso e.RowIndex >= 0 AndAlso e.RowIndex < originalDecimalPlaces.Count Then
            Dim inputValue As String = e.FormattedValue.ToString()
            Dim expectedDecimalPlaces As Integer = originalDecimalPlaces(e.RowIndex)

            Dim parsedValue As Double
            If Double.TryParse(inputValue, NumberStyles.Float, CultureInfo.InvariantCulture, parsedValue) Then
                Dim formattedValue As String = parsedValue.ToString("F" & expectedDecimalPlaces.ToString(), CultureInfo.InvariantCulture)
                DataGridView1.Rows(e.RowIndex).Cells(e.ColumnIndex).Value = formattedValue
            Else
                e.Cancel = True
                MessageBox.Show($"Please enter a valid number with {expectedDecimalPlaces} decimal places.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End If
    End Sub



    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////
    ' //                                                              //
    ' //    MODULE 1:  DFQ TOOL  -  GRAPH                             //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    Private Sub DrawGraph()
        If measuredPositions.Count = 0 Then
            PictureBox3.Image = Nothing
            Return
        End If

        Dim bmp As New Bitmap(PictureBox3.Width, PictureBox3.Height)
        Dim g As Graphics = Graphics.FromImage(bmp)
        g.Clear(Color.White)
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        Dim margin As Integer = 50
        Dim graphWidth As Integer = bmp.Width - 2 * margin
        Dim graphHeight As Integer = bmp.Height - 2 * margin

        Dim etalonPositions As New List(Of Double)
        If etalonValues.Count > 0 Then
            Dim cumulative As Double = 0
            etalonPositions.Add(cumulative)
            For Each etalonVal In etalonValues
                cumulative += etalonVal
                etalonPositions.Add(cumulative)
            Next
        End If

        Dim deviations As New List(Of Double)
        Dim xAxisPositions As New List(Of Double)
        Dim hasEtalon As Boolean = etalonPositions.Count >= measuredPositions.Count

        If hasEtalon Then
            For i As Integer = 0 To measuredPositions.Count - 1
                If i + 1 < etalonPositions.Count Then
                    deviations.Add(measuredPositions(i) - etalonPositions(i + 1))
                    xAxisPositions.Add(etalonPositions(i + 1))
                Else
                    deviations.Add(0)
                    xAxisPositions.Add(If(i > 0, xAxisPositions(i - 1) + 500, 500))
                End If
            Next
        Else
            deviations = measuredPositions.ToList()
            xAxisPositions = measuredPositions.ToList()
        End If

        Dim minDistance As Double = If(xAxisPositions.Count > 0, xAxisPositions.Min(), 0)
        Dim maxDistance As Double = If(xAxisPositions.Count > 0, xAxisPositions.Max(), 5000)
        Dim distanceRange As Double = maxDistance - minDistance
        If distanceRange = 0 Then distanceRange = 1

        Dim maxAbsDev As Double = Math.Max(
            Math.Abs(If(deviations.Count > 0, deviations.Min(), -1)),
            Math.Abs(If(deviations.Count > 0, deviations.Max(), 1)))
        If maxAbsDev = 0 Then maxAbsDev = 1
        Dim minDev As Double = -maxAbsDev
        Dim maxDev As Double = maxAbsDev
        Dim devRange As Double = maxDev - minDev

        Dim gridPen As New Pen(Color.LightGray, 1)
        Dim axisPen As New Pen(Color.Black, 2)
        Dim zeroLinePen As New Pen(Color.Red, 2)

        For i As Integer = 0 To 10
            g.DrawLine(gridPen, margin + (i * graphWidth \ 10), margin, margin + (i * graphWidth \ 10), margin + graphHeight)
            g.DrawLine(gridPen, margin, margin + (i * graphHeight \ 10), margin + graphWidth, margin + (i * graphHeight \ 10))
        Next

        g.DrawLine(axisPen, margin, margin + graphHeight, margin + graphWidth, margin + graphHeight)
        g.DrawLine(axisPen, margin, margin, margin, margin + graphHeight)
        g.DrawLine(zeroLinePen, margin, margin + graphHeight \ 2, margin + graphWidth, margin + graphHeight \ 2)

        If deviations.Count > 0 Then
            Dim dataPen As New Pen(Color.Blue, 2)
            Dim pointBrush As New SolidBrush(Color.Red)
            Dim valueBrush As New SolidBrush(Color.Black)
            Dim valueFont As New Font("Arial", 7, FontStyle.Bold)

            For i As Integer = 0 To deviations.Count - 1
                Dim xPos As Integer = margin + CInt(((xAxisPositions(i) - minDistance) / distanceRange) * graphWidth)
                Dim yPos As Integer = margin + CInt(((maxDev - deviations(i)) / devRange) * graphHeight)

                g.FillEllipse(pointBrush, xPos - 3, yPos - 3, 6, 6)

                Dim valueText As String = deviations(i).ToString("F3")
                Dim textSize = g.MeasureString(valueText, valueFont)
                Dim pointNumberText As String = (i + 1).ToString()
                Dim numberSize = g.MeasureString(pointNumberText, valueFont)

                Dim textX As Single = CSng(xPos + 8)
                Dim textY As Single = CSng(yPos - textSize.Height / 2)
                Dim numberY As Single = textY - numberSize.Height - 2

                If textX + Math.Max(textSize.Width, numberSize.Width) > margin + graphWidth Then
                    textX = CSng(xPos - Math.Max(textSize.Width, numberSize.Width) - 8)
                End If

                g.DrawString(pointNumberText, valueFont, valueBrush, textX, numberY)
                g.DrawString(valueText, valueFont, valueBrush, textX, textY)

                If i < deviations.Count - 1 Then
                    Dim nextXPos As Integer = margin + CInt(((xAxisPositions(i + 1) - minDistance) / distanceRange) * graphWidth)
                    Dim nextYPos As Integer = margin + CInt(((maxDev - deviations(i + 1)) / devRange) * graphHeight)
                    g.DrawLine(dataPen, xPos, yPos, nextXPos, nextYPos)
                End If
            Next
        End If

        Dim font As New Font("Arial", 8)
        Dim textBrush As New SolidBrush(Color.Black)
        g.DrawString(If(hasEtalon, "Deviation from Etalon (microns)", "Measured Positions"), New Font("Arial", 10, FontStyle.Bold), textBrush, CSng(margin), CSng(10))
        g.DrawString("Distance", font, textBrush, CSng(margin + graphWidth / 2), CSng(bmp.Height - 20))
        Dim sf As New StringFormat() With {.FormatFlags = StringFormatFlags.DirectionVertical}
        g.DrawString(If(hasEtalon, "Deviation (um)", "Position"), font, textBrush, CSng(10), CSng(margin + graphHeight / 2), sf)

        PictureBox3.Image = bmp
        g.Dispose()
        gridPen.Dispose()
        axisPen.Dispose()
    End Sub



    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////
    ' //                                                              //
    ' //    MODULE 1:  DFQ TOOL  -  HELPERS                           //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    Private Function IsAlreadyGeneratedFile() As Boolean
        Dim uniqueTimestamps As New HashSet(Of Date)
        Dim timestampPattern = "dd.MM.yyyy/HH:mm:ss"

        For Each line In fileContent
            If line.StartsWith("K0004/") Then
                Dim parts = line.Split(" ", 2, StringSplitOptions.RemoveEmptyEntries)
                If parts.Length = 2 Then
                    Dim timestamp As Date
                    If Date.TryParseExact(parts(1), timestampPattern, CultureInfo.InvariantCulture, DateTimeStyles.None, timestamp) Then
                        uniqueTimestamps.Add(New Date(timestamp.Year, timestamp.Month, timestamp.Day, timestamp.Hour, timestamp.Minute, 0))
                    End If
                End If
            End If
        Next

        Return uniqueTimestamps.Count > 2
    End Function

    Private Sub UpdateStatusLabels()
        Label4.Text = If(measuredPositions.Count = 0, "Measured: No file loaded", $"Measured: {measuredPositions.Count} positions")
        Label5.Text = If(etalonValues.Count = 0, "Etalon: No file loaded", $"Etalon: {etalonValues.Count} values")
    End Sub

    Private Sub NumericUpDown1_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown1.ValueChanged
    End Sub

    Private Sub NumericUpDown2_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown2.ValueChanged
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click
    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click
    End Sub



    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////
    ' //                                                              //
    ' //    MODULE 2:  DUPLEX KOS CALCULATOR  -  TAB BUILDER          //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    Private Sub InitializeDuplexTab()
        tabDuplex = New TabPage("Duplex KOS")
        tabDuplex.BackColor = SystemColors.Control
        tabDuplex.AutoScroll = True

        Dim normalFont As New Font("Segoe UI", 9, FontStyle.Regular)
        Dim smallFont As New Font("Segoe UI", 7)
        Dim smallItalicFont As New Font("Segoe UI", 7, FontStyle.Italic)

        ' === PRE-MEASUREMENT CHECKLIST ===
        Dim grpChecklist As New GroupBox() With {.Text = "Pre-measurement checklist", .Location = New Point(10, 10), .Size = New Size(930, 75), .Font = New Font("Segoe UI", 9, FontStyle.Bold)}

        chkCosDeleted = New CheckBox() With {.Text = "Previous coordinate systems deleted on BOTH machines", .Location = New Point(10, 22), .Size = New Size(370, 22), .Font = normalFont}
        AddHandler chkCosDeleted.CheckedChanged, AddressOf ChecklistChanged

        chkTempReset = New CheckBox() With {.Text = "All temperatures reset to 20C on BOTH machines (axis + material)", .Location = New Point(400, 22), .Size = New Size(380, 22), .Font = normalFont}
        AddHandler chkTempReset.CheckedChanged, AddressOf ChecklistChanged

        chkKosWiped = New CheckBox() With {.Text = "Current KOS drehen values are wiped / set to zero on BOTH machines (recommended)", .Location = New Point(10, 46), .Size = New Size(600, 22), .Font = normalFont}

        grpChecklist.Controls.AddRange({chkCosDeleted, chkTempReset, chkKosWiped})

        ' === MACHINE 1 INPUT ===
        Dim grpM1 As New GroupBox() With {.Text = "Machine 1", .Location = New Point(10, 92), .Size = New Size(390, 200), .Font = New Font("Segoe UI", 9, FontStyle.Bold)}

        Dim lblM1Name As New Label() With {.Text = "Name/Serial:", .Location = New Point(10, 22), .Size = New Size(80, 20), .Font = normalFont}
        txtMachine1Name = New TextBox() With {.Location = New Point(95, 20), .Size = New Size(150, 22), .Font = normalFont, .Text = "Machine 1"}
        grpM1.Controls.AddRange({lblM1Name, txtMachine1Name})

        cmbM1_X = New ComboBox() With {.Location = New Point(85, 48), .Size = New Size(45, 22), .DropDownStyle = ComboBoxStyle.DropDownList, .Font = normalFont}
        cmbM1_X.Items.AddRange({"+", "-"}) : cmbM1_X.SelectedIndex = 1
        cmbM1_Y = New ComboBox() With {.Location = New Point(155, 48), .Size = New Size(45, 22), .DropDownStyle = ComboBoxStyle.DropDownList, .Font = normalFont}
        cmbM1_Y.Items.AddRange({"+", "-"}) : cmbM1_Y.SelectedIndex = 0
        cmbM1_Z = New ComboBox() With {.Location = New Point(225, 48), .Size = New Size(45, 22), .DropDownStyle = ComboBoxStyle.DropDownList, .Font = normalFont}
        cmbM1_Z.Items.AddRange({"+", "-"}) : cmbM1_Z.SelectedIndex = 1
        grpM1.Controls.AddRange({New Label() With {.Text = "Axis dir:", .Location = New Point(10, 50), .Size = New Size(55, 20), .Font = normalFont},
            New Label() With {.Text = "X", .Location = New Point(70, 50), .Size = New Size(15, 20), .Font = normalFont}, cmbM1_X,
            New Label() With {.Text = "Y", .Location = New Point(140, 50), .Size = New Size(15, 20), .Font = normalFont}, cmbM1_Y,
            New Label() With {.Text = "Z", .Location = New Point(210, 50), .Size = New Size(15, 20), .Font = normalFont}, cmbM1_Z})

        grpM1.Controls.Add(New Label() With {.Text = "Ball 1 (origin):  X=0  Y=0  Z=0  (measured then zeroed)", .Location = New Point(10, 80), .Size = New Size(370, 20), .Font = normalFont, .ForeColor = Color.Gray})

        txtM1_B2_X = New TextBox() With {.Location = New Point(73, 106), .Size = New Size(90, 22), .Font = normalFont, .Enabled = False}
        txtM1_B2_Y = New TextBox() With {.Location = New Point(185, 106), .Size = New Size(90, 22), .Font = normalFont, .Enabled = False}
        txtM1_B2_Z = New TextBox() With {.Location = New Point(297, 106), .Size = New Size(82, 22), .Font = normalFont, .Enabled = False}
        grpM1.Controls.AddRange({New Label() With {.Text = "Ball 2:", .Location = New Point(10, 108), .Size = New Size(45, 20), .Font = normalFont},
            New Label() With {.Text = "X", .Location = New Point(58, 108), .Size = New Size(14, 20), .Font = normalFont}, txtM1_B2_X,
            New Label() With {.Text = "Y", .Location = New Point(170, 108), .Size = New Size(14, 20), .Font = normalFont}, txtM1_B2_Y,
            New Label() With {.Text = "Z", .Location = New Point(282, 108), .Size = New Size(14, 20), .Font = normalFont}, txtM1_B2_Z})

        txtM1_B3_X = New TextBox() With {.Location = New Point(73, 136), .Size = New Size(90, 22), .Font = normalFont, .Enabled = False}
        txtM1_B3_Y = New TextBox() With {.Location = New Point(185, 136), .Size = New Size(90, 22), .Font = normalFont, .Enabled = False}
        txtM1_B3_Z = New TextBox() With {.Location = New Point(297, 136), .Size = New Size(82, 22), .Font = normalFont, .Enabled = False}
        grpM1.Controls.AddRange({New Label() With {.Text = "Ball 3:", .Location = New Point(10, 138), .Size = New Size(45, 20), .Font = normalFont},
            New Label() With {.Text = "X", .Location = New Point(58, 138), .Size = New Size(14, 20), .Font = normalFont}, txtM1_B3_X,
            New Label() With {.Text = "Y", .Location = New Point(170, 138), .Size = New Size(14, 20), .Font = normalFont}, txtM1_B3_Y,
            New Label() With {.Text = "Z", .Location = New Point(282, 138), .Size = New Size(14, 20), .Font = normalFont}, txtM1_B3_Z})

        grpM1.Controls.AddRange({New Label() With {.Text = "(bottom near origin)", .Location = New Point(10, 166), .Size = New Size(180, 16), .Font = smallFont, .ForeColor = Color.Gray},
            New Label() With {.Text = "(bottom far / end of X range)", .Location = New Point(190, 166), .Size = New Size(190, 16), .Font = smallFont, .ForeColor = Color.Gray},
            New Label() With {.Text = "Ball 2 = short lever arm (near origin), Ball 3 = long lever arm (far end)", .Location = New Point(10, 182), .Size = New Size(370, 16), .Font = smallItalicFont, .ForeColor = Color.DarkBlue}})

        ' === MACHINE 2 INPUT ===
        Dim grpM2 As New GroupBox() With {.Text = "Machine 2", .Location = New Point(410, 92), .Size = New Size(390, 200), .Font = New Font("Segoe UI", 9, FontStyle.Bold)}

        Dim lblM2Name As New Label() With {.Text = "Name/Serial:", .Location = New Point(10, 22), .Size = New Size(80, 20), .Font = normalFont}
        txtMachine2Name = New TextBox() With {.Location = New Point(95, 20), .Size = New Size(150, 22), .Font = normalFont, .Text = "Machine 2"}
        grpM2.Controls.AddRange({lblM2Name, txtMachine2Name})

        cmbM2_X = New ComboBox() With {.Location = New Point(85, 48), .Size = New Size(45, 22), .DropDownStyle = ComboBoxStyle.DropDownList, .Font = normalFont}
        cmbM2_X.Items.AddRange({"+", "-"}) : cmbM2_X.SelectedIndex = 1
        cmbM2_Y = New ComboBox() With {.Location = New Point(155, 48), .Size = New Size(45, 22), .DropDownStyle = ComboBoxStyle.DropDownList, .Font = normalFont}
        cmbM2_Y.Items.AddRange({"+", "-"}) : cmbM2_Y.SelectedIndex = 1
        cmbM2_Z = New ComboBox() With {.Location = New Point(225, 48), .Size = New Size(45, 22), .DropDownStyle = ComboBoxStyle.DropDownList, .Font = normalFont}
        cmbM2_Z.Items.AddRange({"+", "-"}) : cmbM2_Z.SelectedIndex = 1
        grpM2.Controls.AddRange({New Label() With {.Text = "Axis dir:", .Location = New Point(10, 50), .Size = New Size(55, 20), .Font = normalFont},
            New Label() With {.Text = "X", .Location = New Point(70, 50), .Size = New Size(15, 20), .Font = normalFont}, cmbM2_X,
            New Label() With {.Text = "Y", .Location = New Point(140, 50), .Size = New Size(15, 20), .Font = normalFont}, cmbM2_Y,
            New Label() With {.Text = "Z", .Location = New Point(210, 50), .Size = New Size(15, 20), .Font = normalFont}, cmbM2_Z})

        grpM2.Controls.Add(New Label() With {.Text = "Ball 1 (origin):  X=0  Y=0  Z=0  (measured then zeroed)", .Location = New Point(10, 80), .Size = New Size(370, 20), .Font = normalFont, .ForeColor = Color.Gray})

        txtM2_B2_X = New TextBox() With {.Location = New Point(73, 106), .Size = New Size(90, 22), .Font = normalFont, .Enabled = False}
        txtM2_B2_Y = New TextBox() With {.Location = New Point(185, 106), .Size = New Size(90, 22), .Font = normalFont, .Enabled = False}
        txtM2_B2_Z = New TextBox() With {.Location = New Point(297, 106), .Size = New Size(82, 22), .Font = normalFont, .Enabled = False}
        grpM2.Controls.AddRange({New Label() With {.Text = "Ball 2:", .Location = New Point(10, 108), .Size = New Size(45, 20), .Font = normalFont},
            New Label() With {.Text = "X", .Location = New Point(58, 108), .Size = New Size(14, 20), .Font = normalFont}, txtM2_B2_X,
            New Label() With {.Text = "Y", .Location = New Point(170, 108), .Size = New Size(14, 20), .Font = normalFont}, txtM2_B2_Y,
            New Label() With {.Text = "Z", .Location = New Point(282, 108), .Size = New Size(14, 20), .Font = normalFont}, txtM2_B2_Z})

        txtM2_B3_X = New TextBox() With {.Location = New Point(73, 136), .Size = New Size(90, 22), .Font = normalFont, .Enabled = False}
        txtM2_B3_Y = New TextBox() With {.Location = New Point(185, 136), .Size = New Size(90, 22), .Font = normalFont, .Enabled = False}
        txtM2_B3_Z = New TextBox() With {.Location = New Point(297, 136), .Size = New Size(82, 22), .Font = normalFont, .Enabled = False}
        grpM2.Controls.AddRange({New Label() With {.Text = "Ball 3:", .Location = New Point(10, 138), .Size = New Size(45, 20), .Font = normalFont},
            New Label() With {.Text = "X", .Location = New Point(58, 138), .Size = New Size(14, 20), .Font = normalFont}, txtM2_B3_X,
            New Label() With {.Text = "Y", .Location = New Point(170, 138), .Size = New Size(14, 20), .Font = normalFont}, txtM2_B3_Y,
            New Label() With {.Text = "Z", .Location = New Point(282, 138), .Size = New Size(14, 20), .Font = normalFont}, txtM2_B3_Z})

        grpM2.Controls.AddRange({New Label() With {.Text = "(bottom near origin)", .Location = New Point(10, 166), .Size = New Size(180, 16), .Font = smallFont, .ForeColor = Color.Gray},
            New Label() With {.Text = "(bottom far / end of X range)", .Location = New Point(190, 166), .Size = New Size(190, 16), .Font = smallFont, .ForeColor = Color.Gray},
            New Label() With {.Text = "Ball 2 = short lever arm (near origin), Ball 3 = long lever arm (far end)", .Location = New Point(10, 182), .Size = New Size(370, 16), .Font = smallItalicFont, .ForeColor = Color.DarkBlue}})

        ' === BUTTONS AND MODE ===
        btnDuplexCalculate = New Button() With {.Text = "Calculate", .Location = New Point(10, 300), .Size = New Size(100, 30), .Font = normalFont, .Enabled = False}
        btnDuplexClear = New Button() With {.Text = "Clear", .Location = New Point(120, 300), .Size = New Size(80, 30), .Font = normalFont}

        Dim btnCopyIntegers As New Button() With {.Text = "M1 >> M2 (integers)", .Location = New Point(545, 300), .Size = New Size(140, 30), .Font = normalFont}
        AddHandler btnCopyIntegers.Click, AddressOf btnCopyIntegers_Click

        Dim grpMode As New GroupBox() With {.Text = "Mode", .Location = New Point(220, 288), .Size = New Size(310, 45), .Font = New Font("Segoe UI", 9, FontStyle.Bold)}
        radDuplex = New RadioButton() With {.Text = "DUPLEX (split +/- half)", .Location = New Point(10, 17), .Size = New Size(170, 22), .Font = normalFont, .Checked = True}
        radUnterfloor = New RadioButton() With {.Text = "UNTERFLOOR (to reference)", .Location = New Point(180, 17), .Size = New Size(120, 22), .Font = normalFont}
        AddHandler radUnterfloor.CheckedChanged, AddressOf ModeChanged
        grpMode.Controls.AddRange({radDuplex, radUnterfloor})

        ' === RESULTS ===
        Dim grpResults As New GroupBox() With {.Text = "KOS Drehen Results (um/m)", .Location = New Point(10, 338), .Size = New Size(790, 130), .Font = New Font("Segoe UI", 9, FontStyle.Bold)}
        lblDuplexResult1 = New Label() With {.Text = "Machine 1:  --", .Location = New Point(10, 25), .Size = New Size(770, 28), .Font = New Font("Consolas", 14, FontStyle.Bold), .ForeColor = Color.DarkGreen}
        lblDuplexResult2 = New Label() With {.Text = "Machine 2:  --", .Location = New Point(10, 58), .Size = New Size(770, 28), .Font = New Font("Consolas", 14, FontStyle.Bold), .ForeColor = Color.DarkBlue}
        lblDuplexWarning = New Label() With {.Text = "", .Location = New Point(10, 90), .Size = New Size(770, 35), .Font = New Font("Segoe UI", 8), .ForeColor = Color.OrangeRed}
        grpResults.Controls.AddRange({lblDuplexResult1, lblDuplexResult2, lblDuplexWarning})

        ' === DETAILS ===
        Dim grpDetails As New GroupBox() With {.Text = "Calculation Details", .Location = New Point(10, 472), .Size = New Size(790, 100), .Font = New Font("Segoe UI", 9, FontStyle.Bold)}
        lblDuplexDetails = New Label() With {.Text = "", .Location = New Point(10, 20), .Size = New Size(770, 72), .Font = New Font("Consolas", 8), .ForeColor = Color.DimGray}
        grpDetails.Controls.Add(lblDuplexDetails)

        ' === FIELD LIST ===
        duplexCoordFields.AddRange({txtM1_B2_X, txtM1_B2_Y, txtM1_B2_Z, txtM1_B3_X, txtM1_B3_Y, txtM1_B3_Z,
                                     txtM2_B2_X, txtM2_B2_Y, txtM2_B2_Z, txtM2_B3_X, txtM2_B3_Y, txtM2_B3_Z})

        ' === ASSEMBLE ===
        tabDuplex.Controls.AddRange({grpChecklist, grpM1, grpM2, btnDuplexCalculate, btnDuplexClear, btnCopyIntegers, grpMode, grpResults, grpDetails})
        TabControl1.TabPages.Add(tabDuplex)
    End Sub



    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////
    ' //                                                              //
    ' //    MODULE 2:  DUPLEX KOS CALCULATOR  -  CHECKLIST            //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    Private Sub ChecklistChanged(sender As Object, e As EventArgs)
        Dim allChecked As Boolean = chkCosDeleted.Checked AndAlso chkTempReset.Checked
        For Each tb In duplexCoordFields
            tb.Enabled = allChecked
        Next
        btnDuplexCalculate.Enabled = allChecked
    End Sub

    Private Sub ModeChanged(sender As Object, e As EventArgs)
        If radUnterfloor.Checked Then
            ' Show two explicit warnings requiring acceptance
            Dim result1 As DialogResult = MessageBox.Show(
                "WARNING: You are switching to UNTERFLOOR mode." & vbCrLf & vbCrLf &
                "This is for NON-STANDARD machines with 3 CMMs." & vbCrLf &
                "The two main machines must ALREADY be aligned as duplex." & vbCrLf &
                "Full correction will be applied to the unterfloor machine only." & vbCrLf & vbCrLf &
                "Do you understand and want to continue?",
                "Non-standard machine", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

            If result1 <> DialogResult.Yes Then
                radDuplex.Checked = True
                Return
            End If

            Dim result2 As DialogResult = MessageBox.Show(
                "CONFIRM: The REFERENCE machine KOS values will NOT be changed." & vbCrLf &
                "Only the UNTERFLOOR machine receives the full correction." & vbCrLf & vbCrLf &
                "Machine 1 = REFERENCE (do not touch)" & vbCrLf &
                "Machine 2 = UNTERFLOOR (receives correction)" & vbCrLf & vbCrLf &
                "Accept?",
                "Confirm unterfloor alignment", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

            If result2 <> DialogResult.Yes Then
                radDuplex.Checked = True
                Return
            End If

            unterfloorAccepted = True
            txtMachine1Name.Text = "REFERENCE"
            txtMachine2Name.Text = "UNTERFLOOR"
        Else
            unterfloorAccepted = False
            txtMachine1Name.Text = "Machine 1"
            txtMachine2Name.Text = "Machine 2"
        End If
    End Sub

    Private Function ValidateAxisDirections() As List(Of String)
        Dim warnings As New List(Of String)
        If cmbM1_X Is Nothing OrElse cmbM1_X.SelectedIndex < 0 Then Return warnings
        If cmbM1_X.SelectedItem.ToString() <> cmbM2_X.SelectedItem.ToString() Then warnings.Add("AXIS: X must be same on both machines")
        If cmbM1_Z.SelectedItem.ToString() <> cmbM2_Z.SelectedItem.ToString() Then warnings.Add("AXIS: Z must be same on both machines")
        If cmbM1_Y.SelectedItem.ToString() = cmbM2_Y.SelectedItem.ToString() Then warnings.Add("AXIS: Y must be opposite between machines")
        Return warnings
    End Function



    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////
    ' //                                                              //
    ' //    MODULE 2:  DUPLEX KOS CALCULATOR  -  MAIN CALCULATION     //
    ' //                                                              //
    ' //    Physical rotation (Rx_raw, Rz_raw, Ry_raw) computed from  //
    ' //    ball deltas and lever arms. Intermediate math uses these   //
    ' //    raw values directly. ONLY the final KOS output gets a     //
    ' //    sign correction based on lever arm direction:              //
    ' //                                                              //
    ' //    Verified machine: Z_b2 NEGATIVE, X_b3 NEGATIVE            //
    ' //    zSign = +1 when Z_b2<0 (verified), -1 when Z_b2>0        //
    ' //    xSign = +1 when X_b3<0 (verified), -1 when X_b3>0        //
    ' //                                                              //
    ' //    KOS_X = Rx_raw * zSign / 2  (zSign corrects for Z lever)  //
    ' //    KOS_Y = Ry_raw / 2          (self-correcting)            //
    ' //    KOS_Z = -Rz_raw / 2         (self-correcting)            //
    ' //                                                              //
    ' //    Verified: zSign=1 → M1 X=-87 Y=0 Z=+29  CORRECT          //
    ' //    Field:    zSign=-1 → X flipped only, Y Z unchanged  OK    //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    Private Sub btnDuplexCalculate_Click(sender As Object, e As EventArgs) Handles btnDuplexCalculate.Click
        If Not chkCosDeleted.Checked OrElse Not chkTempReset.Checked Then
            MessageBox.Show("Complete the pre-measurement checklist before calculating." & vbCrLf &
                "Both checkboxes (coordinate systems deleted + temperatures reset) are mandatory.",
                "Checklist Incomplete", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' KOS wipe: soft warning - allow continue
        If Not chkKosWiped.Checked Then
            Dim kosResult As DialogResult = MessageBox.Show(
                "WARNING: You have NOT confirmed that current KOS drehen values are wiped." & vbCrLf & vbCrLf &
                "If old KOS values are still active, the calculated correction will be a RESIDUAL." & vbCrLf &
                "You will need to ADD the result to the existing KOS values manually." & vbCrLf & vbCrLf &
                "Continue anyway?", "KOS Values May Be Active", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If kosResult <> DialogResult.Yes Then Return
        End If

        Try
            Dim m1_b2_x As Double = ParseCoord(txtM1_B2_X.Text) : Dim m1_b2_y As Double = ParseCoord(txtM1_B2_Y.Text) : Dim m1_b2_z As Double = ParseCoord(txtM1_B2_Z.Text)
            Dim m1_b3_x As Double = ParseCoord(txtM1_B3_X.Text) : Dim m1_b3_y As Double = ParseCoord(txtM1_B3_Y.Text) : Dim m1_b3_z As Double = ParseCoord(txtM1_B3_Z.Text)
            Dim m2_b2_x As Double = ParseCoord(txtM2_B2_X.Text) : Dim m2_b2_y As Double = ParseCoord(txtM2_B2_Y.Text) : Dim m2_b2_z As Double = ParseCoord(txtM2_B2_Z.Text)
            Dim m2_b3_x As Double = ParseCoord(txtM2_B3_X.Text) : Dim m2_b3_y As Double = ParseCoord(txtM2_B3_Y.Text) : Dim m2_b3_z As Double = ParseCoord(txtM2_B3_Z.Text)

            Dim dY_b2 As Double = m2_b2_y - m1_b2_y : Dim dY_b3 As Double = m2_b3_y - m1_b3_y
            Dim dX_b2 As Double = m2_b2_x - m1_b2_x : Dim dX_b3 As Double = m2_b3_x - m1_b3_x
            Dim dZ_b3 As Double = m2_b3_z - m1_b3_z

            Dim z_b2_avg As Double = (m1_b2_z + m2_b2_z) / 2.0
            Dim z_b3_avg As Double = (m1_b3_z + m2_b3_z) / 2.0
            Dim x_b3_avg As Double = (m1_b3_x + m2_b3_x) / 2.0

            If Math.Abs(z_b2_avg) < 100 Then
                MessageBox.Show("Ball 2 Z lever arm too short (< 100mm). Cannot compute Rx.", "Insufficient Lever Arm", MessageBoxButtons.OK, MessageBoxIcon.Error) : Return
            End If
            If Math.Abs(x_b3_avg) < 100 Then
                MessageBox.Show("Ball 3 X lever arm too short (< 100mm). Cannot compute Rz.", "Insufficient Lever Arm", MessageBoxButtons.OK, MessageBoxIcon.Error) : Return
            End If

            ' === AXIS DIRECTION vs MEASUREMENT VALIDATION (BLOCKING) ===
            ' Ball 3 X sign must match M1 X axis direction
            ' Ball 2 Z sign must match M1 Z axis direction
            Dim axisErrors As New List(Of String)
            Dim m1xDir As String = cmbM1_X.SelectedItem.ToString()
            Dim m1zDir As String = cmbM1_Z.SelectedItem.ToString()

            If m1xDir = "+" AndAlso m1_b3_x < 0 Then axisErrors.Add("M1 axis X is set to + but Ball 3 X is negative (" & m1_b3_x.ToString("F3") & ")")
            If m1xDir = "-" AndAlso m1_b3_x > 0 Then axisErrors.Add("M1 axis X is set to - but Ball 3 X is positive (" & m1_b3_x.ToString("F3") & ")")
            If m1zDir = "+" AndAlso m1_b2_z < 0 Then axisErrors.Add("M1 axis Z is set to + but Ball 2 Z is negative (" & m1_b2_z.ToString("F3") & ")")
            If m1zDir = "-" AndAlso m1_b2_z > 0 Then axisErrors.Add("M1 axis Z is set to - but Ball 2 Z is positive (" & m1_b2_z.ToString("F3") & ")")

            If axisErrors.Count > 0 Then
                MessageBox.Show("AXIS DIRECTION MISMATCH - cannot continue!" & vbCrLf & vbCrLf &
                    "The axis directions you selected do not match the measured coordinates:" & vbCrLf & vbCrLf &
                    String.Join(vbCrLf, axisErrors) & vbCrLf & vbCrLf &
                    "Fix the axis direction combos or check your ball coordinates.",
                    "Axis Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            Dim Rx_raw As Double = (dY_b2 / z_b2_avg) * 1000000.0
            Dim Rx_contribution_b3 As Double = (Rx_raw / 1000000.0) * z_b3_avg
            Dim residual_dY_b3 As Double = dY_b3 - Rx_contribution_b3
            Dim Rz_raw As Double = (residual_dY_b3 / x_b3_avg) * 1000000.0
            Dim Ry_raw As Double = -(dZ_b3 / x_b3_avg) * 1000000.0

            ' SIGN CORRECTION FOR Z LEVER ARM DIRECTION
            ' The formula was verified on a machine where Z_b2 was NEGATIVE.
            ' KOS_X depends on Z lever arm sign. When Z_b2 is positive, KOS_X flips.
            ' KOS_Y and KOS_Z are self-correcting through their formula negations.
            ' Only KOS_X needs explicit sign correction.
            ' zSign = +1 when Z_b2 is negative (matches verified), -1 when positive
            Dim zSign As Integer = If(z_b2_avg < 0, 1, -1)

            Dim name1 As String = If(String.IsNullOrWhiteSpace(txtMachine1Name.Text), "Machine 1", txtMachine1Name.Text)
            Dim name2 As String = If(String.IsNullOrWhiteSpace(txtMachine2Name.Text), "Machine 2", txtMachine2Name.Text)

            If radUnterfloor.Checked Then
                ' UNTERFLOOR MODE: full correction to Machine 2, Machine 1 untouched
                Dim m2_kos_x As Double = -Rx_raw * zSign
                Dim m2_kos_y As Double = -Ry_raw
                Dim m2_kos_z As Double = Rz_raw

                lblDuplexResult1.Text = name1 & ":  *** DO NOT TOUCH - REFERENCE MACHINE ***"
                lblDuplexResult1.ForeColor = Color.Red
                lblDuplexResult2.Text = String.Format("{0}:  X = {1}    Y = {2}    Z = {3}", name2,
                    Math.Round(m2_kos_x).ToString("+0;-0;0"), Math.Round(m2_kos_y).ToString("+0;-0;0"), Math.Round(m2_kos_z).ToString("+0;-0;0"))
                lblDuplexResult2.ForeColor = Color.DarkBlue

                lblDuplexDetails.Text = String.Format(
                    "MODE: UNTERFLOOR (full correction to {0})" & vbCrLf &
                    "dY_B2={1:F4}  dY_B3={2:F4}  dZ_B3={3:F4}  dX_B2={4:F4}  dX_B3={5:F4}" & vbCrLf &
                    "Rx_full={6:F2}  Rz_full={7:F2}  Ry_full={8:F2}  zSign={9}" & vbCrLf &
                    "Full correction: {0} -> X={10:F2}  Y={11:F2}  Z={12:F2}",
                    name2, dY_b2, dY_b3, dZ_b3, dX_b2, dX_b3,
                    Rx_raw, Rz_raw, Ry_raw, zSign, m2_kos_x, m2_kos_y, m2_kos_z)
            Else
                ' DUPLEX MODE: split by two, opposite signs
                Dim m1_kos_x As Double = (Rx_raw * zSign) / 2.0
                Dim m1_kos_y As Double = Ry_raw / 2.0
                Dim m1_kos_z As Double = -Rz_raw / 2.0

                lblDuplexResult1.ForeColor = Color.DarkGreen
                lblDuplexResult1.Text = String.Format("{0}:  X = {1}    Y = {2}    Z = {3}", name1,
                    Math.Round(m1_kos_x).ToString("+0;-0;0"), Math.Round(m1_kos_y).ToString("+0;-0;0"), Math.Round(m1_kos_z).ToString("+0;-0;0"))
                lblDuplexResult2.ForeColor = Color.DarkBlue
                lblDuplexResult2.Text = String.Format("{0}:  X = {1}    Y = {2}    Z = {3}", name2,
                    Math.Round(-m1_kos_x).ToString("+0;-0;0"), Math.Round(-m1_kos_y).ToString("+0;-0;0"), Math.Round(-m1_kos_z).ToString("+0;-0;0"))

                lblDuplexDetails.Text = String.Format(
                    "MODE: DUPLEX (split +/- half)  zSign={0}" & vbCrLf &
                    "dY_B2={1:F4}  dY_B3={2:F4}  dZ_B3={3:F4}  dX_B2={4:F4}  dX_B3={5:F4}" & vbCrLf &
                    "Rx_full={6:F2}    Rz_residual_dY={7:F4}mm    Rz_full={8:F2}    Ry_full={9:F2}" & vbCrLf &
                    "Exact halved: M1 -> X={10:F2}  Y={11:F2}  Z={12:F2}",
                    zSign, dY_b2, dY_b3, dZ_b3, dX_b2, dX_b3,
                    Rx_raw, residual_dY_b3, Rz_raw, Ry_raw, m1_kos_x, m1_kos_y, m1_kos_z)
            End If

            Dim warnings As New List(Of String)
            warnings.AddRange(ValidateAxisDirections())
            If Math.Abs(z_b2_avg) < 1500 Then warnings.Add(String.Format("Short arm (Ball 2 Z) = {0:F0}mm, recommended >= 1500mm", Math.Abs(z_b2_avg)))
            If Math.Abs(x_b3_avg) < 5000 Then warnings.Add(String.Format("Long arm (Ball 3 X) = {0:F0}mm, recommended >= 5000mm", Math.Abs(x_b3_avg)))
            If Math.Abs(dZ_b3) < NOISE_THRESHOLD_MM Then warnings.Add(String.Format("Ry signal (dZ_B3 = {0:F4}mm) at or below probe noise", dZ_b3))
            If Math.Abs(dX_b2) > NOISE_THRESHOLD_MM AndAlso Math.Abs(dX_b3) > NOISE_THRESHOLD_MM AndAlso Math.Sign(dX_b2) <> Math.Sign(dX_b3) Then warnings.Add("dX signs inconsistent (likely noise, not real Ry)")
            If Math.Abs(Ry_raw) < RY_NOISE_THRESHOLD_UM Then warnings.Add(String.Format("Ry = {0:F2} um/m (below noise threshold)", Ry_raw))
            If radUnterfloor.Checked Then warnings.Add("UNTERFLOOR MODE: only Machine 2 receives correction")
            lblDuplexWarning.Text = String.Join("  |  ", warnings)

        Catch ex As Exception
            MessageBox.Show("Calculation error: " & ex.Message & vbCrLf & "Check all coordinate fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnDuplexClear_Click(sender As Object, e As EventArgs) Handles btnDuplexClear.Click
        For Each tb In duplexCoordFields : tb.Text = "" : Next
        lblDuplexResult1.Text = "Machine 1:  --" : lblDuplexResult2.Text = "Machine 2:  --"
        lblDuplexWarning.Text = "" : lblDuplexDetails.Text = ""
    End Sub

    Private Sub btnCopyIntegers_Click(sender As Object, e As EventArgs)
        ' Copy integer part (up to and including decimal point) from M1 fields to M2 fields
        CopyIntegerPart(txtM1_B2_X, txtM2_B2_X)
        CopyIntegerPart(txtM1_B2_Y, txtM2_B2_Y)
        CopyIntegerPart(txtM1_B2_Z, txtM2_B2_Z)
        CopyIntegerPart(txtM1_B3_X, txtM2_B3_X)
        CopyIntegerPart(txtM1_B3_Y, txtM2_B3_Y)
        CopyIntegerPart(txtM1_B3_Z, txtM2_B3_Z)
        ' Set focus to first M2 field so operator can start typing decimals
        txtM2_B2_X.Focus()
        txtM2_B2_X.SelectionStart = txtM2_B2_X.Text.Length
    End Sub

    Private Sub CopyIntegerPart(source As TextBox, target As TextBox)
        Dim val As String = source.Text.Trim().Replace(",", ".")
        If val = "" Then Return
        Dim dotPos As Integer = val.IndexOf(".")
        If dotPos >= 0 Then
            target.Text = val.Substring(0, dotPos + 1)
        Else
            target.Text = val & "."
        End If
    End Sub

    Private Function ParseCoord(text As String) As Double
        Dim cleaned As String = text.Trim().Replace(",", ".")
        Dim value As Double
        If Double.TryParse(cleaned, NumberStyles.Float, CultureInfo.InvariantCulture, value) Then Return value
        Throw New FormatException("Invalid coordinate value: '" & text & "'")
    End Function



    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////
    ' //                                                              //
    ' //    MODULE 3:  WMACCEPT PROFILE SWITCHER  -  TAB BUILDER      //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    Private Sub InitializeWMAcceptTab()
        tabWMAccept = New TabPage("WMAccept Profiles")
        tabWMAccept.BackColor = SystemColors.Control

        Dim normalFont As New Font("Segoe UI", 9, FontStyle.Regular)

        ' === ADMIN STATUS ===
        lblWMAdminStatus = New Label() With {
            .Location = New Point(10, 10),
            .Size = New Size(770, 22),
            .Font = New Font("Segoe UI", 9, FontStyle.Bold),
            .ForeColor = If(isAdmin, Color.DarkGreen, Color.Red),
            .Text = If(isAdmin, "Running as ADMINISTRATOR - file operations enabled",
                                "NOT running as administrator - Apply/Create/Delete will fail. Restart as admin.")
        }

        ' === PATH INFO ===
        lblWMPath = New Label() With {
            .Text = "Profile folder: " & Application.StartupPath,
            .Location = New Point(10, 35),
            .Size = New Size(770, 20),
            .Font = normalFont,
            .ForeColor = Color.DimGray
        }

        ' === PROFILE SELECTOR ===
        Dim grpProfiles As New GroupBox() With {
            .Text = "Select Profile",
            .Location = New Point(10, 62),
            .Size = New Size(400, 70),
            .Font = New Font("Segoe UI", 9, FontStyle.Bold)
        }

        cmbWMProfiles = New ComboBox() With {
            .Location = New Point(10, 28),
            .Size = New Size(280, 22),
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = normalFont
        }

        btnWMRefresh = New Button() With {
            .Text = "Refresh",
            .Location = New Point(300, 27),
            .Size = New Size(80, 25),
            .Font = normalFont
        }

        grpProfiles.Controls.AddRange({cmbWMProfiles, btnWMRefresh})

        ' === ACTION BUTTONS ===
        Dim grpActions As New GroupBox() With {
            .Text = "Actions",
            .Location = New Point(10, 140),
            .Size = New Size(400, 180),
            .Font = New Font("Segoe UI", 9, FontStyle.Bold)
        }

        btnWMApply = New Button() With {
            .Text = "Apply Profile",
            .Location = New Point(10, 28),
            .Size = New Size(180, 30),
            .Font = normalFont
        }
        Dim lblApplyDesc As New Label() With {
            .Text = "Copy profile files to all WMAccept settings folders",
            .Location = New Point(200, 34),
            .Size = New Size(190, 20),
            .Font = New Font("Segoe UI", 7),
            .ForeColor = Color.DimGray
        }

        btnWMCreate = New Button() With {
            .Text = "Create New Profile",
            .Location = New Point(10, 68),
            .Size = New Size(180, 30),
            .Font = normalFont
        }
        Dim lblCreateDesc As New Label() With {
            .Text = "Clone selected profile, opens files in Notepad for editing",
            .Location = New Point(200, 74),
            .Size = New Size(190, 20),
            .Font = New Font("Segoe UI", 7),
            .ForeColor = Color.DimGray
        }

        btnWMDelete = New Button() With {
            .Text = "Delete Profile",
            .Location = New Point(10, 108),
            .Size = New Size(180, 30),
            .Font = normalFont
        }
        Dim lblDeleteDesc As New Label() With {
            .Text = "Permanently delete selected profile folder",
            .Location = New Point(200, 114),
            .Size = New Size(190, 20),
            .Font = New Font("Segoe UI", 7),
            .ForeColor = Color.DimGray
        }

        btnWMBackup = New Button() With {
            .Text = "Backup Profile",
            .Location = New Point(10, 148),
            .Size = New Size(180, 30),
            .Font = normalFont
        }
        Dim lblBackupDesc As New Label() With {
            .Text = "Create timestamped .zip backup of selected profile",
            .Location = New Point(200, 154),
            .Size = New Size(190, 20),
            .Font = New Font("Segoe UI", 7),
            .ForeColor = Color.DimGray
        }

        grpActions.Controls.AddRange({btnWMApply, lblApplyDesc, btnWMCreate, lblCreateDesc,
                                       btnWMDelete, lblDeleteDesc, btnWMBackup, lblBackupDesc})

        ' === STATUS ===
        lblWMStatus = New Label() With {
            .Text = "",
            .Location = New Point(10, 330),
            .Size = New Size(770, 20),
            .Font = normalFont,
            .ForeColor = Color.DarkBlue
        }

        ' === ASSEMBLE ===
        tabWMAccept.Controls.AddRange({lblWMAdminStatus, lblWMPath, grpProfiles, grpActions, lblWMStatus})
        TabControl1.TabPages.Add(tabWMAccept)

        ' Load profiles on startup
        RefreshWMProfiles()
    End Sub



    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////
    ' //                                                              //
    ' //    MODULE 3:  WMACCEPT PROFILE SWITCHER  -  ACTIONS          //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    Private Sub RefreshWMProfiles()
        cmbWMProfiles.Items.Clear()
        Try
            Dim exePath As String = Application.StartupPath
            Dim directories As String() = Directory.GetDirectories(exePath)
            For Each dir As String In directories
                cmbWMProfiles.Items.Add(Path.GetFileName(dir))
            Next
            lblWMStatus.Text = $"Found {cmbWMProfiles.Items.Count} profiles in {exePath}"
        Catch ex As Exception
            lblWMStatus.Text = "Error scanning profiles: " & ex.Message
        End Try
    End Sub

    Private Sub btnWMRefresh_Click(sender As Object, e As EventArgs) Handles btnWMRefresh.Click
        RefreshWMProfiles()
    End Sub

    Private Sub btnWMApply_Click(sender As Object, e As EventArgs) Handles btnWMApply.Click
        If cmbWMProfiles.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a profile from the list.", "No Profile Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim selectedFolder As String = cmbWMProfiles.SelectedItem.ToString()
            Dim sourcePath As String = Path.Combine(Application.StartupPath, selectedFolder)
            Dim fixedDestinationPath As String = "C:\Users\Public\Documents\WENZEL\WMAccept\settings"

            ' Find WM Accept directories
            Dim programFilesPath As String = "C:\Program Files (x86)\Wenzel"
            Dim wmAcceptDirectories As String() = {}
            If Directory.Exists(programFilesPath) Then
                wmAcceptDirectories = Directory.GetDirectories(programFilesPath, "WM Accept*", SearchOption.TopDirectoryOnly)
            End If

            Dim destinationPaths As New List(Of String) From {fixedDestinationPath}
            For Each dir As String In wmAcceptDirectories
                destinationPaths.Add(dir)
                destinationPaths.Add(Path.Combine(dir, "settings"))
            Next

            Dim filesCopied As Integer = 0
            For Each destinationPath As String In destinationPaths
                If Directory.Exists(destinationPath) Then
                    For Each file As String In Directory.GetFiles(sourcePath)
                        Dim destFile As String = Path.Combine(destinationPath, Path.GetFileName(file))
                        System.IO.File.Copy(file, destFile, True)
                        filesCopied += 1
                    Next
                End If
            Next

            lblWMStatus.Text = $"Profile '{selectedFolder}' applied: {filesCopied} files copied to {destinationPaths.Count} destinations"
            MessageBox.Show("Files copied and overwritten successfully to all destinations!", "Profile Applied", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error applying profile: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnWMCreate_Click(sender As Object, e As EventArgs) Handles btnWMCreate.Click
        If cmbWMProfiles.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a profile to clone from.", "No Profile Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim newProfileName As String = InputBox("Enter the new profile name:", "Create New Profile")
        If String.IsNullOrEmpty(newProfileName) Then Return

        Try
            Dim selectedFolder As String = cmbWMProfiles.SelectedItem.ToString()
            Dim sourcePath As String = Path.Combine(Application.StartupPath, selectedFolder)
            Dim newProfilePath As String = Path.Combine(Application.StartupPath, newProfileName)

            Directory.CreateDirectory(newProfilePath)

            For Each file As String In Directory.GetFiles(sourcePath)
                Dim destFile As String = Path.Combine(newProfilePath, Path.GetFileName(file))
                System.IO.File.Copy(file, destFile, True)
                Process.Start("notepad.exe", destFile)
            Next

            RefreshWMProfiles()
            lblWMStatus.Text = $"Profile '{newProfileName}' created from '{selectedFolder}'"
            MessageBox.Show("New profile created and files copied successfully!", "Profile Created", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error creating profile: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnWMDelete_Click(sender As Object, e As EventArgs) Handles btnWMDelete.Click
        If cmbWMProfiles.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a profile to delete.", "No Profile Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedFolder As String = cmbWMProfiles.SelectedItem.ToString()
        Dim result As DialogResult = MessageBox.Show($"Are you sure you want to delete profile '{selectedFolder}'?",
            "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If result = DialogResult.Yes Then
            Try
                Dim folderPath As String = Path.Combine(Application.StartupPath, selectedFolder)
                Directory.Delete(folderPath, True)
                RefreshWMProfiles()
                lblWMStatus.Text = $"Profile '{selectedFolder}' deleted"
                MessageBox.Show("Profile deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Error deleting profile: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnWMBackup_Click(sender As Object, e As EventArgs) Handles btnWMBackup.Click
        If cmbWMProfiles.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a profile to backup.", "No Profile Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim selectedFolder As String = cmbWMProfiles.SelectedItem.ToString()
            Dim folderPath As String = Path.Combine(Application.StartupPath, selectedFolder)

            If Not Directory.Exists(folderPath) Then
                MessageBox.Show($"Profile folder '{selectedFolder}' does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            Dim zipFileName As String = Path.Combine(Application.StartupPath, $"{selectedFolder}_Backup_{DateTime.Now:yyyyMMdd_HHmmss}.zip")
            ZipFile.CreateFromDirectory(folderPath, zipFileName)

            lblWMStatus.Text = $"Backup created: {Path.GetFileName(zipFileName)}"
            MessageBox.Show($"Backup created successfully!{Environment.NewLine}File: {zipFileName}", "Backup Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error during backup: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////
    ' //                                                              //
    ' //    MODULE 4:  BACKUPER  -  TAB BUILDER                       //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    Private Sub InitializeBackupERTab()
        tabBackup = New TabPage("BackupER")
        tabBackup.BackColor = SystemColors.Control

        ' Scrollable panel inside tab
        pnlBkScroll = New Panel() With {.Location = New Point(0, 0), .Size = New Size(960, 650), .AutoScroll = True}

        Dim nf As New Font("Segoe UI", 9, FontStyle.Regular)
        Dim sf As New Font("Segoe UI", 7)
        Dim bf As New Font("Segoe UI", 9, FontStyle.Bold)
        Dim yPos As Integer = 10

        ' === MODE SELECTOR ===
        Dim grpMode As New GroupBox() With {.Text = "Backup Mode", .Location = New Point(10, yPos), .Size = New Size(930, 50), .Font = bf}
        radBackupAuto = New RadioButton() With {.Text = "AUTO (this PC has the machine software)", .Location = New Point(10, 20), .Size = New Size(350, 22), .Font = nf, .Checked = True}
        radBackupManual = New RadioButton() With {.Text = "MANUAL (backing up from different PC / USB)", .Location = New Point(380, 20), .Size = New Size(350, 22), .Font = nf}
        AddHandler radBackupAuto.CheckedChanged, AddressOf BkModeChanged
        grpMode.Controls.AddRange({radBackupAuto, radBackupManual})
        pnlBkScroll.Controls.Add(grpMode)
        yPos += 58

        ' === OS INFO ===
        Dim grpOS As New GroupBox() With {.Text = "1. Operating System", .Location = New Point(10, yPos), .Size = New Size(930, 55), .Font = bf}
        txtBkOS = New TextBox() With {.Location = New Point(10, 22), .Size = New Size(500, 22), .Font = nf}
        grpOS.Controls.Add(txtBkOS)
        pnlBkScroll.Controls.Add(grpOS)
        yPos += 63

        ' === QUARTIS VERSION ===
        Dim grpQuartis As New GroupBox() With {.Text = "2. Quartis Software Version", .Location = New Point(10, yPos), .Size = New Size(930, 55), .Font = bf}
        cmbBkQuartis = New ComboBox() With {.Location = New Point(10, 22), .Size = New Size(400, 22), .Font = nf}
        btnBkAutoDetect = New Button() With {.Text = "Auto-detect + Parse Config", .Location = New Point(420, 21), .Size = New Size(180, 25), .Font = nf}
        grpQuartis.Controls.AddRange({cmbBkQuartis, btnBkAutoDetect})
        pnlBkScroll.Controls.Add(grpQuartis)
        yPos += 63

        ' === CONTROLLER FILES ===
        Dim grpCtrl As New GroupBox() With {.Text = "3. Controller Files", .Location = New Point(10, yPos), .Size = New Size(930, 145), .Font = bf}
        Dim lblFW As New Label() With {.Text = "Firmware:", .Location = New Point(10, 22), .Size = New Size(70, 20), .Font = nf}
        txtBkFirmware = New TextBox() With {.Location = New Point(85, 20), .Size = New Size(720, 22), .Font = nf}
        btnBkFirmware = New Button() With {.Text = "...", .Location = New Point(810, 19), .Size = New Size(35, 25), .Font = nf}
        Dim lblWP As New Label() With {.Text = "WPDat:", .Location = New Point(10, 52), .Size = New Size(70, 20), .Font = nf}
        txtBkWPDat = New TextBox() With {.Location = New Point(85, 50), .Size = New Size(720, 22), .Font = nf}
        btnBkWPDat = New Button() With {.Text = "...", .Location = New Point(810, 49), .Size = New Size(35, 25), .Font = nf}
        Dim lblHC As New Label() With {.Text = "Head cal:", .Location = New Point(10, 82), .Size = New Size(70, 20), .Font = nf}
        txtBkHeadCal = New TextBox() With {.Location = New Point(85, 80), .Size = New Size(720, 22), .Font = nf}
        btnBkHeadCal = New Button() With {.Text = "...", .Location = New Point(810, 79), .Size = New Size(35, 25), .Font = nf}
        Dim lblHCnote As New Label() With {.Text = "(optional - leave empty if no articulating head)", .Location = New Point(85, 104), .Size = New Size(300, 16), .Font = sf, .ForeColor = Color.Gray}
        Dim lblComp As New Label() With {.Text = "CAA comp:", .Location = New Point(10, 122), .Size = New Size(70, 20), .Font = nf}
        txtBkCompensation = New TextBox() With {.Location = New Point(85, 120), .Size = New Size(720, 22), .Font = nf}
        btnBkCompensation = New Button() With {.Text = "...", .Location = New Point(810, 119), .Size = New Size(35, 25), .Font = nf}
        grpCtrl.Controls.AddRange({lblFW, txtBkFirmware, btnBkFirmware, lblWP, txtBkWPDat, btnBkWPDat,
                                    lblHC, txtBkHeadCal, btnBkHeadCal, lblHCnote, lblComp, txtBkCompensation, btnBkCompensation})
        pnlBkScroll.Controls.Add(grpCtrl)
        yPos += 153

        ' === KMG ARCHIVE + RAW VALUES (grouped) ===
        Dim grpKMG As New GroupBox() With {.Text = "4. Check Software Archive + Raw Values", .Location = New Point(10, yPos), .Size = New Size(930, 115), .Font = bf}
        radBkITICheck = New RadioButton() With {.Text = "ITICheck", .Location = New Point(10, 22), .Size = New Size(80, 22), .Font = nf, .Checked = True}
        radBkWMAccept = New RadioButton() With {.Text = "WMAccept", .Location = New Point(100, 22), .Size = New Size(90, 22), .Font = nf}
        Dim lblKMGPath As New Label() With {.Text = "KMG Archive:", .Location = New Point(10, 52), .Size = New Size(85, 20), .Font = nf}
        txtBkKMGArchive = New TextBox() With {.Location = New Point(100, 50), .Size = New Size(705, 22), .Font = nf}
        btnBkKMGArchive = New Button() With {.Text = "Browse", .Location = New Point(810, 49), .Size = New Size(60, 25), .Font = nf}
        Dim lblRawPath As New Label() With {.Text = "Raw values:", .Location = New Point(10, 82), .Size = New Size(85, 20), .Font = nf}
        txtBkRawValues = New TextBox() With {.Location = New Point(100, 80), .Size = New Size(705, 22), .Font = nf}
        btnBkRawValues = New Button() With {.Text = "Browse", .Location = New Point(810, 79), .Size = New Size(60, 25), .Font = nf}
        grpKMG.Controls.AddRange({radBkITICheck, radBkWMAccept, lblKMGPath, txtBkKMGArchive, btnBkKMGArchive, lblRawPath, txtBkRawValues, btnBkRawValues})
        pnlBkScroll.Controls.Add(grpKMG)
        yPos += 123

        ' === OTHERS: PROTOCOLS ===
        Dim grpPDF As New GroupBox() With {.Text = "5. Others / Protocols (PDF)", .Location = New Point(10, yPos), .Size = New Size(930, 130), .Font = bf}
        chkBkProtocols = New CheckBox() With {.Text = "Protocols are ready for upload", .Location = New Point(10, 20), .Size = New Size(250, 22), .Font = nf}
        AddHandler chkBkProtocols.CheckedChanged, Sub(s, ev)
                                                       txtBkProtocol1.Enabled = chkBkProtocols.Checked
                                                       txtBkProtocol2.Enabled = chkBkProtocols.Checked
                                                       txtBkProtocol3.Enabled = chkBkProtocols.Checked
                                                       btnBkProtocol1.Enabled = chkBkProtocols.Checked
                                                       btnBkProtocol2.Enabled = chkBkProtocols.Checked
                                                       btnBkProtocol3.Enabled = chkBkProtocols.Checked
                                                   End Sub
        Dim lblP1 As New Label() With {.Text = "PDF 1:", .Location = New Point(10, 48), .Size = New Size(45, 20), .Font = nf}
        txtBkProtocol1 = New TextBox() With {.Location = New Point(60, 46), .Size = New Size(745, 22), .Font = nf, .Enabled = False}
        btnBkProtocol1 = New Button() With {.Text = "...", .Location = New Point(810, 45), .Size = New Size(35, 25), .Font = nf, .Enabled = False}
        Dim lblP2 As New Label() With {.Text = "PDF 2:", .Location = New Point(10, 78), .Size = New Size(45, 20), .Font = nf}
        txtBkProtocol2 = New TextBox() With {.Location = New Point(60, 76), .Size = New Size(745, 22), .Font = nf, .Enabled = False}
        btnBkProtocol2 = New Button() With {.Text = "...", .Location = New Point(810, 75), .Size = New Size(35, 25), .Font = nf, .Enabled = False}
        Dim lblP3 As New Label() With {.Text = "PDF 3:", .Location = New Point(10, 108), .Size = New Size(45, 20), .Font = nf}
        txtBkProtocol3 = New TextBox() With {.Location = New Point(60, 106), .Size = New Size(745, 22), .Font = nf, .Enabled = False}
        btnBkProtocol3 = New Button() With {.Text = "...", .Location = New Point(810, 105), .Size = New Size(35, 25), .Font = nf, .Enabled = False}
        grpPDF.Controls.AddRange({chkBkProtocols, lblP1, txtBkProtocol1, btnBkProtocol1, lblP2, txtBkProtocol2, btnBkProtocol2, lblP3, txtBkProtocol3, btnBkProtocol3})
        pnlBkScroll.Controls.Add(grpPDF)
        yPos += 138

        ' === OTHERS: HARDWAREINFO ===
        Dim grpHW As New GroupBox() With {.Text = "6. Others / Hardwareinfo (optional txt or file)", .Location = New Point(10, yPos), .Size = New Size(930, 55), .Font = bf}
        txtBkHWInfo = New TextBox() With {.Location = New Point(10, 22), .Size = New Size(795, 22), .Font = nf}
        btnBkHWInfo = New Button() With {.Text = "Browse", .Location = New Point(810, 21), .Size = New Size(60, 25), .Font = nf}
        grpHW.Controls.AddRange({txtBkHWInfo, btnBkHWInfo})
        pnlBkScroll.Controls.Add(grpHW)
        yPos += 63

        ' === OTHERS: METROKEY ===
        Dim grpMK As New GroupBox() With {.Text = "7. Others / Metrokey (optional image)", .Location = New Point(10, yPos), .Size = New Size(930, 55), .Font = bf}
        txtBkMetrokey = New TextBox() With {.Location = New Point(10, 22), .Size = New Size(650, 22), .Font = nf, .ReadOnly = True}
        btnBkMetrokeyClip = New Button() With {.Text = "Paste clipboard", .Location = New Point(670, 21), .Size = New Size(100, 25), .Font = nf}
        btnBkMetrokey = New Button() With {.Text = "Browse", .Location = New Point(780, 21), .Size = New Size(60, 25), .Font = nf}
        grpMK.Controls.AddRange({txtBkMetrokey, btnBkMetrokeyClip, btnBkMetrokey})
        pnlBkScroll.Controls.Add(grpMK)
        yPos += 63

        ' === OTHERS: QUARTIS SETTINGS ===
        Dim grpQS As New GroupBox() With {.Text = "8. Others / Quartis Settings (folder)", .Location = New Point(10, yPos), .Size = New Size(930, 55), .Font = bf}
        txtBkQuartisSettings = New TextBox() With {.Location = New Point(10, 22), .Size = New Size(795, 22), .Font = nf}
        btnBkQuartisSettings = New Button() With {.Text = "Browse", .Location = New Point(810, 21), .Size = New Size(60, 25), .Font = nf}
        grpQS.Controls.AddRange({txtBkQuartisSettings, btnBkQuartisSettings})
        pnlBkScroll.Controls.Add(grpQS)
        yPos += 63

        ' === OTHERS: SYSTEM DATABASE ===
        Dim grpSDB As New GroupBox() With {.Text = "9. Others / System Database", .Location = New Point(10, yPos), .Size = New Size(930, 55), .Font = bf}
        txtBkSysDB = New TextBox() With {.Location = New Point(10, 22), .Size = New Size(795, 22), .Font = nf}
        btnBkSysDB = New Button() With {.Text = "...", .Location = New Point(810, 21), .Size = New Size(35, 25), .Font = nf}
        grpSDB.Controls.AddRange({txtBkSysDB, btnBkSysDB})
        pnlBkScroll.Controls.Add(grpSDB)
        yPos += 63

        ' === WARNINGS AND STATUS ===
        lblBkWarnings = New Label() With {.Text = "", .Location = New Point(10, yPos), .Size = New Size(930, 40), .Font = sf, .ForeColor = Color.OrangeRed}
        pnlBkScroll.Controls.Add(lblBkWarnings)
        yPos += 45

        ' === REVIEW AND EXECUTE ===
        btnBkReview = New Button() With {.Text = "REVIEW AND CREATE BACKUP", .Location = New Point(10, yPos), .Size = New Size(250, 35), .Font = bf}
        Dim btnBkClearAll As New Button() With {.Text = "Clear All", .Location = New Point(270, yPos), .Size = New Size(80, 35), .Font = nf}
        AddHandler btnBkClearAll.Click, AddressOf btnBkClearAll_Click
        pnlBkScroll.Controls.Add(btnBkReview)
        pnlBkScroll.Controls.Add(btnBkClearAll)
        yPos += 45

        lblBkStatus = New Label() With {.Text = "", .Location = New Point(10, yPos), .Size = New Size(930, 22), .Font = nf, .ForeColor = Color.DarkBlue}
        pnlBkScroll.Controls.Add(lblBkStatus)

        tabBackup.Controls.Add(pnlBkScroll)
        TabControl1.TabPages.Add(tabBackup)
    End Sub



    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////
    ' //                                                              //
    ' //    MODULE 4:  BACKUPER  -  MODE AND AUTO-DETECT              //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    Private Sub BkModeChanged(sender As Object, e As EventArgs)
        If radBackupAuto.Checked Then
            ' Auto-populate OS
            txtBkOS.Text = Environment.OSVersion.ToString() & " " & If(Environment.Is64BitOperatingSystem, "64-bit", "32-bit")
        Else
            txtBkOS.Text = ""
        End If
    End Sub

    Private Sub btnBkAutoDetect_Click(sender As Object, e As EventArgs) Handles btnBkAutoDetect.Click
        ' Auto-populate OS if empty
        If String.IsNullOrWhiteSpace(txtBkOS.Text) AndAlso radBackupAuto.Checked Then
            txtBkOS.Text = Environment.OSVersion.ToString() & " " & If(Environment.Is64BitOperatingSystem, "64-bit", "32-bit")
        End If

        ' Find Quartis versions (only if not already selected)
        Dim wenzelPath As String = "C:\Users\Public\Documents\WENZEL"
        If cmbBkQuartis.SelectedItem Is Nothing OrElse cmbBkQuartis.SelectedItem.ToString() = "" Then
            cmbBkQuartis.Items.Clear()
            If Directory.Exists(wenzelPath) Then
                For Each dir As String In Directory.GetDirectories(wenzelPath, "WM Quartis*")
                    cmbBkQuartis.Items.Add(Path.GetFileName(dir))
                Next
            End If

            If cmbBkQuartis.Items.Count = 0 Then
                Dim sw As String = InputBox("No WM Quartis installation found. Enter software name:", "Software")
                If Not String.IsNullOrEmpty(sw) Then cmbBkQuartis.Items.Add(sw)
            End If

            If cmbBkQuartis.Items.Count = 1 Then
                cmbBkQuartis.SelectedIndex = 0
            ElseIf cmbBkQuartis.Items.Count > 1 Then
                MessageBox.Show("Multiple versions found. Please select one from the dropdown, then click Auto-detect again.", "Select Version", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
        End If

        If cmbBkQuartis.SelectedItem Is Nothing Then Return

        ' Resolve base path
        bkQuartisBasePath = Path.Combine(wenzelPath, cmbBkQuartis.SelectedItem.ToString())

        ' Parse config file
        Dim configPath As String = Path.Combine(bkQuartisBasePath, "Settings", "QuartisConfig.QrtDevCfg")
        If Not File.Exists(configPath) Then
            MessageBox.Show("Config file not found: " & configPath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Try
            Dim configContent As String = File.ReadAllText(configPath)

            ' Helper: extract value attribute for a given param id
            ' Pattern matches: id="paramName" value="someValue"
            Dim firmware As String = BkExtractParam(configContent, "parCmmSorftwareFile")
            If firmware <> "" Then txtBkFirmware.Text = firmware

            Dim wpdat As String = BkExtractParam(configContent, "parCmmDataFile")
            If wpdat <> "" Then txtBkWPDat.Text = wpdat

            Dim headCal As String = BkExtractParam(configContent, "parHeadCaaFile")
            If headCal <> "" Then txtBkHeadCal.Text = headCal

            Dim caaFile As String = BkExtractParam(configContent, "parCmmCaaFile")
            If caaFile <> "" Then txtBkCompensation.Text = caaFile

            Dim sysDB As String = BkExtractParam(configContent, "parCmmSystemDatabase")
            If sysDB <> "" Then
                sysDB = sysDB.Replace("::Qrt.MetrosoftDocuments::", bkQuartisBasePath)
                txtBkSysDB.Text = sysDB
            End If

            ' Quartis Settings folder (files only, not subfolders)
            txtBkQuartisSettings.Text = Path.Combine(bkQuartisBasePath, "Settings")

            ' Try KMG Archive
            If radBkITICheck.Checked Then
                ' ITICheck paths
                Dim itiKMG As String = "C:\iti_Check\KMG_Archive"
                If Directory.Exists(itiKMG) Then
                    Dim confirm As DialogResult = MessageBox.Show("Found ITICheck KMG_Archive at:" & vbCrLf & itiKMG & vbCrLf & vbCrLf & "Is this correct?", "Confirm KMG_Archive", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    If confirm = DialogResult.Yes Then txtBkKMGArchive.Text = itiKMG
                End If
                Dim itiRaw As String = "C:\iti_Check\Messdateien"
                If Directory.Exists(itiRaw) Then
                    Dim confirm As DialogResult = MessageBox.Show("Found ITICheck raw values at:" & vbCrLf & itiRaw & vbCrLf & vbCrLf & "Is this correct?", "Confirm Raw Values", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    If confirm = DialogResult.Yes Then txtBkRawValues.Text = itiRaw
                End If
            Else
                ' WMAccept paths
                If Directory.Exists(wenzelPath) Then
                    For Each dir As String In Directory.GetDirectories(wenzelPath, "WMAccept*")
                        Dim wmKMG As String = Path.Combine(dir, "WMAcceptData", "KMG_Archive")
                        If Directory.Exists(wmKMG) Then
                            Dim confirm As DialogResult = MessageBox.Show("Found WMAccept KMG_Archive at:" & vbCrLf & wmKMG & vbCrLf & vbCrLf & "Is this correct?", "Confirm KMG_Archive", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                            If confirm = DialogResult.Yes Then txtBkKMGArchive.Text = wmKMG
                        End If
                        Dim wmRaw As String = Path.Combine(dir, "WMAcceptData", "Messdateien")
                        If Directory.Exists(wmRaw) Then
                            Dim confirm As DialogResult = MessageBox.Show("Found WMAccept raw values at:" & vbCrLf & wmRaw & vbCrLf & vbCrLf & "Is this correct?", "Confirm Raw Values", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                            If confirm = DialogResult.Yes Then txtBkRawValues.Text = wmRaw
                        End If
                        Exit For
                    Next
                End If
            End If

            lblBkStatus.Text = "Config parsed. Review all fields and fill remaining manually."
        Catch ex As Exception
            MessageBox.Show("Error parsing config: " & ex.Message, "Parse Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////
    ' //                                                              //
    ' //    MODULE 4:  BACKUPER  -  BROWSE BUTTONS                    //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    Private Sub btnBkFirmware_Click(sender As Object, e As EventArgs) Handles btnBkFirmware.Click
        BkBrowseFile(txtBkFirmware, "Firmware file|*.*")
    End Sub

    Private Sub btnBkWPDat_Click(sender As Object, e As EventArgs) Handles btnBkWPDat.Click
        BkBrowseFile(txtBkWPDat, "WPDat file|*.pmc|All files|*.*")
    End Sub

    Private Sub btnBkHeadCal_Click(sender As Object, e As EventArgs) Handles btnBkHeadCal.Click
        BkBrowseFile(txtBkHeadCal, "Head calibration|*.DAT;*.dat|All files|*.*")
    End Sub

    Private Sub btnBkCompensation_Click(sender As Object, e As EventArgs) Handles btnBkCompensation.Click
        BkBrowseFile(txtBkCompensation, "CAA compensation|*.vo2;*.VO2|All files|*.*")
    End Sub

    Private Sub btnBkProtocol1_Click(sender As Object, e As EventArgs) Handles btnBkProtocol1.Click
        BkBrowseFile(txtBkProtocol1, "PDF files|*.pdf")
    End Sub

    Private Sub btnBkProtocol2_Click(sender As Object, e As EventArgs) Handles btnBkProtocol2.Click
        BkBrowseFile(txtBkProtocol2, "PDF files|*.pdf")
    End Sub

    Private Sub btnBkProtocol3_Click(sender As Object, e As EventArgs) Handles btnBkProtocol3.Click
        BkBrowseFile(txtBkProtocol3, "PDF files|*.pdf")
    End Sub

    Private Sub btnBkSysDB_Click(sender As Object, e As EventArgs) Handles btnBkSysDB.Click
        BkBrowseFile(txtBkSysDB, "System database|*.QrtSysDb|All files|*.*")
    End Sub

    Private Sub btnBkKMGArchive_Click(sender As Object, e As EventArgs) Handles btnBkKMGArchive.Click
        BkBrowseFolder(txtBkKMGArchive, "Select KMG_Archive folder")
    End Sub

    Private Sub btnBkRawValues_Click(sender As Object, e As EventArgs) Handles btnBkRawValues.Click
        BkBrowseFolder(txtBkRawValues, "Select Raw Values (Messdateien) folder")
    End Sub

    Private Sub btnBkQuartisSettings_Click(sender As Object, e As EventArgs) Handles btnBkQuartisSettings.Click
        BkBrowseFolder(txtBkQuartisSettings, "Select Quartis Settings folder")
    End Sub

    Private Sub btnBkHWInfo_Click(sender As Object, e As EventArgs) Handles btnBkHWInfo.Click
        BkBrowseFile(txtBkHWInfo, "Text files|*.txt|All files|*.*")
    End Sub

    Private Sub btnBkMetrokey_Click(sender As Object, e As EventArgs) Handles btnBkMetrokey.Click
        BkBrowseFile(txtBkMetrokey, "Images|*.png;*.jpg;*.bmp|All files|*.*")
    End Sub

    Private Sub btnBkMetrokeyClip_Click(sender As Object, e As EventArgs) Handles btnBkMetrokeyClip.Click
        If Clipboard.ContainsImage() Then
            txtBkMetrokey.Text = "<CLIPBOARD IMAGE>"
            lblBkStatus.Text = "Metrokey image captured from clipboard"
        Else
            MessageBox.Show("No image found in clipboard. Copy a screenshot first.", "No Image", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub BkBrowseFile(txt As TextBox, filter As String)
        Dim dlg As New OpenFileDialog() With {.Filter = filter}
        If txt.Text.Length > 0 AndAlso File.Exists(txt.Text) Then
            dlg.InitialDirectory = Path.GetDirectoryName(txt.Text)
        End If
        If dlg.ShowDialog() = DialogResult.OK Then txt.Text = dlg.FileName
    End Sub

    Private Sub BkBrowseFolder(txt As TextBox, desc As String)
        Dim dlg As New FolderBrowserDialog() With {.Description = desc}
        If txt.Text.Length > 0 AndAlso Directory.Exists(txt.Text) Then
            dlg.SelectedPath = txt.Text
        End If
        If dlg.ShowDialog() = DialogResult.OK Then txt.Text = dlg.SelectedPath
    End Sub

    Private Sub btnBkClearAll_Click(sender As Object, e As EventArgs)
        txtBkOS.Text = ""
        cmbBkQuartis.Items.Clear()
        cmbBkQuartis.Text = ""
        txtBkFirmware.Text = ""
        txtBkWPDat.Text = ""
        txtBkHeadCal.Text = ""
        txtBkCompensation.Text = ""
        txtBkKMGArchive.Text = ""
        txtBkProtocol1.Text = ""
        txtBkProtocol2.Text = ""
        txtBkProtocol3.Text = ""
        txtBkHWInfo.Text = ""
        txtBkRawValues.Text = ""
        txtBkMetrokey.Text = ""
        txtBkQuartisSettings.Text = ""
        txtBkSysDB.Text = ""
        bkQuartisBasePath = ""
        lblBkWarnings.Text = ""
        lblBkStatus.Text = "All fields cleared"
    End Sub



    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////
    ' //                                                              //
    ' //    MODULE 4:  BACKUPER  -  REVIEW AND EXECUTE                //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    ' Class to hold file entries for the review grid
    Private Class BkFileEntry
        Public Property Include As Boolean = True
        Public Property Category As String = ""
        Public Property SourcePath As String = ""
        Public Property DestRelPath As String = ""
        Public Property SizeStr As String = ""
        Public Property Warning As String = ""
    End Class

    Private Sub btnBkReview_Click(sender As Object, e As EventArgs) Handles btnBkReview.Click
        ' === VALIDATE ===
        Dim errors As New List(Of String)

        If String.IsNullOrWhiteSpace(txtBkOS.Text) Then errors.Add("OS info is empty")
        If cmbBkQuartis.SelectedItem Is Nothing AndAlso cmbBkQuartis.Text = "" Then errors.Add("Quartis version not selected")

        ' Controller files
        If String.IsNullOrWhiteSpace(txtBkFirmware.Text) Then errors.Add("Firmware not specified")
        If String.IsNullOrWhiteSpace(txtBkWPDat.Text) Then errors.Add("WPDat not specified")
        If String.IsNullOrWhiteSpace(txtBkCompensation.Text) Then errors.Add("CAA compensation not specified")
        If String.IsNullOrWhiteSpace(txtBkKMGArchive.Text) Then errors.Add("KMG Archive not specified")

        ' Protocols: only required if toggle is on
        If chkBkProtocols.Checked Then
            If String.IsNullOrWhiteSpace(txtBkProtocol1.Text) AndAlso
               String.IsNullOrWhiteSpace(txtBkProtocol2.Text) AndAlso
               String.IsNullOrWhiteSpace(txtBkProtocol3.Text) Then
                errors.Add("Protocols enabled but no PDF uploaded")
            End If
        End If

        If errors.Count > 0 Then
            MessageBox.Show("Cannot proceed:" & vbCrLf & vbCrLf & String.Join(vbCrLf, errors), "Validation Errors", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' === COLLECT ALL FILES ===
        Dim files As New List(Of BkFileEntry)

        ' Single files
        BkAddFile(files, "Controller", txtBkFirmware.Text, "Controller", 500000, 10000000, "Expected 0.5-10MB")
        BkAddFile(files, "Controller", txtBkWPDat.Text, "Controller", 0, 50000, "Expected under 50KB")
        If Not String.IsNullOrWhiteSpace(txtBkHeadCal.Text) Then
            BkAddFile(files, "Controller", txtBkHeadCal.Text, "Controller", 0, 5000, "Expected under 5KB")
            ' Head cal age check
            If File.Exists(txtBkHeadCal.Text) Then
                Dim hcAge = DateTime.Now - New FileInfo(txtBkHeadCal.Text).LastWriteTime
                If hcAge.TotalDays < 365 Then
                    files(files.Count - 1).Warning = "Less than 1 year old - unusual"
                End If
            End If
        End If
        BkAddFile(files, "Corrections", txtBkCompensation.Text, "Corrections", 0, 30000, "Expected under 30KB")
        If File.Exists(txtBkCompensation.Text) Then
            Dim caaAge = DateTime.Now - New FileInfo(txtBkCompensation.Text).LastWriteTime
            If caaAge.TotalDays > 2 Then
                files(files.Count - 1).Warning = caaAge.Days & " days old - suspiciously old"
            End If
        End If

        ' KMG Archive folder
        Dim kmgFolderName As String = If(radBkITICheck.Checked, "ITIcheck", "WMaccept")
        If Directory.Exists(txtBkKMGArchive.Text) Then
            BkAddFolder(files, kmgFolderName, txtBkKMGArchive.Text, kmgFolderName)
        End If

        ' Protocols
        If chkBkProtocols.Checked Then
            If Not String.IsNullOrWhiteSpace(txtBkProtocol1.Text) Then BkAddFile(files, "Protocols", txtBkProtocol1.Text, "Others\Protocols")
            If Not String.IsNullOrWhiteSpace(txtBkProtocol2.Text) Then BkAddFile(files, "Protocols", txtBkProtocol2.Text, "Others\Protocols")
            If Not String.IsNullOrWhiteSpace(txtBkProtocol3.Text) Then BkAddFile(files, "Protocols", txtBkProtocol3.Text, "Others\Protocols")
        End If

        ' HW Info
        If Not String.IsNullOrWhiteSpace(txtBkHWInfo.Text) Then BkAddFile(files, "Hardwareinfo", txtBkHWInfo.Text, "Others\Hardwareinfo")

        ' Raw values
        If Not String.IsNullOrWhiteSpace(txtBkRawValues.Text) AndAlso Directory.Exists(txtBkRawValues.Text) Then
            BkAddFolder(files, "Raw values", txtBkRawValues.Text, "Others\Raw values")
        End If

        ' Metrokey
        If Not String.IsNullOrWhiteSpace(txtBkMetrokey.Text) Then
            If txtBkMetrokey.Text = "<CLIPBOARD IMAGE>" Then
                files.Add(New BkFileEntry With {.Category = "Metrokey", .SourcePath = "<CLIPBOARD>", .DestRelPath = "Others\Metrokey\metrokey.png", .SizeStr = "clipboard"})
            Else
                BkAddFile(files, "Metrokey", txtBkMetrokey.Text, "Others\Metrokey")
            End If
        End If

        ' Quartis settings (files only)
        If Not String.IsNullOrWhiteSpace(txtBkQuartisSettings.Text) AndAlso Directory.Exists(txtBkQuartisSettings.Text) Then
            For Each f In Directory.GetFiles(txtBkQuartisSettings.Text)
                BkAddFile(files, "Quartis settings", f, "Others\Quartis settings")
            Next
        End If

        ' System database
        If Not String.IsNullOrWhiteSpace(txtBkSysDB.Text) Then BkAddFile(files, "System database", txtBkSysDB.Text, "Others\System database")

        ' === SHOW REVIEW FORM ===
        Dim reviewForm As New Form() With {
            .Text = "BackupER - Review Files",
            .Size = New Size(950, 600),
            .StartPosition = FormStartPosition.CenterParent,
            .MinimizeBox = False,
            .MaximizeBox = False,
            .FormBorderStyle = FormBorderStyle.FixedDialog
        }

        Dim dgv As New DataGridView() With {
            .Location = New Point(10, 10),
            .Size = New Size(910, 480),
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False
        }

        Dim colInclude As New DataGridViewCheckBoxColumn() With {.Name = "Include", .HeaderText = "Include", .Width = 50}
        Dim colCategory As New DataGridViewTextBoxColumn() With {.Name = "Category", .HeaderText = "Category", .Width = 100, .ReadOnly = True}
        Dim colFile As New DataGridViewTextBoxColumn() With {.Name = "FileName", .HeaderText = "File", .Width = 350, .ReadOnly = True}
        Dim colSize As New DataGridViewTextBoxColumn() With {.Name = "Size", .HeaderText = "Size", .Width = 80, .ReadOnly = True}
        Dim colWarn As New DataGridViewTextBoxColumn() With {.Name = "Warning", .HeaderText = "Warning", .Width = 300, .ReadOnly = True}
        dgv.Columns.AddRange({colInclude, colCategory, colFile, colSize, colWarn})

        For Each fe In files
            Dim rowIdx As Integer = dgv.Rows.Add(fe.Include, fe.Category, Path.GetFileName(fe.SourcePath), fe.SizeStr, fe.Warning)
            dgv.Rows(rowIdx).Tag = fe
            If fe.Warning <> "" Then dgv.Rows(rowIdx).DefaultCellStyle.ForeColor = Color.OrangeRed
            If fe.SourcePath <> "<CLIPBOARD>" AndAlso Not File.Exists(fe.SourcePath) Then
                dgv.Rows(rowIdx).DefaultCellStyle.ForeColor = Color.Red
                dgv.Rows(rowIdx).Cells("Warning").Value = "FILE NOT FOUND"
            End If
        Next

        Dim lblCount As New Label() With {.Text = $"{files.Count} files collected", .Location = New Point(10, 500), .Size = New Size(300, 20)}
        Dim btnCreate As New Button() With {.Text = "CREATE BACKUP", .Location = New Point(700, 500), .Size = New Size(140, 35), .Font = New Font("Segoe UI", 10, FontStyle.Bold), .DialogResult = DialogResult.OK}
        Dim btnCancel As New Button() With {.Text = "Cancel", .Location = New Point(600, 500), .Size = New Size(80, 35), .DialogResult = DialogResult.Cancel}

        reviewForm.Controls.AddRange({dgv, lblCount, btnCreate, btnCancel})
        reviewForm.AcceptButton = btnCreate
        reviewForm.CancelButton = btnCancel

        If reviewForm.ShowDialog() <> DialogResult.OK Then Return

        ' Read back include state from grid
        For i As Integer = 0 To dgv.Rows.Count - 1
            Dim fe As BkFileEntry = CType(dgv.Rows(i).Tag, BkFileEntry)
            fe.Include = CBool(dgv.Rows(i).Cells("Include").Value)
        Next
        reviewForm.Dispose()

        ' === ASK FOR DESTINATION ===
        Dim destDlg As New FolderBrowserDialog() With {.Description = "Select destination folder for backup"}
        If destDlg.ShowDialog() <> DialogResult.OK Then Return

        ' === EXECUTE BACKUP ===
        Try
            Dim mainFolder As String = DateTime.Now.ToString("yyyy") & "_" & DateTime.Now.ToString("MM")
            Dim destRoot As String = Path.Combine(destDlg.SelectedPath, mainFolder)
            Directory.CreateDirectory(destRoot)

            ' Always create all subfolders even if empty
            Directory.CreateDirectory(Path.Combine(destRoot, "Controller"))
            Directory.CreateDirectory(Path.Combine(destRoot, "Corrections"))
            Directory.CreateDirectory(Path.Combine(destRoot, kmgFolderName))
            Directory.CreateDirectory(Path.Combine(destRoot, "Others"))
            Directory.CreateDirectory(Path.Combine(destRoot, "Others\Protocols"))
            Directory.CreateDirectory(Path.Combine(destRoot, "Others\Hardwareinfo"))
            Directory.CreateDirectory(Path.Combine(destRoot, "Others\Raw values"))
            Directory.CreateDirectory(Path.Combine(destRoot, "Others\Metrokey"))
            Directory.CreateDirectory(Path.Combine(destRoot, "Others\Quartis settings"))
            Directory.CreateDirectory(Path.Combine(destRoot, "Others\System database"))

            Dim copiedCount As Integer = 0
            For Each fe In files
                If Not fe.Include Then Continue For
                If fe.SourcePath = "<CLIPBOARD>" Then
                    ' Metrokey clipboard image
                    If Clipboard.ContainsImage() Then
                        Dim clipDest As String = Path.Combine(destRoot, fe.DestRelPath)
                        Directory.CreateDirectory(Path.GetDirectoryName(clipDest))
                        Clipboard.GetImage().Save(clipDest, System.Drawing.Imaging.ImageFormat.Png)
                        copiedCount += 1
                    End If
                ElseIf File.Exists(fe.SourcePath) Then
                    Dim destPath As String = Path.Combine(destRoot, fe.DestRelPath)
                    Directory.CreateDirectory(Path.GetDirectoryName(destPath))
                    File.Copy(fe.SourcePath, destPath, True)
                    copiedCount += 1
                End If
            Next

            ' === GENERATE info.txt WITH MANIFEST ===
            Dim infoContent As New System.Text.StringBuilder()
            infoContent.AppendLine("========================================")
            infoContent.AppendLine("  CALIBRATION BACKUP INFO")
            infoContent.AppendLine("========================================")
            infoContent.AppendLine()
            infoContent.AppendLine("OS: " & txtBkOS.Text)
            infoContent.AppendLine("Software: " & If(cmbBkQuartis.SelectedItem IsNot Nothing, cmbBkQuartis.SelectedItem.ToString(), cmbBkQuartis.Text))
            infoContent.AppendLine("Check software: " & kmgFolderName)
            infoContent.AppendLine("Protocols included: " & If(chkBkProtocols.Checked, "Yes", "No - to be added later"))
            infoContent.AppendLine("Backup date: " & DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
            infoContent.AppendLine("Backup created by: " & Environment.UserName & " on " & Environment.MachineName)
            infoContent.AppendLine()
            infoContent.AppendLine("========================================")
            infoContent.AppendLine("  FILE MANIFEST WITH MD5 CHECKSUMS")
            infoContent.AppendLine("========================================")
            infoContent.AppendLine()

            For Each filePath As String In Directory.GetFiles(destRoot, "*", SearchOption.AllDirectories)
                If Path.GetFileName(filePath).ToLower() = "info.txt" Then Continue For
                Dim relativePath As String = filePath.Substring(destRoot.Length + 1)
                Dim md5Hash As String = BkComputeMD5(filePath)
                infoContent.AppendLine(String.Format("{0,-80} MD5: {1}", relativePath, md5Hash))
            Next

            infoContent.AppendLine()
            infoContent.AppendLine("========================================")
            infoContent.AppendLine("  END OF MANIFEST")
            infoContent.AppendLine("========================================")

            File.WriteAllText(Path.Combine(destRoot, "info.txt"), infoContent.ToString())

            lblBkStatus.Text = $"Backup created: {copiedCount} files at {destRoot}"
            MessageBox.Show($"Backup created successfully!{vbCrLf}{copiedCount} files copied to:{vbCrLf}{destRoot}", "BackupER Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Backup error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BkAddFile(files As List(Of BkFileEntry), category As String, sourcePath As String, destFolder As String, Optional minSize As Long = -1, Optional maxSize As Long = -1, Optional sizeNote As String = "")
        If String.IsNullOrWhiteSpace(sourcePath) Then Return
        Dim fe As New BkFileEntry() With {.Category = category, .SourcePath = sourcePath, .DestRelPath = Path.Combine(destFolder, Path.GetFileName(sourcePath))}
        If File.Exists(sourcePath) Then
            Dim sz As Long = New FileInfo(sourcePath).Length
            fe.SizeStr = If(sz > 1000000, (sz / 1024.0 / 1024.0).ToString("F1") & " MB", (sz / 1024.0).ToString("F0") & " KB")
            If minSize >= 0 AndAlso sz < minSize Then fe.Warning = "Too small. " & sizeNote
            If maxSize >= 0 AndAlso sz > maxSize Then fe.Warning = "Too large. " & sizeNote
        Else
            fe.SizeStr = "N/A"
            fe.Warning = "File not found"
        End If
        files.Add(fe)
    End Sub

    Private Sub BkAddFolder(files As List(Of BkFileEntry), category As String, sourceFolder As String, destFolder As String)
        If Not Directory.Exists(sourceFolder) Then Return
        For Each f In Directory.GetFiles(sourceFolder, "*", SearchOption.AllDirectories)
            Dim relInSource As String = f.Substring(sourceFolder.Length).TrimStart(Path.DirectorySeparatorChar)
            Dim fe As New BkFileEntry() With {
                .Category = category,
                .SourcePath = f,
                .DestRelPath = Path.Combine(destFolder, relInSource)
            }
            Dim sz As Long = New FileInfo(f).Length
            fe.SizeStr = If(sz > 1000000, (sz / 1024.0 / 1024.0).ToString("F1") & " MB", (sz / 1024.0).ToString("F0") & " KB")
            files.Add(fe)
        Next
    End Sub

    Private Sub BkCopyDirectory(sourceDir As String, destDir As String)
        Directory.CreateDirectory(destDir)
        For Each f As String In Directory.GetFiles(sourceDir)
            File.Copy(f, Path.Combine(destDir, Path.GetFileName(f)), True)
        Next
        For Each d As String In Directory.GetDirectories(sourceDir)
            BkCopyDirectory(d, Path.Combine(destDir, Path.GetFileName(d)))
        Next
    End Sub

    Private Function BkComputeMD5(filePath As String) As String
        Using md5 As MD5 = MD5.Create()
            Using stream As FileStream = File.OpenRead(filePath)
                Dim hash As Byte() = md5.ComputeHash(stream)
                Return BitConverter.ToString(hash).Replace("-", "").ToLower()
            End Using
        End Using
    End Function

    Private Function BkExtractParam(configContent As String, paramId As String) As String
        ' Matches: id="paramId" value="someValue" (with possible attributes between or after)
        Dim pattern As String = "id=""" & Regex.Escape(paramId) & """\s+value=""([^""]*?)"""
        Dim m As Match = Regex.Match(configContent, pattern)
        If m.Success Then Return m.Groups(1).Value
        Return ""
    End Function

End Class
