namespace Malik_Travel_and_Tours
{
    partial class AddExpense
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddExpense));
            panel1 = new Panel();
            button1 = new Button();
            label1 = new Label();
            textBox2 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            textBox3 = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            button2 = new Button();
            label6 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.ForestGreen;
            panel1.BackgroundImage = Properties.Resources.bgimg;
            panel1.Controls.Add(label6);
            panel1.Controls.Add(button1);
            panel1.Location = new Point(2, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(907, 64);
            panel1.TabIndex = 2;
            // 
            // button1
            // 
            button1.Location = new Point(789, 14);
            button1.Name = "button1";
            button1.Size = new Size(106, 33);
            button1.TabIndex = 1;
            button1.Text = "Dashboard";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Location = new Point(75, 119);
            label1.Name = "label1";
            label1.Size = new Size(132, 23);
            label1.TabIndex = 3;
            label1.Text = "Expense Details:";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(229, 112);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(419, 30);
            textBox2.TabIndex = 4;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Location = new Point(75, 199);
            label2.Name = "label2";
            label2.Size = new Size(76, 23);
            label2.TabIndex = 3;
            label2.Text = "Amount:";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Location = new Point(75, 271);
            label3.Name = "label3";
            label3.Size = new Size(50, 23);
            label3.TabIndex = 3;
            label3.Text = "Date:";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(229, 192);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(89, 30);
            textBox3.TabIndex = 4;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(226, 263);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(322, 30);
            dateTimePicker1.TabIndex = 5;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(339, 380);
            button2.Name = "button2";
            button2.Size = new Size(147, 29);
            button2.TabIndex = 6;
            button2.Text = "Add Expense";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Showcard Gothic", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(10, 12);
            label6.Name = "label6";
            label6.Size = new Size(369, 35);
            label6.TabIndex = 2;
            label6.Text = "MALIK TRAVEL AND TOURS";
            // 
            // AddExpense
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Green;
            BackgroundImage = Properties.Resources.bgimg;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(910, 588);
            Controls.Add(button2);
            Controls.Add(dateTimePicker1);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "AddExpense";
            Text = "AddExpense";
            Load += AddExpense_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button button1;
        private Label label1;
        private TextBox textBox2;
        private Label label2;
        private Label label3;
        private TextBox textBox3;
        private DateTimePicker dateTimePicker1;
        private Button button2;
        private Label label6;
    }
}