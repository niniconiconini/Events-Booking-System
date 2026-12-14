namespace Event_Booking_System
{
    partial class EventBookingGUI
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EventBookingGUI));
            this.pb_logo = new System.Windows.Forms.PictureBox();
            this.lb_title = new System.Windows.Forms.Label();
            this.lb_tDesc = new System.Windows.Forms.Label();
            this.bt_contactUs = new System.Windows.Forms.Button();
            this.bt_gallery = new System.Windows.Forms.Button();
            this.bt_booking = new System.Windows.Forms.Button();
            this.bt_aboutUs = new System.Windows.Forms.Button();
            this.pl_home = new System.Windows.Forms.Panel();
            this.aboutUs1 = new Event_Booking_System.AboutUs();
            this.booking1 = new Event_Booking_System.Booking();
            this.gallery1 = new Event_Booking_System.Gallery();
            this.contactUs1 = new Event_Booking_System.ContactUs();
            ((System.ComponentModel.ISupportInitialize)(this.pb_logo)).BeginInit();
            this.pl_home.SuspendLayout();
            this.SuspendLayout();
            // 
            // pb_logo
            // 
            this.pb_logo.Image = ((System.Drawing.Image)(resources.GetObject("pb_logo.Image")));
            this.pb_logo.Location = new System.Drawing.Point(12, 12);
            this.pb_logo.Name = "pb_logo";
            this.pb_logo.Size = new System.Drawing.Size(172, 173);
            this.pb_logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pb_logo.TabIndex = 0;
            this.pb_logo.TabStop = false;
            // 
            // lb_title
            // 
            this.lb_title.AutoSize = true;
            this.lb_title.BackColor = System.Drawing.Color.Brown;
            this.lb_title.Font = new System.Drawing.Font("Times New Roman", 54.75F, System.Drawing.FontStyle.Bold);
            this.lb_title.ForeColor = System.Drawing.Color.Gainsboro;
            this.lb_title.Location = new System.Drawing.Point(282, 9);
            this.lb_title.Name = "lb_title";
            this.lb_title.Size = new System.Drawing.Size(457, 83);
            this.lb_title.TabIndex = 2;
            this.lb_title.Text = "Booking JAN";
            // 
            // lb_tDesc
            // 
            this.lb_tDesc.AutoSize = true;
            this.lb_tDesc.Font = new System.Drawing.Font("Malgun Gothic", 20F);
            this.lb_tDesc.ForeColor = System.Drawing.Color.Gainsboro;
            this.lb_tDesc.Location = new System.Drawing.Point(341, 92);
            this.lb_tDesc.Name = "lb_tDesc";
            this.lb_tDesc.Size = new System.Drawing.Size(289, 37);
            this.lb_tDesc.TabIndex = 3;
            this.lb_tDesc.Text = "Event Booking System";
            // 
            // bt_contactUs
            // 
            this.bt_contactUs.Font = new System.Drawing.Font("Georgia", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_contactUs.ForeColor = System.Drawing.Color.IndianRed;
            this.bt_contactUs.Location = new System.Drawing.Point(335, 137);
            this.bt_contactUs.Name = "bt_contactUs";
            this.bt_contactUs.Size = new System.Drawing.Size(140, 39);
            this.bt_contactUs.TabIndex = 5;
            this.bt_contactUs.Text = "Contact Us";
            this.bt_contactUs.UseVisualStyleBackColor = true;
            this.bt_contactUs.Click += new System.EventHandler(this.bt_contactUs_Click);
            // 
            // bt_gallery
            // 
            this.bt_gallery.Font = new System.Drawing.Font("Georgia", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_gallery.ForeColor = System.Drawing.Color.IndianRed;
            this.bt_gallery.Location = new System.Drawing.Point(481, 137);
            this.bt_gallery.Name = "bt_gallery";
            this.bt_gallery.Size = new System.Drawing.Size(117, 39);
            this.bt_gallery.TabIndex = 6;
            this.bt_gallery.Text = "Gallery";
            this.bt_gallery.UseVisualStyleBackColor = true;
            this.bt_gallery.Click += new System.EventHandler(this.bt_gallery_Click);
            // 
            // bt_booking
            // 
            this.bt_booking.Font = new System.Drawing.Font("Georgia", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_booking.ForeColor = System.Drawing.Color.IndianRed;
            this.bt_booking.Location = new System.Drawing.Point(604, 137);
            this.bt_booking.Name = "bt_booking";
            this.bt_booking.Size = new System.Drawing.Size(184, 39);
            this.bt_booking.TabIndex = 7;
            this.bt_booking.Text = "Event Booking";
            this.bt_booking.UseVisualStyleBackColor = true;
            this.bt_booking.Click += new System.EventHandler(this.bt_booking_Click);
            // 
            // bt_aboutUs
            // 
            this.bt_aboutUs.Font = new System.Drawing.Font("Georgia", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_aboutUs.ForeColor = System.Drawing.Color.IndianRed;
            this.bt_aboutUs.Location = new System.Drawing.Point(200, 137);
            this.bt_aboutUs.Name = "bt_aboutUs";
            this.bt_aboutUs.Size = new System.Drawing.Size(129, 39);
            this.bt_aboutUs.TabIndex = 8;
            this.bt_aboutUs.Text = "About Us";
            this.bt_aboutUs.UseVisualStyleBackColor = true;
            this.bt_aboutUs.Click += new System.EventHandler(this.bt_aboutUs_Click_1);
            // 
            // pl_home
            // 
            this.pl_home.BackColor = System.Drawing.Color.Brown;
            this.pl_home.Controls.Add(this.bt_aboutUs);
            this.pl_home.Controls.Add(this.bt_booking);
            this.pl_home.Controls.Add(this.bt_gallery);
            this.pl_home.Controls.Add(this.bt_contactUs);
            this.pl_home.Controls.Add(this.lb_title);
            this.pl_home.Controls.Add(this.pb_logo);
            this.pl_home.Controls.Add(this.lb_tDesc);
            this.pl_home.Dock = System.Windows.Forms.DockStyle.Top;
            this.pl_home.Location = new System.Drawing.Point(0, 0);
            this.pl_home.Name = "pl_home";
            this.pl_home.Size = new System.Drawing.Size(800, 201);
            this.pl_home.TabIndex = 0;
            // 
            // aboutUs1
            // 
            this.aboutUs1.BackColor = System.Drawing.Color.Firebrick;
            this.aboutUs1.Location = new System.Drawing.Point(-3, 193);
            this.aboutUs1.Name = "aboutUs1";
            this.aboutUs1.Size = new System.Drawing.Size(800, 817);
            this.aboutUs1.TabIndex = 1;
            // 
            // booking1
            // 
            this.booking1.BackColor = System.Drawing.Color.Brown;
            this.booking1.Location = new System.Drawing.Point(0, 193);
            this.booking1.Name = "booking1";
            this.booking1.Size = new System.Drawing.Size(800, 817);
            this.booking1.TabIndex = 4;
            // 
            // gallery1
            // 
            this.gallery1.Location = new System.Drawing.Point(0, 193);
            this.gallery1.Name = "gallery1";
            this.gallery1.Size = new System.Drawing.Size(800, 817);
            this.gallery1.TabIndex = 3;
            // 
            // contactUs1
            // 
            this.contactUs1.BackColor = System.Drawing.Color.Firebrick;
            this.contactUs1.Location = new System.Drawing.Point(0, 193);
            this.contactUs1.Name = "contactUs1";
            this.contactUs1.Size = new System.Drawing.Size(800, 831);
            this.contactUs1.TabIndex = 2;
            // 
            // EventBookingGUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Brown;
            this.ClientSize = new System.Drawing.Size(800, 1011);
            this.Controls.Add(this.pl_home);
            this.Controls.Add(this.booking1);
            this.Controls.Add(this.gallery1);
            this.Controls.Add(this.contactUs1);
            this.Controls.Add(this.aboutUs1);
            this.Name = "EventBookingGUI";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EventBookingGUI";
            this.Load += new System.EventHandler(this.EventBookingGUI_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pb_logo)).EndInit();
            this.pl_home.ResumeLayout(false);
            this.pl_home.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private AboutUs aboutUs1;
        private ContactUs contactUs1;
        private Gallery gallery1;
        private Booking booking1;
        private System.Windows.Forms.PictureBox pb_logo;
        private System.Windows.Forms.Label lb_title;
        private System.Windows.Forms.Label lb_tDesc;
        private System.Windows.Forms.Button bt_contactUs;
        private System.Windows.Forms.Button bt_gallery;
        private System.Windows.Forms.Button bt_booking;
        private System.Windows.Forms.Button bt_aboutUs;
        private System.Windows.Forms.Panel pl_home;
    }
}