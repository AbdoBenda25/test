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

namespace FullProject.LicenseClasses
{
    public partial class ManageLicenseClasses : Form
    {
        private clsApplications _App;

        private clsLDLA _LDLA;
        public ManageLicenseClasses()
        {
            InitializeComponent();
        }

        private void RefershScreen()
        {
            dgvLDL.DataSource = clsLDLA.ListAll_LDLA();
            lbRecord.Text = dgvLDL.RowCount.ToString();
        }
        private void ManageLicenseClasses_Load(object sender, EventArgs e)
        {
            RefershScreen();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            NewLDLApp form = new NewLDLApp();

            form.ShowDialog();
            RefershScreen();
        }

        private void sceduleToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void CancelApp()
        {
            _LDLA = clsLDLA.Find((int)dgvLDL.CurrentRow.Cells[0].Value);
            _App = clsApplications.Find(_LDLA.AppID);

            if (_App.AppStatus == 1)
            {
                _App.AppStatus = 2;
                if (_App.Save())
                {
                    MessageBox.Show("Application Canceled");
                }
                else
                {
                    MessageBox.Show("Error!");
                }
            }
            else 
            {
                MessageBox.Show("Cant't Cancel This Application");
            }
        }
        private void cancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are You sure You want to Cancel this Application?", "", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
               CancelApp();
               RefershScreen();
            }
           
            
        }

        private void showApplicationDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PersonInfo form = new PersonInfo((string)dgvLDL.CurrentRow.Cells[2].Value);

            form.ShowDialog();
        }

        private void deleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are You Sure You Want To Delete This Application?","Confirm",MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (clsLDLA.Delete((int)dgvLDL.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Application Deleted Successfuly");
                }
                else
                {
                    MessageBox.Show("error");
                }              
            }
            
        }
    }
}
