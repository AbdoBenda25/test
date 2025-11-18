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

    public partial class cntrlPersonInfoWithFilter : UserControl
    {
        public event Action<int> OnPersonSelected;

        protected virtual void PersonSelected(int personId)
        {
            Action<int> handler = OnPersonSelected;
            if (handler != null)
            {
                handler(personId);
            }
        }

        private bool _ShowAddPerson = true;

        public bool ShowAddPerson
        {
            get { return _ShowAddPerson; }

            set
            {
                _ShowAddPerson = value;
                btnAdd.Visible = _ShowAddPerson;
            }
        }



        //private int _PersonID;

        public int PersonID
        {
            get { return cntrlPersonInfo1.PersonID; }
        }

        public string FullName
        {
            get { return cntrlPersonInfo1.FullName; }
        }


        public clsPeople SelectedPersonInfo
        {
            get{return cntrlPersonInfo1.SelectedPerson; }
        }

        public cntrlPersonInfoWithFilter()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AddEditPerson form = new AddEditPerson();

            form.DataBack += FillData;

            form.ShowDialog();

            
        }

        public void LoadPersonInfo(int personId)
        {
            cbFilter.SelectedIndex = 1;
            tbFilterText.Text = personId.ToString();
            FindNow();          

        }

        private void FindNow()
        {
            switch (cbFilter.Text)
            {
                case "Person ID":
                    cntrlPersonInfo1.LoadPersonInfo(int.Parse(tbFilterText.Text));
                    break;

                case "National No":
                    cntrlPersonInfo1.LoadPersonInfo(tbFilterText.Text);
                    break;

                default:
                    break;
            }

            if (OnPersonSelected != null) 
            {
                OnPersonSelected(cntrlPersonInfo1.PersonID);
            }

        }


        private void FillData(object sender, int ID)
        {
          cntrlPersonInfo1.LoadPersonInfo(ID);
        }

        private void cntrlPersonInfo1_Load(object sender, EventArgs e)
        {
            cbFilter.SelectedIndex = 0;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            FindNow();
        }

        private void cntrlPersonInfoWithFilter_Load(object sender, EventArgs e)
        {

        }
    }
}
