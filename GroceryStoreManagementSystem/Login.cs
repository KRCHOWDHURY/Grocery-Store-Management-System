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
    public partial class FrmLogin : Form
    {
        // Connects on first use, so the Designer can open the form without a database
        private DataAccess da;
        private DataAccess Da
        {
            get { return this.da ?? (this.da = new DataAccess()); }
        }

        public FrmLogin()
        {
            InitializeComponent();

            // Borderless form: keep the taskbar visible when maximized
            this.MaximizedBounds = Screen.PrimaryScreen.WorkingArea;
        }

        // ---------- Sign In ----------

        private void chkShowPass_CheckedChanged(object sender, EventArgs e)
        {
            this.txtPassword.UseSystemPasswordChar = !this.chkShowPass.Checked;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.ClearSignIn();
        }

        private void ClearSignIn()
        {
            this.txtUserID.Clear();
            this.txtPassword.Clear();
            this.chkShowPass.Checked = false;
            this.txtUserID.Focus();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string enteredID = this.txtUserID.Text.Trim();

                if (string.IsNullOrEmpty(enteredID) || string.IsNullOrEmpty(this.txtPassword.Text))
                {
                    MessageBox.Show("Please enter both User ID and Password.");
                    return;
                }

                string sql = "SELECT * FROM UserInfo WHERE UserID = @UserID";
                DataSet ds = this.Da.ExecuteQuery(sql, new SqlParameter("@UserID", enteredID));

                // The password is compared here because SQL Server ignores upper/lower case by default
                if (ds.Tables[0].Rows.Count != 1 || ds.Tables[0].Rows[0]["Password"].ToString() != this.txtPassword.Text)
                {
                    MessageBox.Show("Invalid User ID or Password!");
                    return;
                }

                string userID = ds.Tables[0].Rows[0]["UserID"].ToString();
                string role = ds.Tables[0].Rows[0]["Role"].ToString();
                string status = ds.Tables[0].Rows[0]["Status"].ToString();

                if (status == "Pending")
                {
                    MessageBox.Show("Your account is awaiting Admin approval. Please try again after it is approved.", "Awaiting Approval", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (status != "Active")
                {
                    MessageBox.Show("Your account is deactivated. Please contact Admin.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Form dashboard;

                if (role == "Admin")
                {
                    dashboard = new Admin(userID);
                }
                else if (role == "Salesman")
                {
                    dashboard = new frmSalesmen(userID);
                }
                else
                {
                    MessageBox.Show("This account has an unknown role. Please contact Admin.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                this.Hide();
                dashboard.WindowState = this.WindowState;   // a maximized window stays maximized
                dashboard.ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        private void txtUserID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                this.txtPassword.Focus();
            }
        }

        // ---------- Switching between Sign In and Sign Up ----------

        private void lnkSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.ClearSignIn();
            this.ShowSignUp(true);
        }

        private void lnkSignIn_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.ClearSignUp();
            this.ShowSignUp(false);
        }

        private void ShowSignUp(bool signUp)
        {
            this.pnlLogin.Visible = !signUp;
            this.pnlSignUp.Visible = signUp;

            string title = "Grocery Store Management - " + (signUp ? "Sign Up" : "Sign In");
            this.lblGroceryManagementLogin.Text = title;
            this.Text = title;

            if (signUp)
            {
                this.txtSignUpUserID.Focus();
            }
            else
            {
                this.txtUserID.Focus();
            }
        }

        // ---------- Sign Up (Salesman accounts only) ----------

        private void chkSignUpShowPass_CheckedChanged(object sender, EventArgs e)
        {
            this.txtSignUpPassword.UseSystemPasswordChar = !this.chkSignUpShowPass.Checked;
            this.txtSignUpConfirmPassword.UseSystemPasswordChar = !this.chkSignUpShowPass.Checked;
        }

        private void btnSignUpClear_Click(object sender, EventArgs e)
        {
            this.ClearSignUp();
        }

        private void ClearSignUp()
        {
            this.txtSignUpUserID.Clear();
            this.txtSignUpUserName.Clear();
            this.txtSignUpPassword.Clear();
            this.txtSignUpConfirmPassword.Clear();
            this.chkSignUpShowPass.Checked = false;
            this.txtSignUpUserID.Focus();
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            try
            {
                string userID = this.txtSignUpUserID.Text.Trim();
                string userName = this.txtSignUpUserName.Text.Trim();
                string password = this.txtSignUpPassword.Text;

                if (!this.IsValidToSignUp(userID, userName, password))
                {
                    return;
                }

                // Role and Status are fixed here and are never chosen by the person signing up
                string sql = @"INSERT INTO UserInfo (UserID, UserName, Password, Role, Status, CreatedDate)
                               VALUES (@UserID, @UserName, @Password, 'Salesman', 'Pending', @CreatedDate)";

                int count = this.Da.ExecuteDMLQuery(sql,
                    new SqlParameter("@UserID", userID),
                    new SqlParameter("@UserName", userName),
                    new SqlParameter("@Password", password),
                    new SqlParameter("@CreatedDate", DateTime.Today));

                if (count == 1)
                {
                    MessageBox.Show("Your account has been submitted and is waiting for Admin approval. You can sign in after an Admin approves it.", "Registration Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.ClearSignUp();
                    this.ShowSignUp(false);
                }
                else
                {
                    MessageBox.Show("Registration failed. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (SqlException ex) when (DataAccess.IsDuplicateError(ex))
            {
                // Someone else registered the same ID or name between the check and the insert
                this.ShowSignUpWarning("This User ID or Username is already taken. Please choose another one.", this.txtSignUpUserID);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsValidToSignUp(string userID, string userName, string password)
        {
            if (string.IsNullOrEmpty(userID))
            {
                this.ShowSignUpWarning("Please enter a User ID.", this.txtSignUpUserID);
                return false;
            }
            if (string.IsNullOrEmpty(userName))
            {
                this.ShowSignUpWarning("Please enter a Username.", this.txtSignUpUserName);
                return false;
            }
            if (string.IsNullOrWhiteSpace(password))
            {
                this.ShowSignUpWarning("Please enter a Password.", this.txtSignUpPassword);
                return false;
            }
            if (password != this.txtSignUpConfirmPassword.Text)
            {
                this.ShowSignUpWarning("Password and Confirm Password do not match.", this.txtSignUpConfirmPassword);
                return false;
            }

            DataTable byID = this.Da.ExecuteQueryTable("SELECT UserID FROM UserInfo WHERE UserID = @UserID", new SqlParameter("@UserID", userID));
            if (byID.Rows.Count > 0)
            {
                this.ShowSignUpWarning("This User ID is already taken. Please choose another one.", this.txtSignUpUserID);
                return false;
            }

            DataTable byName = this.Da.ExecuteQueryTable("SELECT UserID FROM UserInfo WHERE UserName = @UserName", new SqlParameter("@UserName", userName));
            if (byName.Rows.Count > 0)
            {
                this.ShowSignUpWarning("This Username is already registered. Please use another one.", this.txtSignUpUserName);
                return false;
            }

            return true;
        }

        private void ShowSignUpWarning(string message, Control field)
        {
            MessageBox.Show(message, "Sign Up", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            field.Focus();
        }
    }
}
