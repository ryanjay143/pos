Imports System.Windows.Forms
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Printing

Public Class Form1

#Region "Classes and Collections"
    Public Class MenuItem
        Public Property Name As String
        Public Property Price As Decimal
        Public Property Category As String
    End Class

    Public Class OrderItem
        Public Property Name As String
        Public Property Price As Decimal
        Public Property Quantity As Integer
        Public ReadOnly Property Subtotal As Decimal
            Get
                Return Price * Quantity
            End Get
        End Property
    End Class

    Private AvailableMenuItems As New List(Of MenuItem)
    Private CurrentOrder As New List(Of OrderItem)
#End Region

#Region "Controls and Variables"
    Private MenuTabControl As New TabControl()
    Private WithEvents OrderDataGridView As New DataGridView()
    Private TotalLabel As New Label()
    Private ChangeLabel As New Label()
    Private ProcessPaymentButton As New Button()
    Private ClearButton As New Button()
    Private WithEvents PrintReceiptButton As New Button()
    Private TimeLabel As New Label()
    Private WithEvents ClockTimer As New Timer()

    Private WithEvents _printDocument As New PrintDocument()

    Private currentTotal As Decimal = 0
    Private _cashTenderedForReceipt As Decimal = 0
    Private _changeForReceipt As Decimal = 0
#End Region

