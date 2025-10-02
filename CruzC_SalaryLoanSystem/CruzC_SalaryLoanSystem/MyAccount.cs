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
    public partial class MyAccount : Form
    {
        DataAccess myData = new DataAccess();

        static string username = Login.login;
        static string name;
        static float salary;

        public MyAccount()
        {
            InitializeComponent();
            txtUsername.Text = username;
            txtName.Text = myData.getName(username);
            txtSalary.Text = myData.getSalary(username).ToString();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (myData.CheckUserAccount(username, txtPassword.Text))
            {
                myData.updateAccount(username, name, float.Parse(txtSalary.Text), txtNewPass.Text);
                lblError.Text = "Updated account.";
            }
            else
            {
                lblError.Text = "Invalid credentials";
                txtPassword.Text = "";
                txtNewPass.Text = "";
            }
        }

        private void loadUserData()
        {
            txtName.Text = name;
            txtSalary.Text = salary.ToString();
        }
    }
}
