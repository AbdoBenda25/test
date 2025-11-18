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

namespace FullProject
{
    public partial class ManagePeople : Form
    {
        private clsPeople person = new clsPeople();
        public ManagePeople()
        {
            InitializeComponent();
        }
        private void Refresh()
        {
            dgvPeople.DataSource = clsPeople.ListAll();
            lbRecords.Text = dgvPeople.RowCount.ToString();
        }
        private void ManagePeople_Load(object sender, EventArgs e)
        {
            Refresh();
            cbFilter.SelectedItem = "None";
        }

   

        private void button1_Click(object sender, EventArgs e)
        {
            AddEditPerson form = new AddEditPerson();

            form.ShowDialog();
            Refresh();
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddEditPerson form = new AddEditPerson();

            form.ShowDialog();
            Refresh();
        }

        private void editToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AddEditPerson form = new AddEditPerson((int)dgvPeople.CurrentRow.Cells[0].Value);
            form.ShowDialog();
            Refresh();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are You Sure You Want To Delete This Pesron?","Delete Person",
                MessageBoxButtons.YesNo,MessageBoxIcon.None,MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                if (clsPeople.Delete((int)dgvPeople.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Person Deleted Successfuly");
                    Refresh();
                }
                else 
                {
                    MessageBox.Show("Person was not Deleted ");
                } 
            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PersonInfo personInfo = new PersonInfo((int)dgvPeople.CurrentRow.Cells[0].Value);

            personInfo.ShowDialog();
            Refresh();
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Under Work");
        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Under Work");
        }

        private void dgvPeople_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
