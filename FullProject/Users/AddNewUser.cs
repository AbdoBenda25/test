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
    public partial class AddEditUser : Form
    {
       private int UserID = -1;
        private clsUsers _User;
        enum enMode
        {
            eAdd,
            eUpdate
        }

        enMode mode;
        public AddEditUser()
        {
            InitializeComponent();
            mode = enMode.eAdd;
        }

        public AddEditUser(int ID)
        {
            InitializeComponent();
            UserID = ID;
            mode = enMode.eUpdate;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void _ResetScreen()
        {
            if (mode == enMode.eAdd)
            {
                lbLabel.Text = "Add New User";
                this.Text = "Add User";
                btnSave.Enabled = false;
                tpLoginInfo.Enabled = false;
                _User = new clsUsers();
            }
            else 
            {
                lbLabel.Text = "Edit User";
                this.Text = "Edit User";
                btnSave.Enabled = true;
                tab.Enabled = true;
            }

            tbUsername.Text = "";
            tbPassword.Text = "";
            tbPasswordConfirm.Text = "";
            cbIsActive.Enabled = true;


        }

        private void _LoadData(int ID)
        {
            _User = clsUsers.Find(ID);

            if (_User != null)
            {
                tbUsername.Text = _User.Username;
                tbPassword.Text = _User.Password;
                tbPasswordConfirm.Text = _User.Password;
                cbIsActive.Checked = _User.isActive;
                cntrlPersonInfoWithFilter1.LoadPersonInfo(_User.PersonID);
            }
        }

        private void AddNewUser_Load(object sender, EventArgs e)
        {
            _ResetScreen();

            if (mode == enMode.eUpdate)
            {
                _LoadData(UserID);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (mode == enMode.eUpdate) 
            {
                tab.SelectedIndex = 1;
                btnSave.Enabled = true;
                tpLoginInfo.Enabled = true;
                return;
            }


            if (cntrlPersonInfoWithFilter1.PersonID != -1)
            {
                if(!clsUsers.isUserExist(cntrlPersonInfoWithFilter1.PersonID)) 
                { 
                    tab.SelectedIndex = 1;
                    btnSave.Enabled = true;
                    tpLoginInfo.Enabled = true;
                }
                else
                {
                    MessageBox.Show("This Person is Already a User");
                }
            }
            else 
            {
                MessageBox.Show("No User");
            }
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (tbPassword.Text == tbPasswordConfirm.Text) 
            {
                _User.PersonID = cntrlPersonInfoWithFilter1.PersonID;
                _User.Password = tbPassword.Text;
                _User.Username = tbUsername.Text;
                _User.isActive = cbIsActive.Checked;

                if (_User.Save())
                {
                    lbUserID.Text = _User.UserID.ToString();
                    lbLabel.Text = "Edit User";
                    this.Text = lbUserID.Text;
                    mode = enMode.eUpdate;
                    MessageBox.Show("Saved Successfuly");
                }
                else 
                {
                    MessageBox.Show("Not Saved");
                }
            }
            else
            {
                MessageBox.Show("Passwords are not matched");
            }

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void cntrlPersonInfoWithFilter1_Load(object sender, EventArgs e)
        {

        }

        private void tbPasswordConfirm_TextChanged(object sender, EventArgs e)
        {
            
           
        }

        private void lbUserID_Click(object sender, EventArgs e)
        {

        }
    }
}
