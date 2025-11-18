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

namespace FullProject.Applications
{
    public partial class ManageApplicationType : Form
    {
        public ManageApplicationType()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void RefreshScreen()
        {
            dgvApplications.DataSource = clsApplicationType.ListAllApplicationsTypes();
            lbApplicationsRecord.Text = dgvApplications.RowCount.ToString();
        }
        private void ManageApplicationType_Load(object sender, EventArgs e)
        {
            RefreshScreen();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateApplicationTypes form = new UpdateApplicationTypes((int)dgvApplications.CurrentRow.Cells[0].Value);

            form.ShowDialog();
            RefreshScreen();
        }
    }
}
