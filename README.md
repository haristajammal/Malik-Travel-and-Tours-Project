# Malik Travel and Tours 🚗✈️

**Malik Travel and Tours** is a vehicle service that provides trusted travel services including summer trips, pick and drop services, and special bookings. This project is made using **C#** and **MySQL**. Users can enter details to book a vehicle, and the admin can track expenses and incomes through the admin portal.

---

## 🛠 Tech Stack

- 💻 **C# (.NET Core / .NET Framework)**
- 🗃 **MySQL** (via MySQL Connector/NET)
- 📐 Windows Forms / WPF / ASP.NET (UI choice)
- 🔐 Secure connection using parameterized queries

---

## 🚀 Getting Started

### 1. Clone the Repo

```bash
git clone https://github.com/yourusername/malik-travel-system.git
2. MySQL Setup
Install MySQL Server (5.7+ recommended)

Create the database:

sql
Copy code
CREATE DATABASE malik_travel_db;
Import the schema:

bash
Copy code
mysql -u root -p malik_travel_db < schema.sql
3. Configure DB Connection in C#
Update your connection string in App.config or appsettings.json:

json
Copy code
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=malik_travel_db;Uid=root;Pwd=yourpassword;"
}
4. Install MySQL Connector
Use NuGet Package Manager:

bash
Copy code
Install-Package MySql.Data
💻 Sample DB Connection in C#
csharp
Copy code
using MySql.Data.MySqlClient;

string connStr = "server=localhost;user=root;database=malik_travel_db;password=yourpassword;";
using (MySqlConnection conn = new MySqlConnection(connStr))
{
    conn.Open();
    string sql = "SELECT * FROM customers";
    MySqlCommand cmd = new MySqlCommand(sql, conn);
    MySqlDataReader rdr = cmd.ExecuteReader();
    while (rdr.Read())
    {
        Console.WriteLine($"{rdr["name"]} - {rdr["email"]}");
    }
    rdr.Close();
}
 📦 Features
🚗 Vehicle booking (user form)

📅 Summer trip and custom travel management

📈 Admin panel to manage bookings, income, and expenses

🔐 Secure database access using parameterized queries

📧 Contact
haris8306827@gmail.com


