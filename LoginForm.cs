using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POS_SQLServer
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            comboAuthentication.SelectedIndex = 0;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
        private void comboAuthentication_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = comboAuthentication.SelectedIndex;
            if (index == 0)
            {
                txtUserName.Enabled = false;
                txtPassword.Enabled = false;
            }
            else
            {
                txtUserName.Enabled = true;
                txtPassword.Enabled = true;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string serverName = txtServerName.Text.Trim();
            string dbName = "db_sv3";
            string userName = txtUserName.Text.Trim();
            string password = txtPassword.Text.Trim();

            int index = comboAuthentication.SelectedIndex;
            try
            {
                if (index == 0)
                {
                    DBConnection.Connect(serverName, dbName);
                }
                else
                {
                    DBConnection.Connect(serverName, dbName, userName, password);
                }
                DialogResult = DialogResult.OK;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error connecting to the database: + {ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
        {

        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(DialogResult != DialogResult.OK)
            {
                Application.Exit();
            }
        }
    }
}