#Region "Form Load and Setup"
    Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
        MyBase.OnPaintBackground(e)
        Using p As New PathGradientBrush(New Point() {
            New Point(0, 0),
            New Point(Me.Width, 0),
            New Point(0, Me.Height)
        })
            p.CenterColor = Color.FromArgb(255, 240, 240, 240)
            p.SurroundColors = New Color() {Color.FromArgb(255, 210, 220, 230), Color.FromArgb(255, 210, 220, 230), Color.FromArgb(255, 210, 220, 230)}
            e.Graphics.FillRectangle(p, Me.ClientRectangle)
        End Using
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "🍕 Supreme Pizza POS"
        Me.Size = New Size(1300, 800)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Font = New Font("Poppins", 12)
        Me.DoubleBuffered = True

        ClockTimer.Interval = 1000
        ClockTimer.Start()
        Timer_Tick(Nothing, Nothing)

        InitializeMenuItems()
        CreatePOSLayout()
        ResetForNewOrder()
    End Sub

    Private Sub CreatePOSLayout()
        Dim PrimaryColor As Color = Color.FromArgb(255, 60, 90, 150)
        Dim AccentColor As Color = Color.FromArgb(255, 80, 180, 150)
        Dim DangerColor As Color = Color.FromArgb(255, 220, 80, 80)
        Dim BackgroundColor As Color = Color.White
        Dim PrintColor As Color = Color.FromArgb(0, 123, 255)

        Dim HeaderPanel As New Panel With {
            .Dock = DockStyle.Top,
            .Height = 70,
            .BackColor = PrimaryColor,
            .Padding = New Padding(20, 0, 20, 0)
        }
        Me.Controls.Add(HeaderPanel)

        TimeLabel.Dock = DockStyle.Right
        TimeLabel.Font = New Font("Poppins", 11, FontStyle.Bold)
        TimeLabel.ForeColor = Color.White
        TimeLabel.AutoSize = False
        TimeLabel.Width = 350
        TimeLabel.TextAlign = ContentAlignment.MiddleRight
        HeaderPanel.Controls.Add(TimeLabel)

        Dim LogoLabel As New Label With {
            .Text = "🍕",
            .Font = New Font("Segoe UI Emoji", 24),
            .Dock = DockStyle.Left,
            .AutoSize = False,
            .Width = 70,
            .TextAlign = ContentAlignment.MiddleCenter
        }
        HeaderPanel.Controls.Add(LogoLabel)

        Dim TitleContainerPanel As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.Transparent
        }
        HeaderPanel.Controls.Add(TitleContainerPanel)

        Dim SubTitleLabel As New Label With {
            .Text = "Developed by: RR Web Solution",
            .Font = New Font("Poppins", 9, FontStyle.Italic),
            .ForeColor = Color.WhiteSmoke,
            .Dock = DockStyle.Top,
            .Height = 30,
            .TextAlign = ContentAlignment.BottomCenter
        }
        TitleContainerPanel.Controls.Add(SubTitleLabel)

        Dim CompanyNameLabel As New Label With {
            .Text = "SUPREME PIZZA",
            .Font = New Font("Poppins", 20, FontStyle.Bold),
            .ForeColor = Color.White,
            .Dock = DockStyle.Fill,
            .TextAlign = ContentAlignment.BottomCenter
        }
        TitleContainerPanel.Controls.Add(CompanyNameLabel)


        MenuTabControl.Dock = DockStyle.Left
        MenuTabControl.Width = 400
        MenuTabControl.Font = New Font("Poppins", 12, FontStyle.Bold)
        MenuTabControl.SizeMode = TabSizeMode.Fixed
        MenuTabControl.ItemSize = New Size(120, 45)
        Me.Controls.Add(MenuTabControl)

        Dim categories = AvailableMenuItems.Select(Function(item) item.Category).Distinct().ToList()
        For Each categoryName As String In categories
            Dim tabPage As New TabPage(categoryName)
            MenuTabControl.TabPages.Add(tabPage)

            Dim buttonPanel As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown, .Padding = New Padding(15), .AutoScroll = True, .WrapContents = False}
            tabPage.Controls.Add(buttonPanel)

            Dim itemsInCategory = AvailableMenuItems.Where(Function(item) item.Category = categoryName).ToList()
            For Each item As MenuItem In itemsInCategory
                Dim itemButton As New Button With {
                    .Text = $"{item.Name} - ₱{item.Price:N2}",
                    .Tag = item,
                    .Size = New Size(350, 70),
                    .BackColor = BackgroundColor,
                    .ForeColor = PrimaryColor,
                    .FlatStyle = FlatStyle.Flat,
                    .Font = New Font("Poppins", 12, FontStyle.Bold),
                    .Cursor = Cursors.Hand,
                    .Margin = New Padding(0, 0, 0, 10)
                }
                itemButton.FlatAppearance.BorderColor = PrimaryColor
                itemButton.FlatAppearance.BorderSize = 2
                MakeButtonModern(itemButton)
                AddHandler itemButton.MouseEnter, Sub(s, e) itemButton.BackColor = Color.FromArgb(255, 230, 240, 255)
                AddHandler itemButton.MouseLeave, Sub(s, e) itemButton.BackColor = BackgroundColor
                AddHandler itemButton.Click, AddressOf MenuItemButton_Click
                buttonPanel.Controls.Add(itemButton)
            Next
        Next

        Dim OrderPanel As New Panel With {.Dock = DockStyle.Fill, .Padding = New Padding(20, 10, 20, 20), .BackColor = Color.Transparent}
        Me.Controls.Add(OrderPanel)
        OrderPanel.BringToFront()

        Dim PaymentGroupBox As New GroupBox With {.Text = "Transaction Details", .Dock = DockStyle.Bottom, .Height = 250, .Font = New Font("Poppins", 12, FontStyle.Bold), .ForeColor = PrimaryColor, .BackColor = Color.Transparent}
        OrderPanel.Controls.Add(PaymentGroupBox)

        Dim OrderHeaderLabel As New Label With {
            .Text = "CURRENT ORDER",
            .Font = New Font("Poppins", 16, FontStyle.Bold),
            .ForeColor = PrimaryColor,
            .Dock = DockStyle.Top,
            .Height = 50,
            .TextAlign = ContentAlignment.MiddleLeft
        }
        OrderPanel.Controls.Add(OrderHeaderLabel)

        Dim GridContainerPanel As New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.Transparent,
            .Padding = New Padding(40, 0, 40, 10)
        }
        OrderPanel.Controls.Add(GridContainerPanel)
        GridContainerPanel.BringToFront()

        OrderDataGridView.Dock = DockStyle.Fill
        OrderDataGridView.AllowUserToAddRows = False
        OrderDataGridView.ReadOnly = True
        OrderDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        OrderDataGridView.Font = New Font("Poppins", 12)
        OrderDataGridView.BackgroundColor = Color.White
        OrderDataGridView.GridColor = Color.LightGray
        OrderDataGridView.ColumnHeadersDefaultCellStyle.BackColor = PrimaryColor
        OrderDataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        OrderDataGridView.ColumnHeadersDefaultCellStyle.Font = New Font("Poppins", 12, FontStyle.Bold)
        OrderDataGridView.EnableHeadersVisualStyles = False
        OrderDataGridView.DefaultCellStyle.SelectionBackColor = Color.LightSkyBlue
        OrderDataGridView.DefaultCellStyle.SelectionForeColor = Color.Black
        OrderDataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue
        OrderDataGridView.RowTemplate.Height = 40
        OrderDataGridView.ColumnHeadersHeight = 55
        GridContainerPanel.Controls.Add(OrderDataGridView)

        Dim removeButtonColumn As New DataGridViewButtonColumn() With {.Name = "LessButton", .HeaderText = "Action", .Text = "-", .UseColumnTextForButtonValue = True, .AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells, .FlatStyle = FlatStyle.Flat}
        removeButtonColumn.DefaultCellStyle.BackColor = Color.Gainsboro
        removeButtonColumn.DefaultCellStyle.ForeColor = Color.Black
        removeButtonColumn.DefaultCellStyle.SelectionBackColor = Color.Silver
        OrderDataGridView.Columns.Add(removeButtonColumn)

        TotalLabel.Dock = DockStyle.Top
        TotalLabel.TextAlign = ContentAlignment.MiddleRight
        TotalLabel.Font = New Font("Poppins", 28, FontStyle.Bold)
        TotalLabel.Padding = New Padding(0, 10, 20, 10)
        TotalLabel.Height = 70
        PaymentGroupBox.Controls.Add(TotalLabel)

        ChangeLabel.Text = "Change: ₱0.00"
        ChangeLabel.Dock = DockStyle.Top
        ChangeLabel.TextAlign = ContentAlignment.MiddleRight
        ChangeLabel.Font = New Font("Poppins", 22, FontStyle.Bold)
        ChangeLabel.ForeColor = Color.FromArgb(255, 40, 160, 100)
        ChangeLabel.Padding = New Padding(0, 0, 20, 10)
        ChangeLabel.Height = 50
        PaymentGroupBox.Controls.Add(ChangeLabel)

        ClearButton.Text = "New Order"
        ClearButton.Size = New Size(180, 65)
        ClearButton.Font = New Font("Poppins", 12, FontStyle.Bold)
        ClearButton.BackColor = DangerColor
        ClearButton.ForeColor = Color.White
        ClearButton.Location = New Point(PaymentGroupBox.Width - 210, 160)
        ClearButton.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        MakeButtonModern(ClearButton, 10)
        AddHandler ClearButton.Click, AddressOf ClearButton_Click
        PaymentGroupBox.Controls.Add(ClearButton)

        ProcessPaymentButton.Text = "Payment"
        ProcessPaymentButton.Size = New Size(180, 65)
        ProcessPaymentButton.Font = New Font("Poppins", 12, FontStyle.Bold)
        ProcessPaymentButton.BackColor = AccentColor
        ProcessPaymentButton.ForeColor = Color.White
        ProcessPaymentButton.Location = New Point(ClearButton.Left - 200, 160)
        ProcessPaymentButton.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        MakeButtonModern(ProcessPaymentButton, 10)
        AddHandler ProcessPaymentButton.Click, AddressOf ProcessPaymentButton_Click
        PaymentGroupBox.Controls.Add(ProcessPaymentButton)

        PrintReceiptButton.Text = "Print Receipt"
        PrintReceiptButton.Size = New Size(180, 65)
        PrintReceiptButton.Font = New Font("Poppins", 12, FontStyle.Bold)
        PrintReceiptButton.BackColor = PrintColor
        PrintReceiptButton.ForeColor = Color.White
        PrintReceiptButton.Location = New Point(ProcessPaymentButton.Left - 200, 160)
        PrintReceiptButton.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        PrintReceiptButton.Visible = False
        MakeButtonModern(PrintReceiptButton, 10)
        PaymentGroupBox.Controls.Add(PrintReceiptButton)
    End Sub

    Private Sub MakeButtonModern(btn As Button, Optional cornerRadius As Integer = 15)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.Region = New Region(New Rectangle(0, 0, btn.Width, btn.Height))
        AddHandler btn.Paint, Sub(s, e)
                                  e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                                  Dim path As New GraphicsPath()
                                  path.AddArc(0, 0, cornerRadius * 2, cornerRadius * 2, 180, 90)
                                  path.AddArc(btn.Width - (cornerRadius * 2), 0, cornerRadius * 2, cornerRadius * 2, 270, 90)
                                  path.AddArc(btn.Width - (cornerRadius * 2), btn.Height - (cornerRadius * 2), cornerRadius * 2, cornerRadius * 2, 0, 90)
                                  path.AddArc(0, btn.Height - (cornerRadius * 2), cornerRadius * 2, cornerRadius * 2, 90, 90)
                                  path.CloseAllFigures()
                                  btn.Region = New Region(path)
                                  Using p As New SolidBrush(btn.BackColor) : e.Graphics.FillPath(p, path) : End Using
                                  Dim sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                                  Using b As New SolidBrush(btn.ForeColor) : e.Graphics.DrawString(btn.Text, btn.Font, b, btn.ClientRectangle, sf) : End Using
                              End Sub
    End Sub

    Private Sub InitializeMenuItems()
        AvailableMenuItems.Clear()

        AvailableMenuItems.Add(New MenuItem With {.Name = "4 Cheese", .Price = 320D, .Category = "Pizza"})
        AvailableMenuItems.Add(New MenuItem With {.Name = "Pepperoni", .Price = 320D, .Category = "Pizza"})
        AvailableMenuItems.Add(New MenuItem With {.Name = "Beef & Mushroom", .Price = 320D, .Category = "Pizza"})
        AvailableMenuItems.Add(New MenuItem With {.Name = "Garlic & Shrimp", .Price = 350D, .Category = "Pizza"})
        AvailableMenuItems.Add(New MenuItem With {.Name = "Creamy Spinach Dip", .Price = 370D, .Category = "Pizza"})
        AvailableMenuItems.Add(New MenuItem With {.Name = "Chicken Alfredo", .Price = 370D, .Category = "Pizza"})
        AvailableMenuItems.Add(New MenuItem With {.Name = "Peach Mango", .Price = 400D, .Category = "Pizza"})
        AvailableMenuItems.Add(New MenuItem With {.Name = "Ham & Cheese", .Price = 250D, .Category = "Pizza"})
        AvailableMenuItems.Add(New MenuItem With {.Name = "Hawaiian", .Price = 280D, .Category = "Pizza"})
        AvailableMenuItems.Add(New MenuItem With {.Name = "Bacon", .Price = 320D, .Category = "Pizza"})
        AvailableMenuItems.Add(New MenuItem With {.Name = "Overload", .Price = 360D, .Category = "Pizza"})
        AvailableMenuItems.Add(New MenuItem With {.Name = "Spicy Hungarian Sausage", .Price = 370D, .Category = "Pizza"})
        AvailableMenuItems.Add(New MenuItem With {.Name = "Meaty Supreme", .Price = 370D, .Category = "Pizza"})
        AvailableMenuItems.Add(New MenuItem With {.Name = "2in1 / 4in1 Pizza", .Price = 420D, .Category = "Pizza"})

        AvailableMenuItems.Add(New MenuItem With {.Name = "Extra Cheese", .Price = 100D, .Category = "Pizza Extras"})
        AvailableMenuItems.Add(New MenuItem With {.Name = "Extra Toppings", .Price = 100D, .Category = "Pizza Extras"})

        AvailableMenuItems.Add(New MenuItem With {.Name = "Ramen (Mild) Dine-in", .Price = 150D, .Category = "Ramen"})
        AvailableMenuItems.Add(New MenuItem With {.Name = "Ramen (Mild) Take-out", .Price = 170D, .Category = "Ramen"})
        AvailableMenuItems.Add(New MenuItem With {.Name = "Ramen (Spicy) Dine-in", .Price = 150D, .Category = "Ramen"})
        AvailableMenuItems.Add(New MenuItem With {.Name = "Ramen (Spicy) Take-out", .Price = 170D, .Category = "Ramen"})

        AvailableMenuItems.Add(New MenuItem With {.Name = "Cheeseburger", .Price = 150D, .Category = "Burgers"})
        AvailableMenuItems.Add(New MenuItem With {.Name = "TLCr", .Price = 160D, .Category = "Burgers"})
        AvailableMenuItems.Add(New MenuItem With {.Name = "4 Cheeseburger", .Price = 180D, .Category = "Burgers"})
        AvailableMenuItems.Add(New MenuItem With {.Name = "Double Cheeseburger", .Price = 200D, .Category = "Burgers"})
    End Sub
