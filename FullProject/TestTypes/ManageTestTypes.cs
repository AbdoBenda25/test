using DVLDBussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FullProject.TestTypes
{
    public partial class ManageTestTypes : Form
    {
        public ManageTestTypes()
        {
            InitializeComponent();
        }

        private void RefreshScreen()
        {
            dgvTests.DataSource = clsTestTypes.ListAllTestTypes();
            lbTestsRecord.Text = dgvTests.RowCount.ToString();
        }
        private void ManageTestTypes_Load(object sender, EventArgs e)
        {
            RefreshScreen();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateTestTypes form = new UpdateTestTypes((int)dgvTests.CurrentRow.Cells[0].Value);

            form.ShowDialog();
            RefreshScreen();
        }
    }
}
