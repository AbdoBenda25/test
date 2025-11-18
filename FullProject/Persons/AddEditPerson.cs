using DVLDBussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace FullProject
{
    public partial class AddEditPerson : Form
    {
        int PersonID = -1;
       private clsPeople _Person = new clsPeople();

        public delegate void ReturnData(object sender, int ID);

        public event ReturnData DataBack;

        private enum enMode
        {
            eAdd,
            eUpdate
        }
      
        enMode mode;
        public AddEditPerson(int ID)
        {
            InitializeComponent();
            PersonID = ID;
            mode = enMode.eUpdate;
        }

        public AddEditPerson()
        {
            InitializeComponent();
            PersonID = -1;
            mode = enMode.eAdd;
        }


        private void FillCountries()
        {

            DataTable tb = clsCountries.GetAllCountries();

            foreach (DataRow row in tb.Rows) 
            { 
                cbCountries.Items.Add(row["CountryName"]);
            }
        }
        private void ResetScreen() 
        {
            FillCountries();
            if (mode == enMode.eAdd)
            {
                cbCountries.SelectedIndex = 99;
                lbTitle.Text = "Add New Person";
            }
            else 
            {
                _Person = clsPeople.Find(PersonID);

                lbTitle.Text = "Edit Person";
                lbPersonID.Text = _Person.PersonID.ToString();
                tbNationalty.Text = _Person.NationalNo ;
                tbFirstName.Text = _Person.FirstName;
                tbSecondName.Text = _Person.SecondName;
                tbThirdName.Text = _Person.ThirdName;
                tbLastName.Text = _Person.LastName;
                DateOfBirth.Value = _Person.DateOfBirth;

                if (_Person.Gendor == "1") { rbFemale.Checked = true; }
                else { rbMale.Checked = true; }

                 tbAddress.Text = _Person.Address;
                  tbPhone.Text = _Person.Phone;
                  tbEmail.Text = _Person.Email;
                  cbCountries.Text = clsCountries.Find(_Person.NationalityCountryID).CountryName;

                 if (_Person.ImagePath != "")
                 {
                    pbPFP.Load(_Person.ImagePath);
                 }

                llRemove.Visible = (_Person.ImagePath != "");
            }
        }

        private void AddEditPerson_Load(object sender, EventArgs e)
        {
            DateOfBirth.MaxDate = DateTime.Now.AddYears(-18);
            
            ResetScreen();
        }

        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            DefualtImage();
        }



        private void SaveInfo()
        {
            int countryID = clsCountries.Find(cbCountries.Text).CountryID;
            _Person.NationalNo = tbNationalty.Text;
            _Person.FirstName = tbFirstName.Text;
            _Person.SecondName = tbSecondName.Text;
            _Person.ThirdName = tbThirdName.Text;
            _Person.LastName = tbLastName.Text;
            _Person.DateOfBirth = DateOfBirth.Value;

            if (rbFemale.Checked) { _Person.Gendor = "1"; }
            else { _Person.Gendor = "0"; }

            _Person.Address = tbAddress.Text;
            _Person.Phone = tbPhone.Text;
            _Person.Email = tbEmail.Text;
            _Person.NationalityCountryID = countryID;

            if (openFileDialog1.FileName != "openFileDialog1")
            {
                _Person.ImagePath = openFileDialog1.FileName;
            }
            else
            {
                _Person.ImagePath = "";
            }

            if (_Person.Save())
            {
                MessageBox.Show("Person Saved Successfuly");

            }
            else
            {
                MessageBox.Show("Person Was Not Saved", "Erorr", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            mode = enMode.eUpdate;

            DataBack?.Invoke(this,_Person.PersonID);
            this.Close();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            SaveInfo();
        }
        private void DefualtImage()
        {
            if (pbPFP.ImageLocation == null)
            {
                if (rbFemale.Checked)
                {
                    pbPFP.Image = Properties.Resources.Female_512;
                }
                else 
                {
                    pbPFP.Image = Properties.Resources.Male_512;
                }
            }
        }
        private void llSet_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK) 
            { 
                string filePath = openFileDialog1.FileName;
                pbPFP.Load(filePath);
                llRemove.Visible = true;
            }

            
        }

        private void llRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // openFileDialog1.FileName = "openFileDialog1";
            pbPFP.ImageLocation = null;           
            DefualtImage();
            llRemove.Visible = false;
        }

        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            DefualtImage();
        }

     
    }
}
