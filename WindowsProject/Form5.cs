using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsProject
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
                MessageBox.Show("RadioButton1 is selected.");
            else if (radioButton2.Checked)
                MessageBox.Show("RadioButton2 is selected.");
            else if (radioButton3.Checked)
                MessageBox.Show("RadioButton3 is selected.");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
                MessageBox.Show("CheckBox1 is selected.");
            else if (checkBox2.Checked)
                MessageBox.Show("CheckBox2 is selected.");
            else if (checkBox3.Checked)
                MessageBox.Show("CheckBox3 is selected.");
        }
    }
}
