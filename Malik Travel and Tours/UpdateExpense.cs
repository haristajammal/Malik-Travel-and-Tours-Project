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
    public partial class UpdateExpense : Form
    {
        private DataTable expensesTable;

        public UpdateExpense(DataTable table)
        {
            InitializeComponent();
            expensesTable = table;
        }
        private void UpdateExpense_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox2.Text, out int id))
            {
                MessageBox.Show("Please enter a valid ID.");
                return;
            }

            string expense = string.IsNullOrWhiteSpace(textBox3.Text) ? null : textBox3.Text;

            int? amount = null;
            if (int.TryParse(textBox4.Text, out int parsedAmount))
                amount = parsedAmount;

            DateTime? date = null;
            if (dateTimePicker1.Checked) 
                date = dateTimePicker1.Value;

            try
            {
                DatabaseHelper.UpdateExpense(id, expense, amount, date);
                MessageBox.Show("Expense updated successfully!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message);
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
