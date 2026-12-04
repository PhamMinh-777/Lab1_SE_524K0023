using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Exer4AppLab1
{
    public partial class Form1 : Form
    {
        double num1 = 0;
        double num2 = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void getValue()
        {
            num1 = Convert.ToDouble(textBox1.Text);
            num2 = Convert.ToDouble(textBox2.Text);
        }

     

        private void BtnAdd_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            getValue();
            double result = num1 + num2;
            lbDisplayRes.Text = result.ToString();
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            getValue();
            double result = num1 - num2;
            lbDisplayRes.Text = result.ToString();
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            getValue();
            double result = num1 * num2;
            lbDisplayRes.Text = result.ToString();
        }

        private void btnDivision_Click(object obj, EventArgs e)
        {
            getValue();
            if (num2 != 0)
            {
                double result = num1 / num2; 
                lbDisplayRes.Text = result.ToString();
            }
            else
            {
                lbDisplayRes.Text = "ERROR";
            }
        }



    }
}
