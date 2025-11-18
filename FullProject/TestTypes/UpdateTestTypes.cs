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
    public partial class UpdateTestTypes : Form
    {

        private int _ID = -1;

        private clsTestTypes _Test;
        public UpdateTestTypes(int ID)
        {
            InitializeComponent();
            _ID = ID;
            _Test = clsTestTypes.Find(ID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _Test.TestTitle = tbTitle.Text;
            _Test.TestDescrption = tbDescrption.Text;
            _Test.fee = Convert.ToDecimal(tbFee.Text);

            if (_Test.Edit())
            {
                MessageBox.Show("Saved Successfuly");
            }
            else
            {
                MessageBox.Show("NOT Saved Successfuly");
            }
            this.Close();
        }

        private void UpdateTestTypes_Load(object sender, EventArgs e)
        {
            lbTestID.Text = _Test.ID.ToString();
            tbTitle.Text = _Test.TestTitle;
            tbDescrption.Text = _Test.TestDescrption;
            tbFee.Text = _Test.fee.ToString();
        }
    }
}
