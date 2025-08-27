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
    public partial class AddIncome : Form
    {
        public AddIncome()
        {
            InitializeComponent();
        }

        private void AddIncome_Load(object sender, EventArgs e)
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
            string destination = textBox2.Text;
            int amount;

            if (!int.TryParse(textBox3.Text, out amount))
            {
                MessageBox.Show("Please enter a valid number for amount.");
                return;
            }

            DateTime date = dateTimePicker1.Value;

            try
            {
                DatabaseHelper.AddIncome(destination, amount, date);
                MessageBox.Show("Income added successfully!");
                Dashboard dashboard = new Dashboard();
                dashboard.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding income: " + ex.Message);
            }
        }

    }
}

