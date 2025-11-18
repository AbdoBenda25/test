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

namespace FullProject.Users
{
    public partial class ChangeUserPassword : Form
    {
        private int _UserID = -1;

        private clsUsers _User;
        public ChangeUserPassword(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
            _User = clsUsers.Find(_UserID);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (tbCurrentPassword.Text == _User.Password)
            {
                if (tbPassword.Text == tbPasswordConfirm.Text)
                {
                    _User.Password = tbPasswordConfirm.Text;
                    if (_User.Save())
                    {
                        MessageBox.Show("Saved Successufly");
                    }
                    else
                    {
                        MessageBox.Show("Not Saved");
                    }
                }
                else
                {
                    MessageBox.Show("Passwords Not Matched");
                }

            }
            else 
            {
                MessageBox.Show("Current Password Not Correct");
            }
        }

        private void ChangeUserPassword_Load(object sender, EventArgs e)
        {
            cntrlUserInfo1.LoadAllInfo(_User.UserID,_User.PersonID);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
