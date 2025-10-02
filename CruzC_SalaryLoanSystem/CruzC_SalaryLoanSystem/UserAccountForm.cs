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
    public partial class UserAccountForm : Form
    {
        static string username = Login.login;
        DataAccess myData = new DataAccess();
        public UserAccountForm()
        {
            InitializeComponent();
        }

        private void applyLoanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ApplyLoan apply = new ApplyLoan();
            apply.Show();
        }

        private void userToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MyAccount myAcc = new MyAccount();
            myAcc.Show();
        }

        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //username = null;
            this.Close();
        }

        private void myLoanStatusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoanStatus loanStat = new LoanStatus();
            loanStat.Show();
        }

        private void loanDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoanDetails loanDet = new LoanDetails();
            loanDet.Show();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            DataSet ds = myData.displayUserLoans(username);

            if (ds.Tables[0].Rows.Count > 0)
            {
                DataTable dt = ds.Tables[0];

                foreach(DataRow dr in dt.Rows)
                {
                    ListViewItem listViewItem = new ListViewItem(dr.ItemArray.Select(Item => Item.ToString()).ToArray());
                    lstLoan.Items.Add(listViewItem);
                }
            }

            else
            {
                lblError.Text = "You have no loans.";
            }
        }
    }
}
