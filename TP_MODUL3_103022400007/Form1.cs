using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TP_MODUL3_103022400007
{
    public partial class Form1 : Form
    {
        private int total = 0;
        private string currentInput = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void buttonAngka_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            currentInput += btn.Text;
            label1.Text = currentInput;
        }

        private void buttonTambah_Click(object sender, EventArgs e)
        {
            if (currentInput != "")
            {
                total += int.Parse(currentInput);
                currentInput = "";
                label1.Text = "0";
            }
        }

        private void buttonSamaDengan_Click(object sender, EventArgs e)
        {
            if (currentInput != "")
            {
                total += int.Parse(currentInput);
                currentInput = "";
            }

            label1.Text = total.ToString();
            total = 0;
        }
    }
}