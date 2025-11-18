using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Delegate
{
    public partial class Form2 : Form
    {

        public delegate void SendBack(object sender, string s);

        public event SendBack sendBack;
        public Form2()
        {
            InitializeComponent();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            string s = tb1.Text;

            sendBack?.Invoke(sender, s);

            this.Close();
        }
    }
}
