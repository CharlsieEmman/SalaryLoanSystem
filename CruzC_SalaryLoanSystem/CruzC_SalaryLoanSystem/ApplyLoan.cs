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
    public partial class ApplyLoan : Form
    {
        DataAccess myData = new DataAccess();

        static string username = Login.login;
        static float takehomeloan = 0.0f;
        static float charge = 0.0f;
        static float monthly = 0.0f;
        static float interest = 0.0f;
        static int months = 0;
        static float loanAmt = 0.0f;

        public ApplyLoan()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (myData.checkLoan(username) && myData.checkSalary(username, float.Parse(txtLoanAmt.Text)))
            {
                computeLoan();
                myData.applyLoan(loanAmt, interest, takehomeloan, charge, int.Parse(txtMonths.Text), monthly, username);
                txtOutput.AppendText("\nLoan applied successfully");
            }
            else
            {
                txtOutput.Clear();
                txtOutput.AppendText("Unable to apply for loan.");
            }
        }

        private void computeLoan()
        {
            months = int.Parse(txtMonths.Text);
            loanAmt = float.Parse(txtLoanAmt.Text);
            takehomeloan = myData.getTakeHomeLoan(loanAmt, months);
            charge = myData.getCharge(loanAmt);
            monthly = myData.getMonthly(loanAmt, int.Parse(txtMonths.Text));
            interest = myData.getInterest(loanAmt, months);

            if (myData.checkSalary(username, loanAmt))
            {
                txtOutput.AppendText("====== LOAN INFORMATION ======");
                txtOutput.AppendText("\n\nTake Home Loan: \t\t" + "₱ " + takehomeloan.ToString());
                txtOutput.AppendText("\nService Charge: \t\t" + "₱ " + charge.ToString());
                txtOutput.AppendText("\nMonthly Amortization: \t" + "₱ " + monthly.ToString());
            }
        }
    }
}
