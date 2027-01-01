using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GroceryStoreManagementSystem
{
    public partial class frmSalesmen : Form
    {
        // Connects on first use, so the Designer can open the form without a database
        private DataAccess da;
        private DataAccess Da
        {
            get { return this.da ?? (this.da = new DataAccess()); }
        }
        private string UserId;

        // Used by the Visual Studio Designer
        public frmSalesmen()
        {
            InitializeComponent();

            // Borderless form: keep the taskbar visible when maximized
            this.MaximizedBounds = Screen.PrimaryScreen.WorkingArea;
        }

        public frmSalesmen(string userID) : this()
        {
            this.UserId = userID;
        }
        private void PopulateGridView(string sql = "select * from Products;", params SqlParameter[] parameters)
        {
            var ds = this.Da.ExecuteQuery(sql, parameters);

            this.dgvProduct.AutoGenerateColumns = false;
            this.dgvProduct.DataSource = ds.Tables[0];
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var sql = "SELECT * FROM Products WHERE ProductName LIKE @Search OR ProductID LIKE @Search";
            PopulateGridView(sql, new SqlParameter("@Search", "%" + DataAccess.EscapeLike(this.txtSearch.Text) + "%"));
        }
        private void frmSalesmen_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || string.IsNullOrEmpty(this.UserId))
            {
                return;
            }

            LoadSalesmenName();
            PopulateGridView();
            AutoIdGenerate();
            timer1.Start();
        }
        private void dgvProduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            DataGridViewRow row = dgvProduct.Rows[e.RowIndex];
            string id = row.Cells["colProductID"].Value.ToString();

            // This reloads the grid with every product whose name contains the clicked name
            txtSearch.Text = row.Cells["colProductName"].Value.ToString();

            // So select the clicked product again, otherwise the first match would be added to the cart
            foreach (DataGridViewRow match in dgvProduct.Rows)
            {
                if (match.Cells["colProductID"].Value.ToString() == id)
                {
                    dgvProduct.CurrentCell = match.Cells["colProductID"];
                    match.Selected = true;
                    break;
                }
            }

            txtQuantity.Text = "1";
        }
        // Checks quantity and stock, then adds the selected product to the cart
        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvProduct.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a product to add.");
                    return;
                }

                DataGridViewRow row = dgvProduct.SelectedRows[0];
                string id = row.Cells["colProductID"].Value.ToString();
                string name = row.Cells["colProductName"].Value.ToString();
                decimal price = Convert.ToDecimal(row.Cells["UnitPrice"].Value);
                int stock = Convert.ToInt32(row.Cells["StockQty"].Value);

                int quantity;

                if (!int.TryParse(txtQuantity.Text, out quantity) || quantity <= 0)
                {
                    MessageBox.Show("Please enter a valid quantity!");
                    return;
                }
                foreach (ListViewItem item in lvCart.Items)
                {
                    if (item.Tag.ToString() == id)
                    {
                        int oldQuantity = Convert.ToInt32(item.SubItems[1].Text);

                        // Check total quantity against stock
                        if (quantity > stock - oldQuantity)
                        {
                            MessageBox.Show("Not enough stock! Available stock: " + stock + ", already in cart: " + oldQuantity);
                            return;
                        }
                        int newQuantity = oldQuantity + quantity;

                        // Update existing item
                        item.SubItems[1].Text = newQuantity.ToString();

                        // The price may have changed since the item was first added
                        item.SubItems[2].Text = price.ToString("0.00");
                        decimal updatedTotalPrice = price * newQuantity;
                        item.SubItems[3].Text = updatedTotalPrice.ToString("0.00");

                        CalculateSubtotal();
                        ClearAll();

                        return;
                    }
                }
                if (quantity > stock)
                {
                    MessageBox.Show("Not enough stock! Available stock: " + stock);
                    ClearAll();
                    return;
                }
                decimal totalPrice = price * quantity;
                ListViewItem newitem = new ListViewItem(name);
                newitem.SubItems.Add(quantity.ToString());
                newitem.SubItems.Add(price.ToString("0.00"));
                newitem.SubItems.Add(totalPrice.ToString("0.00"));

                newitem.Tag = id;
                lvCart.Items.Add(newitem);
                CalculateSubtotal();
                ClearAll();
                CalCulateGrandTotal();


            }
            catch (Exception exc)
            {
                MessageBox.Show("Error: " + exc.Message);
            }
        }
        // Shows the name and quantity of the clicked cart item
        private void lvCart_Click(object sender, EventArgs e)
        {
            if (lvCart.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select an item.");
                return;
            }
            ListViewItem selectedItem = lvCart.SelectedItems[0];
            lblSelectedItem.Text = selectedItem.SubItems[0].Text;
        }
       
        // Removes the selected item from the cart
        private void btnRemoveSelected_Click(object sender, EventArgs e)
        {
            if (lvCart.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select an item to remove.");
                return;
            }
            lvCart.Items.RemoveAt(lvCart.SelectedItems[0].Index);
            lblSelectedItem.Text = "";
            CalculateSubtotal();
        }
        private void btnClearCart_Click(object sender, EventArgs e)
        {
            lvCart.Items.Clear();
            lblSelectedItem.Text = "";
            CalculateSubtotal();
        }
        // Saves the sale, then shows the invoice
        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (this.lvCart.Items.Count == 0)
            {
                MessageBox.Show("Your cart is empty!");
                return;
            }

            string invoiceNo;

            try
            {
                // Nothing is saved until the payment window is confirmed
                using (frmPayment payment = new frmPayment(Convert.ToDecimal(this.lblGrandTotalValue.Text)))
                {
                    if (payment.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }
                    invoiceNo = this.SaveSale(payment.PaymentMethod, payment.TransactionID);
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("Checkout failed. Nothing was saved.\n" + exc.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                frmInvoice invoice = new frmInvoice();

                invoice.InvoiceNo = invoiceNo;
                invoice.UserId = this.UserId;
                this.Hide();
                invoice.WindowState = this.WindowState;   // a maximized window stays maximized
                invoice.ShowDialog(this);
                ResetDashboard();
                this.Show();
            }
            catch (Exception exc)
            {
                // The sale is already saved, so the cart must not stay ready for a second checkout
                this.lvCart.Items.Clear();
                CalculateSubtotal();
                this.Show();
                MessageBox.Show("Invoice " + invoiceNo + " was saved, but the page could not be refreshed.\n" + exc.Message);
            }
        }
        // Saves invoice, invoice details and stock in one transaction: all of them or none of them
        private string SaveSale(string paymentMethod, string transactionId)
        {
            this.Da.BeginTransaction();

            try
            {
                // Taken again inside the transaction, because another cashier may have used the number on screen
                string invoiceNo = this.NextInvoiceNo(true);

                var sql = @"INSERT INTO Invoice (InvoiceNo, SalesmenName, SubTotal, GrandTotal, [DateTime], PaymentMethod, TransactionID)
                            VALUES (@InvoiceNo, @SalesmenName, @SubTotal, @GrandTotal, @DateTime, @PaymentMethod, @TransactionID)";

                this.Da.ExecuteDMLQuery(sql,
                    new SqlParameter("@InvoiceNo", invoiceNo),
                    new SqlParameter("@SalesmenName", this.lblSalesmenName.Text),
                    new SqlParameter("@SubTotal", Convert.ToDecimal(this.lblSubtotalValue.Text)),
                    new SqlParameter("@GrandTotal", Convert.ToDecimal(this.lblGrandTotalValue.Text)),
                    new SqlParameter("@DateTime", DateTime.Now),
                    new SqlParameter("@PaymentMethod", paymentMethod),
                    new SqlParameter("@TransactionID", (object)transactionId ?? DBNull.Value));

                // Save product information
                foreach (ListViewItem item in this.lvCart.Items)
                {
                    var detailSql = @"INSERT INTO InvoiceDetails (InvoiceNo, ProductID, ProductName, Quantity, Price, Total)
                                      VALUES (@InvoiceNo, @ProductID, @ProductName, @Quantity, @Price, @Total)";

                    this.Da.ExecuteDMLQuery(detailSql,
                        new SqlParameter("@InvoiceNo", invoiceNo),
                        new SqlParameter("@ProductID", item.Tag.ToString()),
                        new SqlParameter("@ProductName", item.Text),
                        new SqlParameter("@Quantity", Convert.ToInt32(item.SubItems[1].Text)),
                        new SqlParameter("@Price", Convert.ToDecimal(item.SubItems[2].Text)),
                        new SqlParameter("@Total", Convert.ToDecimal(item.SubItems[3].Text)));

                    this.UpdateStock(item);
                }

                this.Da.CommitTransaction();
                return invoiceNo;
            }
            catch
            {
                this.Da.RollbackTransaction();
                throw;
            }
        }
        private void CalculateSubtotal()
        {
            decimal subtotal = 0;

            foreach (ListViewItem item in lvCart.Items)
            {
                subtotal += Convert.ToDecimal(item.SubItems[3].Text);
            }

            lblSubtotalValue.Text = subtotal.ToString("0.00");
            CalCulateGrandTotal();

        }
        private void CalCulateGrandTotal()
        {
            decimal subtotal = Convert.ToDecimal(lblSubtotalValue.Text);
            decimal taxRate = Convert.ToDecimal(lblVatValue.Text.Replace("%", "")) / 100; 
            decimal taxAmount = subtotal * taxRate;
            decimal grandTotal = subtotal + taxAmount;
            lblGrandTotalValue.Text = grandTotal.ToString("0.00");
        }
        private void ClearAll()
        {

            this.txtSearch.Clear();
            this.txtQuantity.Clear();
        }
        // Shows the next invoice number, such as INV-001
        private void AutoIdGenerate()
        {
            lblShowInvoice.Text = this.NextInvoiceNo(false);
        }
        // Reads the number as an integer, so INV-1000 comes after INV-999
        private string NextInvoiceNo(bool lockTable)
        {
            var sql = "SELECT MAX(TRY_CAST(SUBSTRING(InvoiceNo, 5, 16) AS INT)) FROM Invoice"
                + (lockTable ? " WITH (TABLOCKX, HOLDLOCK)" : "")
                + " WHERE InvoiceNo LIKE 'INV-%'";
            object last = this.Da.ExecuteQueryTable(sql).Rows[0][0];

            int num = last == DBNull.Value ? 0 : Convert.ToInt32(last);

            return "INV-" + (++num).ToString("D3");
        }
        // Reduces a product's stock by the quantity sold
        private void UpdateStock(ListViewItem item)
        {
            var sql = "UPDATE Products SET StockQty = StockQty - @Quantity "
                + "WHERE ProductID = @ProductID AND StockQty >= @Quantity";

            int result = this.Da.ExecuteDMLQuery(sql,
                new SqlParameter("@Quantity", Convert.ToInt32(item.SubItems[1].Text)),
                new SqlParameter("@ProductID", item.Tag.ToString()));

            if (result == 0)
            {
                throw new Exception("Not enough stock for " + item.Text);
            }
        }
        // Updates the date and time label
        private void timer1_Tick(object sender, EventArgs e)
        {
            lblShowDate.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmResetPassword resetPassword = new frmResetPassword(this.UserId);

            // OK means the password was changed; anything else returns to this dashboard
            resetPassword.WindowState = this.WindowState;   // a maximized window stays maximized
            if (resetPassword.ShowDialog() == DialogResult.OK)
            {
                this.Close();
            }
            else
            {
                this.Show();
            }
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmLogin login = new FrmLogin();
            login.WindowState = this.WindowState;   // a maximized window stays maximized
            login.ShowDialog();
            this.Close();
        }
        private void LoadSalesmenName()
        {
            string sql = "SELECT UserName FROM UserInfo WHERE UserID = @UserID";

            DataTable dt = this.Da.ExecuteQueryTable(sql, new SqlParameter("@UserID", this.UserId));

            if (dt.Rows.Count > 0)
            {
                this.lblSalesmenName.Text =
                    dt.Rows[0]["UserName"].ToString();
            }
            else
            {
                MessageBox.Show("Salesman information not found!");
            }
        }

        private void txtSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            txtQuantity.Clear();

        }

        private void txtQuantity_Click(object sender, EventArgs e)
        {
            txtQuantity.Clear();
        }
        // Empties the page for the next sale and refreshes invoice number and stock
        private void ResetDashboard()
        {
            this.lvCart.Items.Clear();
            this.txtSearch.Clear();
            this.txtQuantity.Clear();
            this.lblSelectedItem.Text = "";
            this.lblSubtotalValue.Text = "0.00";
            this.lblGrandTotalValue.Text = "0.00";
            AutoIdGenerate();
            PopulateGridView();
        }
    }
}
