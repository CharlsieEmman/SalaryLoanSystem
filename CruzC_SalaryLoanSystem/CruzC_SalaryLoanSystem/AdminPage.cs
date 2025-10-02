using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using System.Xml.Linq;
using DataHelper;
using System.Net.NetworkInformation;

namespace CruzC_SalaryLoanSystem
{
    public partial class AdminPage : Form
    {
        DataAccess myData = new DataAccess();
        static string username = Login.login;
        public AdminPage()
        {
            InitializeComponent();
        }

        private void allRecordsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            lblLoans.Text = "All Loans";
            lstLoan.Items.Clear();
            viewAll();
        }

        private void allPendingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            lblLoans.Text = "All Pending Loans";
            lstLoan.Items.Clear();
            viewStatus('P');
        }

        private void allApprovedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            lblLoans.Text = "All Approved Loans";
            lstLoan.Items.Clear();
            viewStatus('A');
        }

        private void allRejectedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            lblLoans.Text = "All Rejected Loans";
            lstLoan.Items.Clear();
            viewStatus('R');
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            decideLoanStatus('A');
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            decideLoanStatus('R');
        }

        private void decideLoanStatus(char status)
        {
            lblError.Text = "";

            try
            {
                ListViewItem selectedItem = lstLoan.SelectedItems[0];
                myData.updateLoanStatus(int.Parse(selectedItem.SubItems[0].Text), status);
                lstLoan.Items.Clear();
                viewAll();
            }

            catch (Exception ex)
            {
                lblError.Text = "No record selected";
            }
        }

        private void viewAll()
        {
            DataSet ds = myData.displayAllRecords();

            if (ds.Tables[0].Rows.Count > 0)
            {
                DataTable dt = ds.Tables[0];

                foreach (DataRow dr in dt.Rows)
                {
                    ListViewItem listViewItem = new ListViewItem(dr.ItemArray.Select(Item => Item.ToString()).ToArray());
                    lstLoan.Items.Add(listViewItem);
                }
            }

            else
            {
                lblError.Text = "There are no loan records.";
            }
        }

        private void viewStatus(char status)
        {
            DataSet ds = myData.displayAllStatus(status);

            if (ds.Tables[0].Rows.Count > 0)
            {
                DataTable dt = ds.Tables[0];

                foreach (DataRow dr in dt.Rows)
                {
                    ListViewItem listViewItem = new ListViewItem(dr.ItemArray.Select(Item => Item.ToString()).ToArray());
                    lstLoan.Items.Add(listViewItem);
                }
            }

            else
            {
                lblError.Text = "There are no loan records with the selected status.";
            }
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}