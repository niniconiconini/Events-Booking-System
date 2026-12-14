using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Event_Booking_System
{
    public partial class ManageEvents : UserControl
    {
        public ManageEvents()
        {
            InitializeComponent();
            //updateEvent1.EventUpdated += UpdateEvent1_EventUpdated;
        }

        private void ManageEvents_Load(object sender, EventArgs e)
        {
            updateEvent1.Hide();

            string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0; Data Source=|DataDirectory|\EventBookingSystem.accdb";
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                string query = "SELECT * FROM tbl_eventBooking";
                OleDbDataAdapter adapter = new OleDbDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void bt_updateEvent_Click(object sender, EventArgs e)
        {
            
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to update.");
                return;
            }

            DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
            updateEvent1.LoadEventData(selectedRow);
            updateEvent1.Show();
        }

        private void UpdateEvent1_EventUpdated(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void bt_cancelEvent_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to cancel.");
                return;
            }

            DataGridViewRow row = dataGridView1.SelectedRows[0];
            int eventID = Convert.ToInt32(row.Cells["eventID"].Value);

            var confirmResult = MessageBox.Show("Are you sure to cancel this event?", "Confirm Cancel", MessageBoxButtons.YesNo);
            if (confirmResult == DialogResult.Yes)
            {
                string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0; Data Source=|DataDirectory|\EventBookingSystem.accdb";
                using (OleDbConnection conn = new OleDbConnection(connectionString))
                {
                    string query = "DELETE FROM tbl_eventBooking WHERE eventID=?";
                    OleDbCommand cmd = new OleDbCommand(query, conn);
                    cmd.Parameters.AddWithValue("eventID", eventID);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Event cancelled successfully.");
            }

            RefreshData();
        }

        public void RefreshData()
        {
            string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0; Data Source=|DataDirectory|\EventBookingSystem.accdb";
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                string query = "SELECT * FROM tbl_eventBooking";
                OleDbDataAdapter adapter = new OleDbDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void bt_refresh_Click(object sender, EventArgs e)
        {
            RefreshData();
        }
    }
}
