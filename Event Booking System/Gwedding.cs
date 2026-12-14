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
    public partial class Gwedding : UserControl
    {
        public Gwedding()
        {
            InitializeComponent();
        }

        private void Gwedding_Load(object sender, EventArgs e)
        {
            weddpack11.Hide();
            weddpack21.Hide();
            weddpack31.Hide();
        }

        private void bt_package1_Click(object sender, EventArgs e)
        {
            weddpack11.Show();
            weddpack21.Hide();
            weddpack31.Hide();
        }

        private void bt_package2_Click(object sender, EventArgs e)
        {
            weddpack21.Show();
            weddpack11.Hide();
            weddpack31.Hide();
        }

        private void bt_package3_Click(object sender, EventArgs e)
        {
            weddpack31.Show();
            weddpack11.Hide();
            weddpack21.Hide();
        }
    }
}
