using System;
using System.Drawing;
using System.Windows.Forms;

namespace GroceryStoreManagementSystem
{
    // Demo payment window shown before checkout. No bank or mobile banking service is contacted.
    public partial class frmPayment : Form
    {
        private const string Cash = "Cash";
        private const string MobileBanking = "Mobile Banking";
        private const string Bank = "Bank";

        private readonly decimal amount;
        private string method;

        // Read by the checkout after the window returns OK
        public string PaymentMethod { get; private set; }
        public string TransactionID { get; private set; }

        // Used by the Visual Studio Designer
        public frmPayment()
        {
            InitializeComponent();
        }

        public frmPayment(decimal amount) : this()
        {
            this.amount = amount;
        }

        private void frmPayment_Load(object sender, EventArgs e)
        {
            this.lblAmountValue.Text = this.amount.ToString("0.00");
            this.SelectMethod(Cash);
        }

        private void btnCash_Click(object sender, EventArgs e)
        {
            this.SelectMethod(Cash);
        }

        private void btnMobileBanking_Click(object sender, EventArgs e)
        {
            this.SelectMethod(MobileBanking);
        }

        private void btnBank_Click(object sender, EventArgs e)
        {
            this.SelectMethod(Bank);
        }

        // Highlights the chosen button and shows the fields that belong to it
        private void SelectMethod(string newMethod)
        {
            if (this.method == newMethod)
            {
                return;
            }
            this.method = newMethod;

            this.Highlight(this.btnCash, newMethod == Cash);
            this.Highlight(this.btnMobileBanking, newMethod == MobileBanking);
            this.Highlight(this.btnBank, newMethod == Bank);

            this.pnlCash.Visible = newMethod == Cash;
            this.pnlOnline.Visible = newMethod != Cash;

            if (newMethod == Cash)
            {
                this.ActiveControl = this.txtCashReceived;
                return;
            }

            this.cmbProvider.Items.Clear();
            if (newMethod == MobileBanking)
            {
                this.lblProvider.Text = "Mobile Banking Service";
                this.cmbProvider.Items.AddRange(new object[] { "bKash", "Nagad", "Rocket" });
            }
            else
            {
                this.lblProvider.Text = "Bank Name";
                this.cmbProvider.Items.AddRange(new object[] { "BRAC Bank", "City Bank", "Islami Bank", "Sonali Bank" });
            }
            this.cmbProvider.SelectedIndex = 0;

            // Made here for the demo; a real payment service would send its own number
            this.txtTransactionID.Text = "DEMO-" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
        }

        private void Highlight(Guna.UI2.WinForms.Guna2Button button, bool selected)
        {
            button.FillColor = selected ? Color.FromArgb(46, 125, 50) : Color.White;
            button.ForeColor = selected ? Color.White : Color.Black;
        }

        // Shows the change while the amount is being typed
        private void txtCashReceived_TextChanged(object sender, EventArgs e)
        {
            decimal received;
            bool enough = decimal.TryParse(this.txtCashReceived.Text, out received) && received >= this.amount;

            this.lblChangeValue.Text = enough ? (received - this.amount).ToString("0.00") : "0.00";
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (this.method == Cash)
            {
                decimal received;
                if (!decimal.TryParse(this.txtCashReceived.Text, out received))
                {
                    MessageBox.Show("Please enter the cash received.");
                    this.txtCashReceived.Focus();
                    return;
                }
                if (received < this.amount)
                {
                    MessageBox.Show("Cash received is less than the amount to pay.");
                    this.txtCashReceived.Focus();
                    return;
                }
                this.PaymentMethod = Cash;
                this.TransactionID = null;
            }
            else
            {
                this.PaymentMethod = this.method + " (" + this.cmbProvider.Text + ")";
                this.TransactionID = this.txtTransactionID.Text;
            }

            this.DialogResult = DialogResult.OK;
        }

        // Nothing is saved; the cart stays as it was
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
