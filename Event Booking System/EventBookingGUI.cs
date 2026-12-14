using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Event_Booking_System
{
    public partial class EventBookingGUI : Form
    {
        public EventBookingGUI()
        {
            InitializeComponent();
        }

        private void EventBookingGUI_Load(object sender, EventArgs e)
        {
            aboutUs1.Hide();
            contactUs1.Hide();
            gallery1.Hide();
            booking1.Hide();
        }

        private void bt_aboutUs_Click_1(object sender, EventArgs e)
        {
            // hide other panels
            contactUs1.Hide();
            gallery1.Hide();
            booking1.Hide();

            // show about us panel
            aboutUs1.Show();
        }

        private void bt_contactUs_Click(object sender, EventArgs e)
        {
            // hide other panels
            aboutUs1.Hide();
            gallery1.Hide();
            booking1.Hide();

            // show contact us panel
            contactUs1.Show();
        }

        private void bt_gallery_Click(object sender, EventArgs e)
        {
            // hide other panels
            aboutUs1.Hide();
            contactUs1.Hide();
            booking1.Hide();

            // show gallery panel
            gallery1.Show();
        }

        private void bt_booking_Click(object sender, EventArgs e)
        {
            // hide other panels
            aboutUs1.Hide();
            contactUs1.Hide();
            gallery1.Hide();

            // show booking panel
            booking1.Show();
        }
    }
}
