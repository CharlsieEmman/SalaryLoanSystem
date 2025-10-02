using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Linq.Expressions;
using System.Xml.Linq;

namespace DataHelper
{
    public class DataAccess
    {
        static string myConStr = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Charles\Code\3rd Year\CruzC_SalaryLoanSystem\CruzC_SalaryLoanSystem\MasterDatabase.mdf"";Integrated Security=True";
        SqlConnection myConn = new SqlConnection(myConStr);
        // Read from table

        // Login Page
        public bool CheckUserAccount(string username, string password)
        {
            bool found = false;

            myConn.Open();
            SqlCommand readCmd = new SqlCommand("CheckAccount", myConn);
            readCmd.CommandType = CommandType.StoredProcedure;
            readCmd.Parameters.AddWithValue("@Username", username);
            readCmd.Parameters.AddWithValue ("@Password", password);
            SqlDataReader dr;
            dr = readCmd.ExecuteReader();

            while (dr.Read())
            {
                found = true;
                break;
            }

            myConn.Close();
            return found;
        }

        public bool CheckIfAdmin(string username)
        {
            if (username == "admin")
                return true;
            else
                return false;
        }

        // Registration Page

        public string generateUsername(string name)
        {
            char initial = name[0];

            Random rd = new Random();
            int rand_num = rd.Next(10000, 100000);

            return initial + "-" + rand_num.ToString();
        }

        public void SaveNewRecord(string username, string name, string password, float salary)
        {
            myConn.Open();
            SqlCommand saveCmd = new SqlCommand("SaveRecord", myConn);
            saveCmd.CommandType = CommandType.StoredProcedure;
            saveCmd.Parameters.AddWithValue("@Username", username);
            saveCmd.Parameters.AddWithValue("@Name", name);
            saveCmd.Parameters.AddWithValue("@Password", password);
            saveCmd.Parameters.AddWithValue("@Salary", salary);
            saveCmd.ExecuteNonQuery();
            myConn.Close();
        }

        // User account update page

        public string getName(string username)
        {
            string name = null;

            using (SqlConnection myConn = new SqlConnection(myConStr))
            {
                myConn.Open();
                SqlCommand checkCmd = new SqlCommand("SELECT Name FROM UserAccount WHERE Username = @Username", myConn);
                checkCmd.Parameters.AddWithValue("@Username", username);

                name = checkCmd.ExecuteScalar() as string;

                if (name == null)
                {
                    return null;
                }
            }
            return name;
        }

        public float getSalary(string username)
        {
            float salary;

            using (SqlConnection myConn = new SqlConnection(myConStr))
            {
                myConn.Open();
                SqlCommand checkCmd = new SqlCommand("SELECT Salary FROM UserAccount WHERE Username = @Username", myConn);
                checkCmd.Parameters.AddWithValue("@Username", username);

                object dbSalary = checkCmd.ExecuteScalar();

                if (dbSalary != null)
                {
                    try
                    {
                        salary = Convert.ToSingle(dbSalary);
                    }
                    catch (InvalidCastException)
                    {
                        return float.NaN;
                    }
                }
                else
                {
                    return float.MinValue;
                }
            }
            return salary;
        }

        public void updateAccount(string username, string name, float salary, string password)
        {
            myConn.Open();
            SqlCommand updateCmd = new SqlCommand("UpdateAccount", myConn);
            updateCmd.CommandType = CommandType.StoredProcedure;
            updateCmd.Parameters.AddWithValue("@Username", username);
            updateCmd.Parameters.AddWithValue("@Salary", salary);
            updateCmd.Parameters.AddWithValue("@Password", password);
            updateCmd.ExecuteNonQuery();
            myConn.Close();
        }

        // Loan Application Page

        public bool checkLoan(string username) 
        { 
            using (SqlConnection myConn = new SqlConnection(myConStr))
            {
                myConn.Open();
                SqlCommand checkCmd = new SqlCommand("SELECT Status FROM Loan WHERE Username = @Username", myConn);
                checkCmd.Parameters.AddWithValue("@Username", username);

                using (SqlDataReader reader = checkCmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string loanStatus = reader.GetString(0);
                        if (loanStatus == "P")
                            return false;
                    }
                }
            }

            return true;
        }

