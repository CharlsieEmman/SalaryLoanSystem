namespace CruzC_SalaryLoanSystem
{
    partial class UserAccountForm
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
            this.loanApplicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.applyLoanToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.userToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logOutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lstLoan = new System.Windows.Forms.ListView();
            this.LoanAmt = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Interest = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.TakeHomeLoan = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ServiceCharge = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.MonthsToPay = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.MonthlyAmortization = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Status = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnUpdate = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.loanApplicationToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // loanApplicationToolStripMenuItem
            // 
            this.loanApplicationToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.applyLoanToolStripMenuItem,
            this.userToolStripMenuItem,
            this.logOutToolStripMenuItem});
            this.loanApplicationToolStripMenuItem.Name = "loanApplicationToolStripMenuItem";
            this.loanApplicationToolStripMenuItem.Size = new System.Drawing.Size(109, 20);
            this.loanApplicationToolStripMenuItem.Text = "Loan Application";
            // 
            // applyLoanToolStripMenuItem
            // 
            this.applyLoanToolStripMenuItem.Name = "applyLoanToolStripMenuItem";
            this.applyLoanToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.applyLoanToolStripMenuItem.Text = "Apply Loan";
            this.applyLoanToolStripMenuItem.Click += new System.EventHandler(this.applyLoanToolStripMenuItem_Click);
            // 
            // userToolStripMenuItem
            // 
            this.userToolStripMenuItem.Name = "userToolStripMenuItem";
            this.userToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.userToolStripMenuItem.Text = "My Account";
            this.userToolStripMenuItem.Click += new System.EventHandler(this.userToolStripMenuItem_Click);
            // 
            // logOutToolStripMenuItem
            // 
            this.logOutToolStripMenuItem.Name = "logOutToolStripMenuItem";
            this.logOutToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.logOutToolStripMenuItem.Text = "Log Out";
            this.logOutToolStripMenuItem.Click += new System.EventHandler(this.logOutToolStripMenuItem_Click);
            // 
            // lstLoan
            // 
            this.lstLoan.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.LoanAmt,
            this.Interest,
            this.TakeHomeLoan,
            this.ServiceCharge,
            this.MonthsToPay,
            this.MonthlyAmortization,
            this.Status});
            this.lstLoan.HideSelection = false;
            this.lstLoan.Location = new System.Drawing.Point(12, 65);
            this.lstLoan.Name = "lstLoan";
            this.lstLoan.Size = new System.Drawing.Size(776, 341);
            this.lstLoan.TabIndex = 1;
            this.lstLoan.UseCompatibleStateImageBehavior = false;
            this.lstLoan.View = System.Windows.Forms.View.Details;
            // 
            // LoanAmt
            // 
            this.LoanAmt.Text = "Loan Amount";
            this.LoanAmt.Width = 110;
            // 
            // Interest
            // 
            this.Interest.Text = "Interest";
            this.Interest.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.Interest.Width = 110;
            // 
            // TakeHomeLoan
            // 
            this.TakeHomeLoan.Text = "Take Home Loan";
            this.TakeHomeLoan.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.TakeHomeLoan.Width = 110;
            // 
            // ServiceCharge
            // 
            this.ServiceCharge.Text = "Service Charge";
            this.ServiceCharge.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.ServiceCharge.Width = 110;
            // 
            // MonthsToPay
            // 
            this.MonthsToPay.Text = "Months to Pay";
            this.MonthsToPay.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.MonthsToPay.Width = 110;
            // 
            // MonthlyAmortization
            // 
            this.MonthlyAmortization.Text = "Montly Amortization";
            this.MonthlyAmortization.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.MonthlyAmortization.Width = 110;
            // 
            // Status
            // 
            this.Status.Text = "Status";
            this.Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.Status.Width = 110;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Location = new System.Drawing.Point(369, 412);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(80, 34);
            this.btnUpdate.TabIndex = 2;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(298, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(200, 18);
            this.label1.TabIndex = 3;
            this.label1.Text = "User Loan Status and Details";
            // 
            // lblError
            // 
            this.lblError.AutoSize = true;
            this.lblError.ForeColor = System.Drawing.Color.IndianRed;
            this.lblError.Location = new System.Drawing.Point(456, 425);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(0, 13);
            this.lblError.TabIndex = 4;
            // 
            // UserAccountForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LemonChiffon;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.lstLoan);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "UserAccountForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ABC Company";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem loanApplicationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem applyLoanToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem userToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logOutToolStripMenuItem;
        private System.Windows.Forms.ListView lstLoan;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ColumnHeader LoanAmt;
        private System.Windows.Forms.ColumnHeader Interest;
        private System.Windows.Forms.ColumnHeader TakeHomeLoan;
        private System.Windows.Forms.ColumnHeader ServiceCharge;
        private System.Windows.Forms.ColumnHeader MonthsToPay;
        private System.Windows.Forms.ColumnHeader MonthlyAmortization;
        private System.Windows.Forms.ColumnHeader Status;
        private System.Windows.Forms.Label lblError;
    }
}