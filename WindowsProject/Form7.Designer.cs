namespace WindowsProject
{
    partial class Form7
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtName = new TextBox();
            txtPwd = new TextBox();
            txtCPwd = new TextBox();
            txtAddress = new TextBox();
            txtEmail = new TextBox();
            txtMobile = new TextBox();
            btnSave = new Button();
            btnClear = new Button();
            btnClose = new Button();
            mtbDOB = new MaskedTextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(224, 224, 224);
            label1.Font = new Font("Cambria", 16.2F, FontStyle.Bold | FontStyle.Italic | FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.Location = new Point(94, 9);
            label1.Name = "label1";
            label1.Size = new Size(243, 33);
            label1.TabIndex = 0;
            label1.Text = "Registration Form";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Cambria", 12F, FontStyle.Bold);
            label2.Location = new Point(9, 77);
            label2.Name = "label2";
            label2.Size = new Size(121, 23);
            label2.TabIndex = 11;
            label2.Text = "User Name :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Cambria", 12F, FontStyle.Bold);
            label3.Location = new Point(9, 122);
            label3.Name = "label3";
            label3.Size = new Size(109, 23);
            label3.TabIndex = 12;
            label3.Text = "Password :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Cambria", 12F, FontStyle.Bold);
            label4.Location = new Point(9, 167);
            label4.Name = "label4";
            label4.Size = new Size(143, 23);
            label4.TabIndex = 13;
            label4.Text = "Conform Pwd :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Cambria", 12F, FontStyle.Bold);
            label5.Location = new Point(9, 212);
            label5.Name = "label5";
            label5.Size = new Size(139, 23);
            label5.TabIndex = 14;
            label5.Text = "Date Of Birth :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Cambria", 12F, FontStyle.Bold);
            label6.Location = new Point(9, 257);
            label6.Name = "label6";
            label6.Size = new Size(117, 23);
            label6.TabIndex = 15;
            label6.Text = "Mobile No. :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Cambria", 12F, FontStyle.Bold);
            label7.Location = new Point(9, 302);
            label7.Name = "label7";
            label7.Size = new Size(96, 23);
            label7.TabIndex = 16;
            label7.Text = "Email Id :";
            label7.Click += label7_Click_1;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Cambria", 12F, FontStyle.Bold);
            label8.Location = new Point(9, 347);
            label8.Name = "label8";
            label8.Size = new Size(95, 23);
            label8.TabIndex = 17;
            label8.Text = "Address :";
            // 
            // txtName
            // 
            txtName.Location = new Point(162, 77);
            txtName.Name = "txtName";
            txtName.Size = new Size(263, 27);
            txtName.TabIndex = 1;
            txtName.Validating += txtPwd_Validating;
            // 
            // txtPwd
            // 
            txtPwd.Location = new Point(162, 122);
            txtPwd.MaxLength = 16;
            txtPwd.Name = "txtPwd";
            txtPwd.Size = new Size(263, 27);
            txtPwd.TabIndex = 2;
            txtPwd.Validating += txtPwd_Validating;
            // 
            // txtCPwd
            // 
            txtCPwd.Location = new Point(162, 167);
            txtCPwd.MaxLength = 16;
            txtCPwd.Name = "txtCPwd";
            txtCPwd.Size = new Size(263, 27);
            txtCPwd.TabIndex = 3;
            txtCPwd.Validating += txtCPwd_Validating;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(162, 347);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(263, 27);
            txtAddress.TabIndex = 7;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(162, 302);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(263, 27);
            txtEmail.TabIndex = 6;
            txtEmail.Validating += txtEmail_Validating;
            // 
            // txtMobile
            // 
            txtMobile.Location = new Point(162, 257);
            txtMobile.Name = "txtMobile";
            txtMobile.Size = new Size(263, 27);
            txtMobile.TabIndex = 5;
            txtMobile.KeyPress += txtMobile_KeyPress;
            txtMobile.Validating += txtMobile_Validating;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Cambria", 12F, FontStyle.Bold);
            btnSave.Location = new Point(9, 392);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(138, 46);
            btnSave.TabIndex = 8;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Cambria", 12F, FontStyle.Bold);
            btnClear.Location = new Point(150, 392);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(138, 46);
            btnClear.TabIndex = 9;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnClose
            // 
            btnClose.CausesValidation = false;
            btnClose.Font = new Font("Cambria", 12F, FontStyle.Bold);
            btnClose.Location = new Point(291, 392);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(138, 46);
            btnClose.TabIndex = 10;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // mtbDOB
            // 
            mtbDOB.Location = new Point(162, 212);
            mtbDOB.Mask = "00/00/0000";
            mtbDOB.Name = "mtbDOB";
            mtbDOB.Size = new Size(263, 27);
            mtbDOB.TabIndex = 18;
            mtbDOB.ValidatingType = typeof(DateTime);
            mtbDOB.TypeValidationCompleted += mtbDOB_TypeValidationCompleted;
            // 
            // Form7
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(433, 450);
            Controls.Add(mtbDOB);
            Controls.Add(btnClose);
            Controls.Add(btnClear);
            Controls.Add(btnSave);
            Controls.Add(txtMobile);
            Controls.Add(txtEmail);
            Controls.Add(txtAddress);
            Controls.Add(txtCPwd);
            Controls.Add(txtPwd);
            Controls.Add(txtName);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form7";
            Text = "Form7";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox txtName;
        private TextBox txtPwd;
        private TextBox txtCPwd;
        private TextBox txtAddress;
        private TextBox txtEmail;
        private TextBox txtMobile;
        private Button btnSave;
        private Button btnClear;
        private Button btnClose;
        private MaskedTextBox mtbDOB;
    }
}