        public bool checkSalary(string username, float loan)
        {
            float salary;

            using (SqlConnection myConn = new SqlConnection(myConStr))
            {
                myConn.Open();
                SqlCommand checkCmd = new SqlCommand("SELECT Salary FROM UserAccount WHERE Username = @Username", myConn);
                checkCmd.Parameters.AddWithValue("@Username", username);

                object dbSalary = checkCmd.ExecuteScalar();

                if (dbSalary != null)
                {
                    try
                    {
                        salary = Convert.ToSingle(dbSalary);
                    }
                    catch (InvalidCastException)
                    {
                        return false;
                    }
                }
                else
                    return false;
            }

            return loan <= salary * 2.5;
        }

        public float getTakeHomeLoan(float amount, int months)
        {
            float charge = getCharge(amount);
            float interest = getInterest(amount, months);

            return amount - (interest + charge);
        }

        public float getCharge(float amount)
        {
            return 0.02f * amount;
        }

        public float getMonthly(float takehomeloan, int months)
        {
            return takehomeloan / months;
        }

        public float getInterest(float amount, int months)
        {
            float interestRate;

            if (months >= 1 && months <= 5)
                interestRate = 0.0062f;
            else if (months >= 6 && months <= 10)
                interestRate = 0.0065f;
            else if (months >= 11 && months <= 15)
                interestRate = 0.0068f;
            else if (months >= 16 && months <= 20)
                interestRate = 0.0075f;
            else if (months >= 21 && months <= 24)
                interestRate = 0.008f;
            else
                return -1.0f;

            return amount * months * interestRate;
        }

        public void applyLoan(float loanAmt, float interest, float takehome, float charge, int months, float monthly, string username)
        {
            myConn.Open();
            SqlCommand saveCmd = new SqlCommand("ApplyLoan", myConn);

            saveCmd.CommandType = CommandType.StoredProcedure;

            saveCmd.Parameters.AddWithValue("@LoanAmt", loanAmt);
            saveCmd.Parameters.AddWithValue("@Interest", interest);
            saveCmd.Parameters.AddWithValue("@TakeHomeLoan", takehome);
            saveCmd.Parameters.AddWithValue("@ServiceCharge", charge);
            saveCmd.Parameters.AddWithValue("@MonthsToPay", months);
            saveCmd.Parameters.AddWithValue("@MonthlyAmortization", monthly);
            saveCmd.Parameters.AddWithValue("@Username", username);
            saveCmd.Parameters.AddWithValue("@Status", 'P');
            saveCmd.ExecuteNonQuery();

            myConn.Close();
        }

        public void updateLoanStatus(int loanID, char status)
        {
            myConn.Open();
            SqlCommand updateCmd = new SqlCommand("UpdateLoanStatus", myConn);
            updateCmd.CommandType = CommandType.StoredProcedure;
            updateCmd.Parameters.AddWithValue("@LoanID", loanID);
            updateCmd.Parameters.AddWithValue("@Status", status);
            updateCmd.ExecuteNonQuery();
            myConn.Close();
        }

        // Display records

        public DataSet displayUserLoans(string username)
        {
            using (SqlConnection myConn = new SqlConnection(myConStr))
            {
                myConn.Open();

                SqlDataAdapter da = new SqlDataAdapter("DisplayUserLoans", myConn);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter usernameParam = new SqlParameter("@Username", SqlDbType.NVarChar);
                usernameParam.Value = username;
                da.SelectCommand.Parameters.AddWithValue("@Username", username);

                DataSet ds = new DataSet();
                da.Fill(ds, "myTable");

                return ds;
            }
        }

        public DataSet displayAllStatus(char status)
        {
            using (SqlConnection myConn = new SqlConnection(myConStr))
            {
                myConn.Open();

                SqlDataAdapter da = new SqlDataAdapter("DisplayAllPending", myConn);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                SqlParameter usernameParam = new SqlParameter("@Status", SqlDbType.Char);
                usernameParam.Value = status;
                da.SelectCommand.Parameters.AddWithValue("@Status", status);

                DataSet ds = new DataSet();
                da.Fill(ds, "myTable");

                return ds;
            }
        }

        public DataSet displayAllRecords()
        {
            SqlDataAdapter da = new SqlDataAdapter("DisplayAllRecords", myConn);
            da.SelectCommand.CommandType = CommandType.StoredProcedure;
            DataSet ds = new DataSet();
            da.Fill(ds, "myTable");
            return ds;
        }
    }
}
