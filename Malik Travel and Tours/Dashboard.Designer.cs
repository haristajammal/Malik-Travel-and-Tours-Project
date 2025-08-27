
namespace Malik_Travel_and_Tours
{
    partial class Dashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            panel1 = new Panel();
            button1 = new Button();
            income = new DataGridView();
            expense = new DataGridView();
            addexpense = new Button();
            updateexpense = new Button();
            button2 = new Button();
            sqlCommandBuilder1 = new Microsoft.Data.SqlClient.SqlCommandBuilder();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            dateTimePicker1 = new DateTimePicker();
            label1 = new Label();
            label2 = new Label();
            dateTimePicker2 = new DateTimePicker();
            label3 = new Label();
            label6 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)income).BeginInit();
            ((System.ComponentModel.ISupportInitialize)expense).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.ForestGreen;
            panel1.BackgroundImage = Properties.Resources.bgimg;
            panel1.Controls.Add(label6);
            panel1.Controls.Add(button1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1545, 56);
            panel1.TabIndex = 2;
            // 
            // button1
            // 
            button1.Location = new Point(1438, 16);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 1;
            button1.Text = "Exit";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // income
            // 
            income.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            income.Location = new Point(27, 102);
            income.Name = "income";
            income.RowHeadersWidth = 51;
            income.Size = new Size(714, 442);
            income.TabIndex = 3;
            income.CellContentClick += dataGridView1_CellContentClick;
            // 
            // expense
            // 
            expense.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            expense.Location = new Point(803, 102);
            expense.Name = "expense";
            expense.RowHeadersWidth = 51;
            expense.Size = new Size(714, 442);
            expense.TabIndex = 3;
            // 
            // addexpense
            // 
            addexpense.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            addexpense.Location = new Point(812, 587);
            addexpense.Name = "addexpense";
            addexpense.Size = new Size(164, 29);
            addexpense.TabIndex = 4;
            addexpense.Text = "Add Expense";
            addexpense.UseVisualStyleBackColor = true;
            addexpense.Click += addexpense_Click;
            // 
            // updateexpense
            // 
            updateexpense.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            updateexpense.Location = new Point(1015, 587);
            updateexpense.Name = "updateexpense";
            updateexpense.Size = new Size(187, 29);
            updateexpense.TabIndex = 4;
            updateexpense.Text = "Update Expense";
            updateexpense.UseVisualStyleBackColor = true;
            updateexpense.Click += button2_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(1221, 587);
            button2.Name = "button2";
            button2.Size = new Size(142, 29);
            button2.TabIndex = 5;
            button2.Text = "Delete Expense";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click_1;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.Location = new Point(46, 587);
            button3.Name = "button3";
            button3.Size = new Size(151, 29);
            button3.TabIndex = 6;
            button3.Text = "Add Income";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.Location = new Point(237, 587);
            button4.Name = "button4";
            button4.Size = new Size(144, 29);
            button4.TabIndex = 7;
            button4.Text = "Update Income";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button5.Location = new Point(424, 587);
            button5.Name = "button5";
            button5.Size = new Size(144, 29);
            button5.TabIndex = 8;
            button5.Text = "Delete Income";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Location = new Point(216, 64);
            button6.Name = "button6";
            button6.Size = new Size(138, 29);
            button6.TabIndex = 9;
            button6.Text = "Filter by Date";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(520, 67);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(250, 27);
            dateTimePicker1.TabIndex = 10;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(424, 70);
            label1.Name = "label1";
            label1.Size = new Size(90, 23);
            label1.TabIndex = 11;
            label1.Text = "Start Date:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(803, 67);
            label2.Name = "label2";
            label2.Size = new Size(84, 23);
            label2.TabIndex = 11;
            label2.Text = "End Date:";
            label2.Click += label2_Click;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(909, 63);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(250, 27);
            dateTimePicker2.TabIndex = 10;
            dateTimePicker2.ValueChanged += dateTimePicker2_ValueChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(663, 647);
            label3.Name = "label3";
            label3.Size = new Size(100, 38);
            label3.TabIndex = 12;
            label3.Text = "Profit:";
            label3.Click += label3_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Showcard Gothic", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(27, 8);
            label6.Name = "label6";
            label6.Size = new Size(369, 35);
            label6.TabIndex = 2;
            label6.Text = "MALIK TRAVEL AND TOURS";
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Green;
            BackgroundImage = Properties.Resources.bgimg;
            ClientSize = new Size(1544, 701);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dateTimePicker2);
            Controls.Add(dateTimePicker1);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(updateexpense);
            Controls.Add(addexpense);
            Controls.Add(expense);
            Controls.Add(income);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Dashboard";
            Text = "Dashboard";
            Load += Dashboard_Load_Clean;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)income).EndInit();
            ((System.ComponentModel.ISupportInitialize)expense).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }



        #endregion

        private Panel panel1;
        private Button button1;
        private DataGridView income;
        private DataGridView expense;
        private Button addexpense;
        private Button updateexpense;
        private Button button2;
        private Microsoft.Data.SqlClient.SqlCommandBuilder sqlCommandBuilder1;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private DateTimePicker dateTimePicker1;
        private Label label1;
        private Label label2;
        private DateTimePicker dateTimePicker2;
        private Label label3;
        private Label label6;
    }
}