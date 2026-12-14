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
    public partial class Gallery : UserControl
    {
        public Gallery()
        {
            InitializeComponent();
        }

        private void Gallery_Load_1(object sender, EventArgs e)
        {
            // hide all panels initially
            gbday1.Hide();
            gwedding1.Hide();
            gbaptism1.Hide();
        }

        private void bt_GBirthday_Click(object sender, EventArgs e)
        {
            // hide other panels
            gwedding1.Hide();
            gbaptism1.Hide();

            // show birthday panel
            gbday1.Show();
        }

        private void bt_GWedding_Click(object sender, EventArgs e)
        {
            // hide other panels
            gbday1.Hide();
            gbaptism1.Hide();

            // show wedding panel
            gwedding1.Show();
        }

        private void bt_GBaptism_Click(object sender, EventArgs e)
        {
            // hide other panels
            gbday1.Hide();
            gwedding1.Hide();

            // show baptism panel
            gbaptism1.Show();
        }
    }
}
