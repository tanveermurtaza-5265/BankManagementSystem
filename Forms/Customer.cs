using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace BankManagementSystem
{
    public partial class Customer : Form
    {
        DbConnection db = new DbConnection();  //create an instance of the DbConnection class to manage database connections
        public Customer()
        {
            InitializeComponent();
            DisplayData();
        }
        private void DisplayData() // display data in datagrid view 
        {
            try
            {
                using (MySqlConnection conn = db.GetConnection()) // using statement gurantees that the connection is safely closed and disposed of after use, even if an exception occurs
                {
                    conn.Open();
                    string query = "SELECT * FROM Customers";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn); //acts as a pipe/bridge between the database and the DataTable. MySqlDataAdapter is used to fill a DataTable with the results of the query
                    DataTable dt = new DataTable(); //datatable an in memory temporary database created locally within your application Ram
                    adapter.Fill(dt); // fetch the data in rows from the database and fill it into the DataTable (dt)
                    dataGridView1.DataSource = dt;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnsave_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                // Your database operations here
                string query = "insert into Customers (Customer_ID,Customer_Name,Phone,Email,Address)values (@id ,@name,@phone,@email,@address)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", txtcustomerid.Text);
                cmd.Parameters.AddWithValue("@name", txtcustomername.Text);
                cmd.Parameters.AddWithValue("@phone", txtphone.Text);
                cmd.Parameters.AddWithValue("@email", txtemail.Text);
                cmd.Parameters.AddWithValue("@address", txtaddress.Text);
                cmd.ExecuteNonQuery();// run the non select query (insert, update, delete) against the database. It returns the number of rows affected by the query
                MessageBox.Show("Data Saved Successfully");
                DisplayData();
                txtcustomerid.Clear();
                txtcustomername.Clear();
                txtphone.Clear();
                txtemail.Clear();
                txtaddress.Clear();
                txtcustomerid.Focus();
            }
        }
        private void btnadd_Click(object sender, EventArgs e)
        {
            txtcustomerid.Clear();
            txtcustomername.Clear();
            txtphone.Clear();
            txtemail.Clear();
            txtaddress.Clear();
            txtcustomerid.Focus();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) // use for click event of datagrid veiw to populate the textboxes with the selected row's data for editing or deleting
        {
            if (e.RowIndex >= 0)// check if the clicked cell is not a header cell RowIndex >= 0 ensures that the click is on a valid data row
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtcustomerid.Text = row.Cells["Customer_Id"].Value?.ToString(); // ? null condition
                txtcustomername.Text = row.Cells["Customer_Name"].Value?.ToString();
                txtphone.Text = row.Cells["Phone"].Value?.ToString();
                txtemail.Text = row.Cells["Email"].Value?.ToString();
                txtaddress.Text = row.Cells["Address"].Value?.ToString();
            }
        }

        private void btnupdate_Click_1(object sender, EventArgs e)
        {
            using (MySqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string query = "UPDATE Customers SET Customer_Name=@name, Phone=@phone, Email=@email, Address=@address WHERE Customer_ID=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtcustomerid.Text));
                cmd.Parameters.AddWithValue("@name", txtcustomername.Text);
                cmd.Parameters.AddWithValue("@phone", txtphone.Text);
                cmd.Parameters.AddWithValue("@email", txtemail.Text);
                cmd.Parameters.AddWithValue("@address", txtaddress.Text);
                int count = cmd.ExecuteNonQuery();
                MessageBox.Show(count + " rows updated successfully!");
                DisplayData();
                txtcustomerid.Clear();
                txtcustomername.Clear();
                txtphone.Clear();
                txtemail.Clear();
                txtaddress.Clear();
                txtcustomerid.Focus();
            }
        }

        private void btndelete_Click_1(object sender, EventArgs e)
        {
              DialogResult result = MessageBox.Show("Are you sure you want to delete this record?","Confirm Delete",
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
                string query = "DELETE FROM Customers WHERE Customer_ID=@id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtcustomerid.Text));

                cmd.ExecuteNonQuery();
                MessageBox.Show("Data Deleted Successfully!");
                DisplayData();
                txtcustomerid.Clear();
                txtcustomername.Clear();
                txtphone.Clear();
                txtemail.Clear();
                txtaddress.Clear();
                txtcustomerid.Focus();
            }
        }
    }

}
