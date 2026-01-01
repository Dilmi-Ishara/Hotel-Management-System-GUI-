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
    public partial class HotelReportViewer : Form
    {
        public HotelReportViewer()
        {
            InitializeComponent();
        }

        private DataTable GetRoomData()
        {
            string cs = "Data Source=Aspire-5;Initial Catalog=hoteldb;Integrated Security=True";
            DataTable dt = new DataTable();

            string query = @"
        SELECT 
            [room_id],
            [room_type],
            [price]
        FROM 
            [dbo].[tblroom]";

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
                DataTable HotelData = GetRoomData();

                if (HotelData == null || HotelData.Rows.Count == 0)
                {
                    MessageBox.Show("No sales data found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                HotelCrystalReport myReport = new HotelCrystalReport();
                myReport.SetDataSource(HotelData);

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
