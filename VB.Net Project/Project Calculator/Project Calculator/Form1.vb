
Imports System.Security.Cryptography
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports Microsoft.VisualBasic.Logging
Imports System.Globalization
Imports System.Data

Public Class Form1
    Dim enterFirstValue, enterSecondValue As Double
    Dim op As String
    Dim q As Integer
    Private memoryValue As Double = 0
    Private firstOperand As Double
    Private operation As String
    Private lastOperationPerformed As String = ""
    Private newInput As Boolean = True
    Private lastAnswer As Double = 0
    Private historyList As New List(Of String)
    Private replayIndex As Integer = -1
    Private lastResult As Double = 0
    Private lastOperator As String = ""



    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.Width = 500
        Me.Height = 680
        TxbResults.Width = 365
        Me.KeyPreview = True
        TxbResults.Text = ""

        ToolTip1.SetToolTip(Btn0, "Number 0")
        ToolTip1.SetToolTip(Btn1, "Number 1")
        ToolTip1.SetToolTip(Btn2, "Number 2")
        ToolTip1.SetToolTip(Btn3, "Number 3")
        ToolTip1.SetToolTip(Btn4, "Number 4")
        ToolTip1.SetToolTip(Btn5, "Number 5")
        ToolTip1.SetToolTip(Btn6, "Number 6")
        ToolTip1.SetToolTip(Btn7, "Number 7")
        ToolTip1.SetToolTip(Btn8, "Number 8")
        ToolTip1.SetToolTip(Btn9, "Number 9")

        ToolTip1.SetToolTip(BtnAddition, "Add (+)")
        ToolTip1.SetToolTip(BtnSubstraction, "Subtract (-)")
        ToolTip1.SetToolTip(BtnMultiply, "Multiply (*)")
        ToolTip1.SetToolTip(BtnDevision, "Divide (/)")
        ToolTip1.SetToolTip(BtnMod, "Modulus (%)")
        ToolTip1.SetToolTip(BtnExp, "Exponentiation")

        ToolTip1.SetToolTip(BtnEquals, "Calculate Result (=)")
        ToolTip1.SetToolTip(BtnDot, "Decimal Point")

        ToolTip1.SetToolTip(BtnAC, "All Clear")
        ToolTip1.SetToolTip(BtnC, "Clear Current Entry")
        ToolTip1.SetToolTip(BtnBS, "Backspace")

        ToolTip1.SetToolTip(BtnSqrt, "Square Root")
        ToolTip1.SetToolTip(BtnX2, "Square")
        ToolTip1.SetToolTip(BtnX3, "Cube")
        ToolTip1.SetToolTip(BtnXY, "Power (x^y)")

        ToolTip1.SetToolTip(BtnSin, "Sine")
        ToolTip1.SetToolTip(BtnCos, "Cosine")
        ToolTip1.SetToolTip(BtnTan, "Tangent")
        ToolTip1.SetToolTip(BtnSec, "Secant")
        ToolTip1.SetToolTip(BtnCosec, "Cosecant")
        ToolTip1.SetToolTip(BtnCot, "Cotangent")
        ToolTip1.SetToolTip(BtnReplay, "History")

        ToolTip1.SetToolTip(BtnMC, "Memory Clear ")
        ToolTip1.SetToolTip(BtnMR, "Memory Recall")
        ToolTip1.SetToolTip(BtnMplus, "Memory Add")
        ToolTip1.SetToolTip(BtnMsub, "Memory Subtract")

        ToolTip1.SetToolTip(BtnAns, "Last Answer")
        ToolTip1.SetToolTip(BtnLog, "Logarithm ")
        ToolTip1.SetToolTip(BtnDec, "Decimal")
        ToolTip1.SetToolTip(BtnOct, "Octal")
        ToolTip1.SetToolTip(BtnPie, "Pi (π)")
        ToolTip1.SetToolTip(BtnExp, "Exponential")
        ToolTip1.SetToolTip(BtnX, "Reciprocal")
        ToolTip1.SetToolTip(BtnX2, "Square ")
        ToolTip1.SetToolTip(BtnFactorial, "Factorial")
        ToolTip1.SetToolTip(BtnHex, "Hexadecimal")
        ToolTip1.SetToolTip(BtnBin, "Binary")
        ToolTip1.SetToolTip(BtnPercentage, "Percentage")
        ToolTip1.SetToolTip(BtnInX, "Natural Logarithm")
        ToolTip1.SetToolTip(BtnLogB, "Logarithm Base")
        ToolTip1.SetToolTip(BtnSD, "Scientific Notation")
        ToolTip1.SetToolTip(BtnOpenBracket, "Open Bracket")
        ToolTip1.SetToolTip(BtnCloseBracket, "Close Bracket")



    End Sub

    Private Sub Form1_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        TxbResults.Focus()

        Select Case e.KeyCode
            Case Keys.D0, Keys.NumPad0
                Btn0.PerformClick()
            Case Keys.D1, Keys.NumPad1
                Btn1.PerformClick()
            Case Keys.D2, Keys.NumPad2
                Btn2.PerformClick()
            Case Keys.D3, Keys.NumPad3
                Btn3.PerformClick()
            Case Keys.D4, Keys.NumPad4
                Btn4.PerformClick()
            Case Keys.D5, Keys.NumPad5
                Btn5.PerformClick()
            Case Keys.D6, Keys.NumPad6
                Btn6.PerformClick()
            Case Keys.D7, Keys.NumPad7
                Btn7.PerformClick()
            Case Keys.D8, Keys.NumPad8
                Btn8.PerformClick()
            Case Keys.D9, Keys.NumPad9
                Btn9.PerformClick()
            Case Keys.Add
                BtnAddition.PerformClick()
            Case Keys.Subtract
                BtnSubstraction.PerformClick()
            Case Keys.Multiply
                BtnMultiply.PerformClick()
            Case Keys.Divide
                BtnDevision.PerformClick()
            Case Keys.Enter
                BtnEquals.PerformClick()
            Case Keys.Back
                BtnBS.PerformClick()
            Case Keys.Delete
                BtnC.PerformClick()
            Case Keys.Decimal, Keys.OemPeriod
                BtnDot.PerformClick()
        End Select



    End Sub


    Private Sub StandardToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles StandardToolStripMenuItem.Click
        Form1_Load(sender, e)
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Dim iQuit As DialogResult
        iQuit = MessageBox.Show("Confirm if you want to exit", "Scientific Calculator", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If iQuit = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Private Sub Btn0_Click(sender As Object, e As EventArgs) Handles Btn0.Click
        If TxbResults.Text = "0" Or newInput Then
            TxbResults.Text = "0"

        Else
            TxbResults.Text &= "0"
        End If
        newInput = False
    End Sub

    Private Sub Btn1_Click(sender As Object, e As EventArgs) Handles Btn1.Click

        If TxbResults.Text = "0" Or newInput Then
            TxbResults.Text = "1"
        Else
            TxbResults.Text &= +"1"
        End If
        newInput = False
    End Sub

    Private Sub Btn2_Click(sender As Object, e As EventArgs) Handles Btn2.Click

        If TxbResults.Text = "0" Or newInput Then
            TxbResults.Text = "2"
        Else
            TxbResults.Text &= +"2"
        End If
        newInput = False
    End Sub

    Private Sub Btn3_Click(sender As Object, e As EventArgs) Handles Btn3.Click

        If TxbResults.Text = "0" Or newInput Then
            TxbResults.Text = "3"
        Else
            TxbResults.Text &= +"3"
        End If

        newInput = False
    End Sub

    Private Sub Btn4_Click(sender As Object, e As EventArgs) Handles Btn4.Click

        If TxbResults.Text = "0" Or newInput Then
            TxbResults.Text = "4"
        Else
            TxbResults.Text &= +"4"
        End If

        newInput = False
    End Sub

    Private Sub Btn5_Click(sender As Object, e As EventArgs) Handles Btn5.Click

        If TxbResults.Text = "0" Or newInput Then
            TxbResults.Text = "5"
        Else
            TxbResults.Text &= +"5"
        End If

        newInput = False
    End Sub

    Private Sub Btn6_Click(sender As Object, e As EventArgs) Handles Btn6.Click

        If TxbResults.Text = "0" Or newInput Then
            TxbResults.Text = "6"
        Else
            TxbResults.Text &= +"6"
        End If

        newInput = False
    End Sub

    Private Sub Btn7_Click(sender As Object, e As EventArgs) Handles Btn7.Click
        If TxbResults.Text = "0" Or newInput Then
            TxbResults.Text = "7"
        Else
            TxbResults.Text &= +"7"
        End If

        newInput = False
    End Sub

    Private Sub Btn8_Click(sender As Object, e As EventArgs) Handles Btn8.Click

        If TxbResults.Text = "0" Or newInput Then
            TxbResults.Text = "8"
        Else
            TxbResults.Text &= +"8"
        End If

        newInput = False
    End Sub

    Private Sub Btn9_Click(sender As Object, e As EventArgs) Handles Btn9.Click
        If TxbResults.Text = "0" Or newInput Then
            TxbResults.Text = "9"
        Else
            TxbResults.Text &= +"9"
        End If

        newInput = False

    End Sub


    Private Sub BtnAddition_Click(sender As Object, e As EventArgs) Handles BtnAddition.Click
        If Double.TryParse(TxbResults.Text, enterFirstValue) Then
            op = "+"
            newInput = True
            lastOperator = op
            lastResult = enterFirstValue
            TxbResults.Text = enterFirstValue.ToString() & " " & op
        End If
    End Sub

    Private Sub BtnSubstraction_Click(sender As Object, e As EventArgs) Handles BtnSubstraction.Click


        If TxbResults.Text = "0" Or TxbResults.Text = "" Or newInput Then
            TxbResults.Text = "-"
            newInput = False
            Return
        End If


        If TxbResults.Text = "-" Then
            TxbResults.Text = "0"
            Return
        End If


        If Double.TryParse(TxbResults.Text, enterFirstValue) Then
            op = "-"
            newInput = True
            lastOperator = op
            lastResult = enterFirstValue
            TxbResults.Text = enterFirstValue.ToString() & " " & op
        End If
    End Sub



    Private Sub BtnMultiply_Click(sender As Object, e As EventArgs) Handles BtnMultiply.Click
        If Double.TryParse(TxbResults.Text, enterFirstValue) Then
            op = "*"
            newInput = True
            lastOperator = op
            lastResult = enterFirstValue
            TxbResults.Text = enterFirstValue.ToString() & " " & op
        End If
    End Sub

    Private Sub BtnDevision_Click(sender As Object, e As EventArgs) Handles BtnDevision.Click
        If Double.TryParse(TxbResults.Text, enterFirstValue) Then
            op = "/"
            newInput = True
            lastOperator = op
            lastResult = enterFirstValue
            TxbResults.Text = enterFirstValue.ToString() & " " & op
        End If
    End Sub

    Private Sub BtnMod_Click(sender As Object, e As EventArgs) Handles BtnMod.Click
        If Double.TryParse(TxbResults.Text, enterFirstValue) Then
            op = "Mod"
            newInput = True
            lastOperator = op
            lastResult = enterFirstValue
            TxbResults.Text = enterFirstValue.ToString() & " " & op
        End If
    End Sub

    Private Sub BtnExp_Click(sender As Object, e As EventArgs) Handles BtnExp.Click
        If Double.TryParse(TxbResults.Text, enterFirstValue) Then
            op = "Exp"
            newInput = True
            lastOperator = op
            lastResult = enterFirstValue
            TxbResults.Text = enterFirstValue.ToString() & " " & op
        End If
    End Sub


    Private Sub BtnDot_Click(sender As Object, e As EventArgs) Handles BtnDot.Click
        If newInput Then
            TxbResults.Text = "0."
            newInput = False
        ElseIf TxbResults.Text = "-" Then
            TxbResults.Text = "-0."
        ElseIf Not TxbResults.Text.Contains(".") Then
            TxbResults.Text &= "."
        End If
    End Sub


    Private Sub BtnBS_Click(sender As Object, e As EventArgs) Handles BtnBS.Click
        If TxbResults.Text.Length > 0 Then
            TxbResults.Text = TxbResults.Text.Remove(TxbResults.Text.Length - 1, 1)
        End If
        If TxbResults.Text = "" Then
            TxbResults.Text = "0"
        End If
    End Sub

    Private Sub BtnC_Click(sender As Object, e As EventArgs) Handles BtnC.Click
        TxbResults.Text = "0"
        newInput = True
    End Sub

    Private Sub BtnAC_Click(sender As Object, e As EventArgs) Handles BtnAC.Click
        TxbResults.Text = "0"
        enterFirstValue = 0
        enterSecondValue = 0
        op = ""
        newInput = True
        lastAnswer = 0
        lastResult = 0
        lastOperator = ""
    End Sub

    Private Sub BtnEquals_Click(sender As Object, e As EventArgs) Handles BtnEquals.Click
        If op = "" And lastOperator = "" Then Exit Sub

        enterSecondValue = Double.Parse(TxbResults.Text)

        Try
            Dim currentOp As String = If(op <> "", op, lastOperator)
            Dim currentFirstValue As Double = If(op <> "", enterFirstValue, lastResult)

            Dim displayParts() As String = TxbResults.Text.Split(New Char() {" "c}, StringSplitOptions.RemoveEmptyEntries)
            If displayParts.Length < 2 OrElse Not Double.TryParse(displayParts(1), enterSecondValue) Then
                If Not Double.TryParse(TxbResults.Text, enterSecondValue) Then
                    TxbResults.Text = "Error!"
                    Return
                End If
            End If

            Dim result As Double = 0
            Dim expression As String = $"{currentFirstValue} {currentOp} {enterSecondValue}"

            Select Case currentOp
                Case "+"
                    result = currentFirstValue + enterSecondValue
                Case "-"
                    result = currentFirstValue - enterSecondValue
                Case "*"
                    result = currentFirstValue * enterSecondValue
                Case "/"
                    If enterSecondValue = 0 Then
                        TxbResults.Text = "Error! Division by zero"
                        Return
                    Else
                        result = currentFirstValue / enterSecondValue
                    End If
                Case "Mod"
                    result = currentFirstValue Mod enterSecondValue
                Case "Exp"
                    result = Math.Pow(currentFirstValue, enterSecondValue)
                Case Else
                    TxbResults.Text = "Invalid operation!"
                    Return
            End Select

            TxbResults.Text = $"{currentFirstValue}{currentOp}{enterSecondValue}={result}"

            lastAnswer = result
            lastResult = result
            historyList.Add($"{expression} = {result}")
            replayIndex = historyList.Count - 1
            newInput = True

        Catch ex As Exception
            TxbResults.Text = "Error! " & ex.Message
        End Try
    End Sub

    Private Sub BtnSqrt_Click(sender As Object, e As EventArgs) Handles BtnSqrt.Click
        Try
            Dim number As Double = Convert.ToDouble(TxbResults.Text)

            If number < 0 Then
                TxbResults.Text = "Error!"
            Else
                Dim result As Double = Math.Sqrt(number)
                TxbResults.Text = result.ToString()
            End If

        Catch ex As Exception
            TxbResults.Text = "Error! "
        End Try
    End Sub

    Private Sub BtnX2_Click(sender As Object, e As EventArgs) Handles BtnX2.Click
        Try
            Dim num As Double = Double.Parse(TxbResults.Text)
            TxbResults.Text = $"({num})²={num * num}"
            historyList.Add($"{num}² = {num * num}")
        Catch ex As Exception
            TxbResults.Text = "Error!"
        End Try
    End Sub

    Private Sub BtnX3_Click(sender As Object, e As EventArgs) Handles BtnX3.Click
        Try
            Dim num As Double = Double.Parse(TxbResults.Text)
            TxbResults.Text = $"({num})³={num * num * num}"
            historyList.Add($"{num}³ = {num * num * num}")
        Catch ex As Exception
            TxbResults.Text = "Error!"
        End Try
    End Sub

    Private Sub BtnXY_Click(sender As Object, e As EventArgs) Handles BtnXY.Click
        Try
            Dim x As Double = Double.Parse(TxbResults.Text)
            Dim y As Double = Double.Parse(InputBox("Enter exponent:", "Power"))
            TxbResults.Text = $"({x})^{y}={Math.Pow(x, y)}"
            historyList.Add($"{x}^{y} = {Math.Pow(x, y)}")
        Catch ex As Exception
            TxbResults.Text = "Error!"
        End Try
    End Sub

    Private Sub BtnSin_Click(sender As Object, e As EventArgs) Handles BtnSin.Click
        Try
            Dim angle As Double = Double.Parse(TxbResults.Text)
            TxbResults.Text = $"sin({angle}°)={Math.Sin(angle * Math.PI / 180)}"
            historyList.Add($"sin({angle}°) = {Math.Sin(angle * Math.PI / 180)}")
        Catch ex As Exception
            TxbResults.Text = "Error!"
        End Try
    End Sub

    Private Sub BtnCos_Click(sender As Object, e As EventArgs) Handles BtnCos.Click
        Try
            Dim angle As Double = Double.Parse(TxbResults.Text)
            TxbResults.Text = $"cos({angle}°)={Math.Cos(angle * Math.PI / 180)}"
            historyList.Add($"cos({angle}°) = {Math.Cos(angle * Math.PI / 180)}")
        Catch ex As Exception
            TxbResults.Text = "Error!"
        End Try
    End Sub

    Private Sub BtnTan_Click(sender As Object, e As EventArgs) Handles BtnTan.Click
        Try
            Dim angle As Double = Double.Parse(TxbResults.Text)
            TxbResults.Text = $"tan({angle}°)={Math.Tan(angle * Math.PI / 180)}"
            historyList.Add($"tan({angle}°) = {Math.Tan(angle * Math.PI / 180)}")
        Catch ex As Exception
            TxbResults.Text = "Error!"
        End Try
    End Sub

    Private Sub BtnSec_Click(sender As Object, e As EventArgs) Handles BtnSec.Click
        Try
            Dim angle As Double = Double.Parse(TxbResults.Text)
            Dim cosine As Double = Math.Cos(angle * Math.PI / 180)
            If cosine = 0 Then
                TxbResults.Text = "Undefined"
            Else
                TxbResults.Text = $"sec({angle}°)={1 / cosine}"
                historyList.Add($"sec({angle}°) = {1 / cosine}")
            End If
        Catch ex As Exception
            TxbResults.Text = "Error!"
        End Try
    End Sub

    Private Sub BtnCosec_Click(sender As Object, e As EventArgs) Handles BtnCosec.Click
        Try
            Dim angle As Double = Double.Parse(TxbResults.Text)
            Dim sine As Double = Math.Sin(angle * Math.PI / 180)
            If sine = 0 Then
                TxbResults.Text = "Undefined"
            Else
                TxbResults.Text = $"csc({angle}°)={1 / sine}"
                historyList.Add($"csc({angle}°) = {1 / sine}")
            End If
        Catch ex As Exception
            TxbResults.Text = "Error!"
        End Try
    End Sub

    Private Sub BtnCot_Click(sender As Object, e As EventArgs) Handles BtnCot.Click
        Try
            Dim angle As Double = Double.Parse(TxbResults.Text)
            Dim tangent As Double = Math.Tan(angle * Math.PI / 180)
            If tangent = 0 Then
                TxbResults.Text = "Undefined"
            Else
                TxbResults.Text = $"cot({angle}°)={1 / tangent}"
                historyList.Add($"cot({angle}°) = {1 / tangent}")
            End If
        Catch ex As Exception
            TxbResults.Text = "Error!"
        End Try
    End Sub

    Private Sub BtnLog_Click(sender As Object, e As EventArgs) Handles BtnLog.Click
        Try
            Dim num As Double = Double.Parse(TxbResults.Text)
            If num <= 0 Then
                TxbResults.Text = "Error!"
            Else
                TxbResults.Text = $"log({num})={Math.Log10(num)}"
                historyList.Add($"log({num}) = {Math.Log10(num)}")
            End If
        Catch ex As Exception
            TxbResults.Text = "Error!"
        End Try
    End Sub

    Private Sub BtnInX_Click(sender As Object, e As EventArgs) Handles BtnInX.Click
        Try
            Dim num As Double = Double.Parse(TxbResults.Text)
            If num <= 0 Then
                TxbResults.Text = "Error!"
            Else
                TxbResults.Text = $"ln({num})={Math.Log(num)}"
                historyList.Add($"ln({num}) = {Math.Log(num)}")
            End If
        Catch ex As Exception
            TxbResults.Text = "Error!"
        End Try
    End Sub

    Private Sub BtnLogB_Click(sender As Object, e As EventArgs) Handles BtnLogB.Click
        Try
            Dim x As Double = Double.Parse(TxbResults.Text)
            Dim base As Double = Double.Parse(InputBox("Enter the base for the logarithm:", "Logarithm Base"))
            If x <= 0 Or base <= 0 Or base = 1 Then
                TxbResults.Text = "Error!"
            Else
                TxbResults.Text = $"log{base}({x})={Math.Log(x) / Math.Log(base)}"
                historyList.Add($"log{base}({x}) = {Math.Log(x) / Math.Log(base)}")
            End If
        Catch ex As Exception
            TxbResults.Text = "Error!"
        End Try
    End Sub

    Private Sub BtnFactorial_Click(sender As Object, e As EventArgs) Handles BtnFactorial.Click
        Try
            Dim n As Integer = Integer.Parse(TxbResults.Text)
            If n < 0 Then
                TxbResults.Text = "Error!"
            Else
                Dim result As Long = 1
                For i As Integer = 2 To n
                    result *= i
                Next
                TxbResults.Text = $"({n})!={result}"
                historyList.Add($"{n}! = {result}")
            End If
        Catch ex As Exception
            TxbResults.Text = "Error!"
        End Try
    End Sub

    Private Sub BtnPie_Click(sender As Object, e As EventArgs) Handles BtnPie.Click
        TxbResults.Text = Math.PI.ToString()
    End Sub

    Private Sub BtnEX_Click(sender As Object, e As EventArgs) Handles BtnEX.Click
        Try
            Dim x As Double = Double.Parse(TxbResults.Text)
            TxbResults.Text = $"e^({x})={Math.Exp(x)}"
            historyList.Add($"e^{x} = {Math.Exp(x)}")
        Catch ex As Exception
            TxbResults.Text = "Error!"
        End Try
    End Sub

    Private Sub BtnX10x_Click(sender As Object, e As EventArgs) Handles BtnX10x.Click
        Try
            Dim x As Double = Double.Parse(TxbResults.Text)
            TxbResults.Text = $"10^({x})={Math.Pow(10, x)}"
            historyList.Add($"10^{x} = {Math.Pow(10, x)}")
        Catch ex As Exception
            TxbResults.Text = "Error!"
        End Try
    End Sub

    Private Sub BtnX_Click(sender As Object, e As EventArgs) Handles BtnX.Click
        Try
            Dim x As Double = Double.Parse(TxbResults.Text)
            If x = 0 Then
                TxbResults.Text = "Error!"
            Else
                TxbResults.Text = $"1/({x})={1 / x}"
                historyList.Add($"1/{x} = {1 / x}")
            End If
        Catch ex As Exception
            TxbResults.Text = "Error!"
        End Try
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Try
            Dim num As Double = Double.Parse(TxbResults.Text)
            TxbResults.Text = $"-({num})={-num}"
        Catch ex As Exception
            TxbResults.Text = "Error!"
        End Try
    End Sub

    Private Sub BtnPercentage_Click(sender As Object, e As EventArgs) Handles BtnPercentage.Click
        Try
            Dim num As Double = Double.Parse(TxbResults.Text)
            TxbResults.Text = $"{num}%={num / 100}"
            historyList.Add($"{num}% = {num / 100}")
        Catch ex As Exception
            TxbResults.Text = "Error!"
        End Try
    End Sub

    Private Sub BtnSD_Click(sender As Object, e As EventArgs) Handles BtnSD.Click
        Try
            Dim num As Double = Double.Parse(TxbResults.Text)
            If TxbResults.Text.Contains("E") OrElse TxbResults.Text.Contains("e") Then
                TxbResults.Text = num.ToString("F10").TrimEnd("0"c).TrimEnd("."c)
            Else
                TxbResults.Text = num.ToString("E")
            End If
        Catch ex As Exception
            TxbResults.Text = "Error!"
        End Try
    End Sub

    Private Sub BtnDec_Click(sender As Object, e As EventArgs) Handles BtnDec.Click
        Try
            Dim num As Double = Double.Parse(TxbResults.Text)
            TxbResults.Text = $"dec({num})={CInt(num)}"
        Catch ex As Exception
            TxbResults.Text = "Error!"
        End Try
    End Sub

    Private Sub BtnBin_Click(sender As Object, e As EventArgs) Handles BtnBin.Click
        Try
            Dim num As Integer = Integer.Parse(TxbResults.Text)
            TxbResults.Text = $"bin({num})={Convert.ToString(num, 2)}"
        Catch ex As Exception
            TxbResults.Text = "Error!"
        End Try
    End Sub

    Private Sub BtnOct_Click(sender As Object, e As EventArgs) Handles BtnOct.Click
        Try
            Dim num As Integer = Integer.Parse(TxbResults.Text)
            TxbResults.Text = $"oct({num})={Convert.ToString(num, 8)}"
        Catch ex As Exception
            TxbResults.Text = "Error!"
        End Try
    End Sub

    Private Sub BtnHex_Click(sender As Object, e As EventArgs) Handles BtnHex.Click
        Try
            Dim num As Integer = Integer.Parse(TxbResults.Text)
            TxbResults.Text = $"hex({num})={Convert.ToString(num, 16).ToUpper()}"
        Catch ex As Exception
            TxbResults.Text = "Error!"
        End Try
    End Sub

    Private Sub BtnMplus_Click(sender As Object, e As EventArgs) Handles BtnMplus.Click
        Try
            Dim num As Double = Double.Parse(TxbResults.Text)
            memoryValue += num
            UpdateMemoryStatus()
            TxbResults.Text = $"M+({num})={memoryValue}"
        Catch ex As Exception
            TxbResults.Text = "Error!"
        End Try
    End Sub

    Private Sub BtnMsub_Click(sender As Object, e As EventArgs) Handles BtnMsub.Click
        Try
            Dim num As Double = Double.Parse(TxbResults.Text)
            memoryValue -= num
            UpdateMemoryStatus()
            TxbResults.Text = $"M-({num})={memoryValue}"
        Catch ex As Exception
            TxbResults.Text = "Error!"
        End Try
    End Sub

    Private Sub BtnMC_Click(sender As Object, e As EventArgs) Handles BtnMC.Click
        memoryValue = 0
        UpdateMemoryStatus()
        TxbResults.Text = "Memory cleared"
    End Sub

    Private Sub BtnMR_Click(sender As Object, e As EventArgs) Handles BtnMR.Click
        TxbResults.Text = memoryValue.ToString()
    End Sub

    Private Sub UpdateMemoryStatus()
        Me.Text = "Calculator - Memory: " & memoryValue.ToString()
    End Sub

    Private Sub BtnReplay_Click(sender As Object, e As EventArgs) Handles BtnReplay.Click
        If historyList.Count = 0 Then
            TxbResults.Text = "No history available"
            Return
        End If

        If replayIndex < 0 Then replayIndex = historyList.Count - 1

        Dim entry As String = historyList(replayIndex)
        TxbResults.Text = entry

        If replayIndex > 0 Then
            replayIndex -= 1
        End If
    End Sub

    Private Sub BtnAns_Click(sender As Object, e As EventArgs) Handles BtnAns.Click
        TxbResults.Text = lastAnswer.ToString()
    End Sub

    Private Sub BtnOpenBracket_Click(sender As Object, e As EventArgs) Handles BtnOpenBracket.Click
        If TxbResults.Text = "0" Or newInput Then
            TxbResults.Text = "("
            newInput = False
        Else
            TxbResults.Text &= "("
        End If
    End Sub

    Private Sub BtnCloseBracket_Click(sender As Object, e As EventArgs) Handles BtnCloseBracket.Click
        TxbResults.Text &= ")"
    End Sub


End Class