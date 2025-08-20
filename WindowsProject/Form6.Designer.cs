namespace WindowsProject
{
    partial class Form6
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
            name = new Label();
            label3 = new Label();
            txtName = new TextBox();
            txtFees = new TextBox();
            gbCourses = new GroupBox();
            checkBox16 = new CheckBox();
            checkBox17 = new CheckBox();
            checkBox18 = new CheckBox();
            checkBox19 = new CheckBox();
            checkBox20 = new CheckBox();
            checkBox11 = new CheckBox();
            checkBox12 = new CheckBox();
            checkBox13 = new CheckBox();
            checkBox14 = new CheckBox();
            cb = new CheckBox();
            cbDevops = new CheckBox();
            cbSQLServer = new CheckBox();
            cbMVC = new CheckBox();
            cbASP = new CheckBox();
            cbCSharp = new CheckBox();
            cbAWS = new CheckBox();
            cbLINUX = new CheckBox();
            cbUNIX = new CheckBox();
            cbCplus = new CheckBox();
            cbC = new CheckBox();
            gbTrack = new GroupBox();
            rbSuperFast = new RadioButton();
            rbFast = new RadioButton();
            rbNormal = new RadioButton();
            btnReset = new Button();
            btnClose = new Button();
            gbCourses.SuspendLayout();
            gbTrack.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(255, 224, 192);
            label1.Font = new Font("Vivaldi", 19.8000011F, FontStyle.Bold | FontStyle.Italic | FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.Location = new Point(240, -2);
            label1.Name = "label1";
            label1.Size = new Size(325, 41);
            label1.TabIndex = 0;
            label1.Text = "Naresh I Technologies";
            // 
            // name
            // 
            name.AutoSize = true;
            name.Font = new Font("Elephant", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            name.Location = new Point(3, 47);
            name.Name = "name";
            name.Size = new Size(78, 26);
            name.TabIndex = 1;
            name.Text = "Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Elephant", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(549, 47);
            label3.Name = "label3";
            label3.Size = new Size(120, 26);
            label3.TabIndex = 2;
            label3.Text = "TotalFees:";
            // 
            // txtName
            // 
            txtName.Location = new Point(75, 48);
            txtName.Name = "txtName";
            txtName.Size = new Size(173, 27);
            txtName.TabIndex = 3;
            // 
            // txtFees
            // 
            txtFees.Location = new Point(663, 46);
            txtFees.Name = "txtFees";
            txtFees.ReadOnly = true;
            txtFees.Size = new Size(134, 27);
            txtFees.TabIndex = 4;
            txtFees.Text = "0";
            txtFees.TextAlign = HorizontalAlignment.Right;
            // 
            // gbCourses
            // 
            gbCourses.BackColor = Color.FromArgb(224, 224, 224);
            gbCourses.Controls.Add(checkBox16);
            gbCourses.Controls.Add(checkBox17);
            gbCourses.Controls.Add(checkBox18);
            gbCourses.Controls.Add(checkBox19);
            gbCourses.Controls.Add(checkBox20);
            gbCourses.Controls.Add(checkBox11);
            gbCourses.Controls.Add(checkBox12);
            gbCourses.Controls.Add(checkBox13);
            gbCourses.Controls.Add(checkBox14);
            gbCourses.Controls.Add(cb);
            gbCourses.Controls.Add(cbDevops);
            gbCourses.Controls.Add(cbSQLServer);
            gbCourses.Controls.Add(cbMVC);
            gbCourses.Controls.Add(cbASP);
            gbCourses.Controls.Add(cbCSharp);
            gbCourses.Controls.Add(cbAWS);
            gbCourses.Controls.Add(cbLINUX);
            gbCourses.Controls.Add(cbUNIX);
            gbCourses.Controls.Add(cbCplus);
            gbCourses.Controls.Add(cbC);
            gbCourses.Font = new Font("Elephant", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gbCourses.Location = new Point(3, 81);
            gbCourses.Name = "gbCourses";
            gbCourses.Size = new Size(794, 224);
            gbCourses.TabIndex = 5;
            gbCourses.TabStop = false;
            gbCourses.Text = "Cources Offered";
            gbCourses.Enter += groupBox1_Enter;
            // 
            // checkBox16
            // 
            checkBox16.AutoSize = true;
            checkBox16.Font = new Font("Cambria", 12F);
            checkBox16.Location = new Point(605, 182);
            checkBox16.Name = "checkBox16";
            checkBox16.Size = new Size(180, 27);
            checkBox16.TabIndex = 19;
            checkBox16.Tag = "1000";
            checkBox16.Text = "Hibernant(1000)";
            checkBox16.UseVisualStyleBackColor = true;
            checkBox16.CheckedChanged += checkBox7_CheckedChanged;
            // 
            // checkBox17
            // 
            checkBox17.AutoSize = true;
            checkBox17.Font = new Font("Cambria", 12F);
            checkBox17.Location = new Point(605, 144);
            checkBox17.Name = "checkBox17";
            checkBox17.Size = new Size(156, 27);
            checkBox17.TabIndex = 18;
            checkBox17.Tag = "1500";
            checkBox17.Text = "My SQL(1500)";
            checkBox17.UseVisualStyleBackColor = true;
            checkBox17.CheckedChanged += checkBox7_CheckedChanged;
            // 
            // checkBox18
            // 
            checkBox18.AutoSize = true;
            checkBox18.Font = new Font("Cambria", 12F);
            checkBox18.Location = new Point(605, 106);
            checkBox18.Name = "checkBox18";
            checkBox18.Size = new Size(128, 27);
            checkBox18.TabIndex = 17;
            checkBox18.Tag = "2000";
            checkBox18.Text = "PHP(2000)";
            checkBox18.UseVisualStyleBackColor = true;
            checkBox18.CheckedChanged += checkBox7_CheckedChanged;
            // 
            // checkBox19
            // 
            checkBox19.AutoSize = true;
            checkBox19.Font = new Font("Cambria", 12F);
            checkBox19.Location = new Point(605, 68);
            checkBox19.Name = "checkBox19";
            checkBox19.Size = new Size(160, 27);
            checkBox19.TabIndex = 16;
            checkBox19.Tag = "4000";
            checkBox19.Text = "Hadoop(4000)";
            checkBox19.UseVisualStyleBackColor = true;
            checkBox19.CheckedChanged += checkBox7_CheckedChanged;
            // 
            // checkBox20
            // 
            checkBox20.AutoSize = true;
            checkBox20.Font = new Font("Cambria", 12F);
            checkBox20.Location = new Point(605, 30);
            checkBox20.Name = "checkBox20";
            checkBox20.Size = new Size(153, 27);
            checkBox20.TabIndex = 15;
            checkBox20.Tag = "5000";
            checkBox20.Text = "Python(5000)";
            checkBox20.UseVisualStyleBackColor = true;
            checkBox20.CheckedChanged += checkBox7_CheckedChanged;
            // 
            // checkBox11
            // 
            checkBox11.AutoSize = true;
            checkBox11.Font = new Font("Cambria", 12F);
            checkBox11.Location = new Point(410, 182);
            checkBox11.Name = "checkBox11";
            checkBox11.Size = new Size(148, 27);
            checkBox11.TabIndex = 14;
            checkBox11.Tag = "1000";
            checkBox11.Text = "Spring(1000)";
            checkBox11.UseVisualStyleBackColor = true;
            checkBox11.CheckedChanged += checkBox7_CheckedChanged;
            // 
            // checkBox12
            // 
            checkBox12.AutoSize = true;
            checkBox12.Font = new Font("Cambria", 12F);
            checkBox12.Location = new Point(410, 144);
            checkBox12.Name = "checkBox12";
            checkBox12.Size = new Size(147, 27);
            checkBox12.TabIndex = 13;
            checkBox12.Tag = "2000";
            checkBox12.Text = "Oracle(2000)";
            checkBox12.UseVisualStyleBackColor = true;
            checkBox12.CheckedChanged += checkBox7_CheckedChanged;
            // 
            // checkBox13
            // 
            checkBox13.AutoSize = true;
            checkBox13.Font = new Font("Cambria", 12F);
            checkBox13.Location = new Point(410, 106);
            checkBox13.Name = "checkBox13";
            checkBox13.Size = new Size(133, 27);
            checkBox13.TabIndex = 12;
            checkBox13.Tag = "1500";
            checkBox13.Text = "J2EE(1500)";
            checkBox13.UseVisualStyleBackColor = true;
            checkBox13.CheckedChanged += checkBox7_CheckedChanged;
            // 
            // checkBox14
            // 
            checkBox14.AutoSize = true;
            checkBox14.Font = new Font("Cambria", 12F);
            checkBox14.Location = new Point(410, 68);
            checkBox14.Name = "checkBox14";
            checkBox14.Size = new Size(167, 27);
            checkBox14.TabIndex = 11;
            checkBox14.Tag = "1000";
            checkBox14.Text = "Adv. Java(1000)";
            checkBox14.UseVisualStyleBackColor = true;
            checkBox14.CheckedChanged += checkBox7_CheckedChanged;
            // 
            // cb
            // 
            cb.AutoSize = true;
            cb.Font = new Font("Cambria", 12F);
            cb.Location = new Point(410, 30);
            cb.Name = "cb";
            cb.Size = new Size(172, 27);
            cb.TabIndex = 10;
            cb.Tag = "5000";
            cb.Text = "Core Java(5000)";
            cb.UseVisualStyleBackColor = true;
            cb.CheckedChanged += checkBox7_CheckedChanged;
            // 
            // cbDevops
            // 
            cbDevops.AutoSize = true;
            cbDevops.Font = new Font("Cambria", 12F);
            cbDevops.Location = new Point(223, 176);
            cbDevops.Name = "cbDevops";
            cbDevops.Size = new Size(156, 27);
            cbDevops.TabIndex = 9;
            cbDevops.Tag = "2000";
            cbDevops.Text = "Devops(2000)";
            cbDevops.UseVisualStyleBackColor = true;
            cbDevops.CheckedChanged += checkBox7_CheckedChanged;
            // 
            // cbSQLServer
            // 
            cbSQLServer.AutoSize = true;
            cbSQLServer.Font = new Font("Cambria", 12F);
            cbSQLServer.Location = new Point(223, 138);
            cbSQLServer.Name = "cbSQLServer";
            cbSQLServer.Size = new Size(186, 27);
            cbSQLServer.TabIndex = 8;
            cbSQLServer.Tag = "2000";
            cbSQLServer.Text = "SQL Server(2000)";
            cbSQLServer.UseVisualStyleBackColor = true;
            cbSQLServer.CheckedChanged += checkBox7_CheckedChanged;
            // 
            // cbMVC
            // 
            cbMVC.AutoSize = true;
            cbMVC.Font = new Font("Cambria", 12F);
            cbMVC.Location = new Point(223, 100);
            cbMVC.Name = "cbMVC";
            cbMVC.Size = new Size(130, 27);
            cbMVC.TabIndex = 7;
            cbMVC.Tag = "1000";
            cbMVC.Text = "MVC(1000)";
            cbMVC.UseVisualStyleBackColor = true;
            cbMVC.CheckedChanged += checkBox7_CheckedChanged;
            // 
            // cbASP
            // 
            cbASP.AutoSize = true;
            cbASP.Font = new Font("Cambria", 12F);
            cbASP.Location = new Point(223, 62);
            cbASP.Name = "cbASP";
            cbASP.Size = new Size(164, 27);
            cbASP.TabIndex = 6;
            cbASP.Tag = "4000";
            cbASP.Text = "ASP.NET(4000)";
            cbASP.UseVisualStyleBackColor = true;
            cbASP.CheckedChanged += checkBox7_CheckedChanged;
            // 
            // cbCSharp
            // 
            cbCSharp.AutoSize = true;
            cbCSharp.Font = new Font("Cambria", 12F);
            cbCSharp.Location = new Point(223, 24);
            cbCSharp.Name = "cbCSharp";
            cbCSharp.Size = new Size(153, 27);
            cbCSharp.TabIndex = 5;
            cbCSharp.Tag = "4000";
            cbCSharp.Text = "CSharp(4000)";
            cbCSharp.UseVisualStyleBackColor = true;
            cbCSharp.CheckedChanged += checkBox7_CheckedChanged;
            // 
            // cbAWS
            // 
            cbAWS.AutoSize = true;
            cbAWS.Font = new Font("Cambria", 12F);
            cbAWS.Location = new Point(40, 176);
            cbAWS.Name = "cbAWS";
            cbAWS.Size = new Size(135, 27);
            cbAWS.TabIndex = 4;
            cbAWS.Tag = "5000";
            cbAWS.Text = "AWS (5000)";
            cbAWS.UseVisualStyleBackColor = true;
            cbAWS.CheckedChanged += checkBox7_CheckedChanged;
            // 
            // cbLINUX
            // 
            cbLINUX.AutoSize = true;
            cbLINUX.Font = new Font("Cambria", 12F);
            cbLINUX.Location = new Point(40, 138);
            cbLINUX.Name = "cbLINUX";
            cbLINUX.Size = new Size(151, 27);
            cbLINUX.TabIndex = 3;
            cbLINUX.Tag = "4000";
            cbLINUX.Text = "LINUX (4000)";
            cbLINUX.UseVisualStyleBackColor = true;
            cbLINUX.CheckedChanged += checkBox7_CheckedChanged;
            // 
            // cbUNIX
            // 
            cbUNIX.AutoSize = true;
            cbUNIX.Font = new Font("Cambria", 12F);
            cbUNIX.Location = new Point(40, 100);
            cbUNIX.Name = "cbUNIX";
            cbUNIX.Size = new Size(140, 27);
            cbUNIX.TabIndex = 2;
            cbUNIX.Tag = "2000";
            cbUNIX.Text = "UNIX (2000)";
            cbUNIX.UseVisualStyleBackColor = true;
            cbUNIX.CheckedChanged += checkBox7_CheckedChanged;
            // 
            // cbCplus
            // 
            cbCplus.AutoSize = true;
            cbCplus.Font = new Font("Cambria", 12F);
            cbCplus.Location = new Point(40, 62);
            cbCplus.Name = "cbCplus";
            cbCplus.Size = new Size(129, 27);
            cbCplus.TabIndex = 1;
            cbCplus.Tag = "2000";
            cbCplus.Text = "C++ (2000)";
            cbCplus.UseVisualStyleBackColor = true;
            cbCplus.CheckedChanged += checkBox7_CheckedChanged;
            // 
            // cbC
            // 
            cbC.AutoSize = true;
            cbC.Font = new Font("Cambria", 12F);
            cbC.Location = new Point(40, 24);
            cbC.Name = "cbC";
            cbC.Size = new Size(107, 27);
            cbC.TabIndex = 0;
            cbC.Tag = "1000";
            cbC.Text = "C (1000)";
            cbC.UseVisualStyleBackColor = true;
            cbC.CheckedChanged += checkBox7_CheckedChanged;
            // 
            // gbTrack
            // 
            gbTrack.BackColor = Color.FromArgb(224, 224, 224);
            gbTrack.Controls.Add(rbSuperFast);
            gbTrack.Controls.Add(rbFast);
            gbTrack.Controls.Add(rbNormal);
            gbTrack.Font = new Font("Elephant", 11.999999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gbTrack.Location = new Point(3, 311);
            gbTrack.Name = "gbTrack";
            gbTrack.Size = new Size(794, 72);
            gbTrack.TabIndex = 6;
            gbTrack.TabStop = false;
            gbTrack.Text = "Track";
            gbTrack.Enter += gbTrack_Enter;
            // 
            // rbSuperFast
            // 
            rbSuperFast.AutoSize = true;
            rbSuperFast.Font = new Font("Cambria", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbSuperFast.Location = new Point(585, 32);
            rbSuperFast.Name = "rbSuperFast";
            rbSuperFast.Size = new Size(170, 27);
            rbSuperFast.TabIndex = 2;
            rbSuperFast.TabStop = true;
            rbSuperFast.Tag = "200";
            rbSuperFast.Text = "SuperFast (200)";
            rbSuperFast.UseVisualStyleBackColor = true;
            rbSuperFast.CheckedChanged += rbNormal_CheckedChanged;
            // 
            // rbFast
            // 
            rbFast.AutoSize = true;
            rbFast.Font = new Font("Cambria", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbFast.Location = new Point(312, 32);
            rbFast.Name = "rbFast";
            rbFast.Size = new Size(120, 27);
            rbFast.TabIndex = 1;
            rbFast.TabStop = true;
            rbFast.Tag = "100";
            rbFast.Text = "Fast (100)";
            rbFast.UseVisualStyleBackColor = true;
            rbFast.CheckedChanged += rbNormal_CheckedChanged;
            // 
            // rbNormal
            // 
            rbNormal.AutoSize = true;
            rbNormal.Font = new Font("Cambria", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbNormal.Location = new Point(40, 32);
            rbNormal.Name = "rbNormal";
            rbNormal.Size = new Size(96, 27);
            rbNormal.TabIndex = 0;
            rbNormal.TabStop = true;
            rbNormal.Tag = "0";
            rbNormal.Text = "Normal";
            rbNormal.UseVisualStyleBackColor = true;
            rbNormal.CheckedChanged += rbNormal_CheckedChanged;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.FromArgb(224, 224, 224);
            btnReset.Font = new Font("Cambria", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReset.Location = new Point(182, 389);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(200, 55);
            btnReset.TabIndex = 7;
            btnReset.Text = "Reset Form";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(224, 224, 224);
            btnClose.Font = new Font("Cambria", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.Location = new Point(423, 389);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(200, 55);
            btnClose.TabIndex = 8;
            btnClose.Text = "Close Form";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // Form6
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(800, 450);
            Controls.Add(btnClose);
            Controls.Add(btnReset);
            Controls.Add(gbTrack);
            Controls.Add(gbCourses);
            Controls.Add(txtFees);
            Controls.Add(txtName);
            Controls.Add(label3);
            Controls.Add(name);
            Controls.Add(label1);
            Name = "Form6";
            Text = "Form6";
            gbCourses.ResumeLayout(false);
            gbCourses.PerformLayout();
            gbTrack.ResumeLayout(false);
            gbTrack.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label name;
        private Label label3;
        private TextBox txtName;
        private TextBox txtFees;
        private GroupBox gbCourses;
        private CheckBox checkBox16;
        private CheckBox checkBox17;
        private CheckBox checkBox18;
        private CheckBox checkBox19;
        private CheckBox checkBox20;
        private CheckBox checkBox11;
        private CheckBox checkBox12;
        private CheckBox checkBox13;
        private CheckBox checkBox14;
        private CheckBox cb;
        private CheckBox cbDevops;
        private CheckBox cbSQLServer;
        private CheckBox cbMVC;
        private CheckBox cbASP;
        private CheckBox cbCSharp;
        private CheckBox cbAWS;
        private CheckBox cbLINUX;
        private CheckBox cbUNIX;
        private CheckBox cbCplus;
        private CheckBox cbC;
        private GroupBox gbTrack;
        private RadioButton rbSuperFast;
        private RadioButton rbFast;
        private RadioButton rbNormal;
        private Button btnReset;
        private Button btnClose;
    }
}