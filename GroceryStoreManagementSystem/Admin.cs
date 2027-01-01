using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GroceryStoreManagementSystem
{
    public partial class Admin : Form
    {
        // Connects on first use, so the Designer can open the form without a database
        private DataAccess da;
        private DataAccess Da
        {
            get { return this.da ?? (this.da = new DataAccess()); }
        }
        private string currentUserID;

        private const string ProductSql = "select * from Products;";
        private const string UserSql = "select * from UserInfo;";

        private const string SalesReportSql = "select * from Invoice";

        // Used by the Visual Studio Designer
        public Admin()
        {
            InitializeComponent();

            // Borderless form: keep the taskbar visible when maximized
            this.MaximizedBounds = Screen.PrimaryScreen.WorkingArea;
        }

        public Admin(string userID) : this()
        {
            this.currentUserID = userID;

            this.PopulateGridView(this.dgvProducts, ProductSql);
            this.PopulateGridView(this.dgvStaff, UserSql);
            this.PopulateGridView(this.dgvSalesReport, SalesReportSql);
            this.AutoProductIDGenerate();
        }

        private void PopulateGridView(DataGridView dgv, string sql, params SqlParameter[] parameters)
        {
            var ds = this.Da.ExecuteQuery(sql, parameters);

            dgv.AutoGenerateColumns = false;
            dgv.DataSource = ds.Tables[0];
            dgv.ClearSelection();

        }

        private void btnShowAllDetails_Click(object sender, EventArgs e)
        {
            this.PopulateGridView(this.dgvProducts, ProductSql);
        }

        private void btnSearchProduct_Click(object sender, EventArgs e)
        {
            var sql = "select * from Products where ProductName like @Search;";
            this.PopulateGridView(this.dgvProducts, sql, new SqlParameter("@Search", DataAccess.EscapeLike(this.txtSearchProduct.Text) + "%"));
        }

      

        private void btnProductSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToSaveProduct())
                {
                    return;
                }

                var query = "Select * from Products where ProductID = @ProductID;";
                var ds = this.Da.ExecuteQuery(query, new SqlParameter("@ProductID", this.txtProductID.Text));

                if (ds.Tables[0].Rows.Count == 1)
                {
                    //update
                    var sql = @"update Products
                                        set ProductName = @ProductName,
                                        Category = @Category,
                                        UnitPrice = @UnitPrice,
                                        StockQty = @StockQty,
                                        ExpiryDate = @ExpiryDate,
                                        Supplier = @Supplier
                                        where ProductID = @ProductID;";

                    var count = this.Da.ExecuteDMLQuery(sql, this.ProductParameters());

                    if (count == 1)
                    {
                        MessageBox.Show("Data Updated");
                        this.PopulateGridView(this.dgvProducts, ProductSql);
                    }
                    else
                    {
                        MessageBox.Show("Data hasn't been Updated");
                    }

                }
                else
                {
                    //insert
                    var sql = @"insert into Products (ProductID, ProductName, Category, UnitPrice, StockQty, ExpiryDate, Supplier)
                                values (@ProductID, @ProductName, @Category, @UnitPrice, @StockQty, @ExpiryDate, @Supplier);";
                    var count = this.Da.ExecuteDMLQuery(sql, this.ProductParameters());

                    if (count == 1)
                    {
                        MessageBox.Show("Data Inserted");
                        this.PopulateGridView(this.dgvProducts, ProductSql);
                    }
                    else
                    {
                        MessageBox.Show("Data Insertion Failed");
                    }
                }

                this.PopulateGridView(this.dgvProducts, ProductSql);
                this.ClearAllProduct();
            }

            catch (Exception exc)
            {
                MessageBox.Show("Error: " + exc.Message);
            }
        }

        private SqlParameter[] ProductParameters()
        {
            return new SqlParameter[]
            {
                new SqlParameter("@ProductID", this.txtProductID.Text),
                new SqlParameter("@ProductName", this.txtProductName.Text.Trim()),
                new SqlParameter("@Category", this.cmbCategory.Text),
                new SqlParameter("@UnitPrice", Math.Round(Convert.ToDecimal(this.txtPrice.Text), 2)),
                new SqlParameter("@StockQty", Convert.ToInt32(this.txtStockQty.Text)),
                new SqlParameter("@ExpiryDate", this.dtpExpiryDate.Value.Date),
                new SqlParameter("@Supplier", this.cmbSupplier.Text)
            };
        }

        private void btnClearAllProduct_Click(object sender, EventArgs e)
        {
            this.ClearAllProduct();
            PopulateGridView(this.dgvProducts, ProductSql);
        }

        private void ClearAllProduct()
        {
            this.txtProductID.Clear();
            this.txtProductName.Clear();
            this.cmbCategory.SelectedIndex = -1;
            this.txtPrice.Clear();
            this.txtStockQty.Clear();
            this.dtpExpiryDate.Value = System.DateTime.Today;
            this.cmbSupplier.SelectedIndex = -1;

            this.txtSearchProduct.Clear();

            this.dgvProducts.ClearSelection();
            this.AutoProductIDGenerate();
        }

        private bool IsValidToSaveProduct()
        {
            if (String.IsNullOrEmpty(this.txtProductID.Text) || String.IsNullOrWhiteSpace(this.txtProductName.Text) || String.IsNullOrEmpty(this.cmbCategory.Text) || String.IsNullOrEmpty(this.txtPrice.Text) || String.IsNullOrEmpty(this.txtStockQty.Text) || String.IsNullOrEmpty(this.cmbSupplier.Text))
            {
                MessageBox.Show("All fields are required");
                return false;
            }
            if (!decimal.TryParse(this.txtPrice.Text, out decimal price) || Math.Round(price, 2) <= 0)
            {
                MessageBox.Show("Price must be a valid positive number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtPrice.Focus();
                return false;
            }
            if (!int.TryParse(this.txtStockQty.Text, out int stockQty) || stockQty < 0)
            {
                MessageBox.Show("Stock quantity cannot be negative and must be a whole number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtStockQty.Focus();
                return false;
            }
            // An expired product can still be saved with stock 0, so it can be taken off sale
            if (stockQty > 0 && this.dtpExpiryDate.Value.Date <= System.DateTime.Today)
            {
                MessageBox.Show("Expiry date must be a future date (after today).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.dtpExpiryDate.Focus();
                return false;
            }
            else
            {
                return true;
            }
        }

        private void btnProductRemove_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvProducts.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Please select a row first to remove.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var productID = this.dgvProducts.CurrentRow.Cells["colProductID"].Value.ToString();
                var productName = this.dgvProducts.CurrentRow.Cells["colProductName"].Value.ToString();

                DialogResult dr = MessageBox.Show("Are you sure to remove " + productName + "?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    var sql = "delete from Products where ProductID = @ProductID;";
                    var count = this.Da.ExecuteDMLQuery(sql, new SqlParameter("@ProductID", productID));
                    if (count == 1)
                    {
                        MessageBox.Show("Data Deleted");
                        this.PopulateGridView(this.dgvProducts, ProductSql);
                    }
                    else
                    {
                        MessageBox.Show("Data Deletion Failed");
                    }
                }
            }
            catch (SqlException exc) when (exc.Number == 547)
            {
                // Old invoices refer to this product
                MessageBox.Show("This product has been sold before, so it cannot be removed. Set its stock to 0 instead.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error: " + exc.Message);
            }
        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || string.IsNullOrEmpty(this.currentUserID))
            {
                return;
            }

            this.dgvProducts.ClearSelection();
            this.dgvStaff.ClearSelection();
            this.AutoProductIDGenerate();
        }

        // Leaves the list blank when the value is not one of its items (for example the Pending status)
        private void SelectItem(ComboBox comboBox, object value)
        {
            comboBox.SelectedIndex = comboBox.Items.IndexOf(value.ToString());
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dgvProducts.Rows[e.RowIndex];
                this.txtProductID.Text = row.Cells[0].Value.ToString();
                this.txtProductName.Text = row.Cells[1].Value.ToString();
                this.SelectItem(this.cmbCategory, row.Cells[2].Value);
                this.txtPrice.Text = row.Cells[3].Value.ToString();
                this.txtStockQty.Text = row.Cells[4].Value.ToString();
                this.dtpExpiryDate.Value = Convert.ToDateTime(row.Cells[5].Value);
                this.SelectItem(this.cmbSupplier, row.Cells[6].Value);
            }           
        }


        private void AutoProductIDGenerate()
        {
            // Reads the number as an integer, so P-1000 comes after P-999; an empty table starts at P-001
            var sql = "select max(try_cast(substring(ProductID, 3, 18) as int)) from Products where ProductID like 'P-%';";
            object last = this.Da.ExecuteQueryTable(sql).Rows[0][0];
            var num = last == DBNull.Value ? 0 : Convert.ToInt32(last);
            this.txtProductID.Text = "P-" + (++num).ToString("d3");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            FrmLogin login = new FrmLogin();
            login.WindowState = this.WindowState;   // a maximized window stays maximized
            login.ShowDialog();
            this.Close();
        }

        private void btnResetPass_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmResetPassword resetPassword = new frmResetPassword(this.currentUserID);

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

        private void btnStaffSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToAddUser())
                {
                    return;
                }

                var query = "Select * from UserInfo where UserID = @UserID;";
                var ds = this.Da.ExecuteQuery(query, new SqlParameter("@UserID", this.txtUserID.Text.Trim()));

                if (ds.Tables[0].Rows.Count == 1)
                {
                    //Update
                    var sql = @"update UserInfo
                                set UserName = @UserName,
                                Password = @Password,
                                Role = @Role,
                                Status = @Status,
                                CreatedDate = @CreatedDate
                                where UserID = @UserID;";

                    var count = this.Da.ExecuteDMLQuery(sql, this.StaffParameters());

                    if (count == 1)
                    {
                        MessageBox.Show("Data Updated");
                    }
                    else
                    {
                        MessageBox.Show("Data hasn't been Updated");
                    }
                }
                else
                {
                    //insert
                    var sql = @"insert into UserInfo (UserID, UserName, Password, Role, Status, CreatedDate)
                                values (@UserID, @UserName, @Password, @Role, @Status, @CreatedDate);";
                    var count = this.Da.ExecuteDMLQuery(sql, this.StaffParameters());

                    if (count == 1)
                    {
                        MessageBox.Show("Data Inserted");
                    }
                    else
                    {
                        MessageBox.Show("Data Insertion Failed");
                    }
                }

                this.PopulateGridView(this.dgvStaff, UserSql);
                this.ClearAllStaff();
            }
            catch (SqlException exc) when (DataAccess.IsDuplicateError(exc))
            {
                MessageBox.Show("This User Name is already used by another account.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error: " + exc.Message);
            }
        }

        private SqlParameter[] StaffParameters()
        {
            return new SqlParameter[]
            {
                new SqlParameter("@UserID", this.txtUserID.Text.Trim()),
                new SqlParameter("@UserName", this.txtUserName.Text.Trim()),
                new SqlParameter("@Password", this.txtPassword.Text),
                new SqlParameter("@Role", this.cmbRole.Text),
                new SqlParameter("@Status", this.cmbStatus.Text),
                new SqlParameter("@CreatedDate", this.dtpCreatedDate.Value.Date)
            };
        }

        private bool IsValidToAddUser()
        {
            if (String.IsNullOrWhiteSpace(this.txtUserID.Text) || String.IsNullOrWhiteSpace(this.txtUserName.Text) || String.IsNullOrWhiteSpace(this.txtPassword.Text) || String.IsNullOrEmpty(this.cmbRole.Text) || String.IsNullOrEmpty(this.cmbStatus.Text))
            {
                MessageBox.Show("All fields are required");
                return false;
            }
            if (this.dtpCreatedDate.Value.Date > System.DateTime.Today)
            {
                MessageBox.Show("Created date cannot be in the future.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.dtpCreatedDate.Focus();
                return false;
            }
            else
            {
                return true;
            }
        }

        private void btnClearAllStaff_Click(object sender, EventArgs e)
        {
            this.ClearAllStaff();
        }    
        private void ClearAllStaff()
        {
            this.txtUserID.Clear();
            this.txtUserName.Clear();
            this.cmbRole.SelectedIndex = -1;
            this.txtPassword.Clear();
            this.cmbStatus.SelectedIndex = -1;
            this.dtpCreatedDate.Value = System.DateTime.Today;

            this.txtSearchStaff.Clear();

            this.dgvStaff.ClearSelection();
           // this.AutoUserIDGenerate();
        }
        

        private void dgvStaff_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // The header row has no staff data
            if (e.RowIndex < 0)
            {
                return;
            }

            this.txtUserID.Text = this.dgvStaff.CurrentRow.Cells[0].Value.ToString();
            this.txtUserName.Text = this.dgvStaff.CurrentRow.Cells[1].Value.ToString();
            this.txtPassword.Text = this.dgvStaff.CurrentRow.Cells[2].Value.ToString();
            this.SelectItem(this.cmbRole, this.dgvStaff.CurrentRow.Cells[3].Value);
            this.SelectItem(this.cmbStatus, this.dgvStaff.CurrentRow.Cells[4].Value);
            this.dtpCreatedDate.Value = Convert.ToDateTime(this.dgvStaff.CurrentRow.Cells[5].Value);
        }

        

       /* private void AutoUserIDGenerate()
        {
            var sql = "select max(UserID) from UserInfo;";
            var dt = this.Da.ExecuteQueryTable(sql);
            var oldID = dt.Rows[0][0].ToString();
            var d = oldID.Split('-');
            var num = Convert.ToInt32(d[1]);
            string suffix = "";
            if(this.cmbRole.SelectedItem != null)
            {
                string role = this.cmbRole.SelectedItem.ToString();
                if (role == "Admin")
                {
                    suffix = "A";
                }
                else if (role == "Salesman")
                {
                    suffix = "S";
                }
            }
            var recentID = $"P-{++num}-{suffix}";
            //MessageBox.Show(recentID);
            this.txtUserID.Text = recentID;
        
        }*/

        private void btnChangeStaffSatus_Click(object sender, EventArgs e)
        {
            if (this.dgvStaff.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row first to change status.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string userID = this.dgvStaff.CurrentRow.Cells[0].Value.ToString();
            string currentStatus = this.dgvStaff.CurrentRow.Cells[4].Value.ToString();

            // Pending -> Active (Approve), Active -> Inactive (Deactivate), Inactive -> Active (Activate)
            string newStatus = currentStatus == "Active" ? "Inactive" : "Active";
            string action = currentStatus == "Pending" ? "Approve" : currentStatus == "Active" ? "Deactivate" : "Activate";

            if (MessageBox.Show($"Are you sure you want to {action} this user?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    string sql = "UPDATE UserInfo SET Status = @Status WHERE UserID = @UserID";
                    int count = this.Da.ExecuteDMLQuery(sql, new SqlParameter("@Status", newStatus), new SqlParameter("@UserID", userID));
                    if (count == 1)
                    {
                        MessageBox.Show("User status updated successfully.");
                        this.PopulateGridView(this.dgvStaff, UserSql);
                        this.ClearAllStaff();
                    }
                    else
                    {
                        MessageBox.Show("Failed to update user status.");
                    }
                }
                catch (Exception exc)
                {
                    MessageBox.Show("Error: " + exc.Message);
                }
            }
        }

        private void btnStaffRemove_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvStaff.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Please select a row first to remove.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var userID = this.dgvStaff.CurrentRow.Cells[0].Value.ToString();
                var userName = this.dgvStaff.CurrentRow.Cells[1].Value.ToString();

                var question = this.dgvStaff.CurrentRow.Cells[4].Value.ToString() == "Pending"
                    ? "Reject and delete the pending registration of " + userName + "?"
                    : "Are you sure to remove " + userName + "?";

                DialogResult dr = MessageBox.Show(question, "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    var sql = "delete from UserInfo where UserID = @UserID;";
                    var count = this.Da.ExecuteDMLQuery(sql, new SqlParameter("@UserID", userID));
                    if (count == 1)
                    {
                        MessageBox.Show("Data Deleted");
                        this.PopulateGridView(this.dgvStaff, UserSql);
                    }
                    else
                    {
                        MessageBox.Show("Data Deletion Failed");
                    }
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error: " + exc.Message);
            }
        }

        

        private void btnShowStaffDetails_Click(object sender, EventArgs e)
        {
            this.PopulateGridView(this.dgvStaff, UserSql);
        }

        private void txtSearchreport_TextChanged(object sender, EventArgs e)
        {
            var sql = "SELECT * FROM Invoice WHERE SalesmenName LIKE @Search OR InvoiceNo LIKE @Search";

            this.PopulateGridView(this.dgvSalesReport, sql, new SqlParameter("@Search", "%" + DataAccess.EscapeLike(this.txtSearchreport.Text) + "%"));
        }

        private void btnSearchReport_Click(object sender, EventArgs e)
        {
            txtSearchreport.Clear();

            // Also reload, so sales made while this page was open appear
            this.PopulateGridView(this.dgvSalesReport, SalesReportSql);
        }

        private void txtSearchStaff_TextChanged(object sender, EventArgs e)
        {
            var sql = "SELECT * FROM UserInfo where UserName like @Search;";

            this.PopulateGridView(this.dgvStaff, sql, new SqlParameter("@Search", DataAccess.EscapeLike(this.txtSearchStaff.Text) + "%"));
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.txtSearchStaff.Clear();

            // Also reload, so new Pending registrations appear
            this.PopulateGridView(this.dgvStaff, UserSql);
        }
    }
}
