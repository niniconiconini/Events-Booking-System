using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Event_Booking_System
{
    public partial class UpdateEvent : UserControl
    {
        public UpdateEvent()
        {
            InitializeComponent();
        }

        public void LoadEventData(DataGridViewRow row)
        {
            tb_custName.Text = row.Cells["custName"].Value.ToString();
            tb_contact.Text = row.Cells["contactDetails"].Value.ToString();
            tb_eName.Text = row.Cells["eventName"].Value.ToString();
            dt_eDate.Value = Convert.ToDateTime(row.Cells["eventDate"].Value);
            cb_eType.SelectedItem = row.Cells["eventType"].Value.ToString();
            cb_package.SelectedItem = row.Cells["packageNo"].Value.ToString();
            tb_amt.Text = row.Cells["eventAmount"].Value.ToString();
            
            // parse eventTime into hh, mm, am/pm and split into 3 combo boxes
            string eTime = row.Cells["eventTime"].Value.ToString();
            string[] eTime_parts = eTime.Split(new char[] { ':', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (eTime_parts.Length == 3)
            {
                cb_hh.SelectedItem = eTime_parts[0];
                cb_mm.SelectedItem = eTime_parts[1];
                cb_ampm.SelectedItem = eTime_parts[2];
            }
            
            // Store eventID for update
            this.Tag = row.Cells["eventID"].Value;
        }

        public event EventHandler EventUpdated;

        private void bt_updateEvent_Click(object sender, EventArgs e)
        {

            int Amount = 0;
            // set string amount according to the selected package and event type
            if (cb_eType.SelectedItem.ToString() == "Birthday")
            {
                if (cb_package.SelectedItem.ToString() == "Package 1")
                {
                    Amount = 27600;
                }
                else if (cb_package.SelectedItem.ToString() == "Package 2")
                {
                    Amount = 40000;
                }
                else if (cb_package.SelectedItem.ToString() == "Package 3")
                {
                    Amount = 52000;
                }
            }
            else if (cb_eType.SelectedItem.ToString() == "Wedding")
            {
                if (cb_package.SelectedItem.ToString() == "Package 1")
                {
                    Amount = 49500;
                }
                else if (cb_package.SelectedItem.ToString() == "Package 2")
                {
                    Amount = 82100;
                }
                else if (cb_package.SelectedItem.ToString() == "Package 3")
                {
                    Amount = 140000;
                }
            }
            else if (cb_eType.SelectedItem.ToString() == "Baptism")
            {
                if (cb_package.SelectedItem.ToString() == "Package 1")
                {
                    Amount = 19000;
                }
                else if (cb_package.SelectedItem.ToString() == "Package 2")
                {
                    Amount = 30500;
                }
                else if (cb_package.SelectedItem.ToString() == "Package 3")
                {
                    Amount = 43000;
                }
            }

            // Validate inputs
            if (string.IsNullOrWhiteSpace(tb_custName.Text) || string.IsNullOrWhiteSpace(tb_contact.Text) ||
                string.IsNullOrWhiteSpace(tb_eName.Text) || dt_eDate.Value == null || cb_hh.SelectedItem == null ||
                cb_mm.SelectedItem == null || cb_ampm.SelectedItem == null || cb_eType.SelectedItem == null ||
                cb_package.SelectedItem == null)
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            // record to db
            int eventID = Convert.ToInt32(this.Tag);

            string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0; Data Source=|DataDirectory|\EventBookingSystem.accdb";
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                string query = "UPDATE tbl_eventBooking SET custName=?, contactDetails=?, eventName=?, eventDate=?, eventTime=?, eventType=?, packageNo=?, eventAmount=? WHERE eventID=?";
                OleDbCommand cmd = new OleDbCommand(query, conn);

                cmd.Parameters.AddWithValue("custName", tb_custName.Text);
                cmd.Parameters.AddWithValue("contactDetails", tb_contact.Text);
                cmd.Parameters.AddWithValue("eventName", tb_eName.Text);
                cmd.Parameters.AddWithValue("eventDate", dt_eDate.Text);
                cmd.Parameters.AddWithValue("eventTime", cb_hh.SelectedItem.ToString() + ":" + cb_mm.SelectedItem.ToString() + " " + cb_ampm.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("eventType", cb_eType.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("packageNo", cb_package.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("eventAmount", Amount);
                cmd.Parameters.AddWithValue("eventID", eventID);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Event updated successfully.");
            this.Hide();

            //refresh table
            // Notify parent to refresh
            EventUpdated?.Invoke(this, EventArgs.Empty);
        }

        private void cb_eType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateAmount();
        }

        private void cb_package_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateAmount();
        }

        private void UpdateAmount()
        {
            int Amount = 0;
            if (cb_eType.SelectedItem != null && cb_package.SelectedItem != null)
            {
                string eType = cb_eType.SelectedItem.ToString();
                string package = cb_package.SelectedItem.ToString();

                if (eType == "Birthday")
                {
                    if (package == "Package 1") Amount = 27600;
                    else if (package == "Package 2") Amount = 40000;
                    else if (package == "Package 3") Amount = 52000;
                }
                else if (eType == "Wedding")
                {
                    if (package == "Package 1") Amount = 49500;
                    else if (package == "Package 2") Amount = 82100;
                    else if (package == "Package 3") Amount = 140000;
                }
                else if (eType == "Baptism")
                {
                    if (package == "Package 1") Amount = 19000;
                    else if (package == "Package 2") Amount = 30500;
                    else if (package == "Package 3") Amount = 43000;
                }
            }
            tb_amt.Text = Amount.ToString();
        }
    }
}
