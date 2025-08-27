namespace Malik_Travel_and_Tours
{
    partial class UserPage
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserPage));
            panel1 = new Panel();
            admin = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            booknow = new Button();
            label5 = new Label();
            dateTimePicker1 = new DateTimePicker();
            label6 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.ForestGreen;
            panel1.BackgroundImage = Properties.Resources.bgimg;
            panel1.Controls.Add(admin);
            panel1.Controls.Add(label6);
            panel1.Location = new Point(1, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(613, 56);
            panel1.TabIndex = 0;
            // 
            // admin
            // 
            admin.Location = new Point(516, 16);
            admin.Name = "admin";
            admin.Size = new Size(94, 29);
            admin.TabIndex = 1;
            admin.Text = "admin";
            admin.UseVisualStyleBackColor = true;
            admin.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(12, 101);
            label1.Name = "label1";
            label1.Size = new Size(168, 46);
            label1.TabIndex = 1;
            label1.Text = "Enter Pickup Point\r\n(Kamra, Attock only):";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(12, 190);
            label2.Name = "label2";
            label2.Size = new Size(161, 23);
            label2.TabIndex = 1;
            label2.Text = "Enter Dropoff Point:";
            label2.Click += label1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(12, 248);
            label3.Name = "label3";
            label3.Size = new Size(136, 23);
            label3.TabIndex = 1;
            label3.Text = "Distance (in km):";
            label3.Click += label1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(12, 308);
            label4.Name = "label4";
            label4.Size = new Size(82, 23);
            label4.TabIndex = 1;
            label4.Text = "Your fare:";
            label4.Click += label1_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(186, 105);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(415, 27);
            textBox2.TabIndex = 2;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(186, 189);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(415, 27);
            textBox3.TabIndex = 2;
            textBox3.TextChanged += textBox2_TextChanged;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(186, 247);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(118, 27);
            textBox4.TabIndex = 2;
            textBox4.TextChanged += textBox2_TextChanged;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(186, 304);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(118, 27);
            textBox5.TabIndex = 2;
            textBox5.TextChanged += textBox2_TextChanged;
            // 
            // booknow
            // 
            booknow.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            booknow.Location = new Point(217, 430);
            booknow.Name = "booknow";
            booknow.Size = new Size(127, 60);
            booknow.TabIndex = 3;
            booknow.Text = "Book Now";
            booknow.UseVisualStyleBackColor = true;
            booknow.Click += booknow_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 10F);
            label5.Location = new Point(12, 360);
            label5.Name = "label5";
            label5.Size = new Size(50, 23);
            label5.TabIndex = 1;
            label5.Text = "Date:";
            label5.Click += label1_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(186, 360);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(250, 27);
            dateTimePicker1.TabIndex = 4;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Showcard Gothic", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(11, 16);
            label6.Name = "label6";
            label6.Size = new Size(369, 35);
            label6.TabIndex = 1;
            label6.Text = "MALIK TRAVEL AND TOURS";
            label6.Click += label1_Click;
            // 
            // UserPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Green;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(613, 539);
            Controls.Add(dateTimePicker1);
            Controls.Add(booknow);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "UserPage";
            Text = "UserPage";
            Load += UserPage_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button admin;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private Button booknow;
        private Label label5;
        private DateTimePicker dateTimePicker1;
        private Label label6;
    }
}
