using DataHelper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CruzC_SalaryLoanSystem
{
    public partial class Login : Form
    {
        DataAccess myData = new DataAccess();
        public static string login;
        public Login()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (myData.CheckUserAccount(txtUsername.Text, txtPassword.Text))
            {
                if (myData.CheckIfAdmin(txtUsername.Text))
                {
                    AdminPage admin = new AdminPage();
                    admin.ShowDialog();
                }

                else
                {
                    login = txtUsername.Text;
                    UserAccountForm loadUserForm = new UserAccountForm();
                    loadUserForm.ShowDialog();
                    this.Close();
                }
            }
            else
                MessageBox.Show("Invalid credentials");
        }
    }
}
