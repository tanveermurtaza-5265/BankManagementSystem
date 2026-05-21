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
    public partial class Accounts : Form
    {
        DbConnection db = new DbConnection();
        public Accounts()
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
                cmbCustomerName.DisplayMember = "Customer_Name"; // Set the property to display the customer name in the combo box
                cmbCustomerName.ValueMember = "Customer_ID"; // Set the property to use as the actual value backend (Customer_ID) when an item is selected
                // Optional: Set to -1 to have no selection by default
                cmbCustomerName.SelectedIndex = -1; // Set to -1 to have no selection by default

            }
        }
        private void DisplayData()
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Accounts";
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
                txtaccountid.Text = row.Cells["Account_ID"].Value?.ToString();
                txtaccounttype.Text = row.Cells["Account_Type"].Value?.ToString();
                txtbalance.Text = row.Cells["Balance"].Value?.ToString();
                dateTimePicker1.Value = Convert.ToDateTime(row.Cells["Date_Opened"].Value);
            }
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO Accounts (Account_ID,  Account_Type, Balance,Date_Opened,Customer_ID) VALUES (@accountId,  @accountType, @balance, @dateOpened,@customerid)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@accountid", Convert.ToInt32(txtaccountid.Text));
                cmd.Parameters.AddWithValue("@customerid", cmbCustomerName.SelectedValue);
                cmd.Parameters.AddWithValue("@accounttype", txtaccounttype.Text);
                cmd.Parameters.AddWithValue("@balance", Convert.ToDecimal(txtbalance.Text));
                cmd.Parameters.AddWithValue("@dateOpened", dateTimePicker1.Value.Date);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Account created successfully!");
                // Refresh the data grid view
                DisplayData();
                txtaccountid.Clear();
                txtaccounttype.Clear();
                txtbalance.Clear();
                cmbCustomerName.SelectedIndex = -1;
                dateTimePicker1.Value = DateTime.Now;
                txtaccountid.Focus();
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "UPDATE Accounts SET Account_Type = @accountType, Balance = @balance, Date_Opened = @dateOpened WHERE Account_ID = @accountId";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@accountid", Convert.ToInt32(txtaccountid.Text));
                cmd.Parameters.AddWithValue("@customerid", cmbCustomerName.SelectedValue);
                cmd.Parameters.AddWithValue("@accounttype", txtaccounttype.Text);
                cmd.Parameters.AddWithValue("@balance", Convert.ToDecimal(txtbalance.Text));
                cmd.Parameters.AddWithValue("@dateOpened", dateTimePicker1.Value.Date);
                int count = cmd.ExecuteNonQuery();
                if (count > 0)
                {
                    MessageBox.Show("Account updated successfully!");
                }
                else
                {
                    MessageBox.Show("No account found with the specified ID.");
                }
                // Refresh the data grid view
                DisplayData();
                txtaccountid.Clear();
                txtaccounttype.Clear();
                txtbalance.Clear();
                cmbCustomerName.SelectedIndex = -1;
                dateTimePicker1.Value = DateTime.Now;
                txtaccountid.Focus();
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete",
               MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning);
            if (result == DialogResult.No)
            {
                return;
            }
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM Accounts WHERE Account_ID = @accountId";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@accountId", Convert.ToInt32(txtaccountid.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Account deleted successfully!");
                DisplayData(); // Refresh the data grid view
                txtaccountid.Clear();
                txtaccounttype.Clear();
                txtbalance.Clear();
                cmbCustomerName.SelectedIndex = -1;
                dateTimePicker1.Value = DateTime.Now;
                txtaccountid.Focus();
            }
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            txtaccountid.Clear();
            txtaccounttype.Clear();
            txtbalance.Clear();
            cmbCustomerName.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Now;
            txtaccountid.Focus();
        }
    }
}
