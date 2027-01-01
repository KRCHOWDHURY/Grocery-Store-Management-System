namespace GroceryStoreManagementSystem
{
    partial class Admin : System.Windows.Forms.Form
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlFormAdmin = new Guna.UI2.WinForms.Guna2Panel();
            this.btnLogout = new Guna.UI2.WinForms.Guna2Button();
            this.btnResetPassword = new Guna.UI2.WinForms.Guna2Button();
            this.lblAdminPanel = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.cnbCloseBox = new Guna.UI2.WinForms.Guna2ControlBox();
            this.cnbMaximizeBox = new Guna.UI2.WinForms.Guna2ControlBox();
            this.cnbMinimizeBox = new Guna.UI2.WinForms.Guna2ControlBox();
            this.dcAdmin = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.tbcAdmin = new Guna.UI2.WinForms.Guna2TabControl();
            this.tbpInventory = new System.Windows.Forms.TabPage();
            this.pnlInventoryGridView = new System.Windows.Forms.Panel();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.colProductID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Category = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UnitPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StockQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ExpiryDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Supplier = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnShowAllDetails = new Guna.UI2.WinForms.Guna2Button();
            this.btnSearchProduct = new Guna.UI2.WinForms.Guna2Button();
            this.txtSearchProduct = new Guna.UI2.WinForms.Guna2TextBox();
            this.pnlProduct = new Guna.UI2.WinForms.Guna2Panel();
            this.dtpExpiryDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.cmbSupplier = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.cmbCategory = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtProductID = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnClearAllProduct = new Guna.UI2.WinForms.Guna2Button();
            this.btnProductSave = new Guna.UI2.WinForms.Guna2Button();
            this.btnProductRemove = new Guna.UI2.WinForms.Guna2Button();
            this.txtStockQty = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtProductName = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtPrice = new Guna.UI2.WinForms.Guna2TextBox();
            this.tbpStaffDetails = new System.Windows.Forms.TabPage();
            this.pnlStaffGridView = new System.Windows.Forms.Panel();
            this.dgvStaff = new System.Windows.Forms.DataGridView();
            this.UserID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UserName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Password = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Role = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CreatedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnClear = new Guna.UI2.WinForms.Guna2Button();
            this.txtSearchStaff = new Guna.UI2.WinForms.Guna2TextBox();
            this.pnlSatff = new Guna.UI2.WinForms.Guna2Panel();
            this.btnChangeStaffSatus = new Guna.UI2.WinForms.Guna2Button();
            this.cmbStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnClearAllStaff = new Guna.UI2.WinForms.Guna2Button();
            this.btnStaffRemove = new Guna.UI2.WinForms.Guna2Button();
            this.btnStaffSave = new Guna.UI2.WinForms.Guna2Button();
            this.txtUserName = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtUserID = new Guna.UI2.WinForms.Guna2TextBox();
            this.cmbRole = new Guna.UI2.WinForms.Guna2ComboBox();
            this.dtpCreatedDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.txtPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblCreatedDtae = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.lblUserID = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.tbpSalesReport = new System.Windows.Forms.TabPage();
            this.pnlSalesReportDataGridView = new System.Windows.Forms.Panel();
            this.dgvSalesReport = new System.Windows.Forms.DataGridView();
            this.InvoiceNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SalesmenName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SubTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GrandTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PaymentMethod = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DateTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnClearReportSearch = new Guna.UI2.WinForms.Guna2Button();
            this.txtSearchreport = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblProductID = new System.Windows.Forms.Label();
            this.lblExpiryDate = new System.Windows.Forms.Label();
            this.lblStockQty = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblProductName = new System.Windows.Forms.Label();
            this.pnlFormAdmin.SuspendLayout();
            this.tbcAdmin.SuspendLayout();
            this.tbpInventory.SuspendLayout();
            this.pnlInventoryGridView.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.pnlProduct.SuspendLayout();
            this.tbpStaffDetails.SuspendLayout();
            this.pnlStaffGridView.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStaff)).BeginInit();
            this.pnlSatff.SuspendLayout();
            this.tbpSalesReport.SuspendLayout();
            this.pnlSalesReportDataGridView.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesReport)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlFormAdmin
            // 
            this.pnlFormAdmin.Controls.Add(this.btnLogout);
            this.pnlFormAdmin.Controls.Add(this.btnResetPassword);
            this.pnlFormAdmin.Controls.Add(this.lblAdminPanel);
            this.pnlFormAdmin.Controls.Add(this.cnbCloseBox);
            this.pnlFormAdmin.Controls.Add(this.cnbMaximizeBox);
            this.pnlFormAdmin.Controls.Add(this.cnbMinimizeBox);
            this.pnlFormAdmin.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFormAdmin.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.pnlFormAdmin.Location = new System.Drawing.Point(0, 0);
            this.pnlFormAdmin.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.pnlFormAdmin.Name = "pnlFormAdmin";
            this.pnlFormAdmin.Size = new System.Drawing.Size(1267, 82);
            this.pnlFormAdmin.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnLogout.BackColor = System.Drawing.Color.Transparent;
            this.btnLogout.BorderRadius = 8;
            this.btnLogout.BorderThickness = 1;
            this.btnLogout.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnLogout.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnLogout.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnLogout.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnLogout.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(663, 32);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.PressedColor = System.Drawing.Color.White;
            this.btnLogout.Size = new System.Drawing.Size(160, 37);
            this.btnLogout.TabIndex = 9;
            this.btnLogout.Text = "Logout";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnResetPassword
            // 
            this.btnResetPassword.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnResetPassword.BackColor = System.Drawing.Color.Transparent;
            this.btnResetPassword.BorderRadius = 8;
            this.btnResetPassword.BorderThickness = 1;
            this.btnResetPassword.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnResetPassword.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnResetPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnResetPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnResetPassword.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(176)))), ((int)(((byte)(106)))));
            this.btnResetPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetPassword.ForeColor = System.Drawing.Color.White;
            this.btnResetPassword.Location = new System.Drawing.Point(436, 32);
            this.btnResetPassword.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.btnResetPassword.Name = "btnResetPassword";
            this.btnResetPassword.Size = new System.Drawing.Size(160, 37);
            this.btnResetPassword.TabIndex = 14;
            this.btnResetPassword.Text = "Reset Password";
            this.btnResetPassword.Click += new System.EventHandler(this.btnResetPass_Click);
            // 
            // lblAdminPanel
            // 
            this.lblAdminPanel.AutoSize = false;
            this.lblAdminPanel.BackColor = System.Drawing.Color.Transparent;
            this.lblAdminPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdminPanel.ForeColor = System.Drawing.Color.White;
            this.lblAdminPanel.Location = new System.Drawing.Point(15, 7);
            this.lblAdminPanel.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.lblAdminPanel.Name = "lblAdminPanel";
            this.lblAdminPanel.Size = new System.Drawing.Size(345, 33);
            this.lblAdminPanel.TabIndex = 1;
            this.lblAdminPanel.Text = "Admin Panel";
            // 
            // cnbCloseBox
            // 
            this.cnbCloseBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cnbCloseBox.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(152)))), ((int)(((byte)(166)))));
            this.cnbCloseBox.IconColor = System.Drawing.Color.Black;
            this.cnbCloseBox.Location = new System.Drawing.Point(1224, 16);
            this.cnbCloseBox.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.cnbCloseBox.Name = "cnbCloseBox";
            this.cnbCloseBox.PressedColor = System.Drawing.Color.Transparent;
            this.cnbCloseBox.Size = new System.Drawing.Size(27, 20);
            this.cnbCloseBox.TabIndex = 11;
            // 
            // cnbMaximizeBox
            // 
            this.cnbMaximizeBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cnbMaximizeBox.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MaximizeBox;
            this.cnbMaximizeBox.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(152)))), ((int)(((byte)(166)))));
            this.cnbMaximizeBox.IconColor = System.Drawing.Color.Black;
            this.cnbMaximizeBox.Location = new System.Drawing.Point(1190, 16);
            this.cnbMaximizeBox.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.cnbMaximizeBox.Name = "cnbMaximizeBox";
            this.cnbMaximizeBox.PressedColor = System.Drawing.Color.Transparent;
            this.cnbMaximizeBox.Size = new System.Drawing.Size(27, 20);
            this.cnbMaximizeBox.TabIndex = 40;
            // 
            // cnbMinimizeBox
            // 
            this.cnbMinimizeBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cnbMinimizeBox.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MinimizeBox;
            this.cnbMinimizeBox.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(152)))), ((int)(((byte)(166)))));
            this.cnbMinimizeBox.IconColor = System.Drawing.Color.Black;
            this.cnbMinimizeBox.Location = new System.Drawing.Point(1156, 16);
            this.cnbMinimizeBox.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.cnbMinimizeBox.Name = "cnbMinimizeBox";
            this.cnbMinimizeBox.PressedColor = System.Drawing.Color.Transparent;
            this.cnbMinimizeBox.Size = new System.Drawing.Size(27, 20);
            this.cnbMinimizeBox.TabIndex = 41;
            // 
            // dcAdmin
            // 
            this.dcAdmin.DockIndicatorTransparencyValue = 0.6D;
            this.dcAdmin.TargetControl = this.pnlFormAdmin;
            this.dcAdmin.UseTransparentDrag = true;
            // 
            // tbcAdmin
            // 
            this.tbcAdmin.Controls.Add(this.tbpInventory);
            this.tbcAdmin.Controls.Add(this.tbpStaffDetails);
            this.tbcAdmin.Controls.Add(this.tbpSalesReport);
            this.tbcAdmin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbcAdmin.ItemSize = new System.Drawing.Size(300, 35);
            this.tbcAdmin.Location = new System.Drawing.Point(0, 82);
            this.tbcAdmin.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.tbcAdmin.Name = "tbcAdmin";
            this.tbcAdmin.SelectedIndex = 0;
            this.tbcAdmin.Size = new System.Drawing.Size(1267, 626);
            this.tbcAdmin.TabButtonHoverState.BorderColor = System.Drawing.Color.Empty;
            this.tbcAdmin.TabButtonHoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(73)))), ((int)(((byte)(45)))));
            this.tbcAdmin.TabButtonHoverState.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.tbcAdmin.TabButtonHoverState.ForeColor = System.Drawing.Color.White;
            this.tbcAdmin.TabButtonHoverState.InnerColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(73)))), ((int)(((byte)(45)))));
            this.tbcAdmin.TabButtonIdleState.BorderColor = System.Drawing.Color.Empty;
            this.tbcAdmin.TabButtonIdleState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(56)))), ((int)(((byte)(34)))));
            this.tbcAdmin.TabButtonIdleState.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.tbcAdmin.TabButtonIdleState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(160)))), ((int)(((byte)(167)))));
            this.tbcAdmin.TabButtonIdleState.InnerColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(56)))), ((int)(((byte)(34)))));
            this.tbcAdmin.TabButtonSelectedState.BorderColor = System.Drawing.Color.Empty;
            this.tbcAdmin.TabButtonSelectedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(46)))), ((int)(((byte)(28)))));
            this.tbcAdmin.TabButtonSelectedState.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.tbcAdmin.TabButtonSelectedState.ForeColor = System.Drawing.Color.White;
            this.tbcAdmin.TabButtonSelectedState.InnerColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(187)))), ((int)(((byte)(106)))));
            this.tbcAdmin.TabButtonSize = new System.Drawing.Size(300, 35);
            this.tbcAdmin.TabIndex = 1;
            this.tbcAdmin.TabMenuBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(56)))), ((int)(((byte)(34)))));
            this.tbcAdmin.TabMenuOrientation = Guna.UI2.WinForms.TabMenuOrientation.HorizontalTop;
            // 
            // tbpInventory
            // 
            this.tbpInventory.Controls.Add(this.pnlInventoryGridView);
            this.tbpInventory.Controls.Add(this.btnShowAllDetails);
            this.tbpInventory.Controls.Add(this.btnSearchProduct);
            this.tbpInventory.Controls.Add(this.txtSearchProduct);
            this.tbpInventory.Controls.Add(this.pnlProduct);
            this.tbpInventory.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbpInventory.Location = new System.Drawing.Point(4, 39);
            this.tbpInventory.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.tbpInventory.Name = "tbpInventory";
            this.tbpInventory.Padding = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.tbpInventory.Size = new System.Drawing.Size(1259, 583);
            this.tbpInventory.TabIndex = 0;
            this.tbpInventory.Text = "Inventory";
            this.tbpInventory.UseVisualStyleBackColor = true;
            // 
            // pnlInventoryGridView
            // 
            this.pnlInventoryGridView.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right));
            this.pnlInventoryGridView.Controls.Add(this.dgvProducts);
            this.pnlInventoryGridView.Location = new System.Drawing.Point(3, 290);
            this.pnlInventoryGridView.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlInventoryGridView.Name = "pnlInventoryGridView";
            this.pnlInventoryGridView.Size = new System.Drawing.Size(1253, 292);
            this.pnlInventoryGridView.TabIndex = 22;
            // 
            // dgvProducts
            // 
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvProducts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colProductID,
            this.colProductName,
            this.Category,
            this.UnitPrice,
            this.StockQty,
            this.ExpiryDate,
            this.Supplier});
            this.dgvProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProducts.EnableHeadersVisualStyles = false;
            this.dgvProducts.Location = new System.Drawing.Point(0, 0);
            this.dgvProducts.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvProducts.MultiSelect = false;
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowHeadersVisible = false;
            this.dgvProducts.RowHeadersWidth = 82;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(1253, 292);
            this.dgvProducts.TabIndex = 14;
            this.dgvProducts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellClick);
            // 
            // colProductID
            // 
            this.colProductID.DataPropertyName = "ProductID";
            this.colProductID.HeaderText = "Product ID";
            this.colProductID.MinimumWidth = 10;
            this.colProductID.Name = "colProductID";
            this.colProductID.ReadOnly = true;
            this.colProductID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colProductID.Width = 200;
            // 
            // colProductName
            // 
            this.colProductName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colProductName.DataPropertyName = "ProductName";
            this.colProductName.HeaderText = "Product Name";
            this.colProductName.MinimumWidth = 10;
            this.colProductName.Name = "colProductName";
            this.colProductName.ReadOnly = true;
            this.colProductName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Category
            // 
            this.Category.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Category.DataPropertyName = "Category";
            this.Category.HeaderText = "Category";
            this.Category.MinimumWidth = 10;
            this.Category.Name = "Category";
            this.Category.ReadOnly = true;
            this.Category.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // UnitPrice
            // 
            this.UnitPrice.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.UnitPrice.DataPropertyName = "UnitPrice";
            this.UnitPrice.HeaderText = "Price (BDT)";
            this.UnitPrice.MinimumWidth = 10;
            this.UnitPrice.Name = "UnitPrice";
            this.UnitPrice.ReadOnly = true;
            this.UnitPrice.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // StockQty
            // 
            this.StockQty.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.StockQty.DataPropertyName = "StockQty";
            this.StockQty.HeaderText = "Stock Quantity";
            this.StockQty.MinimumWidth = 10;
            this.StockQty.Name = "StockQty";
            this.StockQty.ReadOnly = true;
            this.StockQty.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // ExpiryDate
            // 
            this.ExpiryDate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ExpiryDate.DataPropertyName = "ExpiryDate";
            this.ExpiryDate.HeaderText = "Expiry Date";
            this.ExpiryDate.MinimumWidth = 10;
            this.ExpiryDate.Name = "ExpiryDate";
            this.ExpiryDate.ReadOnly = true;
            this.ExpiryDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Supplier
            // 
            this.Supplier.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Supplier.DataPropertyName = "Supplier";
            this.Supplier.HeaderText = "Supplier";
            this.Supplier.MinimumWidth = 10;
            this.Supplier.Name = "Supplier";
            this.Supplier.ReadOnly = true;
            this.Supplier.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // btnShowAllDetails
            // 
            this.btnShowAllDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnShowAllDetails.BackColor = System.Drawing.Color.Transparent;
            this.btnShowAllDetails.BorderRadius = 8;
            this.btnShowAllDetails.BorderThickness = 1;
            this.btnShowAllDetails.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnShowAllDetails.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnShowAllDetails.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnShowAllDetails.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnShowAllDetails.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnShowAllDetails.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowAllDetails.ForeColor = System.Drawing.Color.Black;
            this.btnShowAllDetails.Location = new System.Drawing.Point(1097, 251);
            this.btnShowAllDetails.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.btnShowAllDetails.Name = "btnShowAllDetails";
            this.btnShowAllDetails.Size = new System.Drawing.Size(156, 27);
            this.btnShowAllDetails.TabIndex = 21;
            this.btnShowAllDetails.Text = "Show All Details";
            this.btnShowAllDetails.Click += new System.EventHandler(this.btnShowAllDetails_Click);
            // 
            // btnSearchProduct
            // 
            this.btnSearchProduct.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnSearchProduct.BackColor = System.Drawing.Color.Transparent;
            this.btnSearchProduct.BorderRadius = 8;
            this.btnSearchProduct.BorderThickness = 1;
            this.btnSearchProduct.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSearchProduct.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSearchProduct.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSearchProduct.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSearchProduct.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnSearchProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchProduct.ForeColor = System.Drawing.Color.Black;
            this.btnSearchProduct.Location = new System.Drawing.Point(784, 251);
            this.btnSearchProduct.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.btnSearchProduct.Name = "btnSearchProduct";
            this.btnSearchProduct.Size = new System.Drawing.Size(121, 27);
            this.btnSearchProduct.TabIndex = 12;
            this.btnSearchProduct.Text = "Search";
            this.btnSearchProduct.Click += new System.EventHandler(this.btnSearchProduct_Click);
            // 
            // txtSearchProduct
            // 
            this.txtSearchProduct.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtSearchProduct.BorderRadius = 8;
            this.txtSearchProduct.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearchProduct.DefaultText = "";
            this.txtSearchProduct.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSearchProduct.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSearchProduct.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchProduct.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchProduct.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearchProduct.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearchProduct.ForeColor = System.Drawing.Color.Black;
            this.txtSearchProduct.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearchProduct.Location = new System.Drawing.Point(344, 251);
            this.txtSearchProduct.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.txtSearchProduct.Name = "txtSearchProduct";
            this.txtSearchProduct.PlaceholderForeColor = System.Drawing.Color.DarkGray;
            this.txtSearchProduct.PlaceholderText = "Search by product name...";
            this.txtSearchProduct.SelectedText = "";
            this.txtSearchProduct.Size = new System.Drawing.Size(429, 27);
            this.txtSearchProduct.TabIndex = 8;
            // 
            // pnlProduct
            // 
            this.pnlProduct.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right));
            this.pnlProduct.BackColor = System.Drawing.Color.DarkGray;
            this.pnlProduct.BorderRadius = 15;
            this.pnlProduct.BorderThickness = 2;
            this.pnlProduct.Controls.Add(this.lblProductName);
            this.pnlProduct.Controls.Add(this.lblCategory);
            this.pnlProduct.Controls.Add(this.lblPrice);
            this.pnlProduct.Controls.Add(this.lblStockQty);
            this.pnlProduct.Controls.Add(this.lblExpiryDate);
            this.pnlProduct.Controls.Add(this.lblProductID);
            this.pnlProduct.Controls.Add(this.dtpExpiryDate);
            this.pnlProduct.Controls.Add(this.cmbSupplier);
            this.pnlProduct.Controls.Add(this.lblSupplier);
            this.pnlProduct.Controls.Add(this.cmbCategory);
            this.pnlProduct.Controls.Add(this.txtProductID);
            this.pnlProduct.Controls.Add(this.btnClearAllProduct);
            this.pnlProduct.Controls.Add(this.btnProductSave);
            this.pnlProduct.Controls.Add(this.btnProductRemove);
            this.pnlProduct.Controls.Add(this.txtStockQty);
            this.pnlProduct.Controls.Add(this.txtProductName);
            this.pnlProduct.Controls.Add(this.txtPrice);
            this.pnlProduct.Location = new System.Drawing.Point(0, 0);
            this.pnlProduct.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.pnlProduct.Name = "pnlProduct";
            this.pnlProduct.Size = new System.Drawing.Size(1256, 240);
            this.pnlProduct.TabIndex = 0;
            // 
            // dtpExpiryDate
            // 
            this.dtpExpiryDate.Checked = true;
            this.dtpExpiryDate.FillColor = System.Drawing.Color.White;
            this.dtpExpiryDate.FocusedColor = System.Drawing.Color.White;
            this.dtpExpiryDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpExpiryDate.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpExpiryDate.Location = new System.Drawing.Point(188, 170);
            this.dtpExpiryDate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpExpiryDate.MaxDate = new System.DateTime(2030, 1, 1, 0, 0, 0, 0);
            this.dtpExpiryDate.MinDate = new System.DateTime(2026, 7, 26, 0, 0, 0, 0);
            this.dtpExpiryDate.Name = "dtpExpiryDate";
            this.dtpExpiryDate.Size = new System.Drawing.Size(345, 29);
            this.dtpExpiryDate.TabIndex = 17;
            this.dtpExpiryDate.Value = new System.DateTime(2026, 12, 22, 0, 0, 0, 0);
            // 
            // cmbSupplier
            // 
            this.cmbSupplier.BackColor = System.Drawing.Color.Transparent;
            this.cmbSupplier.BorderRadius = 8;
            this.cmbSupplier.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSupplier.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbSupplier.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbSupplier.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbSupplier.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbSupplier.ItemHeight = 18;
            this.cmbSupplier.Items.AddRange(new object[] {
            "Fresh Produce Supplier",
            "Dairy Distributor",
            "Bakery Supplier",
            "Beverage Distributor",
            "Wholesale Grocery Supplier",
            "Packaged Goods Distributor"});
            this.cmbSupplier.Location = new System.Drawing.Point(188, 204);
            this.cmbSupplier.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbSupplier.MaxDropDownItems = 10;
            this.cmbSupplier.Name = "cmbSupplier";
            this.cmbSupplier.Size = new System.Drawing.Size(345, 24);
            this.cmbSupplier.TabIndex = 16;
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.BackColor = System.Drawing.Color.Transparent;
            this.lblSupplier.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplier.ForeColor = System.Drawing.Color.Black;
            this.lblSupplier.Location = new System.Drawing.Point(8, 207);
            this.lblSupplier.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(177, 26);
            this.lblSupplier.TabIndex = 12;
            this.lblSupplier.Text = "Supplier";
            // 
            // cmbCategory
            // 
            this.cmbCategory.BackColor = System.Drawing.Color.Transparent;
            this.cmbCategory.BorderRadius = 8;
            this.cmbCategory.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbCategory.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbCategory.ItemHeight = 18;
            this.cmbCategory.Items.AddRange(new object[] {
            "Fruits",
            "Vegetables",
            "Dairy Products",
            "Bakery Products",
            "Beverages",
            "Snacks",
            "Rice and Grains",
            "Frozen Foods",
            "Canned and Packaged Foods"});
            this.cmbCategory.Location = new System.Drawing.Point(188, 76);
            this.cmbCategory.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbCategory.MaxDropDownItems = 10;
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(345, 24);
            this.cmbCategory.TabIndex = 15;
            // 
            // txtProductID
            // 
            this.txtProductID.BorderRadius = 8;
            this.txtProductID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtProductID.DefaultText = "";
            this.txtProductID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtProductID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtProductID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtProductID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtProductID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtProductID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtProductID.ForeColor = System.Drawing.Color.Black;
            this.txtProductID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtProductID.Location = new System.Drawing.Point(188, 10);
            this.txtProductID.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.txtProductID.Name = "txtProductID";
            this.txtProductID.PlaceholderForeColor = System.Drawing.Color.DarkGray;
            this.txtProductID.PlaceholderText = "";
            this.txtProductID.SelectedText = "";
            this.txtProductID.Size = new System.Drawing.Size(345, 29);
            this.txtProductID.TabIndex = 14;
            // 
            // btnClearAllProduct
            // 
            this.btnClearAllProduct.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnClearAllProduct.BorderRadius = 8;
            this.btnClearAllProduct.BorderThickness = 1;
            this.btnClearAllProduct.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnClearAllProduct.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnClearAllProduct.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnClearAllProduct.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnClearAllProduct.FillColor = System.Drawing.Color.Gray;
            this.btnClearAllProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearAllProduct.ForeColor = System.Drawing.Color.White;
            this.btnClearAllProduct.Location = new System.Drawing.Point(1025, 134);
            this.btnClearAllProduct.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.btnClearAllProduct.Name = "btnClearAllProduct";
            this.btnClearAllProduct.Size = new System.Drawing.Size(189, 49);
            this.btnClearAllProduct.TabIndex = 10;
            this.btnClearAllProduct.Text = "Clear All";
            this.btnClearAllProduct.Click += new System.EventHandler(this.btnClearAllProduct_Click);
            // 
            // btnProductSave
            // 
            this.btnProductSave.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnProductSave.BorderRadius = 8;
            this.btnProductSave.BorderThickness = 1;
            this.btnProductSave.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnProductSave.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnProductSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnProductSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnProductSave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnProductSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProductSave.ForeColor = System.Drawing.Color.White;
            this.btnProductSave.Location = new System.Drawing.Point(1025, 23);
            this.btnProductSave.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.btnProductSave.Name = "btnProductSave";
            this.btnProductSave.Size = new System.Drawing.Size(189, 52);
            this.btnProductSave.TabIndex = 11;
            this.btnProductSave.Text = "Save";
            this.btnProductSave.Click += new System.EventHandler(this.btnProductSave_Click);
            // 
            // btnProductRemove
            // 
            this.btnProductRemove.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnProductRemove.BorderRadius = 8;
            this.btnProductRemove.BorderThickness = 1;
            this.btnProductRemove.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnProductRemove.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnProductRemove.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnProductRemove.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnProductRemove.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnProductRemove.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProductRemove.ForeColor = System.Drawing.Color.White;
            this.btnProductRemove.Location = new System.Drawing.Point(1025, 80);
            this.btnProductRemove.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.btnProductRemove.Name = "btnProductRemove";
            this.btnProductRemove.Size = new System.Drawing.Size(189, 49);
            this.btnProductRemove.TabIndex = 12;
            this.btnProductRemove.Text = "Remove";
            this.btnProductRemove.Click += new System.EventHandler(this.btnProductRemove_Click);
            // 
            // txtStockQty
            // 
            this.txtStockQty.BorderRadius = 8;
            this.txtStockQty.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtStockQty.DefaultText = "";
            this.txtStockQty.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtStockQty.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtStockQty.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtStockQty.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtStockQty.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtStockQty.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtStockQty.ForeColor = System.Drawing.Color.Black;
            this.txtStockQty.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtStockQty.Location = new System.Drawing.Point(188, 138);
            this.txtStockQty.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.txtStockQty.Name = "txtStockQty";
            this.txtStockQty.PlaceholderForeColor = System.Drawing.Color.DarkGray;
            this.txtStockQty.PlaceholderText = "100";
            this.txtStockQty.SelectedText = "";
            this.txtStockQty.Size = new System.Drawing.Size(345, 29);
            this.txtStockQty.TabIndex = 8;
            // 
            // txtProductName
            // 
            this.txtProductName.BorderRadius = 8;
            this.txtProductName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtProductName.DefaultText = "";
            this.txtProductName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtProductName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtProductName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtProductName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtProductName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtProductName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtProductName.ForeColor = System.Drawing.Color.Black;
            this.txtProductName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtProductName.Location = new System.Drawing.Point(188, 42);
            this.txtProductName.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.PlaceholderForeColor = System.Drawing.Color.DarkGray;
            this.txtProductName.PlaceholderText = "e.g. Miniket Rice 5kg";
            this.txtProductName.SelectedText = "";
            this.txtProductName.Size = new System.Drawing.Size(345, 29);
            this.txtProductName.TabIndex = 7;
            // 
            // txtPrice
            // 
            this.txtPrice.BorderRadius = 8;
            this.txtPrice.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPrice.DefaultText = "";
            this.txtPrice.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtPrice.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtPrice.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPrice.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPrice.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPrice.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPrice.ForeColor = System.Drawing.Color.Black;
            this.txtPrice.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPrice.Location = new System.Drawing.Point(188, 106);
            this.txtPrice.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.PlaceholderForeColor = System.Drawing.Color.DarkGray;
            this.txtPrice.PlaceholderText = "5.00";
            this.txtPrice.SelectedText = "";
            this.txtPrice.Size = new System.Drawing.Size(345, 29);
            this.txtPrice.TabIndex = 7;
            // 
            // tbpStaffDetails
            // 
            this.tbpStaffDetails.Controls.Add(this.pnlStaffGridView);
            this.tbpStaffDetails.Controls.Add(this.btnClear);
            this.tbpStaffDetails.Controls.Add(this.txtSearchStaff);
            this.tbpStaffDetails.Controls.Add(this.pnlSatff);
            this.tbpStaffDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbpStaffDetails.Location = new System.Drawing.Point(4, 39);
            this.tbpStaffDetails.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.tbpStaffDetails.Name = "tbpStaffDetails";
            this.tbpStaffDetails.Padding = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.tbpStaffDetails.Size = new System.Drawing.Size(1259, 583);
            this.tbpStaffDetails.TabIndex = 1;
            this.tbpStaffDetails.Text = "Staff Details";
            this.tbpStaffDetails.UseVisualStyleBackColor = true;
            // 
            // pnlStaffGridView
            // 
            this.pnlStaffGridView.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right));
            this.pnlStaffGridView.Controls.Add(this.dgvStaff);
            this.pnlStaffGridView.Location = new System.Drawing.Point(3, 284);
            this.pnlStaffGridView.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlStaffGridView.Name = "pnlStaffGridView";
            this.pnlStaffGridView.Size = new System.Drawing.Size(1253, 298);
            this.pnlStaffGridView.TabIndex = 21;
            // 
            // dgvStaff
            // 
            this.dgvStaff.AllowUserToAddRows = false;
            this.dgvStaff.AllowUserToDeleteRows = false;
            this.dgvStaff.AllowUserToResizeColumns = false;
            this.dgvStaff.AllowUserToResizeRows = false;
            this.dgvStaff.BackgroundColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvStaff.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvStaff.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStaff.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.UserID,
            this.UserName,
            this.Password,
            this.Role,
            this.Status,
            this.CreatedDate});
            this.dgvStaff.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStaff.EnableHeadersVisualStyles = false;
            this.dgvStaff.GridColor = System.Drawing.Color.Silver;
            this.dgvStaff.Location = new System.Drawing.Point(0, 0);
            this.dgvStaff.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvStaff.MultiSelect = false;
            this.dgvStaff.Name = "dgvStaff";
            this.dgvStaff.ReadOnly = true;
            this.dgvStaff.RowHeadersVisible = false;
            this.dgvStaff.RowHeadersWidth = 82;
            this.dgvStaff.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvStaff.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvStaff.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStaff.Size = new System.Drawing.Size(1253, 298);
            this.dgvStaff.TabIndex = 15;
            this.dgvStaff.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStaff_CellClick);
            this.dgvStaff.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStaff_CellClick);
            // 
            // UserID
            // 
            this.UserID.DataPropertyName = "UserID";
            this.UserID.HeaderText = "User ID";
            this.UserID.MinimumWidth = 10;
            this.UserID.Name = "UserID";
            this.UserID.ReadOnly = true;
            this.UserID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.UserID.Width = 200;
            // 
            // UserName
            // 
            this.UserName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.UserName.DataPropertyName = "UserName";
            this.UserName.HeaderText = "User Name";
            this.UserName.MinimumWidth = 10;
            this.UserName.Name = "UserName";
            this.UserName.ReadOnly = true;
            this.UserName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Password
            // 
            this.Password.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Password.DataPropertyName = "Password";
            this.Password.HeaderText = "Password";
            this.Password.MinimumWidth = 10;
            this.Password.Name = "Password";
            this.Password.ReadOnly = true;
            this.Password.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Role
            // 
            this.Role.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Role.DataPropertyName = "Role";
            this.Role.HeaderText = "Role";
            this.Role.MinimumWidth = 10;
            this.Role.Name = "Role";
            this.Role.ReadOnly = true;
            this.Role.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Status
            // 
            this.Status.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Status.DataPropertyName = "Status";
            this.Status.HeaderText = "Status";
            this.Status.MinimumWidth = 10;
            this.Status.Name = "Status";
            this.Status.ReadOnly = true;
            this.Status.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // CreatedDate
            // 
            this.CreatedDate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.CreatedDate.DataPropertyName = "CreatedDate";
            this.CreatedDate.HeaderText = "Created Date";
            this.CreatedDate.MinimumWidth = 10;
            this.CreatedDate.Name = "CreatedDate";
            this.CreatedDate.ReadOnly = true;
            this.CreatedDate.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // btnClear
            // 
            this.btnClear.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnClear.BackColor = System.Drawing.Color.Transparent;
            this.btnClear.BorderRadius = 8;
            this.btnClear.BorderThickness = 1;
            this.btnClear.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnClear.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnClear.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnClear.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnClear.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.Black;
            this.btnClear.Location = new System.Drawing.Point(785, 224);
            this.btnClear.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(132, 27);
            this.btnClear.TabIndex = 20;
            this.btnClear.Text = "Clear";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // txtSearchStaff
            // 
            this.txtSearchStaff.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtSearchStaff.BorderRadius = 8;
            this.txtSearchStaff.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearchStaff.DefaultText = "";
            this.txtSearchStaff.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSearchStaff.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSearchStaff.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchStaff.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchStaff.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearchStaff.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearchStaff.ForeColor = System.Drawing.Color.Black;
            this.txtSearchStaff.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearchStaff.Location = new System.Drawing.Point(333, 224);
            this.txtSearchStaff.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.txtSearchStaff.Name = "txtSearchStaff";
            this.txtSearchStaff.PlaceholderForeColor = System.Drawing.Color.DarkGray;
            this.txtSearchStaff.PlaceholderText = "Search by username...";
            this.txtSearchStaff.SelectedText = "";
            this.txtSearchStaff.Size = new System.Drawing.Size(429, 27);
            this.txtSearchStaff.TabIndex = 16;
            this.txtSearchStaff.TextChanged += new System.EventHandler(this.txtSearchStaff_TextChanged);
            // 
            // pnlSatff
            // 
            this.pnlSatff.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right));
            this.pnlSatff.BackColor = System.Drawing.Color.Silver;
            this.pnlSatff.Controls.Add(this.btnChangeStaffSatus);
            this.pnlSatff.Controls.Add(this.cmbStatus);
            this.pnlSatff.Controls.Add(this.lblStatus);
            this.pnlSatff.Controls.Add(this.btnClearAllStaff);
            this.pnlSatff.Controls.Add(this.btnStaffRemove);
            this.pnlSatff.Controls.Add(this.btnStaffSave);
            this.pnlSatff.Controls.Add(this.txtUserName);
            this.pnlSatff.Controls.Add(this.txtUserID);
            this.pnlSatff.Controls.Add(this.cmbRole);
            this.pnlSatff.Controls.Add(this.dtpCreatedDate);
            this.pnlSatff.Controls.Add(this.txtPassword);
            this.pnlSatff.Controls.Add(this.lblCreatedDtae);
            this.pnlSatff.Controls.Add(this.lblPassword);
            this.pnlSatff.Controls.Add(this.lblRole);
            this.pnlSatff.Controls.Add(this.lblUserID);
            this.pnlSatff.Controls.Add(this.lblUserName);
            this.pnlSatff.Location = new System.Drawing.Point(0, 0);
            this.pnlSatff.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlSatff.Name = "pnlSatff";
            this.pnlSatff.Size = new System.Drawing.Size(1256, 208);
            this.pnlSatff.TabIndex = 0;
            // 
            // btnChangeStaffSatus
            // 
            this.btnChangeStaffSatus.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnChangeStaffSatus.BorderRadius = 8;
            this.btnChangeStaffSatus.BorderThickness = 1;
            this.btnChangeStaffSatus.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnChangeStaffSatus.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnChangeStaffSatus.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnChangeStaffSatus.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnChangeStaffSatus.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnChangeStaffSatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChangeStaffSatus.ForeColor = System.Drawing.Color.White;
            this.btnChangeStaffSatus.Location = new System.Drawing.Point(843, 113);
            this.btnChangeStaffSatus.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.btnChangeStaffSatus.Name = "btnChangeStaffSatus";
            this.btnChangeStaffSatus.Size = new System.Drawing.Size(189, 52);
            this.btnChangeStaffSatus.TabIndex = 33;
            this.btnChangeStaffSatus.Text = "Change Status";
            this.btnChangeStaffSatus.Click += new System.EventHandler(this.btnChangeStaffSatus_Click);
            // 
            // cmbStatus
            // 
            this.cmbStatus.BackColor = System.Drawing.Color.Transparent;
            this.cmbStatus.BorderRadius = 8;
            this.cmbStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbStatus.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbStatus.ItemHeight = 18;
            this.cmbStatus.Items.AddRange(new object[] {
            "Active",
            "Inactive"});
            this.cmbStatus.Location = new System.Drawing.Point(171, 139);
            this.cmbStatus.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbStatus.MaxDropDownItems = 10;
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(345, 24);
            this.cmbStatus.TabIndex = 32;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.Color.Black;
            this.lblStatus.Location = new System.Drawing.Point(23, 142);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(145, 26);
            this.lblStatus.TabIndex = 31;
            this.lblStatus.Text = "Status";
            // 
            // btnClearAllStaff
            // 
            this.btnClearAllStaff.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnClearAllStaff.BackColor = System.Drawing.Color.Silver;
            this.btnClearAllStaff.BorderRadius = 8;
            this.btnClearAllStaff.BorderThickness = 1;
            this.btnClearAllStaff.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnClearAllStaff.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnClearAllStaff.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnClearAllStaff.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnClearAllStaff.FillColor = System.Drawing.Color.Gray;
            this.btnClearAllStaff.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearAllStaff.ForeColor = System.Drawing.Color.White;
            this.btnClearAllStaff.Location = new System.Drawing.Point(1057, 113);
            this.btnClearAllStaff.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.btnClearAllStaff.Name = "btnClearAllStaff";
            this.btnClearAllStaff.Size = new System.Drawing.Size(189, 52);
            this.btnClearAllStaff.TabIndex = 29;
            this.btnClearAllStaff.Text = "Clear All";
            this.btnClearAllStaff.Click += new System.EventHandler(this.btnClearAllStaff_Click);
            // 
            // btnStaffRemove
            // 
            this.btnStaffRemove.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnStaffRemove.BorderRadius = 8;
            this.btnStaffRemove.BorderThickness = 1;
            this.btnStaffRemove.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnStaffRemove.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnStaffRemove.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnStaffRemove.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnStaffRemove.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnStaffRemove.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStaffRemove.ForeColor = System.Drawing.Color.White;
            this.btnStaffRemove.Location = new System.Drawing.Point(1057, 44);
            this.btnStaffRemove.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.btnStaffRemove.Name = "btnStaffRemove";
            this.btnStaffRemove.Size = new System.Drawing.Size(189, 52);
            this.btnStaffRemove.TabIndex = 28;
            this.btnStaffRemove.Text = "Remove";
            this.btnStaffRemove.Click += new System.EventHandler(this.btnStaffRemove_Click);
            // 
            // btnStaffSave
            // 
            this.btnStaffSave.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnStaffSave.BorderRadius = 8;
            this.btnStaffSave.BorderThickness = 1;
            this.btnStaffSave.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnStaffSave.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnStaffSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnStaffSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnStaffSave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnStaffSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStaffSave.ForeColor = System.Drawing.Color.White;
            this.btnStaffSave.Location = new System.Drawing.Point(843, 44);
            this.btnStaffSave.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.btnStaffSave.Name = "btnStaffSave";
            this.btnStaffSave.Size = new System.Drawing.Size(189, 52);
            this.btnStaffSave.TabIndex = 27;
            this.btnStaffSave.Text = "Save";
            this.btnStaffSave.Click += new System.EventHandler(this.btnStaffSave_Click);
            // 
            // txtUserName
            // 
            this.txtUserName.BorderRadius = 8;
            this.txtUserName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUserName.DefaultText = "";
            this.txtUserName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtUserName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtUserName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtUserName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtUserName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtUserName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtUserName.ForeColor = System.Drawing.Color.Black;
            this.txtUserName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtUserName.Location = new System.Drawing.Point(171, 41);
            this.txtUserName.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.PlaceholderForeColor = System.Drawing.Color.DarkGray;
            this.txtUserName.PlaceholderText = "e.g. Abu Bakar";
            this.txtUserName.SelectedText = "";
            this.txtUserName.Size = new System.Drawing.Size(345, 29);
            this.txtUserName.TabIndex = 26;
            // 
            // txtUserID
            // 
            this.txtUserID.BorderRadius = 8;
            this.txtUserID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUserID.DefaultText = "";
            this.txtUserID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtUserID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtUserID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtUserID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtUserID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtUserID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtUserID.ForeColor = System.Drawing.Color.Black;
            this.txtUserID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtUserID.Location = new System.Drawing.Point(171, 9);
            this.txtUserID.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.txtUserID.Name = "txtUserID";
            this.txtUserID.PlaceholderForeColor = System.Drawing.Color.DarkGray;
            this.txtUserID.PlaceholderText = "";
            this.txtUserID.SelectedText = "";
            this.txtUserID.Size = new System.Drawing.Size(345, 29);
            this.txtUserID.TabIndex = 25;
            // 
            // cmbRole
            // 
            this.cmbRole.BackColor = System.Drawing.Color.Transparent;
            this.cmbRole.BorderRadius = 8;
            this.cmbRole.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbRole.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbRole.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbRole.ItemHeight = 18;
            this.cmbRole.Items.AddRange(new object[] {
            "Admin",
            "Salesman"});
            this.cmbRole.Location = new System.Drawing.Point(171, 107);
            this.cmbRole.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbRole.MaxDropDownItems = 10;
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(345, 24);
            this.cmbRole.TabIndex = 24;
            // 
            // dtpCreatedDate
            // 
            this.dtpCreatedDate.Checked = true;
            this.dtpCreatedDate.FillColor = System.Drawing.Color.White;
            this.dtpCreatedDate.FocusedColor = System.Drawing.Color.White;
            this.dtpCreatedDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpCreatedDate.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpCreatedDate.Location = new System.Drawing.Point(171, 169);
            this.dtpCreatedDate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpCreatedDate.MaxDate = new System.DateTime(2030, 1, 1, 0, 0, 0, 0);
            this.dtpCreatedDate.MinDate = new System.DateTime(2026, 7, 28, 0, 0, 0, 0);
            this.dtpCreatedDate.Name = "dtpCreatedDate";
            this.dtpCreatedDate.Size = new System.Drawing.Size(345, 29);
            this.dtpCreatedDate.TabIndex = 23;
            this.dtpCreatedDate.Value = new System.DateTime(2026, 12, 22, 14, 11, 28, 0);
            // 
            // txtPassword
            // 
            this.txtPassword.BorderRadius = 8;
            this.txtPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPassword.DefaultText = "";
            this.txtPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPassword.ForeColor = System.Drawing.Color.Black;
            this.txtPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPassword.Location = new System.Drawing.Point(171, 73);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PlaceholderForeColor = System.Drawing.Color.DarkGray;
            this.txtPassword.PlaceholderText = "";
            this.txtPassword.SelectedText = "";
            this.txtPassword.Size = new System.Drawing.Size(345, 29);
            this.txtPassword.TabIndex = 21;
            // 
            // lblCreatedDtae
            // 
            this.lblCreatedDtae.AutoSize = true;
            this.lblCreatedDtae.BackColor = System.Drawing.Color.Transparent;
            this.lblCreatedDtae.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCreatedDtae.ForeColor = System.Drawing.Color.Black;
            this.lblCreatedDtae.Location = new System.Drawing.Point(23, 174);
            this.lblCreatedDtae.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.lblCreatedDtae.Name = "lblCreatedDtae";
            this.lblCreatedDtae.Size = new System.Drawing.Size(145, 26);
            this.lblCreatedDtae.TabIndex = 19;
            this.lblCreatedDtae.Text = "Created Date";
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.BackColor = System.Drawing.Color.Transparent;
            this.lblPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassword.ForeColor = System.Drawing.Color.Black;
            this.lblPassword.Location = new System.Drawing.Point(23, 78);
            this.lblPassword.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(145, 26);
            this.lblPassword.TabIndex = 18;
            this.lblPassword.Text = "Password";
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.BackColor = System.Drawing.Color.Transparent;
            this.lblRole.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRole.ForeColor = System.Drawing.Color.Black;
            this.lblRole.Location = new System.Drawing.Point(23, 110);
            this.lblRole.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(145, 26);
            this.lblRole.TabIndex = 17;
            this.lblRole.Text = "Role";
            // 
            // lblUserID
            // 
            this.lblUserID.AutoSize = true;
            this.lblUserID.BackColor = System.Drawing.Color.Transparent;
            this.lblUserID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserID.ForeColor = System.Drawing.Color.Black;
            this.lblUserID.Location = new System.Drawing.Point(23, 14);
            this.lblUserID.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.lblUserID.Name = "lblUserID";
            this.lblUserID.Size = new System.Drawing.Size(145, 26);
            this.lblUserID.TabIndex = 16;
            this.lblUserID.Text = "User ID";
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.BackColor = System.Drawing.Color.Transparent;
            this.lblUserName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserName.ForeColor = System.Drawing.Color.Black;
            this.lblUserName.Location = new System.Drawing.Point(23, 46);
            this.lblUserName.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(145, 26);
            this.lblUserName.TabIndex = 15;
            this.lblUserName.Text = "User Name";
            // 
            // tbpSalesReport
            // 
            this.tbpSalesReport.Controls.Add(this.pnlSalesReportDataGridView);
            this.tbpSalesReport.Controls.Add(this.btnClearReportSearch);
            this.tbpSalesReport.Controls.Add(this.txtSearchreport);
            this.tbpSalesReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbpSalesReport.Location = new System.Drawing.Point(4, 39);
            this.tbpSalesReport.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.tbpSalesReport.Name = "tbpSalesReport";
            this.tbpSalesReport.Padding = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.tbpSalesReport.Size = new System.Drawing.Size(1259, 583);
            this.tbpSalesReport.TabIndex = 2;
            this.tbpSalesReport.Text = "Sales Report";
            this.tbpSalesReport.UseVisualStyleBackColor = true;
            // 
            // pnlSalesReportDataGridView
            // 
            this.pnlSalesReportDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right));
            this.pnlSalesReportDataGridView.Controls.Add(this.dgvSalesReport);
            this.pnlSalesReportDataGridView.Location = new System.Drawing.Point(3, 100);
            this.pnlSalesReportDataGridView.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlSalesReportDataGridView.Name = "pnlSalesReportDataGridView";
            this.pnlSalesReportDataGridView.Size = new System.Drawing.Size(1253, 482);
            this.pnlSalesReportDataGridView.TabIndex = 21;
            // 
            // dgvSalesReport
            // 
            this.dgvSalesReport.AllowUserToAddRows = false;
            this.dgvSalesReport.AllowUserToDeleteRows = false;
            this.dgvSalesReport.BackgroundColor = System.Drawing.Color.Silver;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSalesReport.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvSalesReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSalesReport.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.InvoiceNo,
            this.SalesmenName,
            this.SubTotal,
            this.GrandTotal,
            this.PaymentMethod,
            this.DateTime});
            this.dgvSalesReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSalesReport.EnableHeadersVisualStyles = false;
            this.dgvSalesReport.Location = new System.Drawing.Point(0, 0);
            this.dgvSalesReport.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvSalesReport.MultiSelect = false;
            this.dgvSalesReport.Name = "dgvSalesReport";
            this.dgvSalesReport.ReadOnly = true;
            this.dgvSalesReport.RowHeadersVisible = false;
            this.dgvSalesReport.RowHeadersWidth = 82;
            this.dgvSalesReport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSalesReport.Size = new System.Drawing.Size(1253, 482);
            this.dgvSalesReport.TabIndex = 20;
            // 
            // InvoiceNo
            // 
            this.InvoiceNo.DataPropertyName = "InvoiceNo";
            this.InvoiceNo.HeaderText = "Invoice No";
            this.InvoiceNo.MinimumWidth = 10;
            this.InvoiceNo.Name = "InvoiceNo";
            this.InvoiceNo.ReadOnly = true;
            this.InvoiceNo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.InvoiceNo.Width = 200;
            // 
            // SalesmenName
            // 
            this.SalesmenName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.SalesmenName.DataPropertyName = "SalesmenName";
            this.SalesmenName.HeaderText = "Salesmen Name";
            this.SalesmenName.MinimumWidth = 10;
            this.SalesmenName.Name = "SalesmenName";
            this.SalesmenName.ReadOnly = true;
            // 
            // SubTotal
            // 
            this.SubTotal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.SubTotal.DataPropertyName = "SubTotal";
            this.SubTotal.HeaderText = "Subtotal";
            this.SubTotal.MinimumWidth = 10;
            this.SubTotal.Name = "SubTotal";
            this.SubTotal.ReadOnly = true;
            // 
            // GrandTotal
            // 
            this.GrandTotal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.GrandTotal.DataPropertyName = "GrandTotal";
            this.GrandTotal.HeaderText = "Grand Total";
            this.GrandTotal.MinimumWidth = 10;
            this.GrandTotal.Name = "GrandTotal";
            this.GrandTotal.ReadOnly = true;
            // 
            // PaymentMethod
            // 
            this.PaymentMethod.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.PaymentMethod.DataPropertyName = "PaymentMethod";
            this.PaymentMethod.HeaderText = "Payment Method";
            this.PaymentMethod.MinimumWidth = 10;
            this.PaymentMethod.Name = "PaymentMethod";
            this.PaymentMethod.ReadOnly = true;
            // 
            // DateTime
            // 
            this.DateTime.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.DateTime.DataPropertyName = "DateTime";
            this.DateTime.HeaderText = "Date and Time";
            this.DateTime.MinimumWidth = 10;
            this.DateTime.Name = "DateTime";
            this.DateTime.ReadOnly = true;
            // 
            // btnClearReportSearch
            // 
            this.btnClearReportSearch.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnClearReportSearch.BackColor = System.Drawing.Color.Transparent;
            this.btnClearReportSearch.BorderRadius = 8;
            this.btnClearReportSearch.BorderThickness = 1;
            this.btnClearReportSearch.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnClearReportSearch.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnClearReportSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnClearReportSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnClearReportSearch.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnClearReportSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearReportSearch.ForeColor = System.Drawing.Color.Black;
            this.btnClearReportSearch.Location = new System.Drawing.Point(788, 33);
            this.btnClearReportSearch.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.btnClearReportSearch.Name = "btnClearReportSearch";
            this.btnClearReportSearch.Size = new System.Drawing.Size(132, 27);
            this.btnClearReportSearch.TabIndex = 19;
            this.btnClearReportSearch.Text = "Clear";
            this.btnClearReportSearch.Click += new System.EventHandler(this.btnSearchReport_Click);
            // 
            // txtSearchreport
            // 
            this.txtSearchreport.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtSearchreport.BorderRadius = 8;
            this.txtSearchreport.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearchreport.DefaultText = "";
            this.txtSearchreport.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSearchreport.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSearchreport.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchreport.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSearchreport.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearchreport.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSearchreport.ForeColor = System.Drawing.Color.Black;
            this.txtSearchreport.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtSearchreport.Location = new System.Drawing.Point(335, 33);
            this.txtSearchreport.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.txtSearchreport.Name = "txtSearchreport";
            this.txtSearchreport.PlaceholderForeColor = System.Drawing.Color.DarkGray;
            this.txtSearchreport.PlaceholderText = "Search by salesman name or invoice no...";
            this.txtSearchreport.SelectedText = "";
            this.txtSearchreport.Size = new System.Drawing.Size(429, 27);
            this.txtSearchreport.TabIndex = 18;
            this.txtSearchreport.TextChanged += new System.EventHandler(this.txtSearchreport_TextChanged);
            // 
            // lblProductID
            // 
            this.lblProductID.AutoSize = true;
            this.lblProductID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductID.Location = new System.Drawing.Point(8, 15);
            this.lblProductID.Name = "lblProductID";
            this.lblProductID.Size = new System.Drawing.Size(109, 20);
            this.lblProductID.TabIndex = 18;
            this.lblProductID.Text = "Product ID";
            // 
            // lblExpiryDate
            // 
            this.lblExpiryDate.AutoSize = true;
            this.lblExpiryDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExpiryDate.Location = new System.Drawing.Point(8, 175);
            this.lblExpiryDate.Name = "lblExpiryDate";
            this.lblExpiryDate.Size = new System.Drawing.Size(107, 20);
            this.lblExpiryDate.TabIndex = 20;
            this.lblExpiryDate.Text = "Expiry Date";
            // 
            // lblStockQty
            // 
            this.lblStockQty.AutoSize = true;
            this.lblStockQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStockQty.Location = new System.Drawing.Point(8, 143);
            this.lblStockQty.Name = "lblStockQty";
            this.lblStockQty.Size = new System.Drawing.Size(85, 20);
            this.lblStockQty.TabIndex = 21;
            this.lblStockQty.Text = "Stock Quantity";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrice.Location = new System.Drawing.Point(8, 111);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(117, 20);
            this.lblPrice.TabIndex = 22;
            this.lblPrice.Text = "Price (BDT)";
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategory.Location = new System.Drawing.Point(8, 79);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(84, 20);
            this.lblCategory.TabIndex = 23;
            this.lblCategory.Text = "Category";
            // 
            // lblProductName
            // 
            this.lblProductName.AutoSize = true;
            this.lblProductName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductName.Location = new System.Drawing.Point(8, 47);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(138, 20);
            this.lblProductName.TabIndex = 24;
            this.lblProductName.Text = "Product Name";
            // 
            // Admin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1267, 708);
            this.Controls.Add(this.tbcAdmin);
            this.Controls.Add(this.pnlFormAdmin);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.Name = "Admin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Grocery Store Management System - Admin";
            this.Load += new System.EventHandler(this.FormAdmin_Load);
            this.pnlFormAdmin.ResumeLayout(false);
            this.tbcAdmin.ResumeLayout(false);
            this.tbpInventory.ResumeLayout(false);
            this.pnlInventoryGridView.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.pnlProduct.ResumeLayout(false);
            this.pnlProduct.PerformLayout();
            this.tbpStaffDetails.ResumeLayout(false);
            this.pnlStaffGridView.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStaff)).EndInit();
            this.pnlSatff.ResumeLayout(false);
            this.pnlSatff.PerformLayout();
            this.tbpSalesReport.ResumeLayout(false);
            this.pnlSalesReportDataGridView.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSalesReport)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlFormAdmin;
        private Guna.UI2.WinForms.Guna2ControlBox cnbCloseBox;
        private Guna.UI2.WinForms.Guna2ControlBox cnbMaximizeBox;
        private Guna.UI2.WinForms.Guna2ControlBox cnbMinimizeBox;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblAdminPanel;
        private Guna.UI2.WinForms.Guna2Button btnLogout;
        private Guna.UI2.WinForms.Guna2Button btnResetPassword;
        private Guna.UI2.WinForms.Guna2DragControl dcAdmin;
        private Guna.UI2.WinForms.Guna2TabControl tbcAdmin;
        private System.Windows.Forms.TabPage tbpInventory;
        private System.Windows.Forms.TabPage tbpStaffDetails;
        private System.Windows.Forms.TabPage tbpSalesReport;
        private Guna.UI2.WinForms.Guna2Panel pnlProduct;
        private Guna.UI2.WinForms.Guna2TextBox txtStockQty;
        private Guna.UI2.WinForms.Guna2TextBox txtProductName;
        private Guna.UI2.WinForms.Guna2TextBox txtPrice;
        private Guna.UI2.WinForms.Guna2Button btnClearAllProduct;
        private Guna.UI2.WinForms.Guna2Button btnProductSave;
        private Guna.UI2.WinForms.Guna2Button btnProductRemove;
        private Guna.UI2.WinForms.Guna2TextBox txtProductID;
        private System.Windows.Forms.Label lblSupplier;
        private Guna.UI2.WinForms.Guna2ComboBox cmbSupplier;
        private Guna.UI2.WinForms.Guna2ComboBox cmbCategory;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpExpiryDate;
        private Guna.UI2.WinForms.Guna2TextBox txtSearchProduct;
        private Guna.UI2.WinForms.Guna2Button btnSearchProduct;
        private System.Windows.Forms.DataGridView dgvProducts;
        private Guna.UI2.WinForms.Guna2Panel pnlSatff;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label lblUserID;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblCreatedDtae;
        private Guna.UI2.WinForms.Guna2TextBox txtUserName;
        private Guna.UI2.WinForms.Guna2TextBox txtUserID;
        private Guna.UI2.WinForms.Guna2ComboBox cmbRole;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpCreatedDate;
        private Guna.UI2.WinForms.Guna2TextBox txtPassword;
        private Guna.UI2.WinForms.Guna2Button btnClearAllStaff;
        private Guna.UI2.WinForms.Guna2Button btnStaffRemove;
        private Guna.UI2.WinForms.Guna2Button btnStaffSave;
        private System.Windows.Forms.DataGridView dgvStaff;
        private Guna.UI2.WinForms.Guna2TextBox txtSearchStaff;
        private Guna.UI2.WinForms.Guna2ComboBox cmbStatus;
        private System.Windows.Forms.Label lblStatus;
        private Guna.UI2.WinForms.Guna2Button btnChangeStaffSatus;
        private Guna.UI2.WinForms.Guna2Button btnClearReportSearch;
        private Guna.UI2.WinForms.Guna2TextBox txtSearchreport;
        private System.Windows.Forms.DataGridView dgvSalesReport;
        private System.Windows.Forms.DataGridViewTextBoxColumn UserID;
        private System.Windows.Forms.DataGridViewTextBoxColumn UserName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Password;
        private System.Windows.Forms.DataGridViewTextBoxColumn Role;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn CreatedDate;
        private Guna.UI2.WinForms.Guna2Button btnClear;
        private Guna.UI2.WinForms.Guna2Button btnShowAllDetails;
        private System.Windows.Forms.Panel pnlInventoryGridView;
        private System.Windows.Forms.Panel pnlStaffGridView;
        private System.Windows.Forms.Panel pnlSalesReportDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Category;
        private System.Windows.Forms.DataGridViewTextBoxColumn UnitPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn StockQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn ExpiryDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Supplier;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvoiceNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn SalesmenName;
        private System.Windows.Forms.DataGridViewTextBoxColumn SubTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn GrandTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn PaymentMethod;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateTime;
        private System.Windows.Forms.Label lblProductID;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblStockQty;
        private System.Windows.Forms.Label lblExpiryDate;
    }
}