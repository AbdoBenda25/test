using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLDBussinessLayer;
using FullProject.Applications;
using FullProject.LicenseClasses;
using FullProject.TestTypes;
using FullProject.Users;

namespace FullProject
{
    public partial class MainMenu : Form
    {
        Form logIn = null;
        public MainMenu(Form form)
        {
            InitializeComponent();
            
            logIn = form;
        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManagePeople form = new ManagePeople();
            form.ShowDialog();
        }

      

        private void MainMenu_Load(object sender, EventArgs e)
        {
            
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManageUsers form = new ManageUsers();

            form.ShowDialog();
        }

        

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsGlobal.CurrentUser = null;
            clsGlobal.RememberInfo("", "");
            this.Close();
            
            
            
        }

        private void MainMenu_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Close();
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserInfo form = new UserInfo(clsGlobal.CurrentUser.UserID, clsGlobal.CurrentUser.PersonID);

            form.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChangeUserPassword form = new ChangeUserPassword(clsGlobal.CurrentUser.UserID);

            form.ShowDialog();
        }

        private void manageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManageApplicationType form = new ManageApplicationType();

            form.ShowDialog();
        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManageTestTypes form = new ManageTestTypes();

            form.ShowDialog();
        }

        private void localDrivingLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManageLicenseClasses form = new ManageLicenseClasses();

            form.ShowDialog();
        }

        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NewLDLApp form = new NewLDLApp();

            form.ShowDialog();
        }
    }
}
