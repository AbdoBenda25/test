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
    public partial class cntrlPersonInfo : UserControl
    {
       private clsPeople _Person = new clsPeople();

       private int _PersonID = -1;

        public int PersonID
        {
            get { return _PersonID; }
        }

        public clsPeople SelectedPerson
        {
            get { return _Person; }
        }
        public string FullName
        {
            get { return lbFullName.Text; }
        }


        public cntrlPersonInfo()
        {
            InitializeComponent();
           
        }

        public void  LoadPersonInfo(int ID)    
        {
            _Person = clsPeople.Find(ID);

            if (_Person != null) 
            {
                RefreshScreen();
            }
        }

        public void LoadPersonInfo(string NationalNo)
        {
            _Person = clsPeople.Find(NationalNo);

            if (_Person != null)
            {
                RefreshScreen();
            }
        }
        public void RefreshScreen()
        {
            string CountryName = clsCountries.Find(_Person.NationalityCountryID).CountryName;
            _PersonID = _Person.PersonID;
            lbPersonID.Text = _Person.PersonID.ToString();
            lbFullName.Text = _Person.FirstName + " " + _Person.SecondName + " " + _Person.ThirdName + " " + _Person.LastName;
            lbNationalNo.Text = _Person.NationalNo;

            if (_Person.Gendor == "0")
            {
                lbGendor.Text = "Male";
                pbGendorIcon.Image = Properties.Resources.Man_32;

            }
            else 
            { 
             lbGendor.Text = "Female";
             pbGendorIcon.Image = Properties.Resources.Woman_32;
            }

            lbEmail.Text = _Person.Email;
            lbPhone.Text = _Person.Phone;
            lbAddress.Text = _Person.Address;
            lbCountry.Text = CountryName;
            lbDateOfBirth.Text = _Person.DateOfBirth.ToShortDateString();
            if (_Person.ImagePath != "")
            {
                pbPFP.Load(_Person.ImagePath);
            }
            else 
            {
                if (lbGendor.Text == "Male")
                {
                    pbPFP.Image = Properties.Resources.Male_512;
                }
                else 
                {
                    pbPFP.Image = Properties.Resources.Female_512;
                }

            }

        }
        private void cntrlPersonInfo_Load(object sender, EventArgs e)
        {
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AddEditPerson form = new AddEditPerson(_Person.PersonID);

            form.ShowDialog();
            LoadPersonInfo(_Person.PersonID);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
