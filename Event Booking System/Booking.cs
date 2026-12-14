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
    public partial class Booking : UserControl
    {
        public Booking()
        {
            InitializeComponent();
        }

        private void Booking_Load(object sender, EventArgs e)
        {
            bookEvent1.Hide();
            manageEvents1.Hide();
        }

        private void bt_bookEvent_Click(object sender, EventArgs e)
        {
            bookEvent1.Show();
            manageEvents1.Hide();
        }

        private void bt_manageEvents_Click(object sender, EventArgs e)
        {
            bookEvent1.Hide();
            manageEvents1.Show();
            manageEvents1.RefreshData();
        }
    }
}
