namespace lina_ans_najiya_app
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.ComboBox cmbEvent;
        private System.Windows.Forms.ComboBox cmbTicketType;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Button btnBuyTicket;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtName = new TextBox();
            txtEmail = new TextBox();
            cmbEvent = new ComboBox();
            cmbTicketType = new ComboBox();
            numericUpDown1 = new NumericUpDown();
            btnBuyTicket = new Button();
            label5 = new Label();
            label6 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            numericUpDownAge = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAge).BeginInit();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.BackColor = SystemColors.InactiveCaption;
            txtName.Location = new Point(30, 30);
            txtName.Name = "txtName";
            txtName.Size = new Size(200, 27);
            txtName.TabIndex = 0;
            txtName.Text = "enter your name";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = SystemColors.InactiveCaption;
            txtEmail.Location = new Point(30, 70);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(200, 27);
            txtEmail.TabIndex = 1;
            txtEmail.Text = "enter your email";
            txtEmail.TextChanged += txtAge_TextChanged;
            // 
            // cmbEvent
            // 
            cmbEvent.BackColor = SystemColors.InactiveCaption;
            cmbEvent.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEvent.Items.AddRange(new object[] { "Concert", "Theater", "Festival" });
            cmbEvent.Location = new Point(30, 170);
            cmbEvent.Name = "cmbEvent";
            cmbEvent.Size = new Size(200, 28);
            cmbEvent.TabIndex = 3;
            // 
            // cmbTicketType
            // 
            cmbTicketType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTicketType.Items.AddRange(new object[] { "Regular", "VIP" });
            cmbTicketType.Location = new Point(30, 241);
            cmbTicketType.Name = "cmbTicketType";
            cmbTicketType.Size = new Size(200, 28);
            cmbTicketType.TabIndex = 4;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(30, 275);
            numericUpDown1.Maximum = new decimal(new int[] { 2, 0, 0, 0 });
            numericUpDown1.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(60, 27);
            numericUpDown1.TabIndex = 5;
            numericUpDown1.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnBuyTicket
            // 
            btnBuyTicket.BackColor = SystemColors.InactiveCaption;
            btnBuyTicket.Location = new Point(53, 308);
            btnBuyTicket.Name = "btnBuyTicket";
            btnBuyTicket.Size = new Size(200, 30);
            btnBuyTicket.TabIndex = 6;
            btnBuyTicket.Text = "Buy Ticket";
            btnBuyTicket.UseVisualStyleBackColor = false;
            btnBuyTicket.Click += btnBuyTicket_Click;
            // 
            // label5
            // 
            label5.Location = new Point(30, 356);
            label5.Name = "label5";
            label5.Size = new Size(250, 23);
            label5.TabIndex = 7;
            label5.Text = "Selected Item:";
            // 
            // label6
            // 
            label6.Location = new Point(30, 419);
            label6.Name = "label6";
            label6.Size = new Size(250, 23);
            label6.TabIndex = 8;
            label6.Text = "Value:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.WhatsApp_Image_2025_12_08_at_7_571;
            pictureBox1.Location = new Point(300, 30);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(357, 150);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.waqas_picture_sm;
            pictureBox2.Location = new Point(300, 203);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(357, 293);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 10;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 147);
            label1.Name = "label1";
            label1.Size = new Size(107, 20);
            label1.TabIndex = 11;
            label1.Text = "avalible events";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 218);
            label2.Name = "label2";
            label2.Size = new Size(78, 20);
            label2.TabIndex = 12;
            label2.Text = "ticket type";
            // 
            // numericUpDownAge
            // 
            numericUpDownAge.Location = new Point(35, 114);
            numericUpDownAge.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            numericUpDownAge.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownAge.Name = "numericUpDownAge";
            numericUpDownAge.Size = new Size(150, 27);
            numericUpDownAge.TabIndex = 13;
            numericUpDownAge.Value = new decimal(new int[] { 18, 0, 0, 0 });
            // 
            // Form1
            // 
            ClientSize = new Size(667, 522);
            Controls.Add(numericUpDownAge);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtName);
            Controls.Add(txtEmail);
            Controls.Add(cmbEvent);
            Controls.Add(cmbTicketType);
            Controls.Add(numericUpDown1);
            Controls.Add(btnBuyTicket);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(pictureBox1);
            Controls.Add(pictureBox2);
            Name = "Form1";
            Text = "Ticket Selling App";
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAge).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        private Label label1;
        private Label label2;
        private NumericUpDown numericUpDownAge;
    }
}
