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
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            register register = new register();
            register.Show();
            this.Hide();
        }

        private void cancelbtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void logbtn_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string password = textBox2.Text;

            //connection
            string cs = "Data Source=Aspire-5;Initial Catalog=hoteldb;Integrated Security=True";
            SqlConnection con = new SqlConnection(cs);
            con.Open();
            //command
            string sql = "SELECT * FROM tbluser WHERE username=@username AND password=@password";
            SqlCommand com = new SqlCommand(sql, con);
            com.Parameters.AddWithValue("@username", username);
            com.Parameters.AddWithValue("@password", password);
            SqlDataReader dr = com.ExecuteReader();
            {
                if (dr.HasRows)
                {
                    MessageBox.Show("Login Successful!");
                    home home = new home();
                    home.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password.");
                }
            }

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
