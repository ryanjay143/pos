Imports System.Windows.Forms
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.ComponentModel

Public Class FormPayment
    Inherits Form

#Region "Properties and Controls"
    Private ReadOnly totalDue As Decimal

    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(False)>
    Public Property ChangeAmount As Decimal
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(False)>
    Public Property CashTendered As Decimal

    Private TxtCash As TextBox
    Private WithEvents BtnConfirm As Button
    Private WithEvents BtnCancel As Button
#End Region

#Region "Constructor and UI Setup"
    Public Sub New(ByVal amountDue As Decimal)
        Me.totalDue = amountDue
        BuildUserInterface()
        AddHandler Me.Shown, Sub(s, e) TxtCash.Focus()
    End Sub

    Private Sub BuildUserInterface()
        ' --- Form Styling ---
        Me.Text = "Payment"
        Me.Size = New Size(420, 480)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.FormBorderStyle = FormBorderStyle.None ' Borderless para mas modern
        Me.BackColor = Color.FromArgb(240, 242, 245) ' Light gray background
        Me.Padding = New Padding(2) ' Para sa border effect

        ' Allow dragging a borderless form
        Dim drag As Boolean = False
        Dim mouseX, mouseY As Integer
        AddHandler Me.MouseDown, Sub(s, e)
                                     drag = True
                                     mouseX = Cursor.Position.X - Me.Left
                                     mouseY = Cursor.Position.Y - Me.Top
                                 End Sub
        AddHandler Me.MouseMove, Sub(s, e)
                                     If drag Then
                                         Me.Top = Cursor.Position.Y - mouseY
                                         Me.Left = Cursor.Position.X - mouseX
                                     End If
                                 End Sub
        AddHandler Me.MouseUp, Sub(s, e)
                                   drag = False
                               End Sub


        ' --- Define Colors ---
        Dim AccentColor As Color = Color.FromArgb(25, 135, 84)
        Dim DangerColor As Color = Color.FromArgb(220, 53, 69)
        Dim TextColor As Color = Color.FromArgb(52, 58, 64)
        Dim PrimaryColor As Color = Color.FromArgb(13, 110, 253)
        Dim CardBackColor As Color = Color.White

        ' --- Main Layout Panel ---
        Dim MainPanel As New Panel With {
            .Dock = DockStyle.Fill,
            .Padding = New Padding(30),
            .BackColor = CardBackColor
        }
        Me.Controls.Add(MainPanel)

        ' --- Header ---
        Dim LblTitle As New Label With {
            .Text = "TOTAL AMOUNT DUE",
            .Font = New Font("Segoe UI", 11, FontStyle.Bold),
            .ForeColor = Color.FromArgb(108, 117, 125),
            .Dock = DockStyle.Top,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Height = 35
        }
        MainPanel.Controls.Add(LblTitle)

        Dim LblAmountDue As New Label With {
            .Text = $"₱ {totalDue:N2}",
            .Font = New Font("Segoe UI Semibold", 36.0F, FontStyle.Bold),
            .ForeColor = PrimaryColor,
            .Dock = DockStyle.Top,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Height = 80
        }
        MainPanel.Controls.Add(LblAmountDue)

        ' --- Separator ---
        Dim separator As New Panel With {
            .Dock = DockStyle.Top,
            .Height = 25
        }
        MainPanel.Controls.Add(separator)

        ' --- Cash Tendered Prompt ---
        Dim LblCashPrompt As New Label With {
            .Text = "Cash Tendered",
            .Font = New Font("Segoe UI", 12, FontStyle.Bold),
            .ForeColor = TextColor,
            .Dock = DockStyle.Top,
            .TextAlign = ContentAlignment.MiddleLeft,
            .Height = 40
        }
        MainPanel.Controls.Add(LblCashPrompt)

        ' --- Cash TextBox ---
        TxtCash = New TextBox With {
            .Font = New Font("Segoe UI", 24),
            .Dock = DockStyle.Top,
            .Height = 60,
            .TextAlign = HorizontalAlignment.Center,
            .BackColor = Color.FromArgb(248, 249, 250),
            .ForeColor = TextColor,
            .BorderStyle = BorderStyle.FixedSingle
        }
        AddHandler TxtCash.KeyDown, AddressOf TxtCash_KeyDown
        MainPanel.Controls.Add(TxtCash)

        ' --- Buttons ---
        BtnConfirm = New Button With {
            .Text = "✓ Confirm Payment",
            .Font = New Font("Segoe UI", 12, FontStyle.Bold),
            .BackColor = AccentColor,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand,
            .Dock = DockStyle.Bottom,
            .Height = 55
        }
        BtnConfirm.FlatAppearance.BorderSize = 0
        AddHandler BtnConfirm.MouseEnter, Sub(s, ev) BtnConfirm.BackColor = Color.FromArgb(21, 115, 71)
        AddHandler BtnConfirm.MouseLeave, Sub(s, ev) BtnConfirm.BackColor = AccentColor
        MainPanel.Controls.Add(BtnConfirm)

        ' Spacer between buttons
        Dim btnSpacer As New Panel With {
            .Dock = DockStyle.Bottom,
            .Height = 15
        }
        MainPanel.Controls.Add(btnSpacer)

        BtnCancel = New Button With {
            .Text = "✕ Cancel",
            .Font = New Font("Segoe UI", 10, FontStyle.Bold),
            .BackColor = Color.Transparent,
            .ForeColor = Color.FromArgb(108, 117, 125),
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand,
            .Dock = DockStyle.Bottom,
            .Height = 45
        }
        BtnCancel.FlatAppearance.BorderSize = 0
        AddHandler BtnCancel.MouseEnter, Sub(s, ev) BtnCancel.ForeColor = DangerColor
        AddHandler BtnCancel.MouseLeave, Sub(s, ev) BtnCancel.ForeColor = Color.FromArgb(108, 117, 125)
        MainPanel.Controls.Add(BtnCancel)

        Me.AcceptButton = BtnConfirm
        Me.CancelButton = BtnCancel
    End Sub

#End Region

#Region "Event Handlers"
    Private Sub BtnConfirm_Click(sender As Object, e As EventArgs) Handles BtnConfirm.Click
        ConfirmPayment(TxtCash.Text)
    End Sub

    Private Sub BtnCancel_Click(sender As Object, e As EventArgs) Handles BtnCancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub ConfirmPayment(ByVal cashInput As String)
        Dim cashTenderedValue As Decimal
        If Not Decimal.TryParse(cashInput, cashTenderedValue) Then
            MessageBox.Show("Please enter a valid numeric amount.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If cashTenderedValue < totalDue Then
            MessageBox.Show("Insufficient amount. The cash tendered is less than the total due.", "Payment Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Me.CashTendered = cashTenderedValue
        Me.ChangeAmount = cashTenderedValue - totalDue
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub TxtCash_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            BtnConfirm.PerformClick()
            e.SuppressKeyPress = True
        End If
    End Sub
#End Region

End Class