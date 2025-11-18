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
    public partial class NewLDLApp : Form
    {
        private string AppNo = "";

        private clsLDLA _LC = new clsLDLA();

        private clsApplicationType _AppType = clsApplicationType.Find(1);

        private clsApplications _App = new clsApplications();
        public NewLDLApp()
        {
            InitializeComponent();
        }


        private void AllClasses()
        {
             DataTable table = clsLicenseClasses.ListAllClasses();

            foreach (DataRow row in table.Rows)
            {
                cbClasses.Items.Add(row["ClassName"]);
            }
        }

        private void Fill()
        {
            tpAppInfo.Enabled = false;
            cbClasses.SelectedIndex = 0;
            lbCreator.Text = clsGlobal.CurrentUser.Username;
            lbFee.Text = _AppType.fee.ToString();
            AppNo = cntrlPersonInfoWithFilter1.SelectedPersonInfo.NationalNo;
            btnSave.Enabled = false;
            lbAppDate.Text = DateTime.Now.ToShortDateString();


        }

        private void label10_Click(object sender, EventArgs e)
        {
        }

        private void NewLDLApp_Load(object sender, EventArgs e)
        {
            AllClasses();
            Fill();

            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (cntrlPersonInfoWithFilter1.PersonID != -1)
            {
                tabControl1.SelectedIndex = 1;
                tpAppInfo.Enabled = true;
                btnSave.Enabled = true;
            }
            else 
            {
                MessageBox.Show("not found");
            }
         
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SaveInfo()
        {
           clsLicenseClasses _License = clsLicenseClasses.Find(cbClasses.Text);

          _App.ApplicantPersonID = cntrlPersonInfoWithFilter1.SelectedPersonInfo.PersonID;
          _App.AppDate = DateTime.Now;
          _App.AppTypeID = 1;
          _App.AppStatus = 1;
          _App.LastStatusDate = DateTime.Now;
          _App.PaidFees = _AppType.fee;
          _App.CreatedByUserID = clsGlobal.CurrentUser.UserID;

          if (!clsApplications.Exists(_License.LicenseClassID,
              cntrlPersonInfoWithFilter1.SelectedPersonInfo.NationalNo))
          {
              _App.Save();
              _LC.AppID = _App.AppID;
              _LC.LicenseClassID = _License.LicenseClassID;

                if (_LC.Save())
                {
                    MessageBox.Show("Saved Successfuly");
                    lbAppID.Text = _LC.LDLA_ID.ToString();
                }
                else
                {
                    MessageBox.Show("NOT Saved");
                }
          }
          else 
          {
              MessageBox.Show("This Application is Already Applied");
          }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveInfo();
        }
    }
}