#End Region

#Region "Event Handlers and Logic"

    Private Sub Timer_Tick(sender As Object, e As EventArgs) Handles ClockTimer.Tick
        TimeLabel.Text = DateTime.Now.ToString("MMMM dd, yyyy | hh:mm:ss tt")
    End Sub

    Private Sub OrderDataGridView_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles OrderDataGridView.CellContentClick
        If e.RowIndex < 0 Then Return
        If OrderDataGridView.Columns(e.ColumnIndex).Name = "LessButton" Then
            Dim selectedOrderItem = CurrentOrder(e.RowIndex)
            If selectedOrderItem.Quantity > 1 Then
                selectedOrderItem.Quantity -= 1
            Else
                CurrentOrder.Remove(selectedOrderItem)
            End If
            UpdateOrderTable()
            UpdateTotal()
        End If
    End Sub

    Private Sub ProcessPaymentButton_Click(sender As Object, e As EventArgs)
        If currentTotal <= 0 Then
            MessageBox.Show("Please add items to the order first.", "Empty Order", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Using paymentForm As New FormPayment(currentTotal)
            If paymentForm.ShowDialog() = DialogResult.OK Then
                _cashTenderedForReceipt = paymentForm.CashTendered
                _changeForReceipt = paymentForm.ChangeAmount
                ChangeLabel.Text = $"Change: ₱{_changeForReceipt:N2}"

                FinalizeOrder()

                Try
                    _printDocument.Print()
                Catch ex As InvalidPrinterException
                    MessageBox.Show("No printer is installed or configured. The receipt could not be printed automatically.", "Printing Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Catch ex As Exception
                    MessageBox.Show("An unexpected error occurred during printing: " & ex.Message, "Printing Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Using
    End Sub

    Private Sub MenuItemButton_Click(sender As Object, e As EventArgs)
        Dim SelectedItem As MenuItem = CType(CType(sender, Button).Tag, MenuItem)
        Dim existingItem = CurrentOrder.FirstOrDefault(Function(item) item.Name = SelectedItem.Name)
        If existingItem IsNot Nothing Then
            existingItem.Quantity += 1
        Else
            CurrentOrder.Add(New OrderItem With {.Name = SelectedItem.Name, .Price = SelectedItem.Price, .Quantity = 1})
        End If
        UpdateOrderTable()
        UpdateTotal()
    End Sub

    Private Sub FinalizeOrder()
        ProcessPaymentButton.Enabled = False
        MenuTabControl.Enabled = False
        PrintReceiptButton.Visible = True
        PrintReceiptButton.Enabled = True
    End Sub

    Private Sub ResetForNewOrder()
        CurrentOrder.Clear()
        UpdateOrderTable()
        UpdateTotal()
        ChangeLabel.Text = "Change: ₱0.00"
        ProcessPaymentButton.Enabled = False
        MenuTabControl.Enabled = True
        PrintReceiptButton.Visible = False
        _cashTenderedForReceipt = 0
        _changeForReceipt = 0
        If MenuTabControl.TabPages.Count > 0 Then MenuTabControl.SelectTab(0)
    End Sub

    Private Sub UpdateOrderTable()
        Dim firstDisplayed As Integer = OrderDataGridView.FirstDisplayedScrollingRowIndex
        Dim selectedRow As Integer = If(OrderDataGridView.SelectedRows.Count > 0, OrderDataGridView.SelectedRows(0).Index, -1)

        OrderDataGridView.DataSource = Nothing
        OrderDataGridView.DataSource = New BindingSource With {.DataSource = CurrentOrder}

        Dim pesoFormat As String = "₱#,##0.00"

        If OrderDataGridView.Columns.Contains("Price") Then
            OrderDataGridView.Columns("Price").DefaultCellStyle.Format = pesoFormat
        End If
        If OrderDataGridView.Columns.Contains("Subtotal") Then
            OrderDataGridView.Columns("Subtotal").DefaultCellStyle.Format = pesoFormat
        End If

        If OrderDataGridView.Columns.Contains("LessButton") Then
            OrderDataGridView.Columns("LessButton").DisplayIndex = 0
            OrderDataGridView.Columns("LessButton").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
        End If
        If OrderDataGridView.Columns.Contains("Quantity") Then
            OrderDataGridView.Columns("Quantity").DisplayIndex = 1
            OrderDataGridView.Columns("Quantity").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            OrderDataGridView.Columns("Quantity").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        End If
        If OrderDataGridView.Columns.Contains("Name") Then
            OrderDataGridView.Columns("Name").HeaderText = "ITEM NAME"
            OrderDataGridView.Columns("Name").DisplayIndex = 2
            OrderDataGridView.Columns("Name").AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
        End If
        If OrderDataGridView.Columns.Contains("Price") Then
            OrderDataGridView.Columns("Price").DisplayIndex = 3
            OrderDataGridView.Columns("Price").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
        End If
        If OrderDataGridView.Columns.Contains("Subtotal") Then
            OrderDataGridView.Columns("Subtotal").DisplayIndex = 4
            OrderDataGridView.Columns("Subtotal").AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
        End If

        If firstDisplayed >= 0 AndAlso firstDisplayed < OrderDataGridView.RowCount Then OrderDataGridView.FirstDisplayedScrollingRowIndex = firstDisplayed
        If selectedRow >= 0 AndAlso selectedRow < OrderDataGridView.RowCount Then OrderDataGridView.Rows(selectedRow).Selected = True
    End Sub

    Private Sub UpdateTotal()
        currentTotal = CurrentOrder.Sum(Function(item) item.Subtotal)
        TotalLabel.Text = $"TOTAL: ₱{currentTotal:N2}"
        ProcessPaymentButton.Enabled = currentTotal > 0
    End Sub

    Private Sub ClearButton_Click(sender As Object, e As EventArgs)
        ResetForNewOrder()
    End Sub

    Private Sub PrintReceiptButton_Click(sender As Object, e As EventArgs) Handles PrintReceiptButton.Click
        Try
            _printDocument.Print()
        Catch ex As InvalidPrinterException
            MessageBox.Show("No printer is installed or configured.", "Printing Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("An unexpected error occurred during printing: " & ex.Message, "Printing Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub PrintDoc_PrintPage(sender As Object, e As PrintPageEventArgs) Handles _printDocument.PrintPage
        Dim g As Graphics = e.Graphics
        Dim yPos As Single = 0
        Dim leftMargin As Single = 10
        Dim topMargin As Single = 10
        Dim lineHeigt As Single
        Dim headerFont As New Font("Poppins", 14, FontStyle.Bold)
        Dim regularFont As New Font("Poppins", 10)
        Dim boldFont As New Font("Poppins", 10, FontStyle.Bold)
        Dim smallItalicFont As New Font("Poppins", 8, FontStyle.Italic)

        lineHeigt = regularFont.GetHeight(g)
        yPos = topMargin

        g.DrawString("SUPREME PIZZA POS", headerFont, Brushes.Black, leftMargin, yPos)
        yPos += headerFont.GetHeight(g)
        g.DrawString("OFFICIAL RECEIPT", regularFont, Brushes.Black, leftMargin, yPos)
        yPos += lineHeigt

        g.DrawString(DateTime.Now.ToString("MM/dd/yyyy hh:mm tt"), smallItalicFont, Brushes.Black, leftMargin, yPos)
        yPos += lineHeigt * 2
        g.DrawString("QTY  ITEM NAME            PRICE", boldFont, Brushes.Black, leftMargin, yPos)
        yPos += lineHeigt
        g.DrawString("-----------------------------------", regularFont, Brushes.Black, leftMargin, yPos)
        yPos += lineHeigt * 1.5F
        For Each item In CurrentOrder
            Dim itemName As String = If(item.Name.Length > 20, item.Name.Substring(0, 20), item.Name.PadRight(20))
            Dim itemLine As String = $"{item.Quantity.ToString().PadRight(4)} {itemName} {item.Subtotal:N2}"
            g.DrawString(itemLine, regularFont, Brushes.Black, leftMargin, yPos)
            yPos += lineHeigt
        Next
        yPos += lineHeigt
        g.DrawString("-----------------------------------", regularFont, Brushes.Black, leftMargin, yPos)
        yPos += lineHeigt * 1.5F
        g.DrawString($"TOTAL:    {currentTotal:N2}", boldFont, Brushes.Black, leftMargin, yPos)
        yPos += lineHeigt
        g.DrawString($"CASH:     {_cashTenderedForReceipt:N2}", regularFont, Brushes.Black, leftMargin, yPos)
        yPos += lineHeigt
        g.DrawString($"CHANGE:   {_changeForReceipt:N2}", regularFont, Brushes.Black, leftMargin, yPos)
        yPos += lineHeigt * 2
        g.DrawString("Thank you! Please come again.", boldFont, Brushes.Black, leftMargin, yPos)
        yPos += lineHeigt * 2

        g.DrawString("POS System by RR Web Solution", smallItalicFont, Brushes.Gray, leftMargin, yPos)

        e.HasMorePages = False
    End Sub
#End Region

End Class