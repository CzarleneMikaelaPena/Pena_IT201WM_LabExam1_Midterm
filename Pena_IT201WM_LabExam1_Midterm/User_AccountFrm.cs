using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pena_IT201WM_LabExam1_Midterm
{
    public partial class User_AccountFrm : Form
    {
        public User_AccountFrm()
        {
            InitializeComponent();
        }

        private void User_AccountFrm_Load(object sender, EventArgs e)
        {
            txtUsername.Focus();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username, password;
            password = "doctor12345";
            username = "anabelladoctor";
            if (txtUsername.Text == username && txtPassword.Text == password)
            {
                MessageBox.Show("Welcome!!!");
                MainForm adminfrm = new MainForm();
                this.Hide();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
