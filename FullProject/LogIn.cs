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
    public partial class LogIn : Form
    {
        private clsUsers _User;

        public LogIn()
        {
            InitializeComponent();
            
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void LogIn_Load(object sender, EventArgs e)
        {
            string username = "";
            string password = "";
            if (clsGlobal.GetStoredInfo(ref username, ref password))
            {
                tbUsername.Text = username;
                tbPassword.Text = password;
                cbRemember.Checked = true;
                _User = clsUsers.Find(username, password);
                clsGlobal.CurrentUser = _User;

                MainMenu form = new MainMenu(this);
                this.Hide();
                form.ShowDialog();
                this.Show();
            }
            else
            {
                cbRemember.Checked = false;
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }

        private void button2_Click(object sender, EventArgs e)
        {
            _User = clsUsers.Find(tbUsername.Text,tbPassword.Text);

            if (_User != null) 
            {
                if (cbRemember.Checked)
                {
                    clsGlobal.RememberInfo(tbUsername.Text, tbPassword.Text);
                }
                else 
                {
                    clsGlobal.RememberInfo("", "");

                }
                clsGlobal.CurrentUser = _User;
                MainMenu form = new MainMenu(this);
                this.Hide();
                form.ShowDialog();
                this.Show();
            }
            else 
            {
                MessageBox.Show("Username or Password are incorrect");
            }

            
            
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
