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
    public partial class Employees : Form
    {
        DbConnection db = new DbConnection();
        public Employees()
        {
            InitializeComponent();
            DisplayData();
        }
        private void DisplayData()
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Employees";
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
                string query = "INSERT INTO Employees (Employee_ID, Employee_Name, Position, Salary) VALUES (@employeeid, @employeename, @position, @salary)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@employeeid", txtemployeeid.Text);
                cmd.Parameters.AddWithValue("@employeename", txtemployeename.Text);
                cmd.Parameters.AddWithValue("@position", txtposition.Text);
                cmd.Parameters.AddWithValue("@salary", txtsalary.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Employee added successfully.");
                DisplayData();
                txtemployeeid.Clear();
                txtemployeename.Clear();
                txtposition.Clear();
                txtsalary.Clear();
                txtemployeeid.Focus();
            }

        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            txtemployeeid.Clear();
            txtemployeename.Clear();
            txtposition.Clear();
            txtsalary.Clear();
            txtemployeeid.Focus();
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "UPDATE Employees SET Employee_Name = @employeename, Position = @position, Salary = @salary WHERE Employee_ID = @employeeid";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@employeeid", txtemployeeid.Text);
                cmd.Parameters.AddWithValue("@employeename", txtemployeename.Text);
                cmd.Parameters.AddWithValue("@position", txtposition.Text);
                cmd.Parameters.AddWithValue("@salary", txtsalary.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Employee updated successfully.");
                DisplayData();
                txtemployeeid.Clear();
                txtemployeename.Clear();
                txtposition.Clear();
                txtsalary.Clear();
                txtemployeeid.Focus();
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
                string query = "DELETE FROM Employees WHERE Employee_ID = @employeeid";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@employeeid", Convert.ToInt32(txtemployeeid.Text));
                cmd.ExecuteNonQuery();
                MessageBox.Show("Account deleted successfully!");
                DisplayData(); // Refresh the data grid view
                txtemployeeid.Clear();
                txtemployeename.Clear();
                txtposition.Clear();
                txtsalary.Clear();
                txtemployeeid.Focus();

            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtemployeeid.Text = row.Cells["Employee_ID"].Value?.ToString();
                txtemployeename.Text = row.Cells["Employee_Name"].Value?.ToString();
                txtposition.Text = row.Cells["Position"].Value?.ToString();
                txtsalary.Text = row.Cells["Salary"].Value?.ToString();
            }
        }
    }
}
