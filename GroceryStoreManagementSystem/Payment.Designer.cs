namespace GroceryStoreManagementSystem
{
    partial class frmPayment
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
            this.pnlHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.cnbCloseBox = new Guna.UI2.WinForms.Guna2ControlBox();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblAmount = new System.Windows.Forms.Label();
            this.lblAmountValue = new System.Windows.Forms.Label();
            this.lblChooseMethod = new System.Windows.Forms.Label();
            this.btnCash = new Guna.UI2.WinForms.Guna2Button();
            this.btnMobileBanking = new Guna.UI2.WinForms.Guna2Button();
            this.btnBank = new Guna.UI2.WinForms.Guna2Button();
            this.pnlCash = new System.Windows.Forms.Panel();
            this.lblCashReceived = new System.Windows.Forms.Label();
            this.txtCashReceived = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblChange = new System.Windows.Forms.Label();
            this.lblChangeValue = new System.Windows.Forms.Label();
            this.pnlOnline = new System.Windows.Forms.Panel();
            this.lblProvider = new System.Windows.Forms.Label();
            this.cmbProvider = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblTransactionID = new System.Windows.Forms.Label();
            this.txtTransactionID = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblDemoNote = new System.Windows.Forms.Label();
            this.btnConfirm = new Guna.UI2.WinForms.Guna2Button();
            this.btnCancel = new Guna.UI2.WinForms.Guna2Button();
            this.guna2DragControl1 = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.pnlHeader.SuspendLayout();
            this.pnlCash.SuspendLayout();
            this.pnlOnline.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.cnbCloseBox);
            this.pnlHeader.Controls.Add(this.lblHeader);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(460, 50);
            this.pnlHeader.TabIndex = 1;
            // 
            // cnbCloseBox
            // 
            this.cnbCloseBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cnbCloseBox.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(152)))), ((int)(((byte)(166)))));
            this.cnbCloseBox.IconColor = System.Drawing.Color.Black;
            this.cnbCloseBox.Location = new System.Drawing.Point(424, 17);
            this.cnbCloseBox.Name = "cnbCloseBox";
            this.cnbCloseBox.Size = new System.Drawing.Size(20, 16);
            this.cnbCloseBox.TabIndex = 2;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.BackColor = System.Drawing.Color.Transparent;
            this.lblHeader.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Text = "Payment";
            this.lblHeader.Location = new System.Drawing.Point(18, 14);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(80, 20);
            this.lblHeader.TabIndex = 3;
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = false;
            this.lblAmount.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmount.ForeColor = System.Drawing.Color.Black;
            this.lblAmount.Text = "Amount to Pay";
            this.lblAmount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAmount.Location = new System.Drawing.Point(20, 60);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(420, 22);
            this.lblAmount.TabIndex = 4;
            // 
            // lblAmountValue
            // 
            this.lblAmountValue.AutoSize = false;
            this.lblAmountValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmountValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.lblAmountValue.Text = "0.00";
            this.lblAmountValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAmountValue.Location = new System.Drawing.Point(20, 82);
            this.lblAmountValue.Name = "lblAmountValue";
            this.lblAmountValue.Size = new System.Drawing.Size(420, 42);
            this.lblAmountValue.TabIndex = 5;
            // 
            // lblChooseMethod
            // 
            this.lblChooseMethod.AutoSize = false;
            this.lblChooseMethod.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChooseMethod.ForeColor = System.Drawing.Color.Black;
            this.lblChooseMethod.Text = "Choose Payment Method";
            this.lblChooseMethod.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblChooseMethod.Location = new System.Drawing.Point(20, 132);
            this.lblChooseMethod.Name = "lblChooseMethod";
            this.lblChooseMethod.Size = new System.Drawing.Size(420, 22);
            this.lblChooseMethod.TabIndex = 6;
            // 
            // btnCash
            // 
            this.btnCash.BorderRadius = 8;
            this.btnCash.BorderThickness = 1;
            this.btnCash.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnCash.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCash.ForeColor = System.Drawing.Color.White;
            this.btnCash.Text = "Cash";
            this.btnCash.Location = new System.Drawing.Point(20, 160);
            this.btnCash.Name = "btnCash";
            this.btnCash.Size = new System.Drawing.Size(130, 42);
            this.btnCash.TabIndex = 7;
            this.btnCash.Click += new System.EventHandler(this.btnCash_Click);
            // 
            // btnMobileBanking
            // 
            this.btnMobileBanking.BorderRadius = 8;
            this.btnMobileBanking.BorderThickness = 1;
            this.btnMobileBanking.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnMobileBanking.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMobileBanking.ForeColor = System.Drawing.Color.White;
            this.btnMobileBanking.Text = "Mobile Banking";
            this.btnMobileBanking.Location = new System.Drawing.Point(165, 160);
            this.btnMobileBanking.Name = "btnMobileBanking";
            this.btnMobileBanking.Size = new System.Drawing.Size(130, 42);
            this.btnMobileBanking.TabIndex = 8;
            this.btnMobileBanking.Click += new System.EventHandler(this.btnMobileBanking_Click);
            // 
            // btnBank
            // 
            this.btnBank.BorderRadius = 8;
            this.btnBank.BorderThickness = 1;
            this.btnBank.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnBank.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBank.ForeColor = System.Drawing.Color.White;
            this.btnBank.Text = "Bank";
            this.btnBank.Location = new System.Drawing.Point(310, 160);
            this.btnBank.Name = "btnBank";
            this.btnBank.Size = new System.Drawing.Size(130, 42);
            this.btnBank.TabIndex = 9;
            this.btnBank.Click += new System.EventHandler(this.btnBank_Click);
            // 
            // pnlCash
            // 
            this.pnlCash.Controls.Add(this.lblCashReceived);
            this.pnlCash.Controls.Add(this.txtCashReceived);
            this.pnlCash.Controls.Add(this.lblChange);
            this.pnlCash.Controls.Add(this.lblChangeValue);
            this.pnlCash.Location = new System.Drawing.Point(20, 216);
            this.pnlCash.Name = "pnlCash";
            this.pnlCash.Size = new System.Drawing.Size(420, 150);
            this.pnlCash.TabIndex = 10;
            // 
            // lblCashReceived
            // 
            this.lblCashReceived.AutoSize = false;
            this.lblCashReceived.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCashReceived.ForeColor = System.Drawing.Color.Black;
            this.lblCashReceived.Text = "Cash Received";
            this.lblCashReceived.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCashReceived.Location = new System.Drawing.Point(0, 4);
            this.lblCashReceived.Name = "lblCashReceived";
            this.lblCashReceived.Size = new System.Drawing.Size(420, 22);
            this.lblCashReceived.TabIndex = 11;
            // 
            // txtCashReceived
            // 
            this.txtCashReceived.BorderRadius = 8;
            this.txtCashReceived.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCashReceived.DefaultText = "";
            this.txtCashReceived.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCashReceived.ForeColor = System.Drawing.Color.Black;
            this.txtCashReceived.PlaceholderText = "Enter the amount given by the customer";
            this.txtCashReceived.SelectedText = "";
            this.txtCashReceived.Location = new System.Drawing.Point(0, 30);
            this.txtCashReceived.Name = "txtCashReceived";
            this.txtCashReceived.Size = new System.Drawing.Size(420, 36);
            this.txtCashReceived.TabIndex = 12;
            this.txtCashReceived.TextChanged += new System.EventHandler(this.txtCashReceived_TextChanged);
            // 
            // lblChange
            // 
            this.lblChange.AutoSize = false;
            this.lblChange.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChange.ForeColor = System.Drawing.Color.Black;
            this.lblChange.Text = "Change to Return";
            this.lblChange.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblChange.Location = new System.Drawing.Point(0, 84);
            this.lblChange.Name = "lblChange";
            this.lblChange.Size = new System.Drawing.Size(200, 30);
            this.lblChange.TabIndex = 13;
            // 
            // lblChangeValue
            // 
            this.lblChangeValue.AutoSize = false;
            this.lblChangeValue.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChangeValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.lblChangeValue.Text = "0.00";
            this.lblChangeValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblChangeValue.Location = new System.Drawing.Point(220, 84);
            this.lblChangeValue.Name = "lblChangeValue";
            this.lblChangeValue.Size = new System.Drawing.Size(200, 30);
            this.lblChangeValue.TabIndex = 14;
            // 
            // pnlOnline
            // 
            this.pnlOnline.Controls.Add(this.lblProvider);
            this.pnlOnline.Controls.Add(this.cmbProvider);
            this.pnlOnline.Controls.Add(this.lblTransactionID);
            this.pnlOnline.Controls.Add(this.txtTransactionID);
            this.pnlOnline.Visible = false;
            this.pnlOnline.Location = new System.Drawing.Point(20, 216);
            this.pnlOnline.Name = "pnlOnline";
            this.pnlOnline.Size = new System.Drawing.Size(420, 150);
            this.pnlOnline.TabIndex = 15;
            // 
            // lblProvider
            // 
            this.lblProvider.AutoSize = false;
            this.lblProvider.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProvider.ForeColor = System.Drawing.Color.Black;
            this.lblProvider.Text = "Provider";
            this.lblProvider.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblProvider.Location = new System.Drawing.Point(0, 4);
            this.lblProvider.Name = "lblProvider";
            this.lblProvider.Size = new System.Drawing.Size(420, 22);
            this.lblProvider.TabIndex = 16;
            // 
            // cmbProvider
            // 
            this.cmbProvider.BackColor = System.Drawing.Color.Transparent;
            this.cmbProvider.BorderRadius = 8;
            this.cmbProvider.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbProvider.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProvider.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbProvider.ForeColor = System.Drawing.Color.Black;
            this.cmbProvider.ItemHeight = 30;
            this.cmbProvider.Location = new System.Drawing.Point(0, 30);
            this.cmbProvider.Name = "cmbProvider";
            this.cmbProvider.Size = new System.Drawing.Size(420, 36);
            this.cmbProvider.TabIndex = 17;
            // 
            // lblTransactionID
            // 
            this.lblTransactionID.AutoSize = false;
            this.lblTransactionID.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTransactionID.ForeColor = System.Drawing.Color.Black;
            this.lblTransactionID.Text = "Transaction ID (demo)";
            this.lblTransactionID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTransactionID.Location = new System.Drawing.Point(0, 78);
            this.lblTransactionID.Name = "lblTransactionID";
            this.lblTransactionID.Size = new System.Drawing.Size(420, 22);
            this.lblTransactionID.TabIndex = 18;
            // 
            // txtTransactionID
            // 
            this.txtTransactionID.BorderRadius = 8;
            this.txtTransactionID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTransactionID.DefaultText = "";
            this.txtTransactionID.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTransactionID.ForeColor = System.Drawing.Color.Black;
            this.txtTransactionID.ReadOnly = true;
            this.txtTransactionID.SelectedText = "";
            this.txtTransactionID.Location = new System.Drawing.Point(0, 104);
            this.txtTransactionID.Name = "txtTransactionID";
            this.txtTransactionID.Size = new System.Drawing.Size(420, 36);
            this.txtTransactionID.TabIndex = 19;
            // 
            // lblDemoNote
            // 
            this.lblDemoNote.AutoSize = false;
            this.lblDemoNote.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDemoNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.lblDemoNote.Text = "Demo payment: no real money is moved.";
            this.lblDemoNote.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDemoNote.Location = new System.Drawing.Point(20, 374);
            this.lblDemoNote.Name = "lblDemoNote";
            this.lblDemoNote.Size = new System.Drawing.Size(420, 20);
            this.lblDemoNote.TabIndex = 20;
            // 
            // btnConfirm
            // 
            this.btnConfirm.BorderRadius = 8;
            this.btnConfirm.BorderThickness = 1;
            this.btnConfirm.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnConfirm.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfirm.ForeColor = System.Drawing.Color.White;
            this.btnConfirm.Text = "Confirm Payment";
            this.btnConfirm.Location = new System.Drawing.Point(20, 402);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(240, 44);
            this.btnConfirm.TabIndex = 21;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BorderRadius = 8;
            this.btnCancel.BorderThickness = 1;
            this.btnCancel.FillColor = System.Drawing.Color.Transparent;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.Black;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Location = new System.Drawing.Point(275, 402);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(165, 44);
            this.btnCancel.TabIndex = 22;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // guna2DragControl1
            // 
            this.guna2DragControl1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2DragControl1.TargetControl = this.pnlHeader;
            this.guna2DragControl1.UseTransparentDrag = true;
            // 
            // frmPayment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(460, 464);
            this.Controls.Add(this.pnlCash);
            this.Controls.Add(this.pnlOnline);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.lblAmountValue);
            this.Controls.Add(this.lblChooseMethod);
            this.Controls.Add(this.btnCash);
            this.Controls.Add(this.btnMobileBanking);
            this.Controls.Add(this.btnBank);
            this.Controls.Add(this.lblDemoNote);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmPayment";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Payment";
            this.Load += new System.EventHandler(this.frmPayment_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlCash.ResumeLayout(false);
            this.pnlOnline.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlHeader;
        private Guna.UI2.WinForms.Guna2ControlBox cnbCloseBox;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.Label lblAmountValue;
        private System.Windows.Forms.Label lblChooseMethod;
        private Guna.UI2.WinForms.Guna2Button btnCash;
        private Guna.UI2.WinForms.Guna2Button btnMobileBanking;
        private Guna.UI2.WinForms.Guna2Button btnBank;
        private System.Windows.Forms.Panel pnlCash;
        private System.Windows.Forms.Label lblCashReceived;
        private Guna.UI2.WinForms.Guna2TextBox txtCashReceived;
        private System.Windows.Forms.Label lblChange;
        private System.Windows.Forms.Label lblChangeValue;
        private System.Windows.Forms.Panel pnlOnline;
        private System.Windows.Forms.Label lblProvider;
        private Guna.UI2.WinForms.Guna2ComboBox cmbProvider;
        private System.Windows.Forms.Label lblTransactionID;
        private Guna.UI2.WinForms.Guna2TextBox txtTransactionID;
        private System.Windows.Forms.Label lblDemoNote;
        private Guna.UI2.WinForms.Guna2Button btnConfirm;
        private Guna.UI2.WinForms.Guna2Button btnCancel;
        private Guna.UI2.WinForms.Guna2DragControl guna2DragControl1;
    }
}
