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
    public partial class GuestReportViewer : Form
    {
        public GuestReportViewer()
        {
            InitializeComponent();
        }
        private DataTable GetGuestData()
        {
            string cs = "Data Source=Aspire-5;Initial Catalog=hoteldb;Integrated Security=True";
            DataTable dt = new DataTable();

            string query = @"
        SELECT 
            [name],
            [id],
            [phone],
            [address]
        FROM 
            [dbo].[tblguest]";

            using (SqlConnection conn = new SqlConnection(cs))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable GuestData = GetGuestData();

                if (GuestData == null || GuestData.Rows.Count == 0)
                {
                    MessageBox.Show("No sales data found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                GuestCrystalReport myReport = new GuestCrystalReport();
                myReport.SetDataSource(GuestData);

                crystalReportViewer1.ReportSource = myReport;
                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
