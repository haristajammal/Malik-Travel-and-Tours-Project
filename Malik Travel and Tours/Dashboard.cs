using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using System.Data.SqlClient;
namespace Malik_Travel_and_Tours
{
    public partial class Dashboard : Form
    {
        private DataTable expensesTable;
        private DataTable incomeTable;
        string connectionString = "server=localhost;user=root;password=Harishaziq99;database=travel_db;";


        public Dashboard()
        {
            InitializeComponent();
            InitializeTables();
            LoadTables();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            UserPage userPage = new UserPage();
            userPage.Show();
            this.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void InitializeTables()
        {

            expensesTable = new DataTable();
            expensesTable.Columns.Add("ID", typeof(int));
            expensesTable.Columns.Add("Expense", typeof(string));
            expensesTable.Columns.Add("Amount", typeof(int));
            expensesTable.Columns.Add("Date", typeof(DateTime));
            expensesTable.PrimaryKey = new DataColumn[] { expensesTable.Columns["ID"] };

            incomeTable = new DataTable();
            incomeTable.Columns.Add("ID", typeof(int));
            incomeTable.Columns.Add("Destination", typeof(string));
            incomeTable.Columns.Add("Amount", typeof(int));
            incomeTable.Columns.Add("Date", typeof(DateTime));
            incomeTable.PrimaryKey = new DataColumn[] { incomeTable.Columns["ID"] };
        }
        private void LoadTables()
        {
            expense.DataSource = expensesTable;
            income.DataSource = incomeTable;
        }

        private void Dashboard_Load_Clean(object sender, EventArgs e)
        {
            expense.DataSource = DatabaseHelper.ExecuteSelectQuery("SELECT * FROM expenses");
            income.DataSource = DatabaseHelper.ExecuteSelectQuery("SELECT * FROM income");
        }
        private void button2_Click(object sender, EventArgs e)
        {



            UpdateExpense updateForm = new UpdateExpense(expensesTable);
            updateForm.ShowDialog();
            RefreshExpensesGrid();
        }

        private void RefreshExpensesGrid()
        {
            expense.DataSource = DatabaseHelper.ExecuteSelectQuery("SELECT * FROM expenses");
        }
        private void addexpense_Click(object sender, EventArgs e)
        {
            var addForm = new AddExpense();
            addForm.FormClosed += (s, args) =>
            {


            };
            addForm.ShowDialog();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            DeleteExpense deleteForm = new DeleteExpense();
            deleteForm.ShowDialog(); // Show as modal
            RefreshExpensesGrid();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AddIncome addIncomeForm = new AddIncome();
            addIncomeForm.Show();
            this.Close(); //
        }

        private void button4_Click(object sender, EventArgs e)
        {
            UpdateIncome updateIncomeForm = new UpdateIncome();
            updateIncomeForm.Show();
            this.Close(); //
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DeleteIncome deleteIncomeForm = new DeleteIncome();
            deleteIncomeForm.Show();
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            DateTime start = dateTimePicker1.Value.Date;
            DateTime end = dateTimePicker2.Value.Date;

            // Load filtered expense and income
            DataTable filteredExpenses = DatabaseHelper.ExecuteSelectQuery(
                "SELECT * FROM expenses WHERE date BETWEEN @start AND @end",
                new MySql.Data.MySqlClient.MySqlParameter("@start", start),
                new MySql.Data.MySqlClient.MySqlParameter("@end", end));

            DataTable filteredIncome = DatabaseHelper.ExecuteSelectQuery(
                "SELECT * FROM income WHERE date BETWEEN @start AND @end",
                new MySql.Data.MySqlClient.MySqlParameter("@start", start),
                new MySql.Data.MySqlClient.MySqlParameter("@end", end));

            expense.DataSource = filteredExpenses;
            income.DataSource = filteredIncome;

            // Calculate profit
            int totalIncome = filteredIncome.AsEnumerable().Sum(row => row.Field<int>("Amount"));
            int totalExpense = filteredExpenses.AsEnumerable().Sum(row => row.Field<int>("Amount"));
            int profit = totalIncome - totalExpense;

            label3.Text = $"Profit: Rs. {profit}";
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
