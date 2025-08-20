using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsProject
{
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click_1(object sender, EventArgs e)
        {

        }

        private void txtPwd_Validating(object sender, CancelEventArgs e)
        {
            TextBox tb = sender as TextBox;

            if (tb.Text.Trim().Length == 0)
            {
                MessageBox.Show("You can't leave the field empty.", "Warning", MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                e.Cancel = true;
                return;
            }
            if (tb.Name != "txtName")
            {
                if (tb.Text.Trim().Length < 8)
                {
                    MessageBox.Show("Password should between 8 to 16 chars.", "Warning", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                    e.Cancel = true;
                    return;
                }
            }
        }

        private void txtCPwd_Validating(object sender, CancelEventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb.Name == "txtCPwd")
            {
                if (txtPwd.Text != txtCPwd.Text)
                {
                    DialogResult dr = MessageBox.Show("Confirm Password should match with Password.\n\nDo you remember the  password ? ", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (dr == DialogResult.Yes)
                    {
                        txtCPwd.Clear();
                        txtCPwd.Focus();
                    }
                    else
                    {
                        txtPwd.Clear();
                        txtCPwd.Clear();
                        txtPwd.Focus();
                    }
                    return;
                }
                txtPwd.Enabled = txtCPwd.Enabled = false;
            }
        }

        private void mtxtDate_TypeValidationCompleted(object sender, TypeValidationEventArgs e)
        {

        }

        private void mtxtDOB_TypeValidationCompleted(object sender, TypeValidationEventArgs e)
        {

        }

        private void mtbDOB_TypeValidationCompleted(object sender, TypeValidationEventArgs e)
        {
            if (mtbDOB.Text.Replace("/", "").Trim().Length > 0)
            {
                bool Status =
              DateTime.TryParseExact(mtbDOB.Text, "dd/MM/yyyy", null, DateTimeStyles.None, out DateTime dt);
                if (Status)
                {
                    if (dt > DateTime.Now.AddYears(-18))
                    {
                        MessageBox.Show("Minimum 18 years of age is required for registration.", "Date Error",
                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                        e.Cancel = true;
                    }
                }
                else
                {
                    MessageBox.Show("Date entered must be in a valid date format like dd/MM/yyyy.", "Date Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                    e.Cancel = true;
                }
            }
            else
            {
                MessageBox.Show("Date of birth field is mandatory.", "Warning", MessageBoxButtons.OK,
              MessageBoxIcon.Warning);
                e.Cancel = true;
            }
        }

        private void txtMobile_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar) == false && Convert.ToInt32(e.KeyChar) != 8)
            {
                MessageBox.Show("Please enter numeric values only", "Numeric Error", MessageBoxButtons.OK,
                MessageBoxIcon.Error);
                e.Handled = true;
            }
        }

        private void txtMobile_Validating(object sender, CancelEventArgs e)
        {
            if (txtMobile.Text.Trim().Length > 0)
            {
                Regex mobileValidation = new Regex(@"^[6-9]\d{9}$");
                if (!mobileValidation.IsMatch(txtMobile.Text))
                {
                    MessageBox.Show("Entered number is not a valid mobile number.", "Phone Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                    e.Cancel = true;
                }
            }
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if (txtEmail.Text.Trim().Length > 0)
            {
                Regex emailValidation = new Regex(@"^\w+[\w-\.]*\@\w+((-\w+)|(\w*))\.[a-z]{2,3}$");
                if (!emailValidation.IsMatch(txtEmail.Text))
                {
                    MessageBox.Show("Entered string is not in a valid email format.", "Email Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                    e.Cancel = true;
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure of closing the form?", "Confirmation", MessageBoxButtons.YesNo,
MessageBoxIcon.Question) == DialogResult.Yes)
            {
                foreach (Control ctrl in this.Controls)
                {
                    if (ctrl is TextBoxBase)
                    {
                        ctrl.CausesValidation = false;
                    }
                }
                this.Close();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Your registration is successfully completed.", "Confirmation", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBoxBase)
                {
                    TextBoxBase tb = ctrl as TextBoxBase;
                    tb.Clear();
                }
            }
            txtPwd.Enabled = txtCPwd.Enabled = true;
            txtName.Focus();
        }
    }
}
