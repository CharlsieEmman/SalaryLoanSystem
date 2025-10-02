namespace CruzC_SalaryLoanSystem
{
    partial class AdminPage
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.viewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.allRecordsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.allPendingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.allApprovedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.allRejectedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lstLoan = new System.Windows.Forms.ListView();
            this.loanID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.loanAmt = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Interest = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.TakeHomeLoan = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ServiceCharge = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Months = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.MonthlyAmortization = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Username = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Status = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblLoans = new System.Windows.Forms.Label();
            this.btnApprove = new System.Windows.Forms.Button();
            this.btnReject = new System.Windows.Forms.Button();
            this.lblError = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.viewToolStripMenuItem,
            this.logoutToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(874, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // viewToolStripMenuItem
            // 
            this.viewToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.allRecordsToolStripMenuItem,
            this.allPendingToolStripMenuItem,
            this.allApprovedToolStripMenuItem,
            this.allRejectedToolStripMenuItem});
            this.viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            this.viewToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.viewToolStripMenuItem.Text = "View";
            // 
            // allRecordsToolStripMenuItem
            // 
            this.allRecordsToolStripMenuItem.Name = "allRecordsToolStripMenuItem";
            this.allRecordsToolStripMenuItem.Size = new System.Drawing.Size(143, 22);
            this.allRecordsToolStripMenuItem.Text = "All Records";
            this.allRecordsToolStripMenuItem.Click += new System.EventHandler(this.allRecordsToolStripMenuItem_Click);
            // 
            // allPendingToolStripMenuItem
            // 
            this.allPendingToolStripMenuItem.Name = "allPendingToolStripMenuItem";
            this.allPendingToolStripMenuItem.Size = new System.Drawing.Size(143, 22);
            this.allPendingToolStripMenuItem.Text = "All Pending";
            this.allPendingToolStripMenuItem.Click += new System.EventHandler(this.allPendingToolStripMenuItem_Click);
            // 
            // allApprovedToolStripMenuItem
            // 
            this.allApprovedToolStripMenuItem.Name = "allApprovedToolStripMenuItem";
            this.allApprovedToolStripMenuItem.Size = new System.Drawing.Size(143, 22);
            this.allApprovedToolStripMenuItem.Text = "All Approved";
            this.allApprovedToolStripMenuItem.Click += new System.EventHandler(this.allApprovedToolStripMenuItem_Click);
            // 
            // allRejectedToolStripMenuItem
            // 
            this.allRejectedToolStripMenuItem.Name = "allRejectedToolStripMenuItem";
            this.allRejectedToolStripMenuItem.Size = new System.Drawing.Size(143, 22);
            this.allRejectedToolStripMenuItem.Text = "All Rejected";
            this.allRejectedToolStripMenuItem.Click += new System.EventHandler(this.allRejectedToolStripMenuItem_Click);
            // 
            // logoutToolStripMenuItem
            // 
            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            this.logoutToolStripMenuItem.Size = new System.Drawing.Size(57, 20);
            this.logoutToolStripMenuItem.Text = "Logout";
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);
            // 
            // lstLoan
            // 
            this.lstLoan.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.loanID,
            this.loanAmt,
            this.Interest,
            this.TakeHomeLoan,
            this.ServiceCharge,
            this.Months,
            this.MonthlyAmortization,
            this.Username,
            this.Status});
            this.lstLoan.FullRowSelect = true;
            this.lstLoan.HideSelection = false;
            this.lstLoan.Location = new System.Drawing.Point(9, 54);
            this.lstLoan.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.lstLoan.Name = "lstLoan";
            this.lstLoan.Scrollable = false;
            this.lstLoan.Size = new System.Drawing.Size(858, 296);
            this.lstLoan.TabIndex = 1;
            this.lstLoan.UseCompatibleStateImageBehavior = false;
            this.lstLoan.View = System.Windows.Forms.View.Details;
            // 
            // loanID
            // 
            this.loanID.Text = "Loan ID";
            // 
            // loanAmt
            // 
            this.loanAmt.Text = "Loan Amount";
            this.loanAmt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.loanAmt.Width = 100;
            // 
            // Interest
            // 
            this.Interest.Text = "Interest";
            this.Interest.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.Interest.Width = 82;
            // 
            // TakeHomeLoan
            // 
            this.TakeHomeLoan.Text = "Take Home Loan";
            this.TakeHomeLoan.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.TakeHomeLoan.Width = 120;
            // 
            // ServiceCharge
            // 
            this.ServiceCharge.Text = "Charge";
            this.ServiceCharge.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.ServiceCharge.Width = 75;
            // 
            // Months
            // 
            this.Months.Text = "Months to Pay";
            this.Months.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.Months.Width = 100;
            // 
            // MonthlyAmortization
            // 
            this.MonthlyAmortization.Text = "Monthly Amortization";
            this.MonthlyAmortization.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.MonthlyAmortization.Width = 150;
            // 
            // Username
            // 
            this.Username.Text = "Username";
            this.Username.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.Username.Width = 82;
            // 
            // Status
            // 
            this.Status.Text = "Status";
            this.Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.Status.Width = 70;
            // 
            // lblLoans
            // 
            this.lblLoans.AutoSize = true;
            this.lblLoans.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoans.Location = new System.Drawing.Point(383, 28);
            this.lblLoans.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblLoans.Name = "lblLoans";
            this.lblLoans.Size = new System.Drawing.Size(87, 24);
            this.lblLoans.TabIndex = 2;
            this.lblLoans.Text = "All Loans";
            // 
            // btnApprove
            // 
            this.btnApprove.BackColor = System.Drawing.Color.Aquamarine;
            this.btnApprove.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApprove.Location = new System.Drawing.Point(464, 358);
            this.btnApprove.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnApprove.Name = "btnApprove";
            this.btnApprove.Size = new System.Drawing.Size(68, 25);
            this.btnApprove.TabIndex = 3;
            this.btnApprove.Text = "Approve";
            this.btnApprove.UseVisualStyleBackColor = false;
            this.btnApprove.Click += new System.EventHandler(this.btnApprove_Click);
            // 
            // btnReject
            // 
            this.btnReject.BackColor = System.Drawing.Color.LightSalmon;
            this.btnReject.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReject.Location = new System.Drawing.Point(380, 358);
            this.btnReject.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnReject.Name = "btnReject";
            this.btnReject.Size = new System.Drawing.Size(68, 25);
            this.btnReject.TabIndex = 4;
            this.btnReject.Text = "Reject";
            this.btnReject.UseVisualStyleBackColor = false;
            this.btnReject.Click += new System.EventHandler(this.btnReject_Click);
            // 
            // lblError
            // 
            this.lblError.AutoSize = true;
            this.lblError.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblError.ForeColor = System.Drawing.Color.Red;
            this.lblError.Location = new System.Drawing.Point(544, 363);
            this.lblError.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(0, 15);
            this.lblError.TabIndex = 5;
            // 
            // AdminPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PaleTurquoise;
            this.ClientSize = new System.Drawing.Size(874, 392);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.btnReject);
            this.Controls.Add(this.btnApprove);
            this.Controls.Add(this.lblLoans);
            this.Controls.Add(this.lstLoan);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "AdminPage";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Page";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem allRecordsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem allPendingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem allApprovedToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;
        private System.Windows.Forms.ListView lstLoan;
        private System.Windows.Forms.ColumnHeader loanID;
        private System.Windows.Forms.ColumnHeader loanAmt;
        private System.Windows.Forms.ColumnHeader Interest;
        private System.Windows.Forms.ColumnHeader TakeHomeLoan;
        private System.Windows.Forms.ColumnHeader ServiceCharge;
        private System.Windows.Forms.ColumnHeader Months;
        private System.Windows.Forms.ColumnHeader MonthlyAmortization;
        private System.Windows.Forms.ColumnHeader Username;
        private System.Windows.Forms.ColumnHeader Status;
        private System.Windows.Forms.Label lblLoans;
        private System.Windows.Forms.Button btnApprove;
        private System.Windows.Forms.Button btnReject;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem allRejectedToolStripMenuItem;
    }
}