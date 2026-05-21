using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace BankManagementSystem
{
   
    public partial class DashBoard : Form
    {
        DbConnection db = new DbConnection();
        public DashBoard()
        {
            InitializeComponent();
           
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void DashBoard_Load(object sender, EventArgs e)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Customers";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                int customerCount = Convert.ToInt32(cmd.ExecuteScalar());
                lblcustomer.Text = customerCount.ToString();
                string query2 = "SELECT COUNT(*) FROM Loan";
                MySqlCommand cmd2 = new MySqlCommand(query2, conn);
                int accountCount = Convert.ToInt32(cmd2.ExecuteScalar());
                lblloan.Text = accountCount.ToString();
                string query3 = "SELECT COUNT(*) FROM Employees";
                MySqlCommand cmd3 = new MySqlCommand(query3, conn);
                int employeeCount = Convert.ToInt32(cmd3.ExecuteScalar());
                lblemployee.Text = employeeCount.ToString();
            }
        }
    }
}
