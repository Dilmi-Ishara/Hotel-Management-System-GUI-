using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotelsystem
{
    public partial class room : Form
    {
        private string connectionString = "Data Source=Aspire-5;Initial Catalog=hoteldb;Integrated Security=True";

        public room()
        {
            InitializeComponent();

        }
        private void ManageRoomsForm_Load(object sender, EventArgs e)
        {
        }
        
       

        private void LoadRoomData()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT room_id, room_type, price FROM tblroom", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message);
                }
            }
        }

        private void button1add_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=Aspire-5;Initial Catalog=hoteldb;Integrated Security=True";

            // Input validation
            if (string.IsNullOrWhiteSpace(textBox1roomid.Text) ||
                string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2status.Text))
            {
                MessageBox.Show("Please fill all fields before adding a room.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "INSERT INTO tblroom (room_id,room_type , price) VALUES (@RoomID, @RoomType, @Price)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        // Add parameters to prevent SQL injection
                        command.Parameters.AddWithValue("@RoomID", textBox1roomid.Text);
                        command.Parameters.AddWithValue("@RoomType", textBox1.Text);
                        command.Parameters.AddWithValue("@Price", decimal.Parse(textBox2status.Text));

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Room added successfully!");
                            LoadRoomData(); // Reload grid view after adding
                            ClearInputs();  // Clear input fields
                        }
                        else
                        {
                            MessageBox.Show("Failed to add room.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }
        private void ClearInputs()
        {
            textBox1roomid.Clear();
            textBox1.Clear();
            textBox2status.Clear();
        }

        private void button2update_Click(object sender, EventArgs e)
        {
           
        }

        private void button1delete_Click(object sender, EventArgs e)
        {// Validate Room ID
            if (string.IsNullOrWhiteSpace(textBox1roomid.Text))
            {
                MessageBox.Show("Please enter a Room ID to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Connection string for your database
                string connectionString = @"Server=Aspire-5;Database=hoteldb;Trusted_Connection=True;";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // SQL query to delete the room
                    string query = "DELETE FROM [tblroom] WHERE [room_id] = @RoomID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Add Room ID parameter to prevent SQL injection
                        cmd.Parameters.AddWithValue("@RoomID", textBox1roomid.Text);

                        // Execute the query
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Room deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("No room found with the given Room ID.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Display detailed error message
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }


        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void room_Load(object sender, EventArgs e)
        {

        }

    

        private void button3_Click(object sender, EventArgs e)
        {

            home hh = new home();
            hh.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                HotelReportViewer bb = new HotelReportViewer();
                bb.Show();
                this.Hide();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                // Connection string for your database
                string connectionString = @"Server=Aspire-5;Database=hoteldb;Trusted_Connection=True;";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // SQL query to fetch all room data
                    string query = "SELECT [room_id], [room_type], [price] FROM [tblroom]";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            // Bind the data to the DataGridView
                            dataGridView1.DataSource = dt;
                        }
                    }
                }

                MessageBox.Show("Data refreshed successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Handle exceptions
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
