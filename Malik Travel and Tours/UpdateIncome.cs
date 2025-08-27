using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Malik_Travel_and_Tours
{
    public partial class UpdateIncome : Form
    {
        public UpdateIncome()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {


            if (!int.TryParse(textBox2.Text, out int id))
            {
                MessageBox.Show("Please enter a valid ID.");
                return;
            }

            string newDestination = textBox3.Text.Trim();
            string amountText = textBox4.Text.Trim();
            DateTime? newDate = dateTimePicker1.Checked ? dateTimePicker1.Value : (DateTime?)null;

            int? newAmount = null;
            if (!string.IsNullOrEmpty(amountText))
            {
                if (int.TryParse(amountText, out int parsedAmount))
                    newAmount = parsedAmount;
                else
                {
                    MessageBox.Show("Invalid amount entered.");
                    return;
                }
            }

            try
            {
                DatabaseHelper.UpdateIncome(id, newDestination, newAmount, newDate);
                MessageBox.Show("Income updated successfully!");
                this.Close();
                Dashboard dashboard = new Dashboard();
                dashboard.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating income: " + ex.Message);
            }
        }




        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void UpdateIncome_Load(object sender, EventArgs e)
        {

        }
    }
}