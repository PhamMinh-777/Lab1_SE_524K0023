using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Exer20App_TableLayoutPanel
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            Button btn1 = new Button() { Text = "Button 1" };
            Button btn2 = new Button() { Text = "Button 2" };
            Button btn3 = new Button() { Text = "Button 3" };
            Button btn4 = new Button() { Text = "Button 4" };

            tableLayoutPanel1.Controls.Add(btn1,0,0); // add button1 to column 0, row 0
            tableLayoutPanel1.Controls.Add(btn2,1,0);
            tableLayoutPanel1.Controls.Add(btn3, 0, 1);
            tableLayoutPanel1.Controls.Add(btn4, 1,1);

        }
    }
}
