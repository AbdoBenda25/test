using DVLDBussinessLayer;
using FullProject.Users;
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
    public partial class ManageUsers : Form
    {
        public ManageUsers()
        {
            InitializeComponent();
        }

        private void RefreshScreen()
        {
            dgvUsers.DataSource = clsUsers.ListAllUsers();
            lbRecords.Text = dgvUsers.RowCount.ToString();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void ManageUsers_Load(object sender, EventArgs e)
        {
            RefreshScreen();
        }

        private void lbRecords_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddEditUser form = new AddEditUser();

            form.ShowDialog();
            RefreshScreen();
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChangeUserPassword form = new ChangeUserPassword((int)dgvUsers.CurrentRow.Cells[0].Value);

            form.ShowDialog();
            RefreshScreen();
        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserInfo form = new UserInfo((int)dgvUsers.CurrentRow.Cells[0].Value, (int)dgvUsers.CurrentRow.Cells[1].Value);

            form.ShowDialog();
            RefreshScreen();
        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddEditUser form = new AddEditUser();

            form.ShowDialog();
            RefreshScreen();
        }

        private void editToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AddEditUser form = new AddEditUser((int)dgvUsers.CurrentRow.Cells[0].Value);

            form.ShowDialog();
            RefreshScreen();
        }
    }
}
