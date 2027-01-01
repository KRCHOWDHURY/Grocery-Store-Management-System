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
    public partial class frmInvoice : Form
    {
        public string InvoiceNo { get; set; }
        public string UserId { get; set; }
        // Connects on first use, so the Designer can open the form without a database
        private DataAccess da;
        private DataAccess Da
        {
            get { return this.da ?? (this.da = new DataAccess()); }
        }
        public frmInvoice()
        {
            InitializeComponent();

            // Borderless form: keep the taskbar visible when maximized
            this.MaximizedBounds = Screen.PrimaryScreen.WorkingArea;
        }
        // Shows the invoice number, salesman, totals and date
        private void PopulateInvoice()
        {
            try
            {
                var sql = "SELECT * FROM Invoice WHERE InvoiceNo = @InvoiceNo";

                var ds = this.Da.ExecuteQuery(sql, new SqlParameter("@InvoiceNo", this.InvoiceNo));

                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow row = ds.Tables[0].Rows[0];

                    this.lblShowInvoice.Text = row["InvoiceNo"].ToString();
                    this.lblSalesmenName.Text = row["SalesmenName"].ToString();
                    this.lblSubtotalValue.Text = row["SubTotal"].ToString();
                    this.lblGrandTotalValue.Text = row["GrandTotal"].ToString();
                    this.lblShowDate.Text = Convert.ToDateTime(row["DateTime"]).ToString("dd/MM/yyyy hh:mm:ss tt");
                    this.lblPaymentValue.Text = row["PaymentMethod"].ToString();

                    // Cash sales have no transaction ID
                    bool hasTransaction = row["TransactionID"] != DBNull.Value;
                    this.lblTransactionValue.Text = row["TransactionID"].ToString();
                    this.lblTransaction.Visible = hasTransaction;
                    this.lblTransactionValue.Visible = hasTransaction;
                    this.lblCashReceipt.Text = hasTransaction ? "Sales Receipt" : "Cash Receipt";
                }
                else
                {
                    MessageBox.Show("Invoice not found!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading invoice: " + ex.Message);
            }
        }

        // Shows the products sold on this invoice
        private void PopulateListView()
        {
            try
            {
                var sql = "SELECT ProductName, Quantity, Price, Total " +
                          "FROM InvoiceDetails WHERE InvoiceNo = @InvoiceNo ORDER BY DetailID";

                var ds = this.Da.ExecuteQuery(sql, new SqlParameter("@InvoiceNo", this.InvoiceNo));

                this.lvInvoice.Items.Clear();

                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    ListViewItem item =
                        new ListViewItem(row["ProductName"].ToString());

                    item.SubItems.Add(row["Quantity"].ToString());
                    item.SubItems.Add(row["Price"].ToString());
                    item.SubItems.Add(row["Total"].ToString());

                    this.lvInvoice.Items.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading product items: " + ex.Message);
            }
        }

        private void frmInvoice_Load(object sender, EventArgs e)
        {
            if (this.DesignMode || string.IsNullOrEmpty(this.InvoiceNo))
            {
                return;
            }

            PopulateInvoice();
            PopulateListView();
        }
        private void btnGotoDashboard_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void cbExit_Click(object sender, EventArgs e)
        {
            Application.Exit(); 
        }      
    }
}
