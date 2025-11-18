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
    public partial class UpdateApplicationTypes : Form
    {
        private int _ID = -1;

        private clsApplicationType _App;
        public UpdateApplicationTypes(int ID)
        {
            InitializeComponent();
            _ID = ID;
            _App = clsApplicationType.Find(ID);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void UpdateApplicationTypes_Load(object sender, EventArgs e)
        {
            tbTitle.Text = _App.AppTitle;
            tbFee.Text = _App.fee.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            _App.AppTitle = tbTitle.Text;
            _App.fee = Convert.ToDecimal(tbFee.Text);

            if (_App.Edit())
            {
                MessageBox.Show("Saved Successfuly");
            }
            else
            {
                MessageBox.Show("NOT Saved Successfuly");
            }
            this.Close();
        }
    }
}
