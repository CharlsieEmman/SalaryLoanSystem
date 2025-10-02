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
    public partial class Registration : Form
    {
        DataAccess myData = new DataAccess();
        public Registration()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        { 
            if(txtPassword.Text == txtConPass.Text)
            {
                try
                {
                    string username = myData.generateUsername(txtFName.Text);
                    string name = txtFName.Text + " " + txtMI.Text + " " + txtSurname.Text;
                    lblUsername.Text = "Your username is " + username;

                    myData.SaveNewRecord(username, name, txtPassword.Text, float.Parse(txtSalary.Text));
                }
                catch (Exception ex)
                {
                    lblUsername.Text = "Invalid input";
                    txtFName.Text = "";
                    txtMI.Text = "";
                    txtSurname.Text = "";
                    txtSalary.Text = "";
                    txtPassword.Text = "";
                    txtConPass.Text = "";
                }
            }
            else
            {
                lblUsername.Text = "Password does not match";
                txtConPass.Text = "";
            }
        }
    }
}
