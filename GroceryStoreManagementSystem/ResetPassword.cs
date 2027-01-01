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
    public partial class frmResetPassword : Form
    {
        // Connects on first use, so the Designer can open the form without a database
        private DataAccess da;
        private DataAccess Da
        {
            get { return this.da ?? (this.da = new DataAccess()); }
        }
        private string currentUserID;

        // Used by the Visual Studio Designer
        public frmResetPassword()
        {
            InitializeComponent();

            // Borderless form: keep the taskbar visible when maximized
            this.MaximizedBounds = Screen.PrimaryScreen.WorkingArea;
        }

        public frmResetPassword(string currentUserID) : this()
        {
            this.currentUserID = currentUserID;
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            this.txtCurrentPassword.UseSystemPasswordChar = !this.chkShowPassword.Checked;
            this.txtNewPassword.UseSystemPasswordChar = !this.chkShowPassword.Checked;
            this.txtConfirmPassword.UseSystemPasswordChar = !this.chkShowPassword.Checked;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string currentPassword = this.txtCurrentPassword.Text;
                string newPassword = this.txtNewPassword.Text;
                string confirmPassword = this.txtConfirmPassword.Text;

                if (string.IsNullOrEmpty(currentPassword) || string.IsNullOrWhiteSpace(newPassword) || string.IsNullOrEmpty(confirmPassword))
                {
                    MessageBox.Show("Please fill in all fields.");
                    return;
                }

                if (newPassword != confirmPassword)
                {
                    MessageBox.Show("New password and confirm password do not match.");
                    return;
                }

                if (currentPassword == newPassword)
                {
                    MessageBox.Show("New password cannot be the same as the current password.");
                    return;
                }

                string sql = "SELECT * FROM UserInfo WHERE UserID = @UserID";
                DataSet ds = this.Da.ExecuteQuery(sql, new SqlParameter("@UserID", this.currentUserID));

                if (ds.Tables[0].Rows.Count == 0 || ds.Tables[0].Rows[0]["Password"].ToString() != currentPassword)
                {
                    MessageBox.Show("Current password is incorrect.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string updateSql = "UPDATE UserInfo SET Password = @Password WHERE UserID = @UserID";
                int count = this.Da.ExecuteDMLQuery(updateSql,
                    new SqlParameter("@Password", newPassword),
                    new SqlParameter("@UserID", this.currentUserID));

                if (count == 1)
                {
                    MessageBox.Show("Password updated successfully. Please sign in with your new password.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Hide();
                    FrmLogin loginForm = new FrmLogin();
                    loginForm.WindowState = this.WindowState;   // a maximized window stays maximized
                    loginForm.ShowDialog();

                    // Tells the dashboard that opened this form not to show itself again
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to update password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtCurrentPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                this.txtNewPassword.Focus();
            }
        }

        private void txtNewPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                this.txtConfirmPassword.Focus();
            }
        }
    }
}
