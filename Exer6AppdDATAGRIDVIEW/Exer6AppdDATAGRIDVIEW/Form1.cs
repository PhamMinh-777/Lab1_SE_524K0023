using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Exer6AppdDATAGRIDVIEW
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnCount = 3;
            dataGridView1.Columns[0].Name = "ID";
            dataGridView1.Columns[1].Name = "Name";
            dataGridView1.Columns[2].Name = "Age";

            string[] row1 = new string[] {"1", "Quang Minh", "20" };
            string[] row2 = new string[] { "2", "Hoai Thuong", "19" };
            dataGridView1.Rows.Add(row1);
            dataGridView1.Rows.Add(row2);

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            //combo box 
            DataGridViewComboBoxColumn ComboBoxColumn = new DataGridViewComboBoxColumn();
            ComboBoxColumn.HeaderText = "Options";
            ComboBoxColumn.Items.AddRange("Option1", "Option2", "Option3");
            dataGridView1.Columns.Add(ComboBoxColumn);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string[] row = new string[] {tbID.Text,tbName.Text,tbAge.Text};
            dataGridView1.Rows.Add(row);
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
            }
        }
    }
}
