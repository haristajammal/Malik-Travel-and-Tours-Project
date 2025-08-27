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
    public partial class DeleteExpense : Form
    {
        public DeleteExpense()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (!int.TryParse(textBox2.Text, out int id))
            {
                MessageBox.Show("Please enter a valid ID.");
                return;
            }

            try
            {
                DatabaseHelper.DeleteExpense(id);
                MessageBox.Show("Expense deleted successfully!");
                this.Close(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete failed: " + ex.Message);
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
