using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Malik_Travel_and_Tours
{
    public partial class AddExpense : Form
    {
        private DataTable expensesTable;

        public AddExpense(DataTable table)
        {
            InitializeComponent();
            expensesTable = table;
        }


        public AddExpense()
        {
            InitializeComponent();
        }

        private void AddExpense_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string expense = textBox2.Text;
            int amount;
            bool isValidAmount = int.TryParse(textBox3.Text, out amount);
            DateTime date = dateTimePicker1.Value;

            if (!isValidAmount)
            {
                MessageBox.Show("Please enter a valid number for amount.");
                return;
            }

            try
            {
                DatabaseHelper.AddExpense(expense, amount, date);
                MessageBox.Show("Expense added successfully!");
                this.Close(); // Close the form after success
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding expense: " + ex.Message);
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Close();
        }
    }
}
