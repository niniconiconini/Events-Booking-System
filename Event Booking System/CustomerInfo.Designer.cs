namespace Event_Booking_System
{
    partial class CustomerInfo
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tb_contact = new System.Windows.Forms.TextBox();
            this.lb_contact = new System.Windows.Forms.Label();
            this.tb_custName = new System.Windows.Forms.TextBox();
            this.lb_custName = new System.Windows.Forms.Label();
            this.lb_desc = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Javanese Text", 10F);
            this.textBox1.Location = new System.Drawing.Point(336, 216);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(386, 38);
            this.textBox1.TabIndex = 15;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Javanese Text", 20.25F);
            this.label1.Location = new System.Drawing.Point(120, 213);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(179, 62);
            this.label1.TabIndex = 14;
            this.label1.Text = "Event Name:";
            // 
            // tb_contact
            // 
            this.tb_contact.Font = new System.Drawing.Font("Javanese Text", 10F);
            this.tb_contact.Location = new System.Drawing.Point(336, 154);
            this.tb_contact.Name = "tb_contact";
            this.tb_contact.Size = new System.Drawing.Size(386, 38);
            this.tb_contact.TabIndex = 13;
            // 
            // lb_contact
            // 
            this.lb_contact.AutoSize = true;
            this.lb_contact.Font = new System.Drawing.Font("Javanese Text", 20.25F);
            this.lb_contact.Location = new System.Drawing.Point(120, 151);
            this.lb_contact.Name = "lb_contact";
            this.lb_contact.Size = new System.Drawing.Size(217, 62);
            this.lb_contact.TabIndex = 12;
            this.lb_contact.Text = "Contact Details:";
            // 
            // tb_custName
            // 
            this.tb_custName.Font = new System.Drawing.Font("Javanese Text", 10F);
            this.tb_custName.Location = new System.Drawing.Point(336, 92);
            this.tb_custName.Name = "tb_custName";
            this.tb_custName.Size = new System.Drawing.Size(386, 38);
            this.tb_custName.TabIndex = 11;
            // 
            // lb_custName
            // 
            this.lb_custName.AutoSize = true;
            this.lb_custName.Font = new System.Drawing.Font("Javanese Text", 20.25F);
            this.lb_custName.Location = new System.Drawing.Point(120, 89);
            this.lb_custName.Name = "lb_custName";
            this.lb_custName.Size = new System.Drawing.Size(223, 62);
            this.lb_custName.TabIndex = 10;
            this.lb_custName.Text = "Customer Name:";
            // 
            // lb_desc
            // 
            this.lb_desc.AutoSize = true;
            this.lb_desc.Font = new System.Drawing.Font("Javanese Text", 20.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_desc.Location = new System.Drawing.Point(61, 27);
            this.lb_desc.Name = "lb_desc";
            this.lb_desc.Size = new System.Drawing.Size(306, 62);
            this.lb_desc.TabIndex = 9;
            this.lb_desc.Text = "Customer Information";
            // 
            // CustomerInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tb_contact);
            this.Controls.Add(this.lb_contact);
            this.Controls.Add(this.tb_custName);
            this.Controls.Add(this.lb_custName);
            this.Controls.Add(this.lb_desc);
            this.Name = "CustomerInfo";
            this.Size = new System.Drawing.Size(805, 725);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tb_contact;
        private System.Windows.Forms.Label lb_contact;
        private System.Windows.Forms.TextBox tb_custName;
        private System.Windows.Forms.Label lb_custName;
        private System.Windows.Forms.Label lb_desc;
    }
}
