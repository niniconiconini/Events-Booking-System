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
    public partial class Gbaptism : UserControl
    {
        public Gbaptism()
        {
            InitializeComponent();
        }

        private void Gbaptism_Load(object sender, EventArgs e)
        {
            baptpack11.Hide();
            baptpack21.Hide();
            baptpack31.Hide();
        }

        private void bt_package1_Click(object sender, EventArgs e)
        {
            baptpack11.Show();
            baptpack21.Hide();
            baptpack31.Hide();
        }

        private void bt_package2_Click(object sender, EventArgs e)
        {
            baptpack21.Show();
            baptpack11.Hide();
            baptpack31.Hide();
        }

        private void bt_package3_Click(object sender, EventArgs e)
        {
            baptpack31.Show();
            baptpack11.Hide();
            baptpack21.Hide();
        }
    }
}
