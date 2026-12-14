namespace Event_Booking_System
{
    partial class ManageEvents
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.bt_cancelEvent = new System.Windows.Forms.Button();
            this.bt_updateEvent = new System.Windows.Forms.Button();
            this.bt_refresh = new System.Windows.Forms.Button();
            this.updateEvent1 = new Event_Booking_System.UpdateEvent();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.Maroon;
            this.label13.Font = new System.Drawing.Font("Palatino Linotype", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.White;
            this.label13.Location = new System.Drawing.Point(-39, 550);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(1011, 44);
            this.label13.TabIndex = 61;
            this.label13.Text = "==============================================================";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(-50, 594);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(1023, 33);
            this.label12.TabIndex = 60;
            this.label12.Text = "                                                                                 " +
    "                                             ";
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Malgun Gothic", 10F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Malgun Gothic", 10F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.GridColor = System.Drawing.Color.Gainsboro;
            this.dataGridView1.Location = new System.Drawing.Point(33, 31);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Malgun Gothic", 10F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.Size = new System.Drawing.Size(742, 421);
            this.dataGridView1.TabIndex = 62;
            // 
            // bt_cancelEvent
            // 
            this.bt_cancelEvent.Font = new System.Drawing.Font("Georgia", 15F, System.Drawing.FontStyle.Bold);
            this.bt_cancelEvent.ForeColor = System.Drawing.Color.Brown;
            this.bt_cancelEvent.Location = new System.Drawing.Point(309, 481);
            this.bt_cancelEvent.Name = "bt_cancelEvent";
            this.bt_cancelEvent.Size = new System.Drawing.Size(203, 39);
            this.bt_cancelEvent.TabIndex = 63;
            this.bt_cancelEvent.Text = "Cancel Event";
            this.bt_cancelEvent.UseVisualStyleBackColor = true;
            this.bt_cancelEvent.Click += new System.EventHandler(this.bt_cancelEvent_Click);
            // 
            // bt_updateEvent
            // 
            this.bt_updateEvent.Font = new System.Drawing.Font("Georgia", 15F, System.Drawing.FontStyle.Bold);
            this.bt_updateEvent.ForeColor = System.Drawing.Color.Brown;
            this.bt_updateEvent.Location = new System.Drawing.Point(33, 481);
            this.bt_updateEvent.Name = "bt_updateEvent";
            this.bt_updateEvent.Size = new System.Drawing.Size(203, 39);
            this.bt_updateEvent.TabIndex = 64;
            this.bt_updateEvent.Text = "Update Event";
            this.bt_updateEvent.UseVisualStyleBackColor = true;
            this.bt_updateEvent.Click += new System.EventHandler(this.bt_updateEvent_Click);
            // 
            // bt_refresh
            // 
            this.bt_refresh.Font = new System.Drawing.Font("Georgia", 15F, System.Drawing.FontStyle.Bold);
            this.bt_refresh.ForeColor = System.Drawing.Color.Brown;
            this.bt_refresh.Location = new System.Drawing.Point(572, 481);
            this.bt_refresh.Name = "bt_refresh";
            this.bt_refresh.Size = new System.Drawing.Size(203, 39);
            this.bt_refresh.TabIndex = 66;
            this.bt_refresh.Text = "Refresh Events";
            this.bt_refresh.UseVisualStyleBackColor = true;
            this.bt_refresh.Click += new System.EventHandler(this.bt_refresh_Click);
            // 
            // updateEvent1
            // 
            this.updateEvent1.BackColor = System.Drawing.Color.Brown;
            this.updateEvent1.Location = new System.Drawing.Point(0, -3);
            this.updateEvent1.Name = "updateEvent1";
            this.updateEvent1.Size = new System.Drawing.Size(805, 626);
            this.updateEvent1.TabIndex = 65;
            // 
            // ManageEvents
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Brown;
            this.Controls.Add(this.updateEvent1);
            this.Controls.Add(this.bt_refresh);
            this.Controls.Add(this.bt_updateEvent);
            this.Controls.Add(this.bt_cancelEvent);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "ManageEvents";
            this.Size = new System.Drawing.Size(805, 626);
            this.Load += new System.EventHandler(this.ManageEvents_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button bt_cancelEvent;
        private System.Windows.Forms.Button bt_updateEvent;
        private System.Windows.Forms.Button bt_refresh;
        private UpdateEvent updateEvent1;
    }
}
