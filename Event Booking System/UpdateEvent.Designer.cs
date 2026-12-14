namespace Event_Booking_System
{
    partial class UpdateEvent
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.tb_amt = new System.Windows.Forms.TextBox();
            this.lb_amt = new System.Windows.Forms.Label();
            this.cb_package = new System.Windows.Forms.ComboBox();
            this.lb_package = new System.Windows.Forms.Label();
            this.bt_updateEvent = new System.Windows.Forms.Button();
            this.cb_eType = new System.Windows.Forms.ComboBox();
            this.lb_eType = new System.Windows.Forms.Label();
            this.dt_eDate = new System.Windows.Forms.DateTimePicker();
            this.lb_eTime = new System.Windows.Forms.Label();
            this.lb_eDate = new System.Windows.Forms.Label();
            this.tb_eName = new System.Windows.Forms.TextBox();
            this.lb_eName = new System.Windows.Forms.Label();
            this.tb_contact = new System.Windows.Forms.TextBox();
            this.lb_contact = new System.Windows.Forms.Label();
            this.tb_custName = new System.Windows.Forms.TextBox();
            this.lb_custName = new System.Windows.Forms.Label();
            this.cb_ampm = new System.Windows.Forms.ComboBox();
            this.cb_mm = new System.Windows.Forms.ComboBox();
            this.cb_hh = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Maroon;
            this.label13.Font = new System.Drawing.Font("Palatino Linotype", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.White;
            this.label13.Location = new System.Drawing.Point(-36, 551);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(1011, 44);
            this.label13.TabIndex = 78;
            this.label13.Text = "==============================================================";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(-47, 595);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(1023, 33);
            this.label12.TabIndex = 77;
            this.label12.Text = "                                                                                 " +
    "                                             ";
            // 
            // tb_amt
            // 
            this.tb_amt.BackColor = System.Drawing.Color.Gainsboro;
            this.tb_amt.Font = new System.Drawing.Font("Malgun Gothic", 20F);
            this.tb_amt.ForeColor = System.Drawing.Color.Brown;
            this.tb_amt.Location = new System.Drawing.Point(324, 433);
            this.tb_amt.Name = "tb_amt";
            this.tb_amt.ReadOnly = true;
            this.tb_amt.Size = new System.Drawing.Size(363, 43);
            this.tb_amt.TabIndex = 76;
            // 
            // lb_amt
            // 
            this.lb_amt.AutoSize = true;
            this.lb_amt.BackColor = System.Drawing.Color.Brown;
            this.lb_amt.Font = new System.Drawing.Font("Malgun Gothic", 20F);
            this.lb_amt.ForeColor = System.Drawing.Color.Gainsboro;
            this.lb_amt.Location = new System.Drawing.Point(85, 433);
            this.lb_amt.Name = "lb_amt";
            this.lb_amt.Size = new System.Drawing.Size(197, 37);
            this.lb_amt.TabIndex = 75;
            this.lb_amt.Text = "Event Amount:";
            // 
            // cb_package
            // 
            this.cb_package.BackColor = System.Drawing.Color.Gainsboro;
            this.cb_package.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_package.Font = new System.Drawing.Font("Malgun Gothic", 15F);
            this.cb_package.ForeColor = System.Drawing.Color.Brown;
            this.cb_package.FormattingEnabled = true;
            this.cb_package.Items.AddRange(new object[] {
            "Package 1",
            "Package 2",
            "Package 3"});
            this.cb_package.Location = new System.Drawing.Point(326, 379);
            this.cb_package.Name = "cb_package";
            this.cb_package.Size = new System.Drawing.Size(362, 36);
            this.cb_package.TabIndex = 74;
            this.cb_package.SelectedIndexChanged += new System.EventHandler(this.cb_package_SelectedIndexChanged);
            // 
            // lb_package
            // 
            this.lb_package.AutoSize = true;
            this.lb_package.BackColor = System.Drawing.Color.Brown;
            this.lb_package.Font = new System.Drawing.Font("Malgun Gothic", 20F);
            this.lb_package.ForeColor = System.Drawing.Color.Gainsboro;
            this.lb_package.Location = new System.Drawing.Point(86, 379);
            this.lb_package.Name = "lb_package";
            this.lb_package.Size = new System.Drawing.Size(123, 37);
            this.lb_package.TabIndex = 73;
            this.lb_package.Text = "Package:";
            // 
            // bt_updateEvent
            // 
            this.bt_updateEvent.Font = new System.Drawing.Font("Georgia", 15F, System.Drawing.FontStyle.Bold);
            this.bt_updateEvent.ForeColor = System.Drawing.Color.Brown;
            this.bt_updateEvent.Location = new System.Drawing.Point(484, 494);
            this.bt_updateEvent.Name = "bt_updateEvent";
            this.bt_updateEvent.Size = new System.Drawing.Size(203, 39);
            this.bt_updateEvent.TabIndex = 72;
            this.bt_updateEvent.Text = "Update Event";
            this.bt_updateEvent.UseVisualStyleBackColor = true;
            this.bt_updateEvent.Click += new System.EventHandler(this.bt_updateEvent_Click);
            // 
            // cb_eType
            // 
            this.cb_eType.BackColor = System.Drawing.Color.Gainsboro;
            this.cb_eType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_eType.Font = new System.Drawing.Font("Malgun Gothic", 15F);
            this.cb_eType.ForeColor = System.Drawing.Color.Brown;
            this.cb_eType.FormattingEnabled = true;
            this.cb_eType.Items.AddRange(new object[] {
            "Birthday",
            "Wedding",
            "Baptism"});
            this.cb_eType.Location = new System.Drawing.Point(326, 327);
            this.cb_eType.Name = "cb_eType";
            this.cb_eType.Size = new System.Drawing.Size(362, 36);
            this.cb_eType.TabIndex = 71;
            this.cb_eType.SelectedIndexChanged += new System.EventHandler(this.cb_eType_SelectedIndexChanged);
            // 
            // lb_eType
            // 
            this.lb_eType.AutoSize = true;
            this.lb_eType.BackColor = System.Drawing.Color.Brown;
            this.lb_eType.Font = new System.Drawing.Font("Malgun Gothic", 20F);
            this.lb_eType.ForeColor = System.Drawing.Color.Gainsboro;
            this.lb_eType.Location = new System.Drawing.Point(86, 327);
            this.lb_eType.Name = "lb_eType";
            this.lb_eType.Size = new System.Drawing.Size(155, 37);
            this.lb_eType.TabIndex = 70;
            this.lb_eType.Text = "Event Type:";
            // 
            // dt_eDate
            // 
            this.dt_eDate.CalendarFont = new System.Drawing.Font("Malgun Gothic", 15F);
            this.dt_eDate.CalendarForeColor = System.Drawing.Color.Brown;
            this.dt_eDate.CalendarMonthBackground = System.Drawing.Color.Gainsboro;
            this.dt_eDate.CalendarTitleForeColor = System.Drawing.Color.Brown;
            this.dt_eDate.CustomFormat = "MMMM dd yyyy";
            this.dt_eDate.Font = new System.Drawing.Font("Malgun Gothic", 15F);
            this.dt_eDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_eDate.Location = new System.Drawing.Point(325, 233);
            this.dt_eDate.MinDate = new System.DateTime(2026, 7, 9, 0, 0, 0, 0);
            this.dt_eDate.Name = "dt_eDate";
            this.dt_eDate.Size = new System.Drawing.Size(362, 34);
            this.dt_eDate.TabIndex = 68;
            this.dt_eDate.Value = new System.DateTime(2026, 7, 9, 0, 0, 0, 0);
            // 
            // lb_eTime
            // 
            this.lb_eTime.AutoSize = true;
            this.lb_eTime.BackColor = System.Drawing.Color.Brown;
            this.lb_eTime.Font = new System.Drawing.Font("Malgun Gothic", 20F);
            this.lb_eTime.ForeColor = System.Drawing.Color.Gainsboro;
            this.lb_eTime.Location = new System.Drawing.Point(85, 280);
            this.lb_eTime.Name = "lb_eTime";
            this.lb_eTime.Size = new System.Drawing.Size(148, 37);
            this.lb_eTime.TabIndex = 67;
            this.lb_eTime.Text = "Start Time:";
            // 
            // lb_eDate
            // 
            this.lb_eDate.AutoSize = true;
            this.lb_eDate.BackColor = System.Drawing.Color.Brown;
            this.lb_eDate.Font = new System.Drawing.Font("Malgun Gothic", 20F);
            this.lb_eDate.ForeColor = System.Drawing.Color.Gainsboro;
            this.lb_eDate.Location = new System.Drawing.Point(86, 233);
            this.lb_eDate.Name = "lb_eDate";
            this.lb_eDate.Size = new System.Drawing.Size(154, 37);
            this.lb_eDate.TabIndex = 66;
            this.lb_eDate.Text = "Event Date:";
            // 
            // tb_eName
            // 
            this.tb_eName.BackColor = System.Drawing.Color.Gainsboro;
            this.tb_eName.Font = new System.Drawing.Font("Malgun Gothic", 20F);
            this.tb_eName.ForeColor = System.Drawing.Color.Brown;
            this.tb_eName.Location = new System.Drawing.Point(325, 172);
            this.tb_eName.Name = "tb_eName";
            this.tb_eName.Size = new System.Drawing.Size(363, 43);
            this.tb_eName.TabIndex = 65;
            // 
            // lb_eName
            // 
            this.lb_eName.AutoSize = true;
            this.lb_eName.BackColor = System.Drawing.Color.Brown;
            this.lb_eName.Font = new System.Drawing.Font("Malgun Gothic", 20F);
            this.lb_eName.ForeColor = System.Drawing.Color.Gainsboro;
            this.lb_eName.Location = new System.Drawing.Point(87, 172);
            this.lb_eName.Name = "lb_eName";
            this.lb_eName.Size = new System.Drawing.Size(171, 37);
            this.lb_eName.TabIndex = 64;
            this.lb_eName.Text = "Event Name:";
            // 
            // tb_contact
            // 
            this.tb_contact.BackColor = System.Drawing.Color.Gainsboro;
            this.tb_contact.Font = new System.Drawing.Font("Malgun Gothic", 20F);
            this.tb_contact.ForeColor = System.Drawing.Color.Brown;
            this.tb_contact.Location = new System.Drawing.Point(324, 111);
            this.tb_contact.Name = "tb_contact";
            this.tb_contact.Size = new System.Drawing.Size(363, 43);
            this.tb_contact.TabIndex = 63;
            // 
            // lb_contact
            // 
            this.lb_contact.AutoSize = true;
            this.lb_contact.BackColor = System.Drawing.Color.Brown;
            this.lb_contact.Font = new System.Drawing.Font("Malgun Gothic", 20F);
            this.lb_contact.ForeColor = System.Drawing.Color.Gainsboro;
            this.lb_contact.Location = new System.Drawing.Point(85, 111);
            this.lb_contact.Name = "lb_contact";
            this.lb_contact.Size = new System.Drawing.Size(208, 37);
            this.lb_contact.TabIndex = 62;
            this.lb_contact.Text = "Contact Details:";
            // 
            // tb_custName
            // 
            this.tb_custName.BackColor = System.Drawing.Color.Gainsboro;
            this.tb_custName.Font = new System.Drawing.Font("Malgun Gothic", 20F);
            this.tb_custName.ForeColor = System.Drawing.Color.Brown;
            this.tb_custName.Location = new System.Drawing.Point(325, 48);
            this.tb_custName.Name = "tb_custName";
            this.tb_custName.Size = new System.Drawing.Size(363, 43);
            this.tb_custName.TabIndex = 61;
            // 
            // lb_custName
            // 
            this.lb_custName.AutoSize = true;
            this.lb_custName.BackColor = System.Drawing.Color.Brown;
            this.lb_custName.Font = new System.Drawing.Font("Malgun Gothic", 20F);
            this.lb_custName.ForeColor = System.Drawing.Color.Gainsboro;
            this.lb_custName.Location = new System.Drawing.Point(86, 48);
            this.lb_custName.Name = "lb_custName";
            this.lb_custName.Size = new System.Drawing.Size(223, 37);
            this.lb_custName.TabIndex = 60;
            this.lb_custName.Text = "Customer Name:";
            // 
            // cb_ampm
            // 
            this.cb_ampm.BackColor = System.Drawing.Color.Gainsboro;
            this.cb_ampm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_ampm.Font = new System.Drawing.Font("Malgun Gothic", 15F);
            this.cb_ampm.ForeColor = System.Drawing.Color.Brown;
            this.cb_ampm.FormattingEnabled = true;
            this.cb_ampm.Items.AddRange(new object[] {
            "AM",
            "PM"});
            this.cb_ampm.Location = new System.Drawing.Point(581, 280);
            this.cb_ampm.Name = "cb_ampm";
            this.cb_ampm.Size = new System.Drawing.Size(107, 36);
            this.cb_ampm.TabIndex = 81;
            // 
            // cb_mm
            // 
            this.cb_mm.BackColor = System.Drawing.Color.Gainsboro;
            this.cb_mm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_mm.Font = new System.Drawing.Font("Malgun Gothic", 15F);
            this.cb_mm.ForeColor = System.Drawing.Color.Brown;
            this.cb_mm.FormattingEnabled = true;
            this.cb_mm.Items.AddRange(new object[] {
            "00",
            "05",
            "10",
            "15",
            "20",
            "25",
            "30",
            "35",
            "40",
            "45",
            "50",
            "55",
            "60"});
            this.cb_mm.Location = new System.Drawing.Point(455, 280);
            this.cb_mm.Name = "cb_mm";
            this.cb_mm.Size = new System.Drawing.Size(107, 36);
            this.cb_mm.TabIndex = 80;
            // 
            // cb_hh
            // 
            this.cb_hh.BackColor = System.Drawing.Color.Gainsboro;
            this.cb_hh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_hh.Font = new System.Drawing.Font("Malgun Gothic", 15F);
            this.cb_hh.ForeColor = System.Drawing.Color.Brown;
            this.cb_hh.FormattingEnabled = true;
            this.cb_hh.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12"});
            this.cb_hh.Location = new System.Drawing.Point(326, 280);
            this.cb_hh.Name = "cb_hh";
            this.cb_hh.Size = new System.Drawing.Size(107, 36);
            this.cb_hh.TabIndex = 79;
            // 
            // UpdateEvent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Brown;
            this.Controls.Add(this.cb_ampm);
            this.Controls.Add(this.cb_mm);
            this.Controls.Add(this.cb_hh);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.tb_amt);
            this.Controls.Add(this.lb_amt);
            this.Controls.Add(this.cb_package);
            this.Controls.Add(this.lb_package);
            this.Controls.Add(this.bt_updateEvent);
            this.Controls.Add(this.cb_eType);
            this.Controls.Add(this.lb_eType);
            this.Controls.Add(this.dt_eDate);
            this.Controls.Add(this.lb_eTime);
            this.Controls.Add(this.lb_eDate);
            this.Controls.Add(this.tb_eName);
            this.Controls.Add(this.lb_eName);
            this.Controls.Add(this.tb_contact);
            this.Controls.Add(this.lb_contact);
            this.Controls.Add(this.tb_custName);
            this.Controls.Add(this.lb_custName);
            this.Name = "UpdateEvent";
            this.Size = new System.Drawing.Size(805, 626);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox tb_amt;
        private System.Windows.Forms.Label lb_amt;
        private System.Windows.Forms.ComboBox cb_package;
        private System.Windows.Forms.Label lb_package;
        private System.Windows.Forms.Button bt_updateEvent;
        private System.Windows.Forms.ComboBox cb_eType;
        private System.Windows.Forms.Label lb_eType;
        private System.Windows.Forms.DateTimePicker dt_eDate;
        private System.Windows.Forms.Label lb_eTime;
        private System.Windows.Forms.Label lb_eDate;
        private System.Windows.Forms.TextBox tb_eName;
        private System.Windows.Forms.Label lb_eName;
        private System.Windows.Forms.TextBox tb_contact;
        private System.Windows.Forms.Label lb_contact;
        private System.Windows.Forms.TextBox tb_custName;
        private System.Windows.Forms.Label lb_custName;
        private System.Windows.Forms.ComboBox cb_ampm;
        private System.Windows.Forms.ComboBox cb_mm;
        private System.Windows.Forms.ComboBox cb_hh;
    }
}
