using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StringSorterLogic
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
            Result1();
            Result2();
        }

        private void Result1()
        {
            string[] input = { "TH19", "SG20", "TH2" };

            string[] result = StringSorter.Sort(input);

            string inputText = "[\"" + string.Join("\", \"", input) + "\"]";
            string resultText = "[\"" + string.Join("\", \"", result) + "\"]";

            label1.Text = $"{inputText} => {resultText}";
        }

        private void Result2()
        {
            string[] input = {  "TH10", "TH3Netflix","TH1","TH7" };

            string[] result = StringSorter.Sort(input);

            string inputText = "[\"" + string.Join("\", \"", input) + "\"]";
            string resultText = "[\"" + string.Join("\", \"", result) + "\"]";

            label2.Text = $"{inputText} => {resultText}";
        }
    }
}
