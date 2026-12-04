using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Exer16App_ToolStrip
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            ToolStripButton newBtn = new ToolStripButton("New");
            ToolStripButton openBtn = new ToolStripButton("Open");
            ToolStripButton saveBtn = new ToolStripButton("Save");

            toolStrip1.Items.Add(newBtn);
            toolStrip1.Items.Add(openBtn);
            toolStrip1.Items.Add(saveBtn);
        }
    }
}
