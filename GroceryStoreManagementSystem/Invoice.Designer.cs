namespace GroceryStoreManagementSystem
{
    partial class frmInvoice
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.cbExit = new Guna.UI2.WinForms.Guna2ControlBox();
            this.cnbMaximizeBox = new Guna.UI2.WinForms.Guna2ControlBox();
            this.cnbMinimizeBox = new Guna.UI2.WinForms.Guna2ControlBox();
            this.guna2CirclePictureBox1 = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.lblHeader = new System.Windows.Forms.Label();
            this.pnlDetails = new System.Windows.Forms.Panel();
            this.btnGotoDashboard = new Guna.UI2.WinForms.Guna2Button();
            this.lblBorder4 = new System.Windows.Forms.Label();
            this.lblVatValue = new System.Windows.Forms.Label();
            this.lblThankyou = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTax = new System.Windows.Forms.Label();
            this.lblGrandTotalValue = new System.Windows.Forms.Label();
            this.lblGrandTotal = new System.Windows.Forms.Label();
            this.lblDiscount = new System.Windows.Forms.Label();
            this.lblSubtotalValue = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblPayment = new System.Windows.Forms.Label();
            this.lblPaymentValue = new System.Windows.Forms.Label();
            this.lblTransaction = new System.Windows.Forms.Label();
            this.lblTransactionValue = new System.Windows.Forms.Label();
            this.lvInvoice = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblBorder3 = new System.Windows.Forms.Label();
            this.lblBorder2 = new System.Windows.Forms.Label();
            this.lblBorder1 = new System.Windows.Forms.Label();
            this.lblShowDate = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblSalesmenName = new System.Windows.Forms.Label();
            this.lblSalesmen = new System.Windows.Forms.Label();
            this.lblShowInvoice = new System.Windows.Forms.Label();
            this.lblInvoice = new System.Windows.Forms.Label();
            this.lblShopName = new System.Windows.Forms.Label();
            this.lblCashReceipt = new System.Windows.Forms.Label();
            this.pnlReceipt = new System.Windows.Forms.Panel();
            this.PnlInformation = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).BeginInit();
            this.pnlDetails.SuspendLayout();
            this.pnlReceipt.SuspendLayout();
            this.PnlInformation.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BorderRadius = 1;
            this.pnlHeader.Controls.Add(this.cbExit);
            this.pnlHeader.Controls.Add(this.cnbMaximizeBox);
            this.pnlHeader.Controls.Add(this.cnbMinimizeBox);
            this.pnlHeader.Controls.Add(this.guna2CirclePictureBox1);
            this.pnlHeader.Controls.Add(this.lblHeader);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(67)))), ((int)(((byte)(38)))));
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(390, 54);
            this.pnlHeader.TabIndex = 5;
            // 
            // cbExit
            // 
            this.cbExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cbExit.BackColor = System.Drawing.Color.Transparent;
            this.cbExit.BorderRadius = 10;
            this.cbExit.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(152)))), ((int)(((byte)(166)))));
            this.cbExit.IconColor = System.Drawing.Color.White;
            this.cbExit.Location = new System.Drawing.Point(354, 10);
            this.cbExit.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbExit.Name = "cbExit";
            this.cbExit.Size = new System.Drawing.Size(32, 32);
            this.cbExit.TabIndex = 5;
            this.cbExit.Click += new System.EventHandler(this.cbExit_Click);
            // 
            // cnbMaximizeBox
            // 
            this.cnbMaximizeBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cnbMaximizeBox.BackColor = System.Drawing.Color.Transparent;
            this.cnbMaximizeBox.BorderRadius = 10;
            this.cnbMaximizeBox.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MaximizeBox;
            this.cnbMaximizeBox.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(152)))), ((int)(((byte)(166)))));
            this.cnbMaximizeBox.IconColor = System.Drawing.Color.White;
            this.cnbMaximizeBox.Location = new System.Drawing.Point(320, 10);
            this.cnbMaximizeBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cnbMaximizeBox.Name = "cnbMaximizeBox";
            this.cnbMaximizeBox.Size = new System.Drawing.Size(32, 32);
            this.cnbMaximizeBox.TabIndex = 40;
            // 
            // cnbMinimizeBox
            // 
            this.cnbMinimizeBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cnbMinimizeBox.BackColor = System.Drawing.Color.Transparent;
            this.cnbMinimizeBox.BorderRadius = 10;
            this.cnbMinimizeBox.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MinimizeBox;
            this.cnbMinimizeBox.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(152)))), ((int)(((byte)(166)))));
            this.cnbMinimizeBox.IconColor = System.Drawing.Color.White;
            this.cnbMinimizeBox.Location = new System.Drawing.Point(286, 10);
            this.cnbMinimizeBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cnbMinimizeBox.Name = "cnbMinimizeBox";
            this.cnbMinimizeBox.Size = new System.Drawing.Size(32, 32);
            this.cnbMinimizeBox.TabIndex = 41;
            // 
            // guna2CirclePictureBox1
            // 
            this.guna2CirclePictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.guna2CirclePictureBox1.Image = global::GroceryStoreManagementSystem.Properties.Resources.Icon;
            this.guna2CirclePictureBox1.ImageRotate = 0F;
            this.guna2CirclePictureBox1.Location = new System.Drawing.Point(9, 10);
            this.guna2CirclePictureBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.guna2CirclePictureBox1.Name = "guna2CirclePictureBox1";
            this.guna2CirclePictureBox1.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.guna2CirclePictureBox1.Size = new System.Drawing.Size(36, 36);
            this.guna2CirclePictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2CirclePictureBox1.TabIndex = 4;
            this.guna2CirclePictureBox1.TabStop = false;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.BackColor = System.Drawing.Color.Transparent;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI Symbol", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(50, 17);
            this.lblHeader.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(229, 19);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Grocery Store Management System";
            // 
            // pnlDetails
            // 
            this.pnlDetails.Controls.Add(this.btnGotoDashboard);
            this.pnlDetails.Controls.Add(this.lblBorder4);
            this.pnlDetails.Controls.Add(this.lblVatValue);
            this.pnlDetails.Controls.Add(this.lblThankyou);
            this.pnlDetails.Controls.Add(this.label1);
            this.pnlDetails.Controls.Add(this.lblTax);
            this.pnlDetails.Controls.Add(this.lblGrandTotalValue);
            this.pnlDetails.Controls.Add(this.lblGrandTotal);
            this.pnlDetails.Controls.Add(this.lblDiscount);
            this.pnlDetails.Controls.Add(this.lblSubtotalValue);
            this.pnlDetails.Controls.Add(this.lblSubtotal);
            this.pnlDetails.Controls.Add(this.lblPayment);
            this.pnlDetails.Controls.Add(this.lblPaymentValue);
            this.pnlDetails.Controls.Add(this.lblTransaction);
            this.pnlDetails.Controls.Add(this.lblTransactionValue);
            this.pnlDetails.Controls.Add(this.lvInvoice);
            this.pnlDetails.Controls.Add(this.lblBorder3);
            this.pnlDetails.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDetails.Location = new System.Drawing.Point(0, 150);
            this.pnlDetails.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Size = new System.Drawing.Size(390, 436);
            this.pnlDetails.TabIndex = 33;
            // 
            // btnGotoDashboard
            // 
            this.btnGotoDashboard.Animated = true;
            this.btnGotoDashboard.BackColor = System.Drawing.Color.Transparent;
            this.btnGotoDashboard.BorderRadius = 14;
            this.btnGotoDashboard.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnGotoDashboard.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnGotoDashboard.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnGotoDashboard.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnGotoDashboard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnGotoDashboard.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnGotoDashboard.ForeColor = System.Drawing.Color.White;
            this.btnGotoDashboard.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(175)))), ((int)(((byte)(80)))));
            this.btnGotoDashboard.Location = new System.Drawing.Point(88, 356);
            this.btnGotoDashboard.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnGotoDashboard.Name = "btnGotoDashboard";
            this.btnGotoDashboard.Size = new System.Drawing.Size(190, 37);
            this.btnGotoDashboard.TabIndex = 49;
            this.btnGotoDashboard.Text = "Go to Dashboard";
            this.btnGotoDashboard.Click += new System.EventHandler(this.btnGotoDashboard_Click);
            // 
            // lblBorder4
            // 
            this.lblBorder4.AutoSize = true;
            this.lblBorder4.Font = new System.Drawing.Font("Ravie", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBorder4.Location = new System.Drawing.Point(0, 301);
            this.lblBorder4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBorder4.Name = "lblBorder4";
            this.lblBorder4.Size = new System.Drawing.Size(442, 17);
            this.lblBorder4.TabIndex = 48;
            this.lblBorder4.Text = "--------------------------------------------------------------";
            // 
            // lblVatValue
            // 
            this.lblVatValue.AutoSize = true;
            this.lblVatValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVatValue.Location = new System.Drawing.Point(344, 243);
            this.lblVatValue.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblVatValue.Name = "lblVatValue";
            this.lblVatValue.Size = new System.Drawing.Size(28, 17);
            this.lblVatValue.TabIndex = 47;
            this.lblVatValue.Text = "5%";
            this.lblVatValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblThankyou
            // 
            this.lblThankyou.AutoSize = true;
            this.lblThankyou.Font = new System.Drawing.Font("Stencil", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThankyou.Location = new System.Drawing.Point(108, 316);
            this.lblThankyou.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblThankyou.Name = "lblThankyou";
            this.lblThankyou.Size = new System.Drawing.Size(172, 32);
            this.lblThankyou.TabIndex = 33;
            this.lblThankyou.Text = "Thank You";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(340, 261);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 17);
            this.label1.TabIndex = 46;
            this.label1.Text = "0.00";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTax
            // 
            this.lblTax.AutoSize = true;
            this.lblTax.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTax.Location = new System.Drawing.Point(302, 243);
            this.lblTax.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTax.Name = "lblTax";
            this.lblTax.Size = new System.Drawing.Size(37, 17);
            this.lblTax.TabIndex = 44;
            this.lblTax.Text = "Vat :";
            // 
            // lblGrandTotalValue
            // 
            this.lblGrandTotalValue.AutoSize = true;
            this.lblGrandTotalValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGrandTotalValue.Location = new System.Drawing.Point(340, 280);
            this.lblGrandTotalValue.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblGrandTotalValue.Name = "lblGrandTotalValue";
            this.lblGrandTotalValue.Size = new System.Drawing.Size(36, 17);
            this.lblGrandTotalValue.TabIndex = 43;
            this.lblGrandTotalValue.Text = "0.00";
            this.lblGrandTotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblGrandTotal
            // 
            this.lblGrandTotal.AutoSize = true;
            this.lblGrandTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGrandTotal.Location = new System.Drawing.Point(257, 280);
            this.lblGrandTotal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblGrandTotal.Name = "lblGrandTotal";
            this.lblGrandTotal.Size = new System.Drawing.Size(88, 17);
            this.lblGrandTotal.TabIndex = 42;
            this.lblGrandTotal.Text = "Grand Total:";
            // 
            // lblDiscount
            // 
            this.lblDiscount.AutoSize = true;
            this.lblDiscount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDiscount.Location = new System.Drawing.Point(270, 261);
            this.lblDiscount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDiscount.Name = "lblDiscount";
            this.lblDiscount.Size = new System.Drawing.Size(71, 17);
            this.lblDiscount.TabIndex = 40;
            this.lblDiscount.Text = "Discount :";
            // 
            // lblSubtotalValue
            // 
            this.lblSubtotalValue.AutoSize = true;
            this.lblSubtotalValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtotalValue.Location = new System.Drawing.Point(342, 226);
            this.lblSubtotalValue.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSubtotalValue.Name = "lblSubtotalValue";
            this.lblSubtotalValue.Size = new System.Drawing.Size(36, 17);
            this.lblSubtotalValue.TabIndex = 39;
            this.lblSubtotalValue.Text = "0.00";
            this.lblSubtotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtotal.Location = new System.Drawing.Point(276, 226);
            this.lblSubtotal.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(68, 17);
            this.lblSubtotal.TabIndex = 38;
            this.lblSubtotal.Text = "Subtotal :";
            // 
            // lblPayment
            // 
            this.lblPayment.AutoSize = true;
            this.lblPayment.Location = new System.Drawing.Point(8, 226);
            this.lblPayment.Name = "lblPayment";
            this.lblPayment.Size = new System.Drawing.Size(54, 13);
            this.lblPayment.TabIndex = 50;
            this.lblPayment.Text = "Payment :";
            // 
            // lblPaymentValue
            // 
            this.lblPaymentValue.AutoSize = true;
            this.lblPaymentValue.Location = new System.Drawing.Point(66, 226);
            this.lblPaymentValue.Name = "lblPaymentValue";
            this.lblPaymentValue.Size = new System.Drawing.Size(54, 13);
            this.lblPaymentValue.TabIndex = 51;
            this.lblPaymentValue.Text = "Cash";
            // 
            // lblTransaction
            // 
            this.lblTransaction.AutoSize = true;
            this.lblTransaction.Location = new System.Drawing.Point(8, 245);
            this.lblTransaction.Name = "lblTransaction";
            this.lblTransaction.Size = new System.Drawing.Size(54, 13);
            this.lblTransaction.TabIndex = 52;
            this.lblTransaction.Text = "Trx ID :";
            // 
            // lblTransactionValue
            // 
            this.lblTransactionValue.AutoSize = true;
            this.lblTransactionValue.Location = new System.Drawing.Point(66, 245);
            this.lblTransactionValue.Name = "lblTransactionValue";
            this.lblTransactionValue.Size = new System.Drawing.Size(54, 13);
            this.lblTransactionValue.TabIndex = 53;
            this.lblTransactionValue.Text = "";
            // 
            // lvInvoice
            // 
            this.lvInvoice.AllowColumnReorder = true;
            this.lvInvoice.AutoArrange = false;
            this.lvInvoice.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4});
            this.lvInvoice.Dock = System.Windows.Forms.DockStyle.Top;
            this.lvInvoice.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvInvoice.HideSelection = false;
            this.lvInvoice.Location = new System.Drawing.Point(0, 0);
            this.lvInvoice.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.lvInvoice.Name = "lvInvoice";
            this.lvInvoice.Scrollable = false;
            this.lvInvoice.Size = new System.Drawing.Size(390, 195);
            this.lvInvoice.TabIndex = 26;
            this.lvInvoice.UseCompatibleStateImageBehavior = false;
            this.lvInvoice.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Product Name";
            this.columnHeader1.Width = 120;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Quantity";
            this.columnHeader2.Width = 80;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Price";
            this.columnHeader3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnHeader3.Width = 70;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Total";
            this.columnHeader4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.columnHeader4.Width = 80;
            // 
            // lblBorder3
            // 
            this.lblBorder3.AutoSize = true;
            this.lblBorder3.Font = new System.Drawing.Font("Ravie", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBorder3.Location = new System.Drawing.Point(0, 204);
            this.lblBorder3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBorder3.Name = "lblBorder3";
            this.lblBorder3.Size = new System.Drawing.Size(442, 17);
            this.lblBorder3.TabIndex = 33;
            this.lblBorder3.Text = "--------------------------------------------------------------";
            // 
            // lblBorder2
            // 
            this.lblBorder2.AutoSize = true;
            this.lblBorder2.Font = new System.Drawing.Font("Ravie", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBorder2.Location = new System.Drawing.Point(1, 132);
            this.lblBorder2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBorder2.Name = "lblBorder2";
            this.lblBorder2.Size = new System.Drawing.Size(442, 17);
            this.lblBorder2.TabIndex = 43;
            this.lblBorder2.Text = "--------------------------------------------------------------";
            // 
            // lblBorder1
            // 
            this.lblBorder1.AutoSize = true;
            this.lblBorder1.Font = new System.Drawing.Font("Ravie", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBorder1.Location = new System.Drawing.Point(1, 59);
            this.lblBorder1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBorder1.Name = "lblBorder1";
            this.lblBorder1.Size = new System.Drawing.Size(442, 17);
            this.lblBorder1.TabIndex = 42;
            this.lblBorder1.Text = "--------------------------------------------------------------";
            // 
            // lblShowDate
            // 
            this.lblShowDate.AutoSize = true;
            this.lblShowDate.Location = new System.Drawing.Point(69, 112);
            this.lblShowDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblShowDate.Name = "lblShowDate";
            this.lblShowDate.Size = new System.Drawing.Size(33, 13);
            this.lblShowDate.TabIndex = 41;
            this.lblShowDate.Text = "Date ";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(31, 112);
            this.lblDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(36, 13);
            this.lblDate.TabIndex = 40;
            this.lblDate.Text = "Date :";
            // 
            // lblSalesmenName
            // 
            this.lblSalesmenName.AutoSize = true;
            this.lblSalesmenName.Location = new System.Drawing.Point(69, 93);
            this.lblSalesmenName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSalesmenName.Name = "lblSalesmenName";
            this.lblSalesmenName.Size = new System.Drawing.Size(81, 13);
            this.lblSalesmenName.TabIndex = 39;
            this.lblSalesmenName.Text = "SalesmenName";
            // 
            // lblSalesmen
            // 
            this.lblSalesmen.AutoSize = true;
            this.lblSalesmen.Location = new System.Drawing.Point(7, 93);
            this.lblSalesmen.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSalesmen.Name = "lblSalesmen";
            this.lblSalesmen.Size = new System.Drawing.Size(59, 13);
            this.lblSalesmen.TabIndex = 38;
            this.lblSalesmen.Text = "Salesmen :";
            // 
            // lblShowInvoice
            // 
            this.lblShowInvoice.AutoSize = true;
            this.lblShowInvoice.Location = new System.Drawing.Point(69, 75);
            this.lblShowInvoice.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblShowInvoice.Name = "lblShowInvoice";
            this.lblShowInvoice.Size = new System.Drawing.Size(60, 13);
            this.lblShowInvoice.TabIndex = 37;
            this.lblShowInvoice.Text = "Invoice no.";
            // 
            // lblInvoice
            // 
            this.lblInvoice.AutoSize = true;
            this.lblInvoice.Location = new System.Drawing.Point(20, 75);
            this.lblInvoice.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblInvoice.Name = "lblInvoice";
            this.lblInvoice.Size = new System.Drawing.Size(48, 13);
            this.lblInvoice.TabIndex = 36;
            this.lblInvoice.Text = "Invoice :";
            // 
            // lblShopName
            // 
            this.lblShopName.AutoSize = true;
            this.lblShopName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblShopName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(67)))), ((int)(((byte)(38)))));
            this.lblShopName.Location = new System.Drawing.Point(82, 44);
            this.lblShopName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblShopName.Name = "lblShopName";
            this.lblShopName.Size = new System.Drawing.Size(182, 15);
            this.lblShopName.TabIndex = 35;
            this.lblShopName.Text = "Grocery Store Management System";
            // 
            // lblCashReceipt
            // 
            this.lblCashReceipt.AutoSize = true;
            this.lblCashReceipt.Font = new System.Drawing.Font("Stencil", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCashReceipt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(67)))), ((int)(((byte)(38)))));
            this.lblCashReceipt.Location = new System.Drawing.Point(90, 9);
            this.lblCashReceipt.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCashReceipt.Name = "lblCashReceipt";
            this.lblCashReceipt.Size = new System.Drawing.Size(236, 35);
            this.lblCashReceipt.TabIndex = 34;
            this.lblCashReceipt.Text = "Cash Receipt";
            // 
            // pnlReceipt
            // 
            this.pnlReceipt.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlReceipt.Controls.Add(this.PnlInformation);
            this.pnlReceipt.Controls.Add(this.lblBorder2);
            this.pnlReceipt.Controls.Add(this.pnlDetails);
            this.pnlReceipt.Location = new System.Drawing.Point(0, 54);
            this.pnlReceipt.Name = "pnlReceipt";
            this.pnlReceipt.Size = new System.Drawing.Size(390, 586);
            this.pnlReceipt.TabIndex = 42;
            // 
            // PnlInformation
            // 
            this.PnlInformation.Controls.Add(this.lblCashReceipt);
            this.PnlInformation.Controls.Add(this.lblBorder1);
            this.PnlInformation.Controls.Add(this.lblShopName);
            this.PnlInformation.Controls.Add(this.lblInvoice);
            this.PnlInformation.Controls.Add(this.lblShowDate);
            this.PnlInformation.Controls.Add(this.lblShowInvoice);
            this.PnlInformation.Controls.Add(this.lblSalesmen);
            this.PnlInformation.Controls.Add(this.lblDate);
            this.PnlInformation.Controls.Add(this.lblSalesmenName);
            this.PnlInformation.Dock = System.Windows.Forms.DockStyle.Top;
            this.PnlInformation.Location = new System.Drawing.Point(0, 0);
            this.PnlInformation.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.PnlInformation.Name = "PnlInformation";
            this.PnlInformation.Size = new System.Drawing.Size(390, 132);
            this.PnlInformation.TabIndex = 44;
            // 
            // frmInvoice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(390, 640);
            this.Controls.Add(this.pnlReceipt);
            this.Controls.Add(this.pnlHeader);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(67)))), ((int)(((byte)(38)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "frmInvoice";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Invoice";
            this.Load += new System.EventHandler(this.frmInvoice_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).EndInit();
            this.pnlDetails.ResumeLayout(false);
            this.pnlDetails.PerformLayout();
            this.pnlReceipt.ResumeLayout(false);
            this.pnlReceipt.PerformLayout();
            this.PnlInformation.ResumeLayout(false);
            this.PnlInformation.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlHeader;
        private Guna.UI2.WinForms.Guna2CirclePictureBox guna2CirclePictureBox1;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel pnlDetails;
        private System.Windows.Forms.Label lblBorder4;
        private System.Windows.Forms.Label lblVatValue;
        private System.Windows.Forms.Label lblThankyou;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTax;
        private System.Windows.Forms.Label lblGrandTotalValue;
        private System.Windows.Forms.Label lblGrandTotal;
        private System.Windows.Forms.Label lblDiscount;
        private System.Windows.Forms.Label lblSubtotalValue;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblPayment;
        private System.Windows.Forms.Label lblPaymentValue;
        private System.Windows.Forms.Label lblTransaction;
        private System.Windows.Forms.Label lblTransactionValue;
        private System.Windows.Forms.ListView lvInvoice;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.Label lblBorder3;
        private System.Windows.Forms.Label lblBorder2;
        private System.Windows.Forms.Label lblBorder1;
        private System.Windows.Forms.Label lblShowDate;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblSalesmenName;
        private System.Windows.Forms.Label lblSalesmen;
        private System.Windows.Forms.Label lblShowInvoice;
        private System.Windows.Forms.Label lblInvoice;
        private System.Windows.Forms.Label lblShopName;
        private System.Windows.Forms.Label lblCashReceipt;
        private Guna.UI2.WinForms.Guna2Button btnGotoDashboard;
        private Guna.UI2.WinForms.Guna2ControlBox cbExit;
        private Guna.UI2.WinForms.Guna2ControlBox cnbMaximizeBox;
        private Guna.UI2.WinForms.Guna2ControlBox cnbMinimizeBox;
        private System.Windows.Forms.Panel pnlReceipt;
        private System.Windows.Forms.Panel PnlInformation;
    }
}