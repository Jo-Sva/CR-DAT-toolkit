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
    Private bkProtocolTexts As New List(Of TextBox)
    Private bkProtocolButtons As New List(Of Button)
    Private grpBkPDF As GroupBox
    Private pnlBkProtocols As Panel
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
    ' //    MODULE 5:  BETTERcheck                                    //
    ' //    (Ball bar analysis tool, all programmatic)                //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    Private tabBetterCheck As TabPage
    Private lblBcCalibId As Label
    Private lblBcValidity As Label
    Private WithEvents btnBcLoadCal As Button
    Private pnlBcScroll As Panel

    ' Parsed STB data stored in memory
    Private bcTypus As String = ""
    Private bcKalib As String = ""
    Private bcCalibDate As Date
    Private bcValidDate As Date
    Private bcThAus As Double = 0
    Private bcUKal1 As Double = 0
    Private bcUKal2 As Double = 0
    Private bcUKal2Divisor As Double = 1
    Private bcLengths As New List(Of Double)
    Private bcFileLoaded As Boolean = False

    ' R1-R4 upload buttons and info panels
    Private WithEvents btnBcR1 As Button, btnBcR2 As Button, btnBcR3 As Button, btnBcR4 As Button
    Private lblBcR1Status As Label, lblBcR2Status As Label, lblBcR3Status As Label, lblBcR4Status As Label
    Private pnlBcR1_1 As Panel, pnlBcR1_2 As Panel, pnlBcR1_3 As Panel, pnlBcR1_4 As Panel
    Private pnlBcR2_1 As Panel, pnlBcR2_2 As Panel, pnlBcR2_3 As Panel, pnlBcR2_4 As Panel
    Private pnlBcR3_1 As Panel, pnlBcR3_2 As Panel, pnlBcR3_3 As Panel, pnlBcR3_4 As Panel
    Private pnlBcR4_1 As Panel, pnlBcR4_2 As Panel, pnlBcR4_3 As Panel, pnlBcR4_4 As Panel

    ' Tolerance input controls (created in settings dialog, values persist)
    Private txtBcTolE0 As TextBox
    Private txtBcTolE1 As TextBox
    Private txtBcTolMax As TextBox
    Private txtBcMachineLen As TextBox
    Private chkBcAllCombinations As CheckBox

    ' Stored tolerance values (defaults)
    Private bcTolE0 As Double = 50
    Private bcTolE1 As Double = 5
    Private bcTolMax As Double = 100
    Private bcMachineLen As Double = 5000
    Private bcAllCombinations As Boolean = True

    ' Thermal expansion coefficients (µm/m/°C) - from MPE settings
    Private bcAlphaX As Double = 10.0    ' X axis DRO (steel scale, typical)
    Private bcAlphaY As Double = 1.0     ' Y axis DRO (carbon fiber, much smaller)
    Private bcAlphaZ As Double = 10.0    ' Z axis DRO (steel scale, typical)
    ' bcThAus loaded from STB file = ball bar expansion coefficient

    ' Parsed measurement data per diagonal (Nothing = not loaded)
    Private bcR1Data As BcDiagonalData = Nothing
    Private bcR2Data As BcDiagonalData = Nothing
    Private bcR3Data As BcDiagonalData = Nothing
    Private bcR4Data As BcDiagonalData = Nothing
    Private lblBcITIResult As Label
    Private lblBcBetterResult As Label

    Private Class BcDiagonalData
        Public Azimuth As Double = 0
        Public Elevation As Double = 0
        Public DirCosX As Double = 0, DirCosY As Double = 0, DirCosZ As Double = 0
        Public Slope As Double = 0  ' µm/m from linear fit of all-combinations
        Public CumulativePositions As New List(Of Double)
        Public MeasuredDistances As New List(Of Double)
        Public Deviations As New List(Of Double)
        Public FileName As String = ""
        Public AllPositions As New List(Of KeyValuePair(Of Integer, Double))
        Public IndividualRuns As New List(Of List(Of Double))
    End Class



    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////
    ' //                                                              //
    ' //    MODULE 6:  DFQ GENERATOR                                  //
    ' //    (Generate synthetic axis measurement files)               //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    Private tabGenerator As TabPage
    Private lblGenCalibId As Label
    Private lblGenValidity As Label
    Private WithEvents btnGenLoadCal As Button
    Private cmbGenAxis As ComboBox
    Private txtGenDate As TextBox
    Private txtGenTime As TextBox
    Private txtGenPasses As TextBox
    Private txtGenMaxError As TextBox
    Private txtGenReproError As TextBox
    Private WithEvents btnGenGenerate As Button
    Private lblGenStatus As Label
    Private txtGenBarName As TextBox

    Private genTypus As String = ""
    Private genKalib As String = ""
    Private genCalibDate As Date
    Private genValidDate As Date
    Private genThAus As Double = 0
    Private genUKal1 As Double = 0
    Private genUKal2 As Double = 0
    Private genUKal2Divisor As Double = 1
    Private genLengths As New List(Of Double)
    Private genFileLoaded As Boolean = False


    ' Draws a deviation chart into a panel
    Private Sub BcDrawDeviationChart(pnl As Panel, xValues As List(Of Double), yValues As List(Of Double), title As String, isScatter As Boolean)
        pnl.Controls.Clear()
        If yValues.Count = 0 Then Return

        Dim w As Integer = pnl.Width - 2
        Dim h As Integer = pnl.Height - 2
        Dim bmp As New Bitmap(w, h)
        Dim g As Graphics = Graphics.FromImage(bmp)
        g.Clear(Color.White)
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        Dim margin As Integer = 28
        Dim marginR As Integer = 8
        Dim marginB As Integer = 16
        Dim gw As Integer = w - margin - marginR
        Dim gh As Integer = h - margin - marginB

        ' Y range: use tolerance max as minimum scale, ensure bands visible
        Dim maxAbsY As Double = bcTolMax
        Dim dataMax As Double = yValues.Max(Function(v) Math.Abs(v))
        If dataMax > maxAbsY Then maxAbsY = dataMax

        ' Add some headroom
        maxAbsY = maxAbsY * 1.15

        ' X range: always start at 0, end at machine length
        Dim minX As Double = 0
        Dim maxX As Double = bcMachineLen
        If maxX < 1 Then maxX = 5000

        ' Tolerance envelope
        Dim tolPen As New Pen(Color.FromArgb(180, 70, 130, 220), 1.5F)
        tolPen.DashStyle = Drawing2D.DashStyle.Dash

        ' Draw tolerance lines at several X positions
        Dim tolPoints As Integer = 40
        Dim prevTolUp As Point = Nothing, prevTolDn As Point = Nothing
        Dim firstTol As Boolean = True
        For t As Integer = 0 To tolPoints
            Dim xVal As Double = minX + (maxX - minX) * t / tolPoints
            Dim lengthM As Double = Math.Abs(xVal) / 1000.0
            Dim tol As Double = Math.Min(bcTolE0 + bcTolE1 * lengthM, bcTolMax)

            Dim px As Integer = margin + CInt((xVal - minX) / (maxX - minX) * gw)
            Dim pyUp As Integer = margin + CInt((maxAbsY - tol) / (2 * maxAbsY) * gh)
            Dim pyDn As Integer = margin + CInt((maxAbsY + tol) / (2 * maxAbsY) * gh)

            If Not firstTol Then
                g.DrawLine(tolPen, prevTolUp, New Point(px, pyUp))
                g.DrawLine(tolPen, prevTolDn, New Point(px, pyDn))
            End If
            prevTolUp = New Point(px, pyUp)
            prevTolDn = New Point(px, pyDn)
            firstTol = False
        Next

        ' Draw flat max tolerance ceiling/floor
        Dim maxTolPen As New Pen(Color.FromArgb(120, 200, 60, 60), 1.0F)
        maxTolPen.DashStyle = Drawing2D.DashStyle.Dot
        Dim pyMaxUp As Integer = margin + CInt((maxAbsY - bcTolMax) / (2 * maxAbsY) * gh)
        Dim pyMaxDn As Integer = margin + CInt((maxAbsY + bcTolMax) / (2 * maxAbsY) * gh)
        g.DrawLine(maxTolPen, margin, pyMaxUp, margin + gw, pyMaxUp)
        g.DrawLine(maxTolPen, margin, pyMaxDn, margin + gw, pyMaxDn)

        ' Draw effective tolerance envelope (MPE minus calibration uncertainty) - orange dash-dot
        Dim effTolPen As New Pen(Color.FromArgb(160, 200, 120, 30), 1.2F)
        effTolPen.DashStyle = Drawing2D.DashStyle.DashDot
        Dim prevEffUp As Point = Nothing, prevEffDn As Point = Nothing
        Dim firstEff As Boolean = True
        For t As Integer = 0 To tolPoints
            Dim xVal As Double = minX + (maxX - minX) * t / tolPoints
            Dim lenM As Double = Math.Abs(xVal) / 1000.0
            Dim rawTol As Double = Math.Min(bcTolE0 + bcTolE1 * lenM, bcTolMax)
            Dim uncert As Double = bcUKal1 + bcUKal2 * lenM
            Dim effTol As Double = Math.Max(rawTol - uncert, 0)

            Dim px As Integer = margin + CInt((xVal - minX) / (maxX - minX) * gw)
            Dim pyEU As Integer = margin + CInt((maxAbsY - effTol) / (2 * maxAbsY) * gh)
            Dim pyED As Integer = margin + CInt((maxAbsY + effTol) / (2 * maxAbsY) * gh)

            If Not firstEff Then
                g.DrawLine(effTolPen, prevEffUp, New Point(px, pyEU))
                g.DrawLine(effTolPen, prevEffDn, New Point(px, pyED))
            End If
            prevEffUp = New Point(px, pyEU)
            prevEffDn = New Point(px, pyED)
            firstEff = False
        Next

        ' Zero line
        Dim zeroY As Integer = margin + CInt(gh / 2)
        g.DrawLine(New Pen(Color.LightGray, 1), margin, zeroY, margin + gw, zeroY)

        ' Data points
        Dim pointBrush As New SolidBrush(Color.FromArgb(40, 40, 40))
        Dim linePen As New Pen(Color.FromArgb(60, 60, 60), 1.0F)
        Dim redBrush As New SolidBrush(Color.Red)

        Dim prevPt As Point = Nothing
        Dim firstPt As Boolean = True

        For i As Integer = 0 To yValues.Count - 1
            Dim px As Integer = margin + CInt((xValues(i) - minX) / (maxX - minX) * gw)
            Dim py As Integer = margin + CInt((maxAbsY - yValues(i)) / (2 * maxAbsY) * gh)

            ' Check against EFFECTIVE tolerance (MPE minus calibration uncertainty)
            Dim lengthM As Double = Math.Abs(xValues(i)) / 1000.0
            Dim tol As Double = Math.Min(bcTolE0 + bcTolE1 * lengthM, bcTolMax)
            Dim uncert As Double = bcUKal1 + bcUKal2 * lengthM
            Dim effTol As Double = Math.Max(tol - uncert, 0)
            Dim isOOT As Boolean = Math.Abs(yValues(i)) > effTol

            Dim ptSize As Integer = If(isScatter, 3, 4)
            g.FillEllipse(If(isOOT, redBrush, pointBrush), px - ptSize \ 2, py - ptSize \ 2, ptSize, ptSize)

            If Not isScatter AndAlso Not firstPt Then
                g.DrawLine(linePen, prevPt, New Point(px, py))
            End If
            prevPt = New Point(px, py)
            firstPt = False
        Next

        ' Y axis labels
        Dim labelFont As New Font("Segoe UI", 6.5F)
        Dim labelBrush As New SolidBrush(Color.DimGray)
        g.DrawString("+" & maxAbsY.ToString("F0"), labelFont, labelBrush, 1, margin - 4)
        g.DrawString("0", labelFont, labelBrush, margin - 10, zeroY - 5)
        g.DrawString("-" & maxAbsY.ToString("F0"), labelFont, labelBrush, 1, margin + gh - 6)

        ' X axis label
        g.DrawString("µm", labelFont, labelBrush, 1, 1)

        ' Title
        Dim titleFont As New Font("Segoe UI", 6.5F, FontStyle.Bold)
        g.DrawString(title, titleFont, labelBrush, margin + 2, h - marginB + 2)

        ' Frame
        g.DrawRectangle(Pens.LightGray, margin, margin, gw, gh)

        Dim pb As New PictureBox() With {.Location = New Point(0, 0), .Size = New Size(w, h), .Image = bmp}
        pnl.Controls.Add(pb)

        g.Dispose()
    End Sub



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
        InitializeBETTERcheckTab()
        InitializeGeneratorTab()

        ' Apply DPI scaling to programmatic tabs (designer tabs scale automatically)
        Using g As Graphics = Me.CreateGraphics()
            Dim dpiScale As Single = g.DpiX / 96.0F
            If Math.Abs(dpiScale - 1.0F) > 0.01F Then
                Dim sf As New SizeF(dpiScale, dpiScale)
                For Each ctrl As Control In tabDuplex.Controls
                    ctrl.Scale(sf)
                Next
                For Each ctrl As Control In tabWMAccept.Controls
                    ctrl.Scale(sf)
                Next
                For Each ctrl As Control In tabBackup.Controls
                    ctrl.Scale(sf)
                Next
                For Each ctrl As Control In tabBetterCheck.Controls
                    ctrl.Scale(sf)
                Next
                For Each ctrl As Control In tabGenerator.Controls
                    ctrl.Scale(sf)
                Next
            End If
        End Using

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
        grpBkPDF = New GroupBox() With {.Text = "5. Others / Protocols (PDF)", .Location = New Point(10, yPos), .Size = New Size(930, 55), .Font = bf}
        chkBkProtocols = New CheckBox() With {.Text = "Protocols are ready for upload", .Location = New Point(10, 20), .Size = New Size(250, 22), .Font = nf}
        AddHandler chkBkProtocols.CheckedChanged, Sub(s, ev)
                                                       pnlBkProtocols.Visible = chkBkProtocols.Checked
                                                       If chkBkProtocols.Checked Then
                                                           BkEnsureProtocolRow()
                                                           BkResizeProtocolGroup()
                                                       Else
                                                           grpBkPDF.Size = New Size(930, 55)
                                                       End If
                                                   End Sub
        pnlBkProtocols = New Panel() With {.Location = New Point(10, 44), .Size = New Size(910, 300), .Visible = False}
        grpBkPDF.Controls.AddRange({chkBkProtocols, pnlBkProtocols})
        pnlBkScroll.Controls.Add(grpBkPDF)
        yPos += 63

        ' === OTHERS: HARDWAREINFO ===
        Dim grpHW As New GroupBox() With {.Text = "6. Others / Hardwareinfo (txt)", .Location = New Point(10, yPos), .Size = New Size(930, 55), .Font = bf}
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

    Private Sub BkBrowseProtocol(txt As TextBox)
        Dim dlg As New OpenFileDialog() With {.Filter = "PDF files|*.pdf"}
        If dlg.ShowDialog() = DialogResult.OK Then
            txt.Text = dlg.FileName
            BkEnsureProtocolRow()
            BkResizeProtocolGroup()
        End If
    End Sub

    Private Sub BkEnsureProtocolRow()
        ' If all existing rows are populated and count < 10, add a new empty row
        If bkProtocolTexts.Count >= 10 Then Return
        Dim allFilled As Boolean = True
        For Each tb In bkProtocolTexts
            If String.IsNullOrWhiteSpace(tb.Text) Then allFilled = False : Exit For
        Next
        If allFilled OrElse bkProtocolTexts.Count = 0 Then
            Dim idx As Integer = bkProtocolTexts.Count
            Dim yy As Integer = idx * 28
            Dim nf As New Font("Segoe UI", 9)
            Dim lbl As New Label() With {.Text = "PDF " & (idx + 1) & ":", .Location = New Point(0, yy + 2), .Size = New Size(45, 20), .Font = nf}
            Dim txt As New TextBox() With {.Location = New Point(50, yy), .Size = New Size(745, 22), .Font = nf}
            Dim btn As New Button() With {.Text = "...", .Location = New Point(800, yy - 1), .Size = New Size(35, 25), .Font = nf}
            AddHandler btn.Click, Sub(s, ev) BkBrowseProtocol(txt)
            pnlBkProtocols.Controls.AddRange({lbl, txt, btn})
            bkProtocolTexts.Add(txt)
            bkProtocolButtons.Add(btn)
        End If
    End Sub

    Private Sub BkResizeProtocolGroup()
        Dim rowsHeight As Integer = bkProtocolTexts.Count * 28 + 8
        pnlBkProtocols.Size = New Size(910, rowsHeight)
        Dim newGrpHeight As Integer = 48 + rowsHeight
        Dim oldGrpHeight As Integer = grpBkPDF.Height
        Dim delta As Integer = newGrpHeight - oldGrpHeight
        If delta = 0 Then Return

        grpBkPDF.Size = New Size(930, newGrpHeight)

        ' Shift all controls below the protocol group
        Dim grpBottom As Integer = grpBkPDF.Top + newGrpHeight
        For Each ctrl As Control In pnlBkScroll.Controls
            If ctrl IsNot grpBkPDF AndAlso ctrl.Top >= grpBkPDF.Top + oldGrpHeight - 5 Then
                ctrl.Top += delta
            End If
        Next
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
        BkBrowseFile(txtBkHWInfo, "Text files (*.txt)|*.txt")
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
        For Each tb In bkProtocolTexts : tb.Text = "" : Next
        bkProtocolTexts.Clear()
        bkProtocolButtons.Clear()
        pnlBkProtocols.Controls.Clear()
        grpBkPDF.Size = New Size(930, 55)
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
            Dim hasAnyPdf As Boolean = bkProtocolTexts.Any(Function(t) Not String.IsNullOrWhiteSpace(t.Text))
            If Not hasAnyPdf Then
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
        If File.Exists(txtBkWPDat.Text) Then
            Dim wpAge = DateTime.Now - New FileInfo(txtBkWPDat.Text).LastWriteTime
            If wpAge.TotalDays > 4 Then
                files(files.Count - 1).Warning = wpAge.Days & " days old - expected under 4 days"
            End If
        End If
        If Not String.IsNullOrWhiteSpace(txtBkHeadCal.Text) Then
            BkAddFile(files, "Controller", txtBkHeadCal.Text, "Controller", 0, 5000, "Expected under 5KB")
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
            If caaAge.TotalDays > 3 Then
                files(files.Count - 1).Warning = caaAge.Days & " days old - expected under 3 days"
            End If
        End If

        ' KMG Archive folder
        Dim kmgFolderName As String = If(radBkITICheck.Checked, "ITIcheck", "WMaccept")
        If Directory.Exists(txtBkKMGArchive.Text) Then
            BkAddFolder(files, kmgFolderName, txtBkKMGArchive.Text, kmgFolderName)
        End If

        ' Protocols
        If chkBkProtocols.Checked Then
            For Each tb In bkProtocolTexts
                If Not String.IsNullOrWhiteSpace(tb.Text) Then BkAddFile(files, "Protocols", tb.Text, "Others\Protocols")
            Next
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



    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////
    ' //                                                              //
    ' //    MODULE 5:  BETTERcheck  -  TAB BUILDER                    //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    Private Sub InitializeBETTERcheckTab()
        tabBetterCheck = New TabPage("BETTERcheck")
        tabBetterCheck.BackColor = SystemColors.Control

        pnlBcScroll = New Panel() With {.Dock = DockStyle.Fill, .AutoScroll = True}

        Dim nf As New Font("Segoe UI", 9, FontStyle.Regular)
        Dim sf As New Font("Segoe UI", 8)
        Dim bf As New Font("Segoe UI", 9, FontStyle.Bold)
        Dim hf As New Font("Segoe UI", 11, FontStyle.Bold)

        ' === TOP INFO BAR ===
        lblBcCalibId = New Label() With {
            .Text = "No calibration file loaded",
            .Location = New Point(10, 8),
            .Size = New Size(550, 18),
            .Font = sf,
            .ForeColor = Color.DimGray
        }

        lblBcValidity = New Label() With {
            .Text = "",
            .Location = New Point(760, 8),
            .Size = New Size(180, 18),
            .Font = sf,
            .ForeColor = Color.DimGray,
            .TextAlign = ContentAlignment.TopRight
        }

        btnBcLoadCal = New Button() With {
            .Text = "Load cal file",
            .Location = New Point(570, 4),
            .Size = New Size(90, 24),
            .Font = sf
        }

        ' === TOLERANCE SETTINGS BUTTON ===
        Dim btnBcTolSettings As New Button() With {
            .Text = "MPE Settings",
            .Location = New Point(670, 4),
            .Size = New Size(85, 24),
            .Font = sf
        }
        AddHandler btnBcTolSettings.Click, AddressOf BcTolSettingsClick

        pnlBcScroll.Controls.AddRange({lblBcCalibId, lblBcValidity, btnBcLoadCal, btnBcTolSettings})

        ' === BUILD R1 - R4 ROWS ===
        Dim yPos As Integer = 34

        BcBuildDiagonalRow("R1  X+ Y+ Z+", yPos, btnBcR1, lblBcR1Status, pnlBcR1_1, pnlBcR1_2, pnlBcR1_3, pnlBcR1_4, pnlBcScroll, nf, sf, bf, hf)
        yPos += 145

        BcBuildDiagonalRow("R2  X- Y+ Z+", yPos, btnBcR2, lblBcR2Status, pnlBcR2_1, pnlBcR2_2, pnlBcR2_3, pnlBcR2_4, pnlBcScroll, nf, sf, bf, hf)
        yPos += 145

        BcBuildDiagonalRow("R3  X- Y- Z+", yPos, btnBcR3, lblBcR3Status, pnlBcR3_1, pnlBcR3_2, pnlBcR3_3, pnlBcR3_4, pnlBcScroll, nf, sf, bf, hf)
        yPos += 145

        BcBuildDiagonalRow("R4  X+ Y- Z+", yPos, btnBcR4, lblBcR4Status, pnlBcR4_1, pnlBcR4_2, pnlBcR4_3, pnlBcR4_4, pnlBcScroll, nf, sf, bf, hf)
        yPos += 145

        ' === BOTTOM RESULTS SECTION ===
        Dim col3W As Integer = 300
        Dim resGap As Integer = 10

        ' Column 1: ITIcheck recommendation
        Dim grpITI As New GroupBox() With {.Text = "ITIcheck recommendation (µm/m)", .Location = New Point(10, yPos), .Size = New Size(col3W, 100), .Font = bf}
        lblBcITIResult = New Label() With {
            .Text = "Load all 4 diagonals to calculate",
            .Location = New Point(10, 22), .Size = New Size(280, 70),
            .Font = nf, .ForeColor = Color.Gray
        }
        grpITI.Controls.Add(lblBcITIResult)
        pnlBcScroll.Controls.Add(grpITI)

        ' Column 2: BETTERcheck recommendation
        Dim grpBetter As New GroupBox() With {.Text = "BETTERcheck recommendation (µm/m)", .Location = New Point(10 + col3W + resGap, yPos), .Size = New Size(col3W, 100), .Font = bf}
        lblBcBetterResult = New Label() With {
            .Text = "Load all 4 diagonals to calculate",
            .Location = New Point(10, 22), .Size = New Size(280, 70),
            .Font = nf, .ForeColor = Color.Gray
        }
        grpBetter.Controls.Add(lblBcBetterResult)
        pnlBcScroll.Controls.Add(grpBetter)

        ' Column 3: Temperature compensation (placeholder)
        Dim grpTemp As New GroupBox() With {.Text = "Temperature compensation", .Location = New Point(10 + (col3W + resGap) * 2, yPos), .Size = New Size(col3W, 100), .Font = bf}
        Dim lblTempPH As New Label() With {.Text = "(coming soon)", .Location = New Point(10, 22), .Size = New Size(280, 70), .Font = nf, .ForeColor = Color.LightGray, .TextAlign = ContentAlignment.MiddleCenter}
        grpTemp.Controls.Add(lblTempPH)
        pnlBcScroll.Controls.Add(grpTemp)

        tabBetterCheck.Controls.Add(pnlBcScroll)
        TabControl1.TabPages.Add(tabBetterCheck)

        ' Resize form to fit BETTERcheck content
        If Me.Height < 900 Then Me.Height = 900
        If Me.Width < 980 Then Me.Width = 980
        ' Stretch TabControl to fill below header (preserve Top position)
        TabControl1.Width = Me.ClientSize.Width - TabControl1.Left - 10
        TabControl1.Height = Me.ClientSize.Height - TabControl1.Top - 10
        TabControl1.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right

        AddHandler TabControl1.SelectedIndexChanged, AddressOf BcTabSelected
    End Sub

    Private Sub BcBuildDiagonalRow(title As String, yPos As Integer,
                                    ByRef btn As Button, ByRef lblStatus As Label,
                                    ByRef pnl1 As Panel, ByRef pnl2 As Panel,
                                    ByRef pnl3 As Panel, ByRef pnl4 As Panel,
                                    container As Panel,
                                    nf As Font, sf As Font, bf As Font, hf As Font)

        ' Heading
        Dim lblTitle As New Label() With {
            .Text = title,
            .Location = New Point(10, yPos),
            .Size = New Size(110, 24),
            .Font = hf,
            .ForeColor = Color.DarkSlateGray
        }

        ' Upload button
        btn = New Button() With {
            .Text = "Load DFQ",
            .Location = New Point(125, yPos),
            .Size = New Size(75, 24),
            .Font = sf
        }

        ' Status label
        lblStatus = New Label() With {
            .Text = "no file loaded",
            .Location = New Point(205, yPos + 4),
            .Size = New Size(730, 16),
            .Font = sf,
            .ForeColor = Color.Gray
        }

        ' Layout: [Field 1 big] [Field 2 big] [Field 3 small / Field 4 small stacked]
        Dim col1W As Integer = 330
        Dim col2W As Integer = 330
        Dim col3W As Integer = 258
        Dim panelHeight As Integer = 110
        Dim smallH As Integer = 52
        Dim panelY As Integer = yPos + 28
        Dim gap As Integer = 7

        pnl1 = New Panel() With {
            .Location = New Point(10, panelY),
            .Size = New Size(col1W, panelHeight),
            .BorderStyle = BorderStyle.FixedSingle,
            .BackColor = Color.White
        }
        Dim lbl1 As New Label() With {.Text = "Field 1" & vbCrLf & "(placeholder)", .Dock = DockStyle.Fill, .Font = sf, .ForeColor = Color.LightGray, .TextAlign = ContentAlignment.MiddleCenter}
        pnl1.Controls.Add(lbl1)

        pnl2 = New Panel() With {
            .Location = New Point(10 + col1W + gap, panelY),
            .Size = New Size(col2W, panelHeight),
            .BorderStyle = BorderStyle.FixedSingle,
            .BackColor = Color.White
        }
        Dim lbl2 As New Label() With {.Text = "Field 2" & vbCrLf & "(placeholder)", .Dock = DockStyle.Fill, .Font = sf, .ForeColor = Color.LightGray, .TextAlign = ContentAlignment.MiddleCenter}
        pnl2.Controls.Add(lbl2)

        ' Field 3 (top of column 3) - measurement info
        pnl3 = New Panel() With {
            .Location = New Point(10 + col1W + gap + col2W + gap, panelY),
            .Size = New Size(col3W, smallH),
            .BorderStyle = BorderStyle.FixedSingle,
            .BackColor = Color.White
        }
        Dim lbl3 As New Label() With {.Text = "Measurement info", .Dock = DockStyle.Fill, .Font = sf, .ForeColor = Color.LightGray, .TextAlign = ContentAlignment.MiddleCenter}
        pnl3.Controls.Add(lbl3)

        ' Field 4 (bottom of column 3)
        pnl4 = New Panel() With {
            .Location = New Point(10 + col1W + gap + col2W + gap, panelY + smallH + gap - 1),
            .Size = New Size(col3W, smallH),
            .BorderStyle = BorderStyle.FixedSingle,
            .BackColor = Color.White
        }
        Dim lbl4 As New Label() With {.Text = "Field 4" & vbCrLf & "(placeholder)", .Dock = DockStyle.Fill, .Font = sf, .ForeColor = Color.LightGray, .TextAlign = ContentAlignment.MiddleCenter}
        pnl4.Controls.Add(lbl4)

        container.Controls.AddRange({lblTitle, btn, lblStatus, pnl1, pnl2, pnl3, pnl4})
    End Sub



    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////
    ' //                                                              //
    ' //    MODULE 5:  BETTERcheck  -  FILE LOADING                   //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    Private Sub BcTolSettingsClick(sender As Object, e As EventArgs)
        Dim dlg As New Form() With {
            .Text = "MPE Tolerance Settings",
            .Size = New Size(380, 280),
            .StartPosition = FormStartPosition.CenterParent,
            .FormBorderStyle = FormBorderStyle.FixedDialog,
            .MinimizeBox = False,
            .MaximizeBox = False
        }

        Dim nf As New Font("Segoe UI", 9)
        Dim sf As New Font("Segoe UI", 8)

        dlg.Controls.Add(New Label() With {.Text = "Tolerance formula:  E(L) = min( E0 + E1 × L,  Max )", .Location = New Point(15, 15), .Size = New Size(340, 20), .Font = nf, .ForeColor = Color.DimGray})

        dlg.Controls.Add(New Label() With {.Text = "E0 - starting uncertainty (µm):", .Location = New Point(15, 45), .Size = New Size(200, 20), .Font = nf})
        txtBcTolE0 = New TextBox() With {.Location = New Point(220, 43), .Size = New Size(60, 22), .Font = nf, .Text = bcTolE0.ToString()}
        dlg.Controls.Add(txtBcTolE0)

        dlg.Controls.Add(New Label() With {.Text = "E1 - per meter (µm/m):", .Location = New Point(15, 75), .Size = New Size(200, 20), .Font = nf})
        txtBcTolE1 = New TextBox() With {.Location = New Point(220, 73), .Size = New Size(60, 22), .Font = nf, .Text = bcTolE1.ToString()}
        dlg.Controls.Add(txtBcTolE1)

        dlg.Controls.Add(New Label() With {.Text = "Maximum tolerance (µm):", .Location = New Point(15, 105), .Size = New Size(200, 20), .Font = nf})
        txtBcTolMax = New TextBox() With {.Location = New Point(220, 103), .Size = New Size(60, 22), .Font = nf, .Text = bcTolMax.ToString()}
        dlg.Controls.Add(txtBcTolMax)

        dlg.Controls.Add(New Label() With {.Text = "Machine length (mm):", .Location = New Point(15, 135), .Size = New Size(200, 20), .Font = nf})
        txtBcMachineLen = New TextBox() With {.Location = New Point(220, 133), .Size = New Size(60, 22), .Font = nf, .Text = bcMachineLen.ToString()}
        dlg.Controls.Add(txtBcMachineLen)

        chkBcAllCombinations = New CheckBox() With {.Text = "All combinations", .Location = New Point(15, 168), .Size = New Size(330, 22), .Font = nf, .Checked = bcAllCombinations}
        dlg.Controls.Add(chkBcAllCombinations)

        ' Thermal expansion section
        dlg.Controls.Add(New Label() With {.Text = "Thermal expansion coefficients (µm/m/°C):", .Location = New Point(15, 200), .Size = New Size(340, 20), .Font = nf, .ForeColor = Color.DimGray})

        Dim txtAlphaX As New TextBox()
        Dim txtAlphaY As New TextBox()
        Dim txtAlphaZ As New TextBox()

        dlg.Controls.Add(New Label() With {.Text = "α X (DRO):", .Location = New Point(15, 225), .Size = New Size(70, 20), .Font = nf})
        txtAlphaX = New TextBox() With {.Location = New Point(90, 223), .Size = New Size(50, 22), .Font = nf, .Text = bcAlphaX.ToString()}
        dlg.Controls.Add(txtAlphaX)

        dlg.Controls.Add(New Label() With {.Text = "α Y (DRO):", .Location = New Point(155, 225), .Size = New Size(70, 20), .Font = nf})
        txtAlphaY = New TextBox() With {.Location = New Point(230, 223), .Size = New Size(50, 22), .Font = nf, .Text = bcAlphaY.ToString()}
        dlg.Controls.Add(txtAlphaY)

        dlg.Controls.Add(New Label() With {.Text = "α Z (DRO):", .Location = New Point(295, 225), .Size = New Size(70, 20), .Font = nf})
        txtAlphaZ = New TextBox() With {.Location = New Point(370, 223), .Size = New Size(50, 22), .Font = nf, .Text = bcAlphaZ.ToString()}
        dlg.Controls.Add(txtAlphaZ)

        Dim barAlphaText As String = If(bcFileLoaded, "α bar (from STB): " & bcThAus.ToString("F2"), "α bar: load STB first")
        dlg.Controls.Add(New Label() With {.Text = barAlphaText, .Location = New Point(15, 252), .Size = New Size(300, 18), .Font = sf, .ForeColor = Color.Gray})

        dlg.Size = New Size(450, 360)
        Dim btnOK As New Button() With {.Text = "OK", .Location = New Point(240, 275), .Size = New Size(80, 30), .DialogResult = DialogResult.OK}
        Dim btnCancel As New Button() With {.Text = "Cancel", .Location = New Point(330, 275), .Size = New Size(80, 30), .DialogResult = DialogResult.Cancel}
        dlg.Controls.AddRange({btnOK, btnCancel})
        dlg.AcceptButton = btnOK
        dlg.CancelButton = btnCancel

        If dlg.ShowDialog() = DialogResult.OK Then
            Double.TryParse(txtBcTolE0.Text.Replace(",", "."), NumberStyles.Float, CultureInfo.InvariantCulture, bcTolE0)
            Double.TryParse(txtBcTolE1.Text.Replace(",", "."), NumberStyles.Float, CultureInfo.InvariantCulture, bcTolE1)
            Double.TryParse(txtBcTolMax.Text.Replace(",", "."), NumberStyles.Float, CultureInfo.InvariantCulture, bcTolMax)
            Double.TryParse(txtBcMachineLen.Text.Replace(",", "."), NumberStyles.Float, CultureInfo.InvariantCulture, bcMachineLen)
            bcAllCombinations = chkBcAllCombinations.Checked
            Double.TryParse(txtAlphaX.Text.Replace(",", "."), NumberStyles.Float, CultureInfo.InvariantCulture, bcAlphaX)
            Double.TryParse(txtAlphaY.Text.Replace(",", "."), NumberStyles.Float, CultureInfo.InvariantCulture, bcAlphaY)
            Double.TryParse(txtAlphaZ.Text.Replace(",", "."), NumberStyles.Float, CultureInfo.InvariantCulture, bcAlphaZ)

            BcRecomputeAndRefreshAll()
        End If
        dlg.Dispose()
    End Sub

    Private Sub BcTabSelected(sender As Object, e As EventArgs)
        If TabControl1.SelectedTab IsNot tabBetterCheck Then Return
        If bcFileLoaded Then Return
        BcLoadCalibrationFile()
    End Sub

    Private Sub btnBcLoadCal_Click(sender As Object, e As EventArgs) Handles btnBcLoadCal.Click
        BcLoadCalibrationFile()
    End Sub

    Private Sub btnBcR1_Click(sender As Object, e As EventArgs) Handles btnBcR1.Click
        bcR1Data = BcLoadAndParseDFQ("R1", lblBcR1Status, pnlBcR1_1, pnlBcR1_2, pnlBcR1_3, pnlBcR1_4)
    End Sub

    Private Sub btnBcR2_Click(sender As Object, e As EventArgs) Handles btnBcR2.Click
        bcR2Data = BcLoadAndParseDFQ("R2", lblBcR2Status, pnlBcR2_1, pnlBcR2_2, pnlBcR2_3, pnlBcR2_4)
    End Sub

    Private Sub btnBcR3_Click(sender As Object, e As EventArgs) Handles btnBcR3.Click
        bcR3Data = BcLoadAndParseDFQ("R3", lblBcR3Status, pnlBcR3_1, pnlBcR3_2, pnlBcR3_3, pnlBcR3_4)
    End Sub

    Private Sub btnBcR4_Click(sender As Object, e As EventArgs) Handles btnBcR4.Click
        bcR4Data = BcLoadAndParseDFQ("R4", lblBcR4Status, pnlBcR4_1, pnlBcR4_2, pnlBcR4_3, pnlBcR4_4)
    End Sub

    Private Function BcLoadAndParseDFQ(name As String, lblStatus As Label, pnl1 As Panel, pnl2 As Panel, pnl3 As Panel, pnl4 As Panel) As BcDiagonalData
        If Not bcFileLoaded Then
            MessageBox.Show("Load calibration certificate file first.", "No Calibration", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return Nothing
        End If

        Dim dlg As New OpenFileDialog() With {
            .Filter = "DFQ Files (*.dfq)|*.dfq|All Files (*.*)|*.*",
            .Title = "Select " & name & " measurement file"
        }
        If dlg.ShowDialog() <> DialogResult.OK Then Return Nothing

        Try
            ' Read file handling encoding issues
            Dim rawBytes() As Byte = File.ReadAllBytes(dlg.FileName)
            Dim fileText As String = System.Text.Encoding.Default.GetString(rawBytes)
            Dim lines() As String = fileText.Split({vbCrLf, vbCr, vbLf}, StringSplitOptions.None)

            ' Collect K0001 values, detecting block boundaries by index resets
            Dim blocks As New List(Of List(Of Double))
            Dim currentBlock As New List(Of Double)
            Dim lastIndex As Integer = Integer.MaxValue

            For Each line As String In lines
                Dim trimmed As String = line.Trim()
                If trimmed.StartsWith("K0001/") Then
                    Dim parts() As String = trimmed.Split({" "c}, 2, StringSplitOptions.RemoveEmptyEntries)
                    If parts.Length = 2 Then
                        ' Extract index number
                        Dim idxStr As String = parts(0).Replace("K0001/", "")
                        Dim idx As Integer = 0
                        Integer.TryParse(idxStr, idx)

                        ' Detect block boundary: index resets to 1 or drops
                        If idx <= lastIndex AndAlso currentBlock.Count > 0 Then
                            blocks.Add(currentBlock)
                            currentBlock = New List(Of Double)
                        End If
                        lastIndex = idx

                        Dim val As Double
                        If Double.TryParse(parts(1).Replace(",", "."), NumberStyles.Float, CultureInfo.InvariantCulture, val) Then
                            currentBlock.Add(val)
                        End If
                    End If
                End If
            Next
            If currentBlock.Count > 0 Then blocks.Add(currentBlock)

            ' Block 0 = absolute ball positions (6 values)
            ' Block 1+ = measurement runs (33 values each = 11 positions × 3)
            If blocks.Count < 2 OrElse blocks(0).Count < 6 Then
                MessageBox.Show("Unexpected file structure. Found " & blocks.Count & " blocks.", "Parse Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return Nothing
            End If

            Dim data As New BcDiagonalData()
            data.FileName = Path.GetFileName(dlg.FileName)

            ' Parse absolute positions from block 0
            Dim b1x As Double = blocks(0)(0), b1y As Double = blocks(0)(1), b1z As Double = blocks(0)(2)
            Dim b2x As Double = blocks(0)(3), b2y As Double = blocks(0)(4), b2z As Double = blocks(0)(5)

            ' Compute azimuth and elevation
            Dim dx As Double = b2x - b1x
            Dim dy As Double = b2y - b1y
            Dim dz As Double = b2z - b1z
            Dim totalLen As Double = Math.Sqrt(dx * dx + dy * dy + dz * dz)

            data.Azimuth = Math.Atan2(dy, dx) * 180.0 / Math.PI
            If data.Azimuth < 0 Then data.Azimuth += 360.0
            data.Azimuth = Math.Round(data.Azimuth, 1)
            data.Elevation = Math.Round(Math.Abs(Math.Asin(Math.Abs(dz) / totalLen) * 180.0 / Math.PI), 1)

            ' Store unit direction cosines for squareness calculation
            data.DirCosX = dx / totalLen
            data.DirCosY = dy / totalLen
            data.DirCosZ = dz / totalLen

            ' Extract cumulative positions from each measurement run
            ' Position = every 3rd value (index 0, 3, 6, 9...)
            Dim allRuns As New List(Of List(Of Double))
            For runIdx As Integer = 1 To blocks.Count - 1
                Dim runBlock As List(Of Double) = blocks(runIdx)
                Dim runPositions As New List(Of Double)
                For i As Integer = 0 To runBlock.Count - 1 Step 3
                    runPositions.Add(runBlock(i))
                Next
                allRuns.Add(runPositions)
            Next

            ' Average positions across all runs (for consecutive deviations)
            Dim nPositions As Integer = allRuns(0).Count
            data.CumulativePositions.Clear()
            For i As Integer = 0 To nPositions - 1
                Dim sum As Double = 0
                Dim count As Integer = 0
                For Each run In allRuns
                    If i < run.Count Then
                        sum += run(i)
                        count += 1
                    End If
                Next
                data.CumulativePositions.Add(sum / count)
            Next

            ' Store ALL individual positions from every run (for all-combinations)
            data.AllPositions.Clear()
            For Each run In allRuns
                For i As Integer = 0 To run.Count - 1
                    data.AllPositions.Add(New KeyValuePair(Of Integer, Double)(i, run(i)))
                Next
            Next

            ' Store individual runs for per-pass analysis
            data.IndividualRuns = allRuns

            ' Compute measured distances (consecutive differences)
            data.MeasuredDistances.Clear()
            For i As Integer = 0 To data.CumulativePositions.Count - 2
                data.MeasuredDistances.Add(data.CumulativePositions(i + 1) - data.CumulativePositions(i))
            Next

            ' Compare to calibrated lengths
            Dim compareCount As Integer = Math.Min(data.MeasuredDistances.Count, bcLengths.Count)
            data.Deviations.Clear()
            For i As Integer = 0 To compareCount - 1
                Dim devMicrons As Double = (data.MeasuredDistances(i) - bcLengths(i)) * 1000.0
                data.Deviations.Add(devMicrons)
            Next

            ' Update status
            lblStatus.Text = data.FileName
            lblStatus.ForeColor = Color.DarkBlue

            ' Populate Field 3
            BcPopulateField3(pnl3, data)

            ' Populate Field 1: consecutive deviations chart (start at zero)
            Dim xConsecutive As New List(Of Double)
            Dim yConsecutive As New List(Of Double)
            xConsecutive.Add(0) : yConsecutive.Add(0)  ' origin point
            For i As Integer = 0 To data.Deviations.Count - 1
                xConsecutive.Add(data.CumulativePositions(i + 1))
                yConsecutive.Add(data.Deviations(i))
            Next
            BcDrawDeviationChart(pnl1, xConsecutive, yConsecutive, "Consecutive deviations /µm", False)
            BcMakeField1Clickable(pnl1, data)

            ' Populate Field 2: same if not all-combinations, or all-combinations scatter
            If bcAllCombinations Then
                Dim xAll As New List(Of Double)
                Dim yAll As New List(Of Double)
                BcComputeAllCombinations(data, xAll, yAll)
                BcDrawDeviationChart(pnl2, xAll, yAll, "All combinations /µm", True)
            Else
                BcDrawDeviationChart(pnl2, xConsecutive, yConsecutive, "Consecutive deviations /µm", False)
            End If

            ' Populate Field 4: min/max deviations and reproducibility
            BcPopulateField4(pnl4, data)

            ' Check if all 4 diagonals are loaded → compute squareness
            BcTryComputeSquareness()

            Return data
        Catch ex As Exception
            MessageBox.Show("Error parsing " & name & " DFQ: " & ex.Message, "Parse Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return Nothing
        End Try
    End Function

    Private Sub BcTryComputeSquareness()
        If bcR1Data Is Nothing OrElse bcR2Data Is Nothing OrElse bcR3Data Is Nothing OrElse bcR4Data Is Nothing Then
            lblBcITIResult.Text = "Load all 4 diagonals to calculate"
            lblBcITIResult.ForeColor = Color.Gray
            Return
        End If

        ' ITIcheck method: average all runs, first-last ball only
        Dim diags() As BcDiagonalData = {bcR1Data, bcR2Data, bcR3Data, bcR4Data}
        Dim totalCalib As Double = 0
        For Each l In bcLengths : totalCalib += l : Next
        Dim totalCalibM As Double = totalCalib / 1000.0

        ' Compute averaged first-last slope per diagonal
        Dim slopes(3) As Double
        For d As Integer = 0 To 3
            Dim data As BcDiagonalData = diags(d)

            ' Group AllPositions back into runs by tracking position index resets
            Dim runs As New List(Of List(Of Double))
            Dim currentRun As New List(Of Double)
            Dim lastPosIdx As Integer = -1
            For Each kvp In data.AllPositions
                If kvp.Key <= lastPosIdx AndAlso currentRun.Count > 0 Then
                    runs.Add(currentRun)
                    currentRun = New List(Of Double)
                End If
                lastPosIdx = kvp.Key
                currentRun.Add(kvp.Value)
            Next
            If currentRun.Count > 0 Then runs.Add(currentRun)

            ' Average first-to-last deviation across all runs
            Dim sumDev As Double = 0
            For Each run In runs
                Dim measured As Double = run(run.Count - 1) - run(0)
                sumDev += (measured - totalCalib) * 1000.0 ' µm
            Next
            Dim avgDev As Double = sumDev / runs.Count
            slopes(d) = avgDev / totalCalibM ' µm/m
        Next

        ' Average absolute direction cosine products across all 4 diagonals
        Dim avgNxNy As Double = 0, avgNyNz As Double = 0, avgNxNz As Double = 0
        For Each diagData In diags
            avgNxNy += Math.Abs(diagData.DirCosX * diagData.DirCosY)
            avgNyNz += Math.Abs(diagData.DirCosY * diagData.DirCosZ)
            avgNxNz += Math.Abs(diagData.DirCosX * diagData.DirCosZ)
        Next
        avgNxNy /= 4 : avgNyNz /= 4 : avgNxNz /= 4

        ' Sign pattern (verified against two known datasets):
        ' XY: +(R1 - R2 + R3 - R4)
        ' YZ: -(R1 + R2 - R3 - R4)  (negated)
        ' XZ: -(R1 - R2 - R3 + R4)  (negated)
        Dim alphaXY As Double = (slopes(0) - slopes(1) + slopes(2) - slopes(3)) / (4 * avgNxNy)
        Dim alphaYZ As Double = -(slopes(0) + slopes(1) - slopes(2) - slopes(3)) / (4 * avgNyNz)
        Dim alphaXZ As Double = -(slopes(0) - slopes(1) - slopes(2) + slopes(3)) / (4 * avgNxNz)

        lblBcITIResult.Text = String.Format("XY = {0:F1}" & vbCrLf & "YZ = {1:F1}" & vbCrLf & "XZ = {2:F1}",
            alphaXY, alphaYZ, alphaXZ)
        lblBcITIResult.ForeColor = Color.DarkBlue
        lblBcITIResult.Font = New Font("Consolas", 12, FontStyle.Bold)

        ' === BETTERcheck: least-squares using ALL data points from ALL diagonals ===
        BcComputeBetterCheck(diags)
        lblBcITIResult.Refresh()
        lblBcBetterResult.Refresh()
    End Sub

    Private Sub BcComputeBetterCheck(diags() As BcDiagonalData)
        ' BETTERcheck: use ALL pairwise deviations from ALL diagonals
        ' Each data point: deviation_ij = alpha_XY * nx*ny * L_ij + alpha_YZ * ny*nz * L_ij + alpha_XZ * nx*nz * L_ij
        ' This gives hundreds of equations for 3 unknowns → robust least-squares

        ' Build overdetermined system A*x = b
        ' For each pair (i,j) on diagonal d:
        '   row: [nx_d*ny_d*L_ij, ny_d*nz_d*L_ij, nx_d*nz_d*L_ij]
        '   rhs: deviation_ij in µm

        ' Collect all equations
        Dim ata(2, 2) As Double  ' A^T * A (3×3)
        Dim atb(2) As Double     ' A^T * b (3×1)

        Dim totalPoints As Integer = 0

        For Each diagData In diags
            Dim nx As Double = diagData.DirCosX
            Dim ny As Double = diagData.DirCosY
            Dim nz As Double = diagData.DirCosZ

            ' All pairwise combinations from this diagonal
            For i As Integer = 0 To diagData.AllPositions.Count - 2
                For j As Integer = i + 1 To diagData.AllPositions.Count - 1
                    Dim posIdxI As Integer = diagData.AllPositions(i).Key
                    Dim posIdxJ As Integer = diagData.AllPositions(j).Key
                    Dim valI As Double = diagData.AllPositions(i).Value
                    Dim valJ As Double = diagData.AllPositions(j).Value

                    Dim loIdx As Integer = Math.Min(posIdxI, posIdxJ)
                    Dim hiIdx As Integer = Math.Max(posIdxI, posIdxJ)
                    Dim measDist As Double = Math.Abs(valJ - valI)

                    Dim calibDist As Double = 0
                    For k As Integer = loIdx To Math.Min(hiIdx - 1, bcLengths.Count - 1)
                        calibDist += bcLengths(k)
                    Next

                    Dim devMicrons As Double = (measDist - calibDist) * 1000.0
                    Dim L_m As Double = calibDist / 1000.0 ' calibrated distance in meters

                    If L_m < 0.001 Then Continue For ' skip zero-distance pairs

                    ' Row of A: [nx*ny*L, ny*nz*L, nx*nz*L]
                    Dim a0 As Double = nx * ny * L_m
                    Dim a1 As Double = ny * nz * L_m
                    Dim a2 As Double = nx * nz * L_m

                    ' Accumulate A^T * A
                    ata(0, 0) += a0 * a0 : ata(0, 1) += a0 * a1 : ata(0, 2) += a0 * a2
                    ata(1, 0) += a1 * a0 : ata(1, 1) += a1 * a1 : ata(1, 2) += a1 * a2
                    ata(2, 0) += a2 * a0 : ata(2, 1) += a2 * a1 : ata(2, 2) += a2 * a2

                    ' Accumulate A^T * b
                    atb(0) += a0 * devMicrons
                    atb(1) += a1 * devMicrons
                    atb(2) += a2 * devMicrons

                    totalPoints += 1
                Next
            Next
        Next

        If totalPoints < 3 Then
            lblBcBetterResult.Text = "Insufficient data"
            lblBcBetterResult.ForeColor = Color.Red
            Return
        End If

        ' Solve 3×3 system by Cramer's rule
        Dim det As Double = ata(0, 0) * (ata(1, 1) * ata(2, 2) - ata(1, 2) * ata(2, 1)) -
                            ata(0, 1) * (ata(1, 0) * ata(2, 2) - ata(1, 2) * ata(2, 0)) +
                            ata(0, 2) * (ata(1, 0) * ata(2, 1) - ata(1, 1) * ata(2, 0))

        If Math.Abs(det) < 0.000001 Then
            lblBcBetterResult.Text = "Singular matrix"
            lblBcBetterResult.ForeColor = Color.Red
            Return
        End If

        Dim detXY As Double = atb(0) * (ata(1, 1) * ata(2, 2) - ata(1, 2) * ata(2, 1)) -
                              ata(0, 1) * (atb(1) * ata(2, 2) - ata(1, 2) * atb(2)) +
                              ata(0, 2) * (atb(1) * ata(2, 1) - ata(1, 1) * atb(2))

        Dim detYZ As Double = ata(0, 0) * (atb(1) * ata(2, 2) - ata(1, 2) * atb(2)) -
                              atb(0) * (ata(1, 0) * ata(2, 2) - ata(1, 2) * ata(2, 0)) +
                              ata(0, 2) * (ata(1, 0) * atb(2) - atb(1) * ata(2, 0))

        Dim detXZ As Double = ata(0, 0) * (ata(1, 1) * atb(2) - atb(1) * ata(2, 1)) -
                              ata(0, 1) * (ata(1, 0) * atb(2) - atb(1) * ata(2, 0)) +
                              atb(0) * (ata(1, 0) * ata(2, 1) - ata(1, 1) * ata(2, 0))

        Dim alphaXY As Double = detXY / det
        Dim alphaYZ As Double = -(detYZ / det)  ' negate to match ITIcheck sign convention
        Dim alphaXZ As Double = -(detXZ / det)  ' negate to match ITIcheck sign convention

        lblBcBetterResult.Text = String.Format("XY = {0:F1}" & vbCrLf & "YZ = {1:F1}" & vbCrLf & "XZ = {2:F1}" & vbCrLf & "({3} data points)",
            alphaXY, alphaYZ, alphaXZ, totalPoints)
        lblBcBetterResult.ForeColor = Color.DarkGreen
        lblBcBetterResult.Font = New Font("Consolas", 12, FontStyle.Bold)
    End Sub

    Private Sub BcComputeAllCombinations(data As BcDiagonalData,
                                         Optional xOut As List(Of Double) = Nothing,
                                         Optional yOut As List(Of Double) = Nothing,
                                         Optional devsOut As List(Of Double) = Nothing,
                                         Optional lengthsOut As List(Of Double) = Nothing)
        ' ALL C(n,2) pairs from pooled positions - no filtering by position index
        For i As Integer = 0 To data.AllPositions.Count - 2
            For j As Integer = i + 1 To data.AllPositions.Count - 1
                Dim posIdxI As Integer = data.AllPositions(i).Key
                Dim posIdxJ As Integer = data.AllPositions(j).Key
                Dim valI As Double = data.AllPositions(i).Value
                Dim valJ As Double = data.AllPositions(j).Value

                ' Sort so we always subtract smaller position index from larger
                Dim loIdx As Integer = Math.Min(posIdxI, posIdxJ)
                Dim hiIdx As Integer = Math.Max(posIdxI, posIdxJ)
                Dim measDist As Double = Math.Abs(valJ - valI)

                ' Calibrated distance = sum of STB lengths between sorted indices
                Dim calibDist As Double = 0
                For k As Integer = loIdx To Math.Min(hiIdx - 1, bcLengths.Count - 1)
                    calibDist += bcLengths(k)
                Next

                Dim devMicrons As Double = (measDist - calibDist) * 1000.0

                If xOut IsNot Nothing Then xOut.Add(calibDist)
                If yOut IsNot Nothing Then yOut.Add(devMicrons)
                If devsOut IsNot Nothing Then devsOut.Add(devMicrons)
                If lengthsOut IsNot Nothing Then lengthsOut.Add(calibDist)
            Next
        Next
    End Sub

    Private Sub BcRefreshDiagonal(data As BcDiagonalData, pnl1 As Panel, pnl2 As Panel, pnl3 As Panel)
        BcPopulateField3(pnl3, data)

        Dim xConsecutive As New List(Of Double)
        Dim yConsecutive As New List(Of Double)
        xConsecutive.Add(0) : yConsecutive.Add(0)
        For i As Integer = 0 To data.Deviations.Count - 1
            xConsecutive.Add(data.CumulativePositions(i + 1))
            yConsecutive.Add(data.Deviations(i))
        Next
        BcDrawDeviationChart(pnl1, xConsecutive, yConsecutive, "Consecutive deviations /µm", False)
        BcMakeField1Clickable(pnl1, data)

        If bcAllCombinations Then
            Dim xAll As New List(Of Double)
            Dim yAll As New List(Of Double)
            BcComputeAllCombinations(data, xAll, yAll)
            BcDrawDeviationChart(pnl2, xAll, yAll, "All combinations /µm", True)
        Else
            BcDrawDeviationChart(pnl2, xConsecutive, yConsecutive, "Consecutive deviations /µm", False)
        End If
    End Sub

    Private Sub BcMakeField1Clickable(pnl As Panel, data As BcDiagonalData)
        pnl.Cursor = Cursors.Hand
        pnl.Tag = data
        RemoveHandler pnl.Click, AddressOf BcField1Click
        AddHandler pnl.Click, AddressOf BcField1Click
        For Each ctrl As Control In pnl.Controls
            ctrl.Cursor = Cursors.Hand
            RemoveHandler ctrl.Click, AddressOf BcField1Click
            AddHandler ctrl.Click, AddressOf BcField1Click
        Next
    End Sub

    Private Sub BcField1Click(sender As Object, e As EventArgs)
        Dim pnl As Panel = Nothing
        If TypeOf sender Is Panel Then
            pnl = CType(sender, Panel)
        ElseIf TypeOf sender Is Control Then
            pnl = CType(CType(sender, Control).Parent, Panel)
        End If
        If pnl Is Nothing OrElse pnl.Tag Is Nothing Then Return
        BcShowField1Detail(CType(pnl.Tag, BcDiagonalData))
    End Sub

    Private Sub BcShowField1Detail(dData As BcDiagonalData)
        Dim dlg As New Form() With {
            .Text = "Deviation Analysis — " & dData.FileName,
            .Size = New Size(900, 620),
            .StartPosition = FormStartPosition.CenterParent,
            .MinimizeBox = False,
            .FormBorderStyle = FormBorderStyle.Sizable
        }

        Dim nf As New Font("Segoe UI", 9)
        Dim sf As New Font("Segoe UI", 8)

        ' Graph area
        Dim pbGraph As New PictureBox() With {.Location = New Point(10, 10), .Size = New Size(860, 420), .BorderStyle = BorderStyle.FixedSingle}
        dlg.Controls.Add(pbGraph)

        ' Pass selector panel (checkboxes — multiple passes selectable)
        Dim pnlPasses As New FlowLayoutPanel() With {.Location = New Point(10, 440), .Size = New Size(860, 35), .FlowDirection = FlowDirection.LeftToRight, .AutoScroll = True}
        Dim chkAvg As New CheckBox() With {.Text = "Average", .AutoSize = True, .Font = nf, .Checked = True}
        pnlPasses.Controls.Add(chkAvg)

        Dim passChecks As New List(Of CheckBox)
        For p As Integer = 0 To dData.IndividualRuns.Count - 1
            Dim chk As New CheckBox() With {.Text = "Pass " & (p + 1).ToString(), .AutoSize = True, .Font = nf}
            pnlPasses.Controls.Add(chk)
            passChecks.Add(chk)
        Next
        dlg.Controls.Add(pnlPasses)

        ' Mutual exclusion: Average vs individual passes
        Dim suppressToggle As Boolean = False
        AddHandler chkAvg.CheckedChanged, Sub(s, ev)
                                              If suppressToggle Then Return
                                              If chkAvg.Checked Then
                                                  suppressToggle = True
                                                  For Each c In passChecks : c.Checked = False : Next
                                                  suppressToggle = False
                                              End If
                                          End Sub
        For Each chk In passChecks
            Dim localChk As CheckBox = chk
            AddHandler localChk.CheckedChanged, Sub(s, ev)
                                                    If suppressToggle Then Return
                                                    If localChk.Checked AndAlso chkAvg.Checked Then
                                                        suppressToggle = True
                                                        chkAvg.Checked = False
                                                        suppressToggle = False
                                                    End If
                                                End Sub
        Next

        ' Info labels
        Dim lblInfo As New Label() With {.Location = New Point(10, 480), .Size = New Size(860, 80), .Font = nf}
        dlg.Controls.Add(lblInfo)

        ' Series colors for individual passes
        Dim seriesColors() As Color = {
            Color.FromArgb(220, 50, 50),
            Color.FromArgb(50, 130, 220),
            Color.FromArgb(50, 180, 80),
            Color.FromArgb(200, 130, 0),
            Color.FromArgb(150, 50, 200),
            Color.FromArgb(0, 170, 170),
            Color.FromArgb(200, 60, 150),
            Color.FromArgb(100, 100, 100),
            Color.FromArgb(180, 180, 0),
            Color.FromArgb(80, 50, 30)
        }

        ' Draw handler
        Dim drawGraph As Action = Sub()
                                      ' Determine which passes are selected
                                      Dim showAverage As Boolean = chkAvg.Checked
                                      Dim selectedPasses As New List(Of Integer)
                                      If Not showAverage Then
                                          For pi As Integer = 0 To passChecks.Count - 1
                                              If passChecks(pi).Checked Then selectedPasses.Add(pi)
                                          Next
                                      End If
                                      ' If nothing selected at all, show average
                                      If Not showAverage AndAlso selectedPasses.Count = 0 Then
                                          suppressToggle = True
                                          chkAvg.Checked = True
                                          suppressToggle = False
                                          showAverage = True
                                      End If

                                      ' Build list of series to draw: each is (positions, deviations, color, label)
                                      Dim allSeries As New List(Of Tuple(Of List(Of Double), List(Of Double), Color, String))

                                      If showAverage Then
                                          allSeries.Add(Tuple.Create(dData.CumulativePositions, dData.Deviations, Color.FromArgb(80, 80, 80), "Average"))
                                      Else
                                          For Each pi In selectedPasses
                                              Dim run As List(Of Double) = dData.IndividualRuns(pi)
                                              Dim pos As New List(Of Double)
                                              Dim dvs As New List(Of Double)
                                              pos.Add(run(0))
                                              For ri As Integer = 1 To run.Count - 1
                                                  pos.Add(run(ri))
                                                  If ri - 1 < bcLengths.Count Then
                                                      dvs.Add((run(ri) - run(ri - 1) - bcLengths(ri - 1)) * 1000.0)
                                                  End If
                                              Next
                                              Dim clr As Color = seriesColors(pi Mod seriesColors.Length)
                                              allSeries.Add(Tuple.Create(pos, dvs, clr, "Pass " & (pi + 1).ToString()))
                                          Next
                                      End If

                                      ' Draw enlarged graph
                                      Dim w As Integer = pbGraph.Width
                                      Dim h As Integer = pbGraph.Height
                                      Dim bmp As New Bitmap(w, h)
                                      Dim g As Graphics = Graphics.FromImage(bmp)
                                      g.Clear(Color.White)
                                      g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

                                      Dim mL As Integer = 55, mR As Integer = 15, mT As Integer = 15, mB As Integer = 50
                                      Dim gw As Integer = w - mL - mR
                                      Dim gh As Integer = h - mT - mB

                                      ' Y range: find max across all series
                                      Dim maxAbsY As Double = bcTolMax
                                      For Each ser In allSeries
                                          If ser.Item2.Count > 0 Then
                                              Dim dataMax As Double = ser.Item2.Max(Function(v) Math.Abs(v))
                                              If dataMax > maxAbsY Then maxAbsY = dataMax
                                          End If
                                      Next
                                      maxAbsY *= 1.15

                                      ' X range
                                      Dim minX As Double = 0
                                      Dim maxX As Double = bcMachineLen
                                      If maxX < 1 Then maxX = 5000

                                      ' Grid lines
                                      Dim gridPen As New Pen(Color.FromArgb(240, 240, 240), 1)
                                      For yStep As Integer = -CInt(maxAbsY) To CInt(maxAbsY) Step CInt(Math.Max(maxAbsY / 5, 1))
                                          If yStep = 0 Then Continue For
                                          Dim py As Integer = mT + CInt((maxAbsY - yStep) / (2 * maxAbsY) * gh)
                                          g.DrawLine(gridPen, mL, py, mL + gw, py)
                                          g.DrawString(yStep.ToString(), sf, Brushes.Gray, CSng(2), CSng(py - 6))
                                      Next

                                      ' Zero line
                                      Dim zeroY As Integer = mT + CInt(gh / 2)
                                      g.DrawLine(New Pen(Color.LightGray, 1.5F), mL, zeroY, mL + gw, zeroY)
                                      g.DrawString("0", sf, Brushes.Gray, CSng(mL - 14), CSng(zeroY - 6))

                                      ' Tolerance envelope (blue dashed)
                                      Dim tolPen As New Pen(Color.FromArgb(180, 70, 130, 220), 1.5F)
                                      tolPen.DashStyle = Drawing2D.DashStyle.Dash
                                      Dim effTolPen As New Pen(Color.FromArgb(160, 200, 120, 30), 1.2F)
                                      effTolPen.DashStyle = Drawing2D.DashStyle.DashDot
                                      Dim prevTU As Point = Nothing, prevTD As Point = Nothing
                                      Dim prevEU As Point = Nothing, prevED As Point = Nothing
                                      Dim firstT As Boolean = True
                                      For t As Integer = 0 To 40
                                          Dim xVal As Double = minX + (maxX - minX) * t / 40
                                          Dim lenM As Double = xVal / 1000.0
                                          Dim tol As Double = Math.Min(bcTolE0 + bcTolE1 * lenM, bcTolMax)
                                          Dim unc As Double = bcUKal1 + bcUKal2 * lenM
                                          Dim eff As Double = Math.Max(tol - unc, 0)
                                          Dim px As Integer = mL + CInt(xVal / maxX * gw)
                                          Dim pyTU As Integer = mT + CInt((maxAbsY - tol) / (2 * maxAbsY) * gh)
                                          Dim pyTD As Integer = mT + CInt((maxAbsY + tol) / (2 * maxAbsY) * gh)
                                          Dim pyEU As Integer = mT + CInt((maxAbsY - eff) / (2 * maxAbsY) * gh)
                                          Dim pyED As Integer = mT + CInt((maxAbsY + eff) / (2 * maxAbsY) * gh)
                                          If Not firstT Then
                                              g.DrawLine(tolPen, prevTU, New Point(px, pyTU))
                                              g.DrawLine(tolPen, prevTD, New Point(px, pyTD))
                                              g.DrawLine(effTolPen, prevEU, New Point(px, pyEU))
                                              g.DrawLine(effTolPen, prevED, New Point(px, pyED))
                                          End If
                                          prevTU = New Point(px, pyTU) : prevTD = New Point(px, pyTD)
                                          prevEU = New Point(px, pyEU) : prevED = New Point(px, pyED)
                                          firstT = False
                                      Next

                                      ' Max tolerance lines
                                      Dim pyMU As Integer = mT + CInt((maxAbsY - bcTolMax) / (2 * maxAbsY) * gh)
                                      Dim pyMD As Integer = mT + CInt((maxAbsY + bcTolMax) / (2 * maxAbsY) * gh)
                                      Dim maxPen As New Pen(Color.FromArgb(120, 200, 60, 60), 1.0F)
                                      maxPen.DashStyle = Drawing2D.DashStyle.Dot
                                      g.DrawLine(maxPen, mL, pyMU, mL + gw, pyMU)
                                      g.DrawLine(maxPen, mL, pyMD, mL + gw, pyMD)

                                      ' Find worst deviation and worst reproducibility (on average data)
                                      Dim worstDevIdx As Integer = -1, worstDevVal As Double = 0
                                      Dim worstReproIdx As Integer = -1, worstReproVal As Double = 0
                                      If showAverage Then
                                          Dim devs As List(Of Double) = dData.Deviations
                                          If devs.Count > 0 Then
                                              For i As Integer = 0 To devs.Count - 1
                                                  If Math.Abs(devs(i)) > Math.Abs(worstDevVal) Then worstDevVal = devs(i) : worstDevIdx = i
                                              Next
                                          End If
                                          If dData.IndividualRuns.Count > 1 Then
                                              For posIdx As Integer = 0 To dData.CumulativePositions.Count - 2
                                                  Dim dists As New List(Of Double)
                                                  For Each run In dData.IndividualRuns
                                                      If posIdx + 1 < run.Count Then dists.Add(run(posIdx + 1) - run(posIdx))
                                                  Next
                                                  If dists.Count > 1 Then
                                                      Dim rng As Double = (dists.Max() - dists.Min()) * 1000.0
                                                      If rng > worstReproVal Then worstReproVal = rng : worstReproIdx = posIdx
                                                  End If
                                              Next
                                          End If
                                      End If

                                      ' Draw each series
                                      Dim ptFont As New Font("Segoe UI", 7)
                                      For si As Integer = 0 To allSeries.Count - 1
                                          Dim positions As List(Of Double) = allSeries(si).Item1
                                          Dim devs As List(Of Double) = allSeries(si).Item2
                                          Dim serColor As Color = allSeries(si).Item3
                                          Dim serBrush As New SolidBrush(serColor)
                                          Dim serPen As New Pen(serColor, If(showAverage, 1.5F, 1.2F))
                                          Dim showLabels As Boolean = (allSeries.Count = 1) ' labels only for single series

                                          ' Highlights only for average view
                                          If showAverage AndAlso si = 0 Then
                                              For i As Integer = 0 To devs.Count - 1
                                                  Dim cumPos As Double = If(i + 1 < positions.Count, positions(i + 1), positions(positions.Count - 1))
                                                  Dim px As Integer = mL + CInt(cumPos / maxX * gw)
                                                  If i = worstDevIdx Then
                                                      g.FillRectangle(New SolidBrush(Color.FromArgb(30, 255, 0, 0)), px - 12, mT, 24, gh)
                                                  End If
                                                  If i = worstReproIdx Then
                                                      g.FillRectangle(New SolidBrush(Color.FromArgb(25, 0, 0, 255)), px - 12, mT, 24, gh)
                                                  End If
                                              Next
                                          End If

                                          ' Origin point
                                          Dim px0 As Integer = mL + CInt(0 / maxX * gw)
                                          Dim py0 As Integer = mT + CInt(gh / 2)
                                          g.FillEllipse(serBrush, px0 - 3, py0 - 3, 6, 6)
                                          If showLabels Then g.DrawString("0", ptFont, serBrush, CSng(px0 - 3), CSng(py0 + 6))
                                          Dim prevPt As New Point(px0, py0)

                                          For i As Integer = 0 To devs.Count - 1
                                              Dim cumPos As Double = If(i + 1 < positions.Count, positions(i + 1), positions(positions.Count - 1))
                                              Dim px As Integer = mL + CInt(cumPos / maxX * gw)
                                              Dim py As Integer = mT + CInt((maxAbsY - devs(i)) / (2 * maxAbsY) * gh)

                                              ' Check effective tolerance for coloring
                                              Dim lenM As Double = cumPos / 1000.0
                                              Dim tol As Double = Math.Min(bcTolE0 + bcTolE1 * lenM, bcTolMax)
                                              Dim unc As Double = bcUKal1 + bcUKal2 * lenM
                                              Dim eff As Double = Math.Max(tol - unc, 0)
                                              Dim isOOT As Boolean = Math.Abs(devs(i)) > eff

                                              ' Line
                                              g.DrawLine(serPen, prevPt, New Point(px, py))

                                              ' Point — red if OOT in single-series view, else series color
                                              Dim ptBrush As Brush = If(isOOT AndAlso allSeries.Count = 1, Brushes.Red, serBrush)
                                              g.FillEllipse(ptBrush, px - 3, py - 3, 6, 6)

                                              ' Label only for single series
                                              If showLabels Then
                                                  Dim ptLblBrush As Brush = If(isOOT, Brushes.Red, serBrush)
                                                  g.DrawString((i + 1).ToString(), ptFont, ptLblBrush, CSng(px - 3), CSng(py + 6))
                                              End If

                                              prevPt = New Point(px, py)
                                          Next

                                          serPen.Dispose()
                                          serBrush.Dispose()
                                      Next

                                      ' Legend (for multi-series)
                                      If allSeries.Count > 1 Then
                                          Dim legFont As New Font("Segoe UI", 7.5F)
                                          Dim legX As Integer = mL + 8
                                          Dim legY As Integer = mT + 4
                                          For si As Integer = 0 To allSeries.Count - 1
                                              Dim clr As Color = allSeries(si).Item3
                                              g.FillRectangle(New SolidBrush(clr), legX, legY, 10, 10)
                                              g.DrawString(allSeries(si).Item4, legFont, New SolidBrush(clr), CSng(legX + 13), CSng(legY - 1))
                                              legY += 14
                                          Next
                                          legFont.Dispose()
                                      End If

                                      ' X axis labels
                                      g.DrawString("Position (mm)", nf, Brushes.Gray, CSng(mL + gw / 2 - 30), CSng(h - 20))
                                      g.DrawString("Deviation (µm)", nf, Brushes.Gray, 2, 1)

                                      ' X scale ticks
                                      Dim xStep As Double = Math.Max(Math.Round(maxX / 8 / 500) * 500, 500)
                                      Dim xv As Double = 0
                                      While xv <= maxX
                                          Dim px As Integer = mL + CInt(xv / maxX * gw)
                                          g.DrawLine(Pens.LightGray, px, mT + gh, px, mT + gh + 5)
                                          g.DrawString(xv.ToString("F0"), sf, Brushes.Gray, CSng(px - 10), CSng(mT + gh + 6))
                                          xv += xStep
                                      End While

                                      ' Frame
                                      g.DrawRectangle(Pens.LightGray, mL, mT, gw, gh)
                                      g.Dispose()
                                      pbGraph.Image = bmp

                                      ' Info text
                                      Dim infoText As String = ""
                                      If showAverage Then
                                          infoText = String.Format("Showing: Average of {0} passes  |  ", dData.IndividualRuns.Count)
                                          If worstDevIdx >= 0 Then infoText &= String.Format("Worst deviation: Ball {0} = {1:+0.0;-0.0} µm (red highlight)  |  ", worstDevIdx + 1, worstDevVal)
                                          If worstReproIdx >= 0 Then infoText &= String.Format("Worst reproducibility: Ball {0} = {1:F1} µm (blue highlight)", worstReproIdx + 1, worstReproVal)
                                      Else
                                          Dim passNames As New List(Of String)
                                          For Each pi In selectedPasses : passNames.Add("Pass " & (pi + 1).ToString()) : Next
                                          infoText = "Showing: " & String.Join(", ", passNames)
                                      End If
                                      lblInfo.Text = infoText
                                  End Sub

        ' Wire up checkboxes
        AddHandler chkAvg.CheckedChanged, Sub(s, ev) drawGraph()
        For Each chk In passChecks
            AddHandler chk.CheckedChanged, Sub(s, ev) drawGraph()
        Next

        ' Initial draw
        drawGraph()

        dlg.ShowDialog()
        dlg.Dispose()
    End Sub

    Private Sub BcPopulateField3(pnl As Panel, data As BcDiagonalData)
        pnl.Controls.Clear()

        ' Build distance list based on mode
        Dim distances As New List(Of Double)
        Dim distanceLengths As New List(Of Double)

        If bcAllCombinations Then
            BcComputeAllCombinations(data, Nothing, Nothing, distances, distanceLengths)
        Else
            ' Consecutive only
            distances.AddRange(data.Deviations)
            For i As Integer = 0 To data.Deviations.Count - 1
                distanceLengths.Add(If(i < bcLengths.Count, bcLengths(i), 0))
            Next
        End If

        ' Compute tolerance utilization
        Dim outOfTol As Integer = 0
        Dim maxUtilization As Double = 0

        For i As Integer = 0 To distances.Count - 1
            Dim lengthMeters As Double = distanceLengths(i) / 1000.0
            Dim rawTol As Double = Math.Min(bcTolE0 + bcTolE1 * lengthMeters, bcTolMax)
            Dim uncert As Double = bcUKal1 + bcUKal2 * lengthMeters
            Dim effTol As Double = Math.Max(rawTol - uncert, 0)
            If effTol <= 0 Then effTol = Math.Max(bcTolMax - uncert, 0.1)

            Dim absDev As Double = Math.Abs(distances(i))
            If absDev > effTol Then outOfTol += 1
            Dim util As Double = If(effTol > 0, (absDev / effTol) * 100.0, 0)
            If util > maxUtilization Then maxUtilization = util
        Next

        Dim sf As New Font("Segoe UI", 7.5F)
        Dim yy As Integer = 2
        Dim lineH As Integer = 10

        Dim lblAz As New Label() With {.Text = "Azimuth:  " & data.Azimuth.ToString("F1") & "°", .Location = New Point(4, yy), .Size = New Size(120, lineH), .Font = sf}
        Dim lblEl As New Label() With {.Text = "Elevation:  " & data.Elevation.ToString("F1") & "°", .Location = New Point(130, yy), .Size = New Size(120, lineH), .Font = sf}
        yy += lineH

        Dim lblND As New Label() With {.Text = "Distances:  " & distances.Count.ToString(), .Location = New Point(4, yy), .Size = New Size(140, lineH), .Font = sf}
        Dim lblOOT As New Label() With {
            .Text = "Out of tol:  " & outOfTol.ToString(),
            .Location = New Point(148, yy),
            .Size = New Size(100, lineH),
            .Font = sf,
            .ForeColor = If(outOfTol > 0, Color.Red, Color.DarkGreen)
        }
        yy += lineH

        Dim utilColor As Color = If(maxUtilization > 100, Color.Red, If(maxUtilization > 80, Color.OrangeRed, Color.DarkGreen))
        Dim lblUtil As New Label() With {
            .Text = "Tol. utilization:  " & maxUtilization.ToString("F2") & " %",
            .Location = New Point(4, yy),
            .Size = New Size(245, lineH),
            .Font = New Font("Segoe UI", 7.5F, FontStyle.Bold),
            .ForeColor = utilColor
        }

        pnl.Controls.AddRange({lblAz, lblEl, lblND, lblOOT, lblUtil})

        ' Make clickable for detail view - store data and computed values
        pnl.Cursor = Cursors.Hand
        pnl.Tag = New Object() {data, distances.Count, outOfTol, maxUtilization}
        RemoveHandler pnl.Click, AddressOf BcField3Click
        AddHandler pnl.Click, AddressOf BcField3Click
        For Each ctrl As Control In pnl.Controls
            ctrl.Cursor = Cursors.Hand
            RemoveHandler ctrl.Click, AddressOf BcField3Click
            AddHandler ctrl.Click, AddressOf BcField3Click
        Next
    End Sub

    Private Sub BcField3Click(sender As Object, e As EventArgs)
        Dim pnl As Panel = Nothing
        If TypeOf sender Is Panel Then
            pnl = CType(sender, Panel)
        ElseIf TypeOf sender Is Control Then
            pnl = CType(CType(sender, Control).Parent, Panel)
        End If
        If pnl Is Nothing OrElse pnl.Tag Is Nothing Then Return

        Dim tagArr() As Object = CType(pnl.Tag, Object())
        Dim diagData As BcDiagonalData = CType(tagArr(0), BcDiagonalData)
        Dim nDistances As Integer = CInt(tagArr(1))
        Dim nOutOfTol As Integer = CInt(tagArr(2))
        Dim tolUtil As Double = CDbl(tagArr(3))

        BcShowField3Detail(diagData, nDistances, nOutOfTol, tolUtil)
    End Sub

    Private Sub BcShowField3Detail(diagData As BcDiagonalData, nDistances As Integer, nOutOfTol As Integer, tolUtil As Double)
        Dim dlg As New Form() With {
            .Text = "Measurement Info — " & diagData.FileName,
            .Size = New Size(580, 420),
            .StartPosition = FormStartPosition.CenterParent,
            .MinimizeBox = False,
            .MaximizeBox = False,
            .FormBorderStyle = FormBorderStyle.FixedDialog
        }

        Dim nf As New Font("Segoe UI", 9)
        Dim bf As New Font("Segoe UI", 10, FontStyle.Bold)
        Dim sf As New Font("Segoe UI", 8)

        ' === AZIMUTH VISUALIZATION (left) ===
        Dim pbAz As New PictureBox() With {.Location = New Point(15, 15), .Size = New Size(200, 200), .BorderStyle = BorderStyle.FixedSingle}
        Dim bmpAz As New Bitmap(200, 200)
        Using g As Graphics = Graphics.FromImage(bmpAz)
            g.Clear(Color.White)
            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

            ' Draw machine footprint rectangle (X horizontal=wider, Y vertical=shorter)
            Dim rectX As Integer = 20
            Dim rectY As Integer = 40
            Dim rectW As Integer = 160  ' X axis - longer
            Dim rectH As Integer = 120  ' Y axis - shorter
            g.FillRectangle(New SolidBrush(Color.FromArgb(245, 245, 245)), rectX, rectY, rectW, rectH)
            g.DrawRectangle(New Pen(Color.LightGray, 2), rectX, rectY, rectW, rectH)

            ' Axis arrows at bottom-left corner
            Dim axOx As Integer = rectX + 8
            Dim axOy As Integer = rectY + rectH - 8
            ' X arrow → right
            g.DrawLine(New Pen(Color.Gray, 1.5F), axOx, axOy, axOx + 30, axOy)
            g.DrawLine(New Pen(Color.Gray, 1.5F), axOx + 30, axOy, axOx + 25, axOy - 3)
            g.DrawLine(New Pen(Color.Gray, 1.5F), axOx + 30, axOy, axOx + 25, axOy + 3)
            g.DrawString("X", sf, Brushes.Gray, axOx + 32, axOy - 7)
            ' Y arrow → up
            g.DrawLine(New Pen(Color.Gray, 1.5F), axOx, axOy, axOx, axOy - 30)
            g.DrawLine(New Pen(Color.Gray, 1.5F), axOx, axOy - 30, axOx - 3, axOy - 25)
            g.DrawLine(New Pen(Color.Gray, 1.5F), axOx, axOy - 30, axOx + 3, axOy - 25)
            g.DrawString("Y", sf, Brushes.Gray, axOx - 12, axOy - 36)

            ' Draw diagonal from center based on azimuth
            ' Machine X = screen right, Machine Y = screen up (inverted)
            Dim cx As Double = rectX + rectW / 2.0
            Dim cy As Double = rectY + rectH / 2.0
            Dim azRad As Double = diagData.Azimuth * Math.PI / 180.0
            Dim halfLenX As Double = rectW * 0.4
            Dim halfLenY As Double = rectH * 0.4
            Dim halfLen As Double = Math.Min(halfLenX, halfLenY)

            Dim x1 As Double = cx - Math.Cos(azRad) * halfLen
            Dim y1 As Double = cy + Math.Sin(azRad) * halfLen
            Dim x2 As Double = cx + Math.Cos(azRad) * halfLen
            Dim y2 As Double = cy - Math.Sin(azRad) * halfLen

            ' Draw line
            g.DrawLine(New Pen(Color.DarkBlue, 2.5F), CSng(x1), CSng(y1), CSng(x2), CSng(y2))

            ' Start circle
            g.FillEllipse(Brushes.DarkGreen, CSng(x1) - 5, CSng(y1) - 5, 10, 10)

            ' End arrow
            Dim arrowLen As Double = 12
            Dim arrowAng As Double = 0.4
            Dim ax1 As Double = x2 - arrowLen * Math.Cos(azRad - arrowAng)
            Dim ay1 As Double = y2 + arrowLen * Math.Sin(azRad - arrowAng)
            Dim ax2 As Double = x2 - arrowLen * Math.Cos(azRad + arrowAng)
            Dim ay2 As Double = y2 + arrowLen * Math.Sin(azRad + arrowAng)
            Dim arrowPen As New Pen(Color.DarkRed, 2.5F)
            g.DrawLine(arrowPen, CSng(x2), CSng(y2), CSng(ax1), CSng(ay1))
            g.DrawLine(arrowPen, CSng(x2), CSng(y2), CSng(ax2), CSng(ay2))

            ' Azimuth label
            g.DrawString("Azimuth: " & diagData.Azimuth.ToString("F1") & "°", bf, Brushes.DarkBlue, 5, 2)
        End Using
        pbAz.Image = bmpAz

        ' === ELEVATION VISUALIZATION (right) ===
        Dim pbEl As New PictureBox() With {.Location = New Point(230, 15), .Size = New Size(200, 200), .BorderStyle = BorderStyle.FixedSingle}
        Dim bmpEl As New Bitmap(200, 200)
        Using g As Graphics = Graphics.FromImage(bmpEl)
            g.Clear(Color.White)
            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

            ' Draw side view rectangle (horizontal longer, matching azimuth proportions)
            Dim sideX As Integer = 20
            Dim sideY As Integer = 40
            Dim sideW As Integer = 160  ' horizontal extent
            Dim sideH As Integer = 120  ' Z height
            g.FillRectangle(New SolidBrush(Color.FromArgb(245, 245, 245)), sideX, sideY, sideW, sideH)
            g.DrawRectangle(New Pen(Color.LightGray, 2), sideX, sideY, sideW, sideH)

            ' Base line at bottom of rectangle
            Dim baseY As Integer = sideY + sideH
            Dim baseX As Integer = sideX + 10

            ' Horizontal reference
            g.DrawLine(New Pen(Color.FromArgb(80, Color.LightGray), 1) With {.DashStyle = Drawing2D.DashStyle.Dot}, baseX, baseY - 5, sideX + sideW - 5, baseY - 5)
            g.DrawString("horiz.", sf, Brushes.LightGray, sideX + sideW - 35, baseY - 18)

            ' Z arrow at left
            g.DrawLine(New Pen(Color.Gray, 1.5F), baseX, baseY - 5, baseX, baseY - 40)
            g.DrawLine(New Pen(Color.Gray, 1.5F), baseX, baseY - 40, baseX - 3, baseY - 35)
            g.DrawLine(New Pen(Color.Gray, 1.5F), baseX, baseY - 40, baseX + 3, baseY - 35)
            g.DrawString("Z", sf, Brushes.Gray, baseX - 12, baseY - 48)

            ' Elevation line from base
            Dim elRad As Double = diagData.Elevation * Math.PI / 180.0
            Dim lineLen As Double = sideW * 0.75
            Dim ex2 As Double = baseX + lineLen * Math.Cos(elRad)
            Dim ey2 As Double = (baseY - 5) - lineLen * Math.Sin(elRad)

            g.DrawLine(New Pen(Color.DarkBlue, 2.5F), baseX, baseY - 5, CSng(ex2), CSng(ey2))

            ' Start circle
            g.FillEllipse(Brushes.DarkGreen, baseX - 5, baseY - 10, 10, 10)

            ' End arrow
            Dim eax1 As Double = ex2 - 12 * Math.Cos(elRad - 0.4)
            Dim eay1 As Double = ey2 + 12 * Math.Sin(elRad - 0.4)
            Dim eax2 As Double = ex2 - 12 * Math.Cos(elRad + 0.4)
            Dim eay2 As Double = ey2 + 12 * Math.Sin(elRad + 0.4)
            g.DrawLine(New Pen(Color.DarkRed, 2.5F), CSng(ex2), CSng(ey2), CSng(eax1), CSng(eay1))
            g.DrawLine(New Pen(Color.DarkRed, 2.5F), CSng(ex2), CSng(ey2), CSng(eax2), CSng(eay2))

            ' Angle arc
            If diagData.Elevation > 1 Then
                Dim arcRect As New Rectangle(baseX - 40, baseY - 45, 80, 80)
                g.DrawArc(New Pen(Color.Gray, 1), arcRect, 0, -CSng(diagData.Elevation))
            End If

            ' Elevation label
            g.DrawString("Elevation: " & diagData.Elevation.ToString("F1") & "°", bf, Brushes.DarkBlue, 5, 2)
        End Using
        pbEl.Image = bmpEl

        ' === MEASUREMENT INFO (bottom left) ===
        Dim grpInfo As New GroupBox() With {.Text = "Measurement details", .Location = New Point(15, 225), .Size = New Size(200, 140), .Font = bf}

        ' Count passes from AllPositions
        Dim nPasses As Integer = 1
        Dim lastPosIdx As Integer = -1
        For Each kvp In diagData.AllPositions
            If kvp.Key <= lastPosIdx AndAlso lastPosIdx >= 0 Then nPasses += 1
            lastPosIdx = kvp.Key
        Next
        Dim nPositions As Integer = diagData.CumulativePositions.Count

        Dim yy As Integer = 22
        grpInfo.Controls.Add(New Label() With {.Text = "Passes: " & nPasses, .Location = New Point(10, yy), .Size = New Size(180, 18), .Font = nf}) : yy += 20
        grpInfo.Controls.Add(New Label() With {.Text = "Positions per pass: " & nPositions, .Location = New Point(10, yy), .Size = New Size(180, 18), .Font = nf}) : yy += 20
        grpInfo.Controls.Add(New Label() With {.Text = "Consecutive distances: " & diagData.Deviations.Count, .Location = New Point(10, yy), .Size = New Size(180, 18), .Font = nf}) : yy += 20

        Dim combLabel As String = If(bcAllCombinations, "All combinations: " & nDistances, "All combinations: OFF")
        grpInfo.Controls.Add(New Label() With {.Text = combLabel, .Location = New Point(10, yy), .Size = New Size(180, 18), .Font = nf}) : yy += 20
        grpInfo.Controls.Add(New Label() With {.Text = "Out of tolerance: " & nOutOfTol, .Location = New Point(10, yy), .Size = New Size(180, 18), .Font = nf, .ForeColor = If(nOutOfTol > 0, Color.Red, Color.DarkGreen)})

        ' === TOLERANCE UTILIZATION BAR (bottom right) ===
        Dim grpTol As New GroupBox() With {.Text = "Tolerance utilization", .Location = New Point(230, 225), .Size = New Size(320, 140), .Font = bf}

        Dim pbBar As New PictureBox() With {.Location = New Point(10, 25), .Size = New Size(295, 55)}
        Dim bmpBar As New Bitmap(295, 55)
        Using g As Graphics = Graphics.FromImage(bmpBar)
            g.Clear(Color.White)
            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

            Dim barX As Integer = 5
            Dim barY As Integer = 10
            Dim barW As Integer = 280
            Dim barH As Integer = 25

            ' Background
            g.FillRectangle(New SolidBrush(Color.FromArgb(240, 240, 240)), barX, barY, barW, barH)
            g.DrawRectangle(Pens.LightGray, barX, barY, barW, barH)

            ' Fill based on utilization (cap visual at 120%)
            Dim fillFraction As Double = Math.Min(tolUtil / 100.0, 1.2)
            Dim fillW As Integer = CInt(barW * fillFraction)
            Dim fillColor As Color = If(tolUtil > 100, Color.FromArgb(220, 60, 60), If(tolUtil > 80, Color.FromArgb(230, 160, 50), Color.FromArgb(60, 160, 60)))
            g.FillRectangle(New SolidBrush(fillColor), barX, barY, fillW, barH)

            ' 100% mark
            Dim mark100 As Integer = barX + barW
            g.DrawLine(New Pen(Color.DarkRed, 2), mark100, barY - 3, mark100, barY + barH + 3)

            ' 80% mark
            Dim mark80 As Integer = barX + CInt(barW * 0.8)
            g.DrawLine(New Pen(Color.FromArgb(100, Color.Orange), 1) With {.DashStyle = Drawing2D.DashStyle.Dash}, mark80, barY, mark80, barY + barH)

            ' Percentage text
            Dim percentText As String = tolUtil.ToString("F1") & " %"
            Dim textSize As SizeF = g.MeasureString(percentText, bf)
            g.DrawString(percentText, bf, Brushes.Black, CSng(barX + barW / 2) - textSize.Width / 2, CSng(barY + barH + 2))
        End Using
        pbBar.Image = bmpBar

        Dim tolDesc As String = String.Format("MPE: E0={0} + E1={1}×L  Max={2} µm", bcTolE0, bcTolE1, bcTolMax)
        Dim uncDesc As String = String.Format("Uncertainty: U1={0} + U2={1}×L (from STB)", bcUKal1, bcUKal2)
        grpTol.Controls.Add(pbBar)
        grpTol.Controls.Add(New Label() With {.Text = tolDesc, .Location = New Point(10, 85), .Size = New Size(295, 16), .Font = sf, .ForeColor = Color.Gray})
        grpTol.Controls.Add(New Label() With {.Text = uncDesc, .Location = New Point(10, 100), .Size = New Size(295, 16), .Font = sf, .ForeColor = Color.FromArgb(200, 120, 30)})
        grpTol.Controls.Add(New Label() With {.Text = If(bcAllCombinations, "Mode: All combinations", "Mode: Consecutive only"), .Location = New Point(10, 115), .Size = New Size(295, 16), .Font = sf, .ForeColor = Color.Gray})

        dlg.Controls.AddRange({pbAz, pbEl, grpInfo, grpTol})
        dlg.ShowDialog()
        dlg.Dispose()
    End Sub

    Private Sub BcPopulateField4(pnl As Panel, data As BcDiagonalData)
        pnl.Controls.Clear()

        Dim sf As New Font("Segoe UI", 7.5F)
        Dim bsf As New Font("Segoe UI", 7.5F, FontStyle.Bold)
        Dim yy As Integer = 2
        Dim lineH As Integer = 10

        ' Closest and furthest deviation from zero (by absolute value, keeping sign)
        If data.Deviations.Count > 0 Then
            Dim sorted = data.Deviations.OrderBy(Function(v) Math.Abs(v)).ToList()
            Dim closest As Double = sorted.First()
            Dim furthest As Double = sorted.Last()
            Dim lblFar As New Label() With {.Text = "Furthest: " & furthest.ToString("+0.0;-0.0") & " µm", .Location = New Point(4, yy), .Size = New Size(245, lineH), .Font = bsf, .ForeColor = Color.DarkRed}
            yy += lineH
            Dim lblClose As New Label() With {.Text = "Closest:  " & closest.ToString("+0.0;-0.0") & " µm", .Location = New Point(4, yy), .Size = New Size(245, lineH), .Font = sf, .ForeColor = Color.DarkGreen}
            yy += lineH
            pnl.Controls.AddRange({lblFar, lblClose})
        End If

        ' Reproducibility: group AllPositions by position index, compute range per group
        Dim posGroups As New Dictionary(Of Integer, List(Of Double))
        For Each kvp In data.AllPositions
            If Not posGroups.ContainsKey(kvp.Key) Then posGroups(kvp.Key) = New List(Of Double)
            posGroups(kvp.Key).Add(kvp.Value)
        Next

        Dim hasMultiple As Boolean = posGroups.Values.Any(Function(g) g.Count > 1)

        If hasMultiple Then
            Dim ranges As New List(Of Double)
            For Each grp In posGroups.Values
                If grp.Count > 1 Then
                    ranges.Add((grp.Max() - grp.Min()) * 1000.0)
                End If
            Next
            If ranges.Count > 0 Then
                Dim maxRange As Double = ranges.Max()
                Dim minRange As Double = ranges.Min()
                Dim lblRepMax As New Label() With {.Text = "Max repro: " & maxRange.ToString("F1") & " µm", .Location = New Point(4, yy), .Size = New Size(245, lineH), .Font = bsf, .ForeColor = Color.DarkBlue}
                yy += lineH
                Dim lblRepMin As New Label() With {.Text = "Min repro: " & minRange.ToString("F1") & " µm", .Location = New Point(4, yy), .Size = New Size(245, lineH), .Font = sf, .ForeColor = Color.DarkBlue}
                pnl.Controls.AddRange({lblRepMax, lblRepMin})
            End If
        Else
            Dim lblNoRepro As New Label() With {.Text = "Single pass - no reproducibility", .Location = New Point(4, yy), .Size = New Size(245, lineH), .Font = sf, .ForeColor = Color.Gray}
            pnl.Controls.Add(lblNoRepro)
        End If

        ' Make panel clickable for detail view
        pnl.Cursor = Cursors.Hand
        pnl.Tag = data
        RemoveHandler pnl.Click, AddressOf BcField4Click
        AddHandler pnl.Click, AddressOf BcField4Click
        For Each ctrl As Control In pnl.Controls
            ctrl.Cursor = Cursors.Hand
            RemoveHandler ctrl.Click, AddressOf BcField4Click
            AddHandler ctrl.Click, AddressOf BcField4Click
        Next
    End Sub

    Private Sub BcField4Click(sender As Object, e As EventArgs)
        Dim pnl As Panel = Nothing
        If TypeOf sender Is Panel Then
            pnl = CType(sender, Panel)
        ElseIf TypeOf sender Is Control Then
            pnl = CType(CType(sender, Control).Parent, Panel)
        End If
        If pnl Is Nothing OrElse pnl.Tag Is Nothing Then Return

        Dim diagData As BcDiagonalData = CType(pnl.Tag, BcDiagonalData)
        BcShowDetailWindow(diagData)
    End Sub

    Private Sub BcShowDetailWindow(diagData As BcDiagonalData)
        Dim dlg As New Form() With {
            .Text = "Distance Details — " & diagData.FileName,
            .Size = New Size(650, 500),
            .StartPosition = FormStartPosition.CenterParent,
            .MinimizeBox = False,
            .FormBorderStyle = FormBorderStyle.Sizable
        }

        Dim dgv As New DataGridView() With {
            .Dock = DockStyle.Fill,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .ReadOnly = True,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .BackgroundColor = Color.White,
            .RowHeadersVisible = False,
            .Font = New Font("Segoe UI", 9)
        }

        dgv.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "Pos", .HeaderText = "Position (mm)", .FillWeight = 15})
        dgv.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "Measured", .HeaderText = "Measured (mm)", .FillWeight = 18})
        dgv.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "Calibrated", .HeaderText = "Calibrated (mm)", .FillWeight = 18})
        dgv.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "Deviation", .HeaderText = "Deviation (µm)", .FillWeight = 15})
        dgv.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "Repro", .HeaderText = "Repro (µm)", .FillWeight = 12})

        ' Group positions by index for reproducibility
        Dim posGroups As New Dictionary(Of Integer, List(Of Double))
        For Each kvp In diagData.AllPositions
            If Not posGroups.ContainsKey(kvp.Key) Then posGroups(kvp.Key) = New List(Of Double)
            posGroups(kvp.Key).Add(kvp.Value)
        Next

        ' Compute reproducibility per consecutive distance
        ' Group measured distances by position pair
        Dim distGroups As New Dictionary(Of Integer, List(Of Double))
        Dim nPositions As Integer = 0
        For Each grp In posGroups
            If grp.Key + 1 > nPositions Then nPositions = grp.Key + 1
        Next

        ' For each consecutive pair, compute measured distance per run
        For posIdx As Integer = 0 To nPositions - 2
            If Not posGroups.ContainsKey(posIdx) OrElse Not posGroups.ContainsKey(posIdx + 1) Then Continue For
            Dim starts As List(Of Double) = posGroups(posIdx)
            Dim ends As List(Of Double) = posGroups(posIdx + 1)

            distGroups(posIdx) = New List(Of Double)
            Dim nRuns As Integer = Math.Min(starts.Count, ends.Count)
            For r As Integer = 0 To nRuns - 1
                distGroups(posIdx).Add(ends(r) - starts(r))
            Next
        Next

        ' Populate grid
        For i As Integer = 0 To diagData.Deviations.Count - 1
            Dim cumPos As Double = If(i + 1 < diagData.CumulativePositions.Count, diagData.CumulativePositions(i + 1), 0)
            Dim measDist As Double = If(i < diagData.MeasuredDistances.Count, diagData.MeasuredDistances(i), 0)
            Dim calibDist As Double = If(i < bcLengths.Count, bcLengths(i), 0)
            Dim devUm As Double = diagData.Deviations(i)

            ' Reproducibility for this distance
            Dim reproStr As String = "-"
            If distGroups.ContainsKey(i) AndAlso distGroups(i).Count > 1 Then
                Dim range As Double = (distGroups(i).Max() - distGroups(i).Min()) * 1000.0
                reproStr = range.ToString("F1")
            End If

            Dim rowIdx As Integer = dgv.Rows.Add(
                cumPos.ToString("F0"),
                measDist.ToString("F4"),
                calibDist.ToString("F4"),
                devUm.ToString("+0.0;-0.0"),
                reproStr
            )

            ' Color deviations
            If Math.Abs(devUm) > bcTolMax Then
                dgv.Rows(rowIdx).Cells("Deviation").Style.ForeColor = Color.Red
            End If
        Next

        dlg.Controls.Add(dgv)
        dlg.ShowDialog()
        dlg.Dispose()
    End Sub

    Private Sub BcRecomputeAndRefreshAll()
        ' Recompute deviations from stored cumulative positions with current bcLengths
        Dim allData() As BcDiagonalData = {bcR1Data, bcR2Data, bcR3Data, bcR4Data}
        For Each d In allData
            If d Is Nothing Then Continue For
            d.MeasuredDistances.Clear()
            For i As Integer = 0 To d.CumulativePositions.Count - 2
                d.MeasuredDistances.Add(d.CumulativePositions(i + 1) - d.CumulativePositions(i))
            Next
            Dim compareCount As Integer = Math.Min(d.MeasuredDistances.Count, bcLengths.Count)
            d.Deviations.Clear()
            For i As Integer = 0 To compareCount - 1
                d.Deviations.Add((d.MeasuredDistances(i) - bcLengths(i)) * 1000.0)
            Next
        Next

        ' Refresh all panels
        If bcR1Data IsNot Nothing Then BcRefreshDiagonal(bcR1Data, pnlBcR1_1, pnlBcR1_2, pnlBcR1_3) : BcPopulateField4(pnlBcR1_4, bcR1Data)
        If bcR2Data IsNot Nothing Then BcRefreshDiagonal(bcR2Data, pnlBcR2_1, pnlBcR2_2, pnlBcR2_3) : BcPopulateField4(pnlBcR2_4, bcR2Data)
        If bcR3Data IsNot Nothing Then BcRefreshDiagonal(bcR3Data, pnlBcR3_1, pnlBcR3_2, pnlBcR3_3) : BcPopulateField4(pnlBcR3_4, bcR3Data)
        If bcR4Data IsNot Nothing Then BcRefreshDiagonal(bcR4Data, pnlBcR4_1, pnlBcR4_2, pnlBcR4_3) : BcPopulateField4(pnlBcR4_4, bcR4Data)
        BcTryComputeSquareness()
        pnlBcScroll.Refresh()
    End Sub

    Private Sub BcLoadCalibrationFile()
        Dim dlg As New OpenFileDialog() With {
            .Filter = "STB Calibration Files (*.stb)|*.stb|All Files (*.*)|*.*",
            .Title = "Select Ball Bar Calibration Certificate File"
        }

        If dlg.ShowDialog() <> DialogResult.OK Then
            If Not bcFileLoaded Then
                lblBcCalibId.Text = "No calibration file loaded - click tab again to retry"
            End If
            Return
        End If

        Try
            Dim lines() As String = File.ReadAllLines(dlg.FileName)

            ' Reset stored values
            bcTypus = "" : bcKalib = ""
            bcThAus = 0 : bcUKal1 = 0 : bcUKal2 = 0 : bcUKal2Divisor = 1
            bcLengths.Clear()
            Dim datumCount As Integer = 0

            For Each line As String In lines
                Dim trimmed As String = line.Trim()
                If trimmed = "" Then Continue For

                If trimmed.StartsWith("$_Typus:") Then
                    bcTypus = trimmed.Substring(8).Trim()

                ElseIf trimmed.StartsWith("$_Kalib:") Then
                    bcKalib = trimmed.Substring(8).Trim()

                ElseIf trimmed.StartsWith("$_Datum:") Then
                    Dim dateStr As String = trimmed.Substring(8).Trim()
                    Dim parsedDate As Date
                    If Date.TryParseExact(dateStr, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, parsedDate) Then
                        datumCount += 1
                        If datumCount = 1 Then
                            bcCalibDate = parsedDate
                        ElseIf datumCount = 2 Then
                            bcValidDate = parsedDate
                        End If
                    End If

                ElseIf trimmed.StartsWith("$_ThAus:") Then
                    Dim val As String = trimmed.Substring(8).Trim().Replace(",", ".")
                    Double.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, bcThAus)

                ElseIf trimmed.StartsWith("$_UKal1:") Then
                    Dim val As String = trimmed.Substring(8).Trim().Replace(",", ".")
                    Double.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, bcUKal1)

                ElseIf trimmed.StartsWith("$_UKal2:") Then
                    ' Format: "0,5/1000" - value and divisor
                    Dim val As String = trimmed.Substring(8).Trim().Replace(",", ".")
                    If val.Contains("/") Then
                        Dim parts() As String = val.Split("/"c)
                        Double.TryParse(parts(0), NumberStyles.Float, CultureInfo.InvariantCulture, bcUKal2)
                        Double.TryParse(parts(1), NumberStyles.Float, CultureInfo.InvariantCulture, bcUKal2Divisor)
                    Else
                        Double.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, bcUKal2)
                    End If

                ElseIf trimmed.StartsWith("$_Anz__:") Then
                    ' Number of lengths - we don't enforce this, just read all $_L_STB lines
                    ' (stored for reference if needed)

                ElseIf trimmed.StartsWith("$_L_STB:") Then
                    Dim val As String = trimmed.Substring(8).Trim().Replace(",", ".")
                    Dim length As Double
                    If Double.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, length) Then
                        bcLengths.Add(length)
                    End If
                End If
            Next

            If bcLengths.Count = 0 Then
                MessageBox.Show("No calibrated lengths found in file.", "Parse Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            ' If only one date (calibration), assume 2-year validity
            If datumCount = 1 Then bcValidDate = bcCalibDate.AddYears(2)

            bcFileLoaded = True

            ' Update top info bar
            lblBcCalibId.Text = bcKalib & "  |  " & bcTypus & "  |  " & bcLengths.Count & " lengths (~" & bcLengths(0).ToString("F0") & "mm)"
            lblBcCalibId.ForeColor = Color.DarkBlue

            Dim daysRemaining As Integer = (bcValidDate - DateTime.Now).Days
            If daysRemaining < 0 Then
                lblBcValidity.Text = "EXPIRED " & Math.Abs(daysRemaining) & " days ago!"
                lblBcValidity.ForeColor = Color.Red
            ElseIf daysRemaining < 90 Then
                lblBcValidity.Text = "Valid: " & daysRemaining & " days remaining"
                lblBcValidity.ForeColor = Color.OrangeRed
            Else
                lblBcValidity.Text = "Valid: " & daysRemaining & " days remaining"
                lblBcValidity.ForeColor = Color.DarkGreen
            End If

            ' Refresh all already-loaded diagonals with new cal data
            BcRecomputeAndRefreshAll()

        Catch ex As Exception
            MessageBox.Show("Error reading calibration file: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////
    ' //                                                              //
    ' //    MODULE 6:  DFQ GENERATOR  -  TAB BUILDER                  //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    Private Sub InitializeGeneratorTab()
        tabGenerator = New TabPage("Axis Generator")
        tabGenerator.BackColor = SystemColors.Control

        Dim nf As New Font("Segoe UI", 9)
        Dim sf As New Font("Segoe UI", 8)
        Dim bf As New Font("Segoe UI", 9, FontStyle.Bold)

        ' === TOP: Cal file info ===
        lblGenCalibId = New Label() With {.Text = "No calibration file loaded", .Location = New Point(10, 10), .Size = New Size(500, 18), .Font = sf, .ForeColor = Color.DimGray}
        lblGenValidity = New Label() With {.Text = "", .Location = New Point(700, 10), .Size = New Size(230, 18), .Font = sf, .ForeColor = Color.DimGray, .TextAlign = ContentAlignment.TopRight}
        btnGenLoadCal = New Button() With {.Text = "Load cal file", .Location = New Point(520, 6), .Size = New Size(90, 24), .Font = sf}

        ' === PARAMETERS ===
        Dim grpParams As New GroupBox() With {.Text = "Generator Parameters", .Location = New Point(10, 35), .Size = New Size(920, 130), .Font = bf}

        grpParams.Controls.Add(New Label() With {.Text = "Axis:", .Location = New Point(10, 25), .Size = New Size(35, 20), .Font = nf})
        cmbGenAxis = New ComboBox() With {.Location = New Point(50, 22), .Size = New Size(50, 22), .Font = nf, .DropDownStyle = ComboBoxStyle.DropDownList}
        cmbGenAxis.Items.AddRange({"X", "Y", "Z"})
        cmbGenAxis.SelectedIndex = 0
        grpParams.Controls.Add(cmbGenAxis)

        grpParams.Controls.Add(New Label() With {.Text = "Date:", .Location = New Point(120, 25), .Size = New Size(35, 20), .Font = nf})
        txtGenDate = New TextBox() With {.Location = New Point(160, 22), .Size = New Size(85, 22), .Font = nf, .Text = DateTime.Now.ToString("dd.MM.yyyy")}
        grpParams.Controls.Add(txtGenDate)

        grpParams.Controls.Add(New Label() With {.Text = "Time:", .Location = New Point(260, 25), .Size = New Size(35, 20), .Font = nf})
        txtGenTime = New TextBox() With {.Location = New Point(300, 22), .Size = New Size(60, 22), .Font = nf, .Text = "10:00:00"}
        grpParams.Controls.Add(txtGenTime)

        grpParams.Controls.Add(New Label() With {.Text = "Passes:", .Location = New Point(380, 25), .Size = New Size(45, 20), .Font = nf})
        txtGenPasses = New TextBox() With {.Location = New Point(430, 22), .Size = New Size(40, 22), .Font = nf, .Text = "3"}
        grpParams.Controls.Add(txtGenPasses)

        grpParams.Controls.Add(New Label() With {.Text = "Ball bar name in DFQ:", .Location = New Point(10, 60), .Size = New Size(130, 20), .Font = nf})
        txtGenBarName = New TextBox() With {.Location = New Point(145, 57), .Size = New Size(200, 22), .Font = nf, .Text = "Gulová mierka"}
        grpParams.Controls.Add(txtGenBarName)

        grpParams.Controls.Add(New Label() With {.Text = "Max error (µm):", .Location = New Point(10, 95), .Size = New Size(95, 20), .Font = nf})
        txtGenMaxError = New TextBox() With {.Location = New Point(110, 92), .Size = New Size(50, 22), .Font = nf, .Text = "5"}
        grpParams.Controls.Add(txtGenMaxError)

        grpParams.Controls.Add(New Label() With {.Text = "Repro error (µm):", .Location = New Point(180, 95), .Size = New Size(105, 20), .Font = nf})
        txtGenReproError = New TextBox() With {.Location = New Point(290, 92), .Size = New Size(50, 22), .Font = nf, .Text = "3.0"}
        grpParams.Controls.Add(txtGenReproError)

        grpParams.Controls.Add(New Label() With {.Text = "0 = exact match to etalon", .Location = New Point(360, 95), .Size = New Size(200, 20), .Font = sf, .ForeColor = Color.Gray})

        ' === GENERATE BUTTON ===
        btnGenGenerate = New Button() With {.Text = "GENERATE DFQ", .Location = New Point(10, 175), .Size = New Size(150, 35), .Font = bf}
        lblGenStatus = New Label() With {.Text = "", .Location = New Point(170, 180), .Size = New Size(760, 25), .Font = nf, .ForeColor = Color.DimGray}

        tabGenerator.Controls.AddRange({lblGenCalibId, lblGenValidity, btnGenLoadCal, grpParams, btnGenGenerate, lblGenStatus})
        TabControl1.TabPages.Add(tabGenerator)

        AddHandler TabControl1.SelectedIndexChanged, AddressOf GenTabSelected
    End Sub



    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////
    ' //                                                              //
    ' //    MODULE 6:  DFQ GENERATOR  -  LOGIC                        //
    ' //                                                              //
    ' //////////////////////////////////////////////////////////////////
    ' //////////////////////////////////////////////////////////////////

    Private Sub GenTabSelected(sender As Object, e As EventArgs)
        If TabControl1.SelectedTab IsNot tabGenerator Then Return
        If genFileLoaded Then Return
        GenLoadCalFile()
    End Sub

    Private Sub btnGenLoadCal_Click(sender As Object, e As EventArgs) Handles btnGenLoadCal.Click
        GenLoadCalFile()
    End Sub

    Private Sub GenLoadCalFile()
        Dim dlg As New OpenFileDialog() With {
            .Filter = "STB Calibration Files (*.stb)|*.stb|All Files (*.*)|*.*",
            .Title = "Select Ball Bar Calibration Certificate File"
        }
        If dlg.ShowDialog() <> DialogResult.OK Then Return

        Try
            Dim lines() As String = File.ReadAllLines(dlg.FileName)
            genTypus = "" : genKalib = ""
            genThAus = 0 : genUKal1 = 0 : genUKal2 = 0 : genUKal2Divisor = 1
            genLengths.Clear()
            Dim datumCount As Integer = 0

            For Each line As String In lines
                Dim trimmed As String = line.Trim()
                If trimmed = "" Then Continue For
                If trimmed.StartsWith("$_Typus:") Then genTypus = trimmed.Substring(8).Trim()
                If trimmed.StartsWith("$_Kalib:") Then genKalib = trimmed.Substring(8).Trim()
                If trimmed.StartsWith("$_Datum:") Then
                    Dim dateStr As String = trimmed.Substring(8).Trim()
                    Dim parsedDate As Date
                    If Date.TryParseExact(dateStr, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, parsedDate) Then
                        datumCount += 1
                        If datumCount = 1 Then genCalibDate = parsedDate
                        If datumCount = 2 Then genValidDate = parsedDate
                    End If
                End If
                If trimmed.StartsWith("$_ThAus:") Then Double.TryParse(trimmed.Substring(8).Trim().Replace(",", "."), NumberStyles.Float, CultureInfo.InvariantCulture, genThAus)
                If trimmed.StartsWith("$_UKal1:") Then Double.TryParse(trimmed.Substring(8).Trim().Replace(",", "."), NumberStyles.Float, CultureInfo.InvariantCulture, genUKal1)
                If trimmed.StartsWith("$_UKal2:") Then
                    Dim val As String = trimmed.Substring(8).Trim().Replace(",", ".")
                    If val.Contains("/") Then
                        Dim parts() As String = val.Split("/"c)
                        Double.TryParse(parts(0), NumberStyles.Float, CultureInfo.InvariantCulture, genUKal2)
                        Double.TryParse(parts(1), NumberStyles.Float, CultureInfo.InvariantCulture, genUKal2Divisor)
                    Else
                        Double.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, genUKal2)
                    End If
                End If
                If trimmed.StartsWith("$_L_STB:") Then
                    Dim val As String = trimmed.Substring(8).Trim().Replace(",", ".")
                    Dim length As Double
                    If Double.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, length) Then genLengths.Add(length)
                End If
            Next

            If genLengths.Count = 0 Then
                MessageBox.Show("No calibrated lengths found.", "Parse Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            ' If only one date (calibration), assume 2-year validity
            If datumCount = 1 Then genValidDate = genCalibDate.AddYears(2)

            genFileLoaded = True
            lblGenCalibId.Text = genKalib & "  |  " & genTypus & "  |  " & genLengths.Count & " lengths (~" & genLengths(0).ToString("F0") & "mm)"
            lblGenCalibId.ForeColor = Color.DarkBlue

            Dim daysRemaining As Integer = (genValidDate - DateTime.Now).Days
            lblGenValidity.Text = If(daysRemaining < 0, "EXPIRED!", "Valid: " & daysRemaining & " days")
            lblGenValidity.ForeColor = If(daysRemaining < 0, Color.Red, If(daysRemaining < 90, Color.OrangeRed, Color.DarkGreen))

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnGenGenerate_Click(sender As Object, e As EventArgs) Handles btnGenGenerate.Click
        If Not genFileLoaded Then
            MessageBox.Show("Load calibration file first.", "No Calibration", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Parse parameters
        Dim axis As String = cmbGenAxis.SelectedItem.ToString()
        Dim numPasses As Integer = 3
        Integer.TryParse(txtGenPasses.Text, numPasses)
        If numPasses < 1 Then numPasses = 1

        Dim maxErrorUm As Double = 5
        Double.TryParse(txtGenMaxError.Text.Replace(",", "."), NumberStyles.Float, CultureInfo.InvariantCulture, maxErrorUm)

        Dim reproErrorUm As Double = 3.0
        Double.TryParse(txtGenReproError.Text.Replace(",", "."), NumberStyles.Float, CultureInfo.InvariantCulture, reproErrorUm)

        ' Parse base date/time
        Dim baseDateTime As DateTime
        Dim dateTimeStr As String = txtGenDate.Text & "/" & txtGenTime.Text
        If Not DateTime.TryParseExact(dateTimeStr, "dd.MM.yyyy/HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, baseDateTime) Then
            MessageBox.Show("Invalid date/time format. Use dd.MM.yyyy and HH:mm:ss", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Ask where to save
        Dim saveDlg As New SaveFileDialog() With {
            .Filter = "DFQ Files (*.dfq)|*.dfq",
            .Title = "Save generated DFQ file",
            .FileName = "OS_" & axis & ".dfq"
        }
        If saveDlg.ShowDialog() <> DialogResult.OK Then Return

        Try
            Dim rng As New Random()
            Dim nLengths As Integer = genLengths.Count
            Dim nPositions As Integer = nLengths + 1
            Dim totalCalib As Double = genLengths.Sum()

            ' Compute ball positions for block 0 based on axis
            ' Ball-to-ball distance is always ~1000mm (physical bar length)
            Dim b1x, b1y, b1z, b2x, b2y, b2z As Double
            Dim barLen As Double = 1000.0

            Select Case axis
                Case "X"
                    ' Bar along X axis: azimuth ~0°, elevation ~0°
                    b1x = -500 : b1y = -800 : b1z = -1200
                    b2x = b1x + barLen : b2y = b1y + rng.NextDouble() * 5 - 2.5 : b2z = b1z + rng.NextDouble() * 2 - 1
                Case "Y"
                    ' Bar along Y axis: azimuth ~270°, elevation ~0°
                    b1x = -1200 : b1y = 1200 : b1z = -1500
                    b2x = b1x + rng.NextDouble() * 5 - 2.5 : b2y = b1y - barLen : b2z = b1z + rng.NextDouble() * 2 - 1
                Case Else ' Z
                    ' Bar along Z axis: elevation ~90°
                    b1x = -2400 : b1y = 1000 : b1z = -1550
                    b2x = b1x + rng.NextDouble() * 15 - 7.5 : b2y = b1y + rng.NextDouble() * 10 - 5 : b2z = b1z + barLen
            End Select

            ' Build DFQ content
            Dim sb As New System.Text.StringBuilder()

            ' Header - K1001 = values per pass + 2 (for Block 0's two ball centers)
            Dim totalValues As Integer = nPositions * 3
            sb.AppendLine("K0100 6")
            sb.AppendLine("K1001 " & (totalValues + 2).ToString())
            sb.AppendLine("K1002 " & txtGenBarName.Text)
            Dim charNames() As String = {"WCheck1_x", "WCheck1_y", "WCheck1_z", "WCheck2_x", "WCheck2_y", "WCheck2_z"}
            For i As Integer = 1 To 6
                sb.AppendLine("K2001/" & i & " " & charNames(i - 1))
                sb.AppendLine("K2002/" & i & " " & charNames(i - 1))
                sb.AppendLine("K2022/" & i & " 6")
            Next

            ' Block 0: absolute ball positions
            Dim block0Time As String = baseDateTime.ToString("dd.MM.yyyy/HH:mm:ss")
            Dim block0Vals() As Double = {b1x, b1y, b1z, b2x, b2y, b2z}
            For i As Integer = 1 To 6
                sb.AppendLine("K0001/" & i & " " & block0Vals(i - 1).ToString("F6"))
                sb.AppendLine("K0002/" & i & " 0")
                sb.AppendLine("K0004/" & i & " " & block0Time)
            Next

            ' === GENERATE DEVIATIONS ===
            ' Step 1: base deviation per distance = random ±maxError µm
            Dim maxErrorMm As Double = maxErrorUm / 1000.0
            Dim reproMm As Double = reproErrorUm / 1000.0
            Dim baseDeviations(nLengths - 1) As Double
            For i As Integer = 0 To nLengths - 1
                baseDeviations(i) = (rng.NextDouble() * 2 - 1) * maxErrorMm
            Next

            ' Step 2: generate each pass = base + random repro noise per step
            ' === WRITE PASSES TO FILE ===
            For p As Integer = 0 To numPasses - 1
                Dim passTime As DateTime = baseDateTime.AddMinutes(3 + p * 3)
                Dim passTimeStr As String = passTime.ToString("dd.MM.yyyy/HH:mm:ss")

                Dim cumPos As Double = rng.NextDouble() * 0.0002 - 0.0001 ' near zero start

                Dim idx As Integer = 1
                ' Position 0
                sb.AppendLine("K0001/" & idx & " " & cumPos.ToString("F6"))
                sb.AppendLine("K0002/" & idx & " 0")
                sb.AppendLine("K0004/" & idx & " " & passTimeStr)
                idx += 1
                sb.AppendLine("K0001/" & idx & " " & (rng.NextDouble() * 0.002 - 0.001).ToString("F6"))
                sb.AppendLine("K0002/" & idx & " 0")
                sb.AppendLine("K0004/" & idx & " " & passTimeStr)
                idx += 1
                sb.AppendLine("K0001/" & idx & " " & (rng.NextDouble() * 0.002 - 0.001).ToString("F6"))
                sb.AppendLine("K0002/" & idx & " 0")
                sb.AppendLine("K0004/" & idx & " " & passTimeStr)
                idx += 1

                ' Positions 1 to nLengths
                For i As Integer = 0 To nLengths - 1
                    ' Each step: calibrated length + base deviation + repro noise
                    cumPos += genLengths(i) + baseDeviations(i) + (rng.NextDouble() * 2 - 1) * reproMm
                    sb.AppendLine("K0001/" & idx & " " & cumPos.ToString("F6"))
                    sb.AppendLine("K0002/" & idx & " 0")
                    sb.AppendLine("K0004/" & idx & " " & passTimeStr)
                    idx += 1
                    sb.AppendLine("K0001/" & idx & " " & (rng.NextDouble() * 2 - 1).ToString("F6"))
                    sb.AppendLine("K0002/" & idx & " 0")
                    sb.AppendLine("K0004/" & idx & " " & passTimeStr)
                    idx += 1
                    sb.AppendLine("K0001/" & idx & " " & (rng.NextDouble() * 2 - 1).ToString("F6"))
                    sb.AppendLine("K0002/" & idx & " 0")
                    sb.AppendLine("K0004/" & idx & " " & passTimeStr)
                    idx += 1
                Next
            Next

            File.WriteAllText(saveDlg.FileName, sb.ToString(), System.Text.Encoding.GetEncoding("iso-8859-1"))
            lblGenStatus.Text = "Generated: " & saveDlg.FileName
            lblGenStatus.ForeColor = Color.DarkGreen

        Catch ex As Exception
            MessageBox.Show("Generation error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
