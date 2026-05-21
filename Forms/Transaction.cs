using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Cmp;

namespace BankManagementSystem
{
    public partial class Transaction : Form
    {
        DbConnection db = new DbConnection();
        public Transaction()
        {
            InitializeComponent();
            LoadAccounts();
            DisplayDate();
        }
        private void LoadAccounts()
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "SELECT Account_ID FROM Accounts";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                cmbAccountID.DataSource = dt;
                cmbAccountID.DisplayMember = "Account_ID";
                cmbAccountID.ValueMember = "Account_ID";
                cmbAccountID.SelectedIndex = -1; // Optional: Set to -1 to have no selection by default
            }
        }
        private void DisplayDate()
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Transactions";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "Insert into Transactions (Transaction_ID, Account_ID, Transaction_Type, Amount, Transaction_Date) VALUES (@transactionid, @accountid, @transactiontype, @amount, @transactiondate)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@transactionid", Convert.ToInt32(txttransactionid.Text));
                cmd.Parameters.AddWithValue("@accountid", Convert.ToInt32(cmbAccountID.SelectedValue));
                cmd.Parameters.AddWithValue("@transactiontype", txttransactiontype.Text);
                cmd.Parameters.AddWithValue("@amount", Convert.ToDecimal(txtamount.Text));
                cmd.Parameters.AddWithValue("@transactiondate", dateTimePicker1.Value);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Transaction saved successfully.");
                DisplayDate();
                txttransactionid.Clear();
                txttransactiontype.Clear();
                txtamount.Clear();
                cmbAccountID.SelectedIndex = -1;
                dateTimePicker1.Value = DateTime.Now;
                txttransactionid.Focus();
            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txttransactionid.Text = row.Cells["Transaction_ID"].Value?.ToString();
                txttransactiontype.Text = row.Cells["Transaction_Type"].Value?.ToString();
                txtamount.Text = row.Cells["Amount"].Value?.ToString();
                dateTimePicker1.Value = Convert.ToDateTime(row.Cells["Transaction_Date"].Value);
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "UPDATE Transactions SET Account_ID = @accountid, Transaction_Type = @transactiontype, Amount = @amount, Transaction_Date = @transactiondate WHERE Transaction_ID = @transactionid";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@transactionid", Convert.ToInt32(txttransactionid.Text));
                cmd.Parameters.AddWithValue("@accountid", Convert.ToInt32(cmbAccountID.SelectedValue));
                cmd.Parameters.AddWithValue("@transactiontype", txttransactiontype.Text);
                cmd.Parameters.AddWithValue("@amount", Convert.ToDecimal(txtamount.Text));
                cmd.Parameters.AddWithValue("@transactiondate", dateTimePicker1.Value);
                int count = cmd.ExecuteNonQuery();
                if (count > 0)
                {
                    MessageBox.Show("Transaction updated successfully.");
                    DisplayDate();
                    txttransactionid.Clear();
                    txttransactiontype.Clear();
                    txtamount.Clear();
                    cmbAccountID.SelectedIndex = -1;
                    dateTimePicker1.Value = DateTime.Now;
                    txttransactionid.Focus();
                }
                else
                {
                    MessageBox.Show("No transaction found with the specified ID.");
                }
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
                string query = "DELETE FROM Transactions WHERE Transaction_ID = @transactionid";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@transactionid", Convert.ToInt32(txttransactionid.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Transaction deleted successfully.");
                DisplayDate();
                txttransactionid.Clear();
                txttransactiontype.Clear();
                txtamount.Clear();
                cmbAccountID.SelectedIndex = -1;
                dateTimePicker1.Value = DateTime.Now;
                txttransactionid.Focus();
            }
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            txttransactionid.Clear();
            txttransactiontype.Clear();
            txtamount.Clear();
            cmbAccountID.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Now;
            txttransactionid.Focus();
        }

      
    }
}