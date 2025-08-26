using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        string operation = "";
        double value = 0;
        bool operationPressed = false;

        public Form1()
        {
            InitializeComponent();
        }
        private void button_Click(object sender, EventArgs e)
        {
            if ((txtDisplay.Text == "0") || operationPressed)
            {
                txtDisplay.Clear();
            }
                operationPressed = false;
                Button b = (Button)sender;
                txtDisplay.Text = txtDisplay.Text + b.Text;
            
        }
        private void operator_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            operation = b
                .Text;
            value = double.Parse(txtDisplay.Text);
            operationPressed = true;

        }
        private void btC_Click(object sender, EventArgs e)
        {
            txtDisplay.Clear();
            value = 0;
            operation = "";
            operationPressed = false;
        }

        private void btBy_Click(object sender, EventArgs e)
        {
            double secondValue = double.Parse(txtDisplay.Text);
            switch(operation)
            {
                case "+": txtDisplay.Text = (value + secondValue).ToString(); break;
                case "-": txtDisplay.Text = (value - secondValue).ToString();break;
                case "*": txtDisplay.Text = (value * secondValue).ToString(); break;
                case "/":
                    if (secondValue != 0)
                    {
                        txtDisplay.Text = (value / secondValue).ToString(); break;
                    }
                    else
                        txtDisplay.Text = "Error";

                    break;
                    default: break;

            }
            operationPressed = false;
        }

        private void btDot_Click(object sender, EventArgs e)
        {
            if (operationPressed || txtDisplay.Text == "0")
            {
                txtDisplay.Clear();
                txtDisplay.Text = "0.";
                operationPressed = false;
            }
            else if (!txtDisplay.Text.Contains("."))
            {
                txtDisplay.Text += ".";
            }
        }

    }
}
