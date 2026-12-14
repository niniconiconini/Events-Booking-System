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
    public partial class BookEvent : UserControl
    {
        public BookEvent()
        {
            InitializeComponent();
            this.cb_eType.SelectedIndexChanged += new System.EventHandler(this.cb_eType_SelectedIndexChanged);
        }

        private void bt_bookEvent_Click(object sender, EventArgs e)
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
            string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0; Data Source=|DataDirectory|\EventBookingSystem.accdb";

            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                string query = "INSERT INTO tbl_eventBooking(custName, contactDetails, eventName, eventDate, eventTime, eventType, packageNo, eventAmount) " +
                                "VALUES (customerName, custContact, evtName, evtDate, evtTime, evtType, packNum, evtAmt)";
                OleDbCommand cmd = new OleDbCommand(query, conn);

                // Pass the user's input as parameter
                cmd.Parameters.AddWithValue("custName", tb_custName.Text);
                cmd.Parameters.AddWithValue("contactDetails", tb_contact.Text);
                cmd.Parameters.AddWithValue("eventName", tb_eName.Text);
                cmd.Parameters.AddWithValue("eventDate", dt_eDate.Text);
                cmd.Parameters.AddWithValue("eventTime", cb_hh.SelectedItem.ToString() + ":" + cb_mm.SelectedItem.ToString() + " " + cb_ampm.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("eventType", cb_eType.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("packageNo", cb_package.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("eventAmount", Amount);

                conn.Open();

                OleDbDataReader reader = cmd.ExecuteReader();
            }
            
            // Show the receipt as a pop-up dialog
            using (var dialog = new Receipt())
            {
                dialog.ShowDialog();
            }

            //clear the input fields after booking
            tb_custName.Clear();
            tb_contact.Clear();
            tb_eName.Clear();
            dt_eDate.Value = DateTime.Now;
            cb_hh.SelectedIndex = -1;
            cb_mm.SelectedIndex = -1;
            cb_ampm.SelectedIndex = -1;
            cb_eType.SelectedIndex = -1;
            cb_package.SelectedIndex = -1;
            tb_amt.Clear();
        }

        private void cb_package_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateAmount();
        }

        private void cb_eType_SelectedIndexChanged(object sender, EventArgs e)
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
