using DVLDBussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FullProject
{
    public partial class cntrlUserInfo : UserControl
    {
        private int _UserID = -1;

        private clsUsers _User = new clsUsers();
        public int PersonID
        {
            get { return cntrlPersonInfo1.PersonID; }
        }

        public int UserID
        {
            get { return _UserID; }
        }

        public clsUsers SelectedUser
        {
            get { return _User; }
        }
        public cntrlUserInfo()
        {
            InitializeComponent();
        }
     
        public void LoadUserInfo(int UserID)
        {
            _User = clsUsers.Find(UserID);
            _UserID = UserID;

           lbUserID.Text = _User.UserID.ToString();
           lbUsername.Text = _User.Username;
            if (_User.isActive)
            {
                lbIsActive.Text = "YES";
            }
            else
            {
                lbIsActive.Text = "NO";
            }


            }
        public void LoadAllInfo(int UserID,int PersonID)
        {
            cntrlPersonInfo1.LoadPersonInfo(PersonID);
            LoadUserInfo(UserID);
        }

    }
}
