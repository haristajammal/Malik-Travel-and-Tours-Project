using System.Windows.Forms;

namespace Malik_Travel_and_Tours
{
    public partial class UserPage : Form
    {
        public UserPage()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Admin adminLogin = new Admin();
            adminLogin.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void booknow_Click(object sender, EventArgs e)
        {
            string pickup = textBox2.Text;
            string dropoff = textBox3.Text;
            string distance = textBox4.Text;
            string fare = textBox5.Text;
            string date = dateTimePicker1.Value.ToShortDateString();

            string message = $"Booking Request:\n" +
                             $"Pickup Point: {pickup}\n" +
                             $"Dropoff Point: {dropoff}\n" +
                             $"Distance: {distance}\n" +
                             $"Date: {date}";
            string encodedMessage = Uri.EscapeDataString(message);

            string url = $"https://wa.me/923205834030?text={encodedMessage}";

            System.Diagnostics.ProcessStartInfo psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            };
            System.Diagnostics.Process.Start(psi);
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void UserPage_Load(object sender, EventArgs e)
        {

        }
    }
}
