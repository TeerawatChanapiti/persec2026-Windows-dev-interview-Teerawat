using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BracketValidator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string input = textBox1.Text;

            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("กรุณากรอกข้อมูล", "Error");
                return;
            }

            bool result = BracketValidatorLogic.IsValid(input);

            label1.Text = "ข้อมูลเป็น : " + result.ToString();
        }
    }
}
