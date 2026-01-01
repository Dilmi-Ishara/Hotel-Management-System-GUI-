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
using System.Xml.Linq;

namespace Hotelsystem
{
    public partial class payment : Form
    {
        // Connection string to your database
        SqlConnection con = new SqlConnection("Data Source=Aspire-5;Initial Catalog=hoteldb;Integrated Security=True");

        public payment()
        {
            InitializeComponent();
            LoadRoomTypes();
            LoadRoomPrice();

           
        }


        private void LoadRoomTypes()
        {

            string cs = "Data Source=Aspire-5;Initial Catalog=hoteldb;Integrated Security=True";
            string query = "SELECT [room_id], [room_type], [price] FROM [dbo].[tblroom]";

            try
            {
                using (SqlConnection conn = new SqlConnection(cs))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        DataTable dt = new DataTable();
                        dt.Load(reader);

                        // Bind data to ComboBox
                        comboBoxRoomType.DataSource = dt;
                        comboBoxRoomType.DisplayMember = "room_type"; // Room type shown to the user
                        comboBoxRoomType.ValueMember = "room_id";    // Room ID used internally
                        comboBoxRoomType.SelectedIndex = -1;         // Set no selection initially
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading room types: {ex.Message}");
            }
        }


        private void LoadRoomPrice()
        {
            if (comboBoxRoomType.SelectedValue != null && int.TryParse(comboBoxRoomType.SelectedValue.ToString(), out int selectedRoomId))
            {
                string cs = "Data Source=Aspire-5;Initial Catalog=hoteldb;Integrated Security=True";
                string query = "SELECT [price] FROM [dbo].[tblroom] WHERE [room_id] = @room_id";

                try
                {
                    using (SqlConnection conn = new SqlConnection(cs))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@room_id", selectedRoomId);
                            conn.Open();

                            object result = cmd.ExecuteScalar(); // Fetch single price value
                            if (result != null)
                            {
                                txtPrice.Text = result.ToString(); // Set price in the textbox
                            }
                            else
                            {
                                txtPrice.Clear(); // Clear if no result
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading room price: {ex.Message}");
                }
            }
            else
            {
                txtPrice.Clear(); // Clear if no selection or invalid value
            }
        }



        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            {
                home hh = new home();
                hh.Show();
                this.Hide();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            
                // Connection string for the database
                string connectionString = "Data Source=Aspire-5;Initial Catalog=hoteldb;Integrated Security=True";

                if (string.IsNullOrWhiteSpace(txtPhone.Text))
                {
                    MessageBox.Show("Please enter a phone number.");
                    return;
                }

                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        // SQL query to fetch guest name based on the phone number
                        string query = "SELECT Name FROM tblguest WHERE phone = @Phone";
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            // Add parameter to prevent SQL injection
                            command.Parameters.AddWithValue("@Phone", txtPhone.Text);

                            object result = command.ExecuteScalar();

                            if (result != null)
                            {
                            // Load the guest name into the Room Type (or relevant) textbox
                            txtname.Text = result.ToString();
                            }
                            else
                            {
                                MessageBox.Show("No guest found with the provided phone number.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}");
                }
            }
       

        private void cmbRoomType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Update with your actual database connection string
            string connectionString = "Data Source=Aspire-5;Initial Catalog=hoteldb;Integrated Security=True";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // SQL query to fetch the price of the selected room type
                    string query = "SELECT Price FROM tblroom WHERE room_type = @RoomType";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Add the selected room type as a parameter
                        command.Parameters.AddWithValue("@RoomType", comboBoxRoomType.SelectedItem.ToString());

                        object result = command.ExecuteScalar();

                        if (result != null)
                        {
                            // Display the price in the Price textbox
                            txtPrice.Text = result.ToString();
                        }
                        else
                        {
                            MessageBox.Show("Price not found for the selected room type.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading price: {ex.Message}");
            }
        }





        private void button2_Click(object sender, EventArgs e)
        {
            try
    {
        // Validate Price
        if (decimal.TryParse(txtPrice.Text, out decimal price))
        {
            // Validate Number of Days
            if (int.TryParse(txtNoofDays.Text, out int numberOfDays))
            {
                // Calculate Total Amount
                decimal totalAmount = price * numberOfDays;

                        // Display in Total Amount TextBox
                        txtTotalAmount.Text = totalAmount.ToString("0.00"); // Format to 2 decimal places
            }
            else
            {
                MessageBox.Show("Please enter a valid number of days.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtNoofDays.Focus();
            }
        }
        else
        {
            MessageBox.Show("Please enter a valid price.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPrice.Focus();
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
        }

        // Clear fields after operations (optional)
        private void ClearFields()
        {
            txtPhone.Text = "";
            comboBoxRoomType.Text = "";
            txtPrice.Text = "";
            txtNoofDays.Text = "";
            txtTotalAmount.Text = "";
        }

        private void panel2_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint_2(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint_3(object sender, PaintEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            home hh = new home();
            hh.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRoomPrice();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            string cs = "Data Source=Aspire-5;Initial Catalog=hoteldb;Integrated Security=True";

            // Validate inputs
            if (string.IsNullOrWhiteSpace(txtPhone.Text) ||
                string.IsNullOrWhiteSpace(txtname.Text) ||
                comboBoxRoomType.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtPrice.Text) ||
                string.IsNullOrWhiteSpace(txtNoofDays.Text) ||
                string.IsNullOrWhiteSpace(txtTotalAmount.Text))
            {
                MessageBox.Show("Please fill in all the fields before adding the record.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // SQL query to insert data
            string query = @"
        INSERT INTO [dbo].[tblpayment] 
        ([phone], [name], [room_type], [price], [No_of_days], [total_amount]) 
        VALUES 
        (@phone, @name, @room_type, @price, @No_of_days, @total_amount)";

            try
            {
                using (SqlConnection conn = new SqlConnection(cs))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Add parameters
                        cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@name", txtname.Text.Trim());
                        cmd.Parameters.AddWithValue("@room_type", comboBoxRoomType.Text.Trim());
                        cmd.Parameters.AddWithValue("@price", decimal.Parse(txtPrice.Text.Trim()));
                        cmd.Parameters.AddWithValue("@No_of_days", int.Parse(txtNoofDays.Text.Trim()));
                        cmd.Parameters.AddWithValue("@total_amount", decimal.Parse(txtTotalAmount.Text.Trim()));

                        // Open connection and execute the query
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Record added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                          
                        }
                        else
                        {
                            MessageBox.Show("No record was added. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while adding the record: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            {
                // Clear all the textboxes
                txtPhone.Text = string.Empty;
                txtname.Text = string.Empty;
                comboBoxRoomType.SelectedIndex = -1; // Reset dropdown
                txtPrice.Text = string.Empty;
                txtNoofDays.Text = string.Empty;
                txtTotalAmount.Text = string.Empty;

                MessageBox.Show("All fields have been cleared.", "Cleared", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Please enter a phone number to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Connection string for your database
                string connectionString = @"Server=Aspire-5;Database=hoteldb;Trusted_Connection=True;";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // SQL query to delete the payment record by phone
                    string query = "DELETE FROM [tblpayment] WHERE [phone] = @Phone";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Add parameter to prevent SQL injection
                        cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);

                        // Execute the delete command
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Record deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("No record found with the given phone number.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle errors
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

