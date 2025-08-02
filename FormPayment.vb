Imports Microsoft.VisualBasic

Imports System.Windows.Forms

Public Class FormPayment

    Private ReadOnly totalDue As Decimal
    Public Property ChangeAmount As Decimal

    Public Sub New(ByVal amountDue As Decimal)
        ' GI-AYO NAKO: Gitanggal ang "InitializeComponent()" dinhi.
        ' Dili ni kinahanglan kung kita mismo ang maghimo sa tanang controls (buttons, labels, etc.) pinaagi sa code.
        Me.totalDue = amountDue
    End Sub

    Private Sub FormPayment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "Payment"
        Me.Size = New System.Drawing.Size(400, 300)
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.StartPosition = FormStartPosition.CenterParent
        Me.ControlBox = False

        Dim LblAmountDue As New Label With {
            .Text = $"Total Amount Due: {totalDue:C}",
            .Font = New Font("Arial", 14, FontStyle.Bold),
            .Location = New Point(20, 20),
            .AutoSize = True
        }

        Dim LblCash As New Label With {
            .Text = "Cash Tendered:",
            .Font = New Font("Segoe UI", 10),
            .Location = New Point(20, 70),
            .AutoSize = True
        }

        Dim TxtCash As New TextBox With {
            .Name = "TxtCash", ' Gidugangan nako ug Ngalan para dali pangitaon
            .Font = New Font("Arial", 18, FontStyle.Bold),
            .Location = New Point(20, 95),
            .Size = New Size(340, 40)
        }
        AddHandler TxtCash.KeyDown, AddressOf TxtCash_KeyDown

        Dim BtnConfirm As New Button With {
            .Text = "Confirm Payment",
            .Font = New Font("Segoe UI", 10, FontStyle.Bold),
            .Location = New Point(20, 150),
            .Size = New Size(340, 50),
            .BackColor = Color.ForestGreen,
            .ForeColor = Color.White
        }
        ' I-link ang Click event sa usa ka Lahi nga Sub para mas limpyo tan-awon
        AddHandler BtnConfirm.Click, AddressOf BtnConfirm_Click

        Dim BtnCancel As New Button With {
            .Text = "Cancel",
            .Font = New Font("Segoe UI", 10),
            .Location = New Point(20, 210),
            .Size = New Size(100, 30)
        }
        AddHandler BtnCancel.Click, Sub(s, ev)
                                        Me.DialogResult = DialogResult.Cancel
                                        Me.Close()
                                    End Sub

        Me.Controls.Add(LblAmountDue)
        Me.Controls.Add(LblCash)
        Me.Controls.Add(TxtCash)
        Me.Controls.Add(BtnConfirm)
        Me.Controls.Add(BtnCancel)

        TxtCash.Focus()
    End Sub

    ' Event handler para sa Confirm Button
    Private Sub BtnConfirm_Click(sender As Object, e As EventArgs)
        ' Pangitaon ang TextBox sa form pinaagi sa iyang ngalan
        Dim TxtCash As TextBox = CType(Me.Controls("TxtCash"), TextBox)
        ConfirmPayment(TxtCash.Text)
    End Sub

    Private Sub ConfirmPayment(ByVal cashInput As String)
        Dim cashTendered As Decimal
        If Not Decimal.TryParse(cashInput, cashTendered) Then
            MessageBox.Show("Please enter a valid amount.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If cashTendered < totalDue Then
            MessageBox.Show("Insufficient payment!", "Payment Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Me.ChangeAmount = cashTendered - totalDue
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub TxtCash_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            ConfirmPayment(CType(sender, TextBox).Text)
            e.SuppressKeyPress = True
        End If
    End Sub

End Class
