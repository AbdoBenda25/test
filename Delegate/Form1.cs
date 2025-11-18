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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();

            form2.sendBack += Form2_sendBack;

            form2.ShowDialog();
        }

        private void Form2_sendBack(object sender, string s)
        {
            tb.Text = s;
        }
    }
}
