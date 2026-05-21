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
    public partial class Loan : Form
    {
        DbConnection db = new DbConnection();
        public Loan()
        {
            InitializeComponent();
            LoadCustomers();
            DisplayData();
        }
        private void LoadCustomers()
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "SELECT Customer_ID, Customer_Name FROM Customers";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                cmbCustomerName.DataSource = dt;
                cmbCustomerName.DisplayMember = "Customer_Name";
                cmbCustomerName.ValueMember = "Customer_ID";
                cmbCustomerName.SelectedIndex = -1; // Optional: Set to -1 to have no selection by default

            }
        }
        private void DisplayData()
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Loan";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtloanid.Text = row.Cells["Loan_ID"].Value?.ToString();
                txtloantype.Text = row.Cells["Loan_Type"].Value?.ToString();
                txtamount.Text = row.Cells["Amount"].Value?.ToString();
                txtinterestrate.Text = row.Cells["Interest_Rate"].Value?.ToString();
                dateTimePicker1.Value = Convert.ToDateTime(row.Cells["Loan_Date"].Value);
            }
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO Loan (Loan_ID, Loan_Type,Amount,Interest_Rate,Loan_Date,Customer_ID) VALUES (@loanid, @loantype, @amount, @interestrate, @loandate, @customerid)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@loanid", Convert.ToInt32(txtloanid.Text));
                cmd.Parameters.AddWithValue("@loantype", txtloantype.Text);
                cmd.Parameters.AddWithValue("@amount", Convert.ToDecimal(txtamount.Text));
                cmd.Parameters.AddWithValue("@interestrate", Convert.ToDecimal(txtinterestrate.Text));
                cmd.Parameters.AddWithValue("@loandate", dateTimePicker1.Value);
                cmd.Parameters.AddWithValue("@customerid", cmbCustomerName.SelectedValue);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Data Saved Successfully");
                DisplayData();
                txtloanid.Clear();
                txtloantype.Clear();
                txtamount.Clear();
                txtinterestrate.Clear();
                cmbCustomerName.SelectedIndex = -1;
                dateTimePicker1.Value = DateTime.Now;
                txtloanid.Focus();
            }
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            txtloanid.Clear();
            txtloantype.Clear();
            txtamount.Clear();
            txtinterestrate.Clear();
            cmbCustomerName.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Now;
            txtloanid.Focus();
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "UPDATE Loan SET Loan_Type=@loantype, Amount=@amount, Interest_Rate=@interestrate, Loan_Date=@loandate, Customer_ID=@customerid WHERE Loan_ID=@loanid";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@loanid", Convert.ToInt32(txtloanid.Text));
                cmd.Parameters.AddWithValue("@loantype", txtloantype.Text);
                cmd.Parameters.AddWithValue("@amount", Convert.ToDecimal(txtamount.Text));
                cmd.Parameters.AddWithValue("@interestrate", Convert.ToDecimal(txtinterestrate.Text));
                cmd.Parameters.AddWithValue("@loandate", dateTimePicker1.Value);
                cmd.Parameters.AddWithValue("@customerid", cmbCustomerName.SelectedValue);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Data Updated Successfully");
                DisplayData();
                txtloanid.Clear();
                txtloantype.Clear();
                txtamount.Clear();
                txtinterestrate.Clear();
                cmbCustomerName.SelectedIndex = -1;
                dateTimePicker1.Value = DateTime.Now;
                txtloanid.Focus();
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete",
         MessageBoxButtons.YesNo,
           MessageBoxIcon.Warning
);

            if (result == DialogResult.No)
            {
                return;
            }
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM Loan WHERE Loan_ID=@loanid";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@loanid", Convert.ToInt32(txtloanid.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Data Deleted Successfully");
                DisplayData();
                txtloanid.Clear();
                txtloantype.Clear();
                txtamount.Clear();
                txtinterestrate.Clear();
                cmbCustomerName.SelectedIndex = -1;
                dateTimePicker1.Value = DateTime.Now;
                txtloanid.Focus();
            }
        }
    }
}
