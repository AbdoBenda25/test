using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FullProject
{
    public partial class PersonInfo : Form
    {

        public PersonInfo(int personID)
        {
            InitializeComponent();
            cntrlPersonInfo1.LoadPersonInfo(personID);
        }

        public PersonInfo(string No)
        {
            InitializeComponent();
            cntrlPersonInfo1.LoadPersonInfo(No);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PersonInfo_Load(object sender, EventArgs e)
        {

        }
    }
}
