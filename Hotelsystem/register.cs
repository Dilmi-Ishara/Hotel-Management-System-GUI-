using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotelsystem
{
    public partial class register : Form
    {
        public register()
        {
            InitializeComponent();
        }


        private void btncancel1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {
            {
                // Connection string to your SQL Server
                string connectionString = "Data Source=Aspire-5;Initial Catalog=hoteldb;Integrated Security=True";

                // Collect user inputs
                string userid = textBox4.Text.Trim();
                string username = textBox3.Text.Trim();
                string password = textBox1.Text.Trim();
                string email = textBox2.Text.Trim();

                // Validate inputs
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(email))
                {
                    MessageBox.Show("All fields are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        // SQL Insert command
                        string query = "INSERT INTO tbluser (Username, Password, Email) VALUES (@Username, @Password, @Email)";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@Username", username);
                            command.Parameters.AddWithValue("@Password", password);
                            command.Parameters.AddWithValue("@Email", email);

                            int result = command.ExecuteNonQuery();

                            if (result > 0)
                            {
                                MessageBox.Show("Registration successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                {
                                    login log = new login();
                                    log.Show();
                                    this.Hide();
                                }
                            }
                            else
                            {
                                MessageBox.Show("Registration failed. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

           
        }

       
        private void btnback_Click(object sender, EventArgs e)
        {
            login log = new login();
            log.Show();
            this.Hide();
        }
    }
    
}
