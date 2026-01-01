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
    public partial class book : Form
    {
        // Connection string to your database
        private string connectionString = "Data Source=Aspire-5;Initial Catalog=hoteldb;Integrated Security=True";

        public book()
        {
            InitializeComponent();
            LoadRoomTypes();
            LoadBookingData();

        }


        private void LoadBookingData()
        {
            try
            {
                // Connection string for your database
                string connectionString = @"Server=Aspire-5;Database=hoteldb;Trusted_Connection=True;";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT [name], [id], [room type], [check_in_date], [check_out_date] FROM tblbook";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                           
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading booking data: " + ex.Message);
            }
        }


        // Method to load room types into ComboBox
        private void LoadRoomTypes()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT room_id, room_type FROM tblroom";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        SqlDataReader reader = cmd.ExecuteReader();

                        // Clear existing items in the ComboBox
                        comboroom.Items.Clear();

                        // Add items to the ComboBox
                        while (reader.Read())
                        {
                            comboroom.Items.Add(new ComboBoxItem
                            {
                                Text = reader["room_type"].ToString(),
                                Value = reader["room_id"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading room types: " + ex.Message);
            }
        }


        // Form Load Event
        private void BookingForm_Load(object sender, EventArgs e)
        {



        }

        // Method to load data into the DataGridView


        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void buttonSave_Click(object sender, EventArgs e)
        {

        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(textBoxname.Text) ||
                string.IsNullOrWhiteSpace(textBoxID.Text) ||
                comboroom.SelectedItem == null ||
                string.IsNullOrWhiteSpace(dateTimePicker1.Text) ||
                string.IsNullOrWhiteSpace(dateTimePicker2.Text))
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }

            // Retrieve selected room type
            string roomType = comboroom.SelectedItem.ToString();

            try
            {
                // Insert booking data into the database
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "INSERT INTO tblbook ([name], [id], [room type], [check_in_date], [check_out_date]) " +
                                   "VALUES (@Name, @ID, @RoomType, @CheckInDate, @CheckOutDate)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", textBoxname.Text);
                        cmd.Parameters.AddWithValue("@ID", textBoxID.Text);
                        cmd.Parameters.AddWithValue("@RoomType", roomType);
                        cmd.Parameters.AddWithValue("@CheckInDate", dateTimePicker1.Value);
                        cmd.Parameters.AddWithValue("@CheckOutDate", dateTimePicker2.Value);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Booking added successfully!");

                            // Reload the data into the DataGridView
                            LoadBookingData();
                        }
                        else
                        {
                            MessageBox.Show("Failed to add booking. Please try again.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding booking: " + ex.Message);
            }


        }



        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(textBoxID.Text) ||
                string.IsNullOrWhiteSpace(textBoxname.Text) ||
                comboroom.SelectedItem == null ||
                string.IsNullOrWhiteSpace(dateTimePicker1.Text) ||
                string.IsNullOrWhiteSpace(dateTimePicker2.Text))
            {
                MessageBox.Show("Please fill all fields before updating!");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "UPDATE tblbook SET [name] = @Name, [room type] = @RoomType, " +
                                   "[check_in_date] = @CheckInDate, [check_out_date] = @CheckOutDate " +
                                   "WHERE [id] = @ID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", textBoxname.Text);
                        cmd.Parameters.AddWithValue("@RoomType", comboroom.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@CheckInDate", dateTimePicker1.Value);
                        cmd.Parameters.AddWithValue("@CheckOutDate", dateTimePicker2.Value);
                        cmd.Parameters.AddWithValue("@ID", textBoxID.Text);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Booking updated successfully!");
                            LoadBookingData(); // Reload data into the DataGridView

                        }
                        else
                        {
                            MessageBox.Show("No booking found with the provided ID.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating booking: " + ex.Message);
            }

        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            {
                // Clear all inputs
                textBoxname.Clear();                   // Clear the name text box
                textBoxID.Clear();                     // Clear the ID text box
                comboroom.SelectedIndex = -1;          // Reset the dropdown to no selection
                dateTimePicker1.Value = DateTime.Now;  // Reset the check-in date to the current date
                dateTimePicker2.Value = DateTime.Now;  // Reset the check-out date to the current date

                // Optionally, reset focus to the first input field
                textBoxname.Focus();

            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        
            
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
            {
                home hh = new home();
                hh.Show();
                this.Hide();
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void book_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            home hh = new home();
            hh.Show();
            this.Hide();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Validate if the ID text box is not empty
            if (string.IsNullOrWhiteSpace(textBoxID.Text))
            {
                MessageBox.Show("Please enter an ID to search!");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT [name], [id], [room type], [check_in_date], [check_out_date] FROM tblbook WHERE [id] = @ID";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@ID", textBoxID.Text);

                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            // Load data into fields
                            textBoxname.Text = reader["name"].ToString();
                            textBoxID.Text = reader["id"].ToString();

                            // Ensure ComboBox is populated before setting the selected value
                            if (comboroom.Items.Count == 0)
                            {
                                LoadRoomTypes(); // Call method to load room types into ComboBox
                            }

                            string roomType = reader["room type"].ToString();
                            if (comboroom.Items.Contains(roomType))
                            {
                                comboroom.SelectedItem = roomType;
                            }
                            else
                            {
                                MessageBox.Show($"Room type '{roomType}' not found in the available options!");
                                comboroom.SelectedIndex = -1; // Clear selection if room type doesn't match
                            }

                            dateTimePicker1.Value = Convert.ToDateTime(reader["check_in_date"]);
                            dateTimePicker2.Value = Convert.ToDateTime(reader["check_out_date"]);
                        }
                        else
                        {
                            MessageBox.Show("No booking found with the entered ID!");

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching for booking: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            {
                if (string.IsNullOrWhiteSpace(textBoxID.Text))
                {
                    MessageBox.Show("Please enter a valid ID to delete.");
                    return;
                }

                string id = textBoxID.Text;

                string query = "DELETE FROM [hoteldb].[dbo].[tblbook] WHERE [id] = @ID";
                using (SqlConnection conn = new SqlConnection("Aspire-5"))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", id);

                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Record deleted successfully.");
                        }
                        else
                        {
                            MessageBox.Show("No record found with the specified ID.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }
        public class ComboBoxItem
        {
            public string Text { get; set; } // Room Type
            public string Value { get; set; } // Room ID

            public override string ToString()
            {
                return Text; // Display room_type in the ComboBox
            }
        }
    }
}


