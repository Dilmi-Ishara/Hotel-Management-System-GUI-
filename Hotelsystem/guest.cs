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
    public partial class guest : Form
    {
        SqlConnection con = new SqlConnection("Data Source=Aspire-5;Initial Catalog=hoteldb;Integrated Security=True");

        public guest()
        {
            InitializeComponent();
            LoadGuests();
        }

        // Load Guests into DataGridView
        private void LoadGuests()
        {
            try
            {
                con.Close();
                con.Open();
                string query = "SELECT * FROM tblguest";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void ClearFields()
        {
            txtName.Text = "";
            txtID.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";
        }

        private void guest_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void button2save_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    con.Close();
                    con.Open();
                    string query = "UPDATE tblguest SET name=@Name, phone=@Phone, address=@Address WHERE id=@ID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Name", txtName.Text);
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                    cmd.Parameters.AddWithValue("@ID", txtID.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Guest details updated successfully!");
                    LoadGuests();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    con.Close();
                }
            }

        }

        private void button2delete_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    con.Open();
                    string query = "DELETE FROM tblguest WHERE id=@ID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ID", Int32.Parse(txtID.Text));
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Guest deleted successfully!");
                    LoadGuests();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    con.Close();
                }
                // Clear Input Fields
            }
        }

        

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                    txtID.Text = row.Cells["id"].Value.ToString();
                    txtName.Text = row.Cells["name"].Value.ToString();
                    txtPhone.Text = row.Cells["Phone"].Value.ToString();
                    txtAddress.Text = row.Cells["Address"].Value.ToString();
                }
            }
        }

        private void button2add_Click(object sender, EventArgs e)
        {
           
                // Validate input fields
                if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtPhone.Text) || string.IsNullOrEmpty(txtAddress.Text))
                {
                    MessageBox.Show("Please fill in all fields!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    // Open database connection
                    con.Open();

                    // SQL query to insert guest details into the database
                    string query = "INSERT INTO tblguest (name,id , phone, address) VALUES (@Name,@id, @Phone, @Address)";
                    SqlCommand cmd = new SqlCommand(query, con);

                    // Pass values from the form to SQL query parameters
                    cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@id", Int32.Parse(txtID.Text));
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@Address", txtAddress.Text);

                    // Execute the query
                    cmd.ExecuteNonQuery();

                    // Display success message
                    MessageBox.Show("Guest added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Refresh DataGridView to show the new guest
                    LoadGuests();

                    // Clear input fields
                    ClearFields();
                }
                catch (Exception ex)
                {
                    // Handle errors and display error message
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    // Ensure the database connection is closed
                    con.Close();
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

        private void panel2_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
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
           GuestReportViewer bb = new GuestReportViewer();
            bb.Show();
            this.Hide();
        }
    }
    }


