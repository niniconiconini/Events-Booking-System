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
    public partial class Receipt : Form
    {
        public Receipt()
        {
            InitializeComponent();
        }

        private void ReceiptPop_Load(object sender, EventArgs e)
        {
            // Adjust your file path here:
            string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0; Data Source=|DataDirectory|\EventBookingSystem.accdb";

            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                string query = "SELECT TOP 1 eventID, custName, contactDetails, eventName, eventDate, eventTime, eventType, packageNo, eventAmount FROM tbl_eventBooking ORDER BY eventID DESC";
                OleDbCommand cmd = new OleDbCommand(query, conn);

                conn.Open();

                OleDbDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    lb_eventID.Text = $"{reader["eventID"]}";
                    lb_custName.Text = $"{reader["custName"]}";
                    lb_contact.Text = $"{reader["contactDetails"]}";
                    lb_eName.Text = $"{reader["eventName"]}";
                    lb_eDate.Text = $"{reader["eventDate"]}";
                    lb_eTime.Text = $"{reader["eventTime"]}";
                    lb_eType.Text = $"{reader["eventType"]}";
                    lb_package.Text = $"{reader["packageNo"]}";
                    lb_tAmt.Text = $"{reader["eventAmount"]}";
                }
                else
                {
                    lb_custName.Text = "Invalid.";
                    lb_contact.Text = "Invalid.";
                    lb_eName.Text = "Invalid.";
                    lb_eDate.Text = "Invalid.";
                    lb_eTime.Text = "Invalid.";
                    lb_eType.Text = "Invalid.";
                    lb_package.Text = "Invalid.";
                    lb_tAmt.Text = "Invalid.";
                }
            }
        }

        private void bt_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
