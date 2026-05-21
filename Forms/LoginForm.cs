using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Data.Common;
namespace BankManagementSystem
{
    public partial class LoginForm : Form
    {
        // important line to connect database
        DbConnection db = new DbConnection(); 
        public LoginForm() // constructor of login form class
        {
            InitializeComponent();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        { 
            string username = txtusername.Text;
            string password = txtpassword.Text;
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password)) 
            {
                MessageBox.Show("Please enter both username and password.");
                return;
            }
            MySqlConnection conn = db.GetConnection(); 
            try // use try catch block to handle exceptions
            {
                conn.Open();
                string query = "SELECT * FROM Users WHERE Username=@u AND Password=@p";// query looking for username and password in database....And @u and @p are parameters to prevent sql injection
                MySqlCommand cmd = new MySqlCommand(query, conn);// execute the query and pass the query and connection as parameters
                cmd.Parameters.AddWithValue("@u", txtusername.Text);//safley map the actual textbox values onto those sql placeholders
                cmd.Parameters.AddWithValue("@p", txtpassword.Text);
                MySqlDataReader dr = cmd.ExecuteReader();//cmd object to execute the query and store the result in datareader object(dr)
                if (dr.HasRows)
                {
                    MessageBox.Show("Login Successful");
                    MainMenu d = new MainMenu(); // show the main menu form if login is successful
                    d.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password");
                }

                conn.Close(); 
            }
            catch (Exception ex) // block intercepts the crash and safely output the error message
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtpassword_TextChanged(object sender, EventArgs e)
        {
            txtpassword.UseSystemPasswordChar = true;
        }
        private void btnexit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
