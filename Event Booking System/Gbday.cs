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
    public partial class Gbday : UserControl
    {
        public Gbday()
        {
            InitializeComponent();
        }

        private void Gbday_Load(object sender, EventArgs e)
        {
            bdaypack11.Hide();
            bdaypack21.Hide();
            bdaypack31.Hide();
        }

        private void bt_package1_Click(object sender, EventArgs e)
        {
            bdaypack11.Show();

            bdaypack21.Hide();
            bdaypack31.Hide();
        }

        private void bt_package2_Click(object sender, EventArgs e)
        {
            bdaypack21.Show();

            bdaypack11.Hide();
            bdaypack31.Hide();
        }

        private void bt_package3_Click(object sender, EventArgs e)
        {
            bdaypack31.Show();

            bdaypack11.Hide();
            bdaypack21.Hide();
        }
    }
}
