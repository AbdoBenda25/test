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
    public partial class UserInfo : Form
    {
        private int _UserID = -1;
        private int _PersonID = -1;
        public UserInfo()
        {
            InitializeComponent();
        }

        public UserInfo(int UserID,int PersonID)
        {
            InitializeComponent();
            _UserID = UserID;
            _PersonID = PersonID;
            cntrlUserInfo1.LoadAllInfo(_UserID, _PersonID);
            
        }

        private void UserInfo_Load(object sender, EventArgs e)
        {

        }

        private void cntrlUserInfo1_Load(object sender, EventArgs e)
        {

        }
    }
}
