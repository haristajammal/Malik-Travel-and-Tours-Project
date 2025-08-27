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
    public partial class DeleteIncome : Form
    {
        public DeleteIncome()
        {
            InitializeComponent();
        }

        private void DeleteIncome_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox2.Text, out int id))
            {
                MessageBox.Show("Please enter a valid numeric ID.");
                return;
            }

            try
            {
                DatabaseHelper.DeleteIncome(id);
                MessageBox.Show("Income record deleted successfully!");
                this.Close();
                Dashboard dashboard = new Dashboard();
                dashboard.Show();
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting income: " + ex.Message);
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Dashboard dash = new Dashboard();
            dash.Show();
            this.Close();
        }
    }
}
