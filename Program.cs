using System;
using Microsoft.Data.SqlClient;

namespace CsharpVS
{
    class Program
    {
        static string connectionString =
            "Server=localhost;Database=ShopDB;Trusted_Connection=True;TrustServerCertificate=True;";

        static void Main()
        {
            // Database aur tables create karein
            CreateDatabase();
            CreateTables();

            while (true)
            {
                Console.WriteLine("\n===== CATEGORY MENU =====");
                Console.WriteLine("1. Category Add karein");
                Console.WriteLine("2. Categories Dekhein");
                Console.WriteLine("3. Category Update karein");
                Console.WriteLine("4. Category Delete karein");
                Console.WriteLine("5. Product Add karein");
                Console.WriteLine("6. Products Dekhein");
                Console.WriteLine("0. Exit");
                Console.Write("Option chunein: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddCategory();
                        break;
                    case "2": ViewCategories();
                        break;
                    case "3": UpdateCategory();
                        break;
                    case "4": DeleteCategory();
                        break;
                    case "5": AddProduct();
                        break;
                    case "6": ViewProducts();
                        break;
                    case "0": return;
                    default: Console.WriteLine("Ghalat option!");
                        break;
                }
            }
        }

        static void AddCategory()
        {
            Console.Write("Category ka naam: ");
            string name = Console.ReadLine();

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand(
                "INSERT INTO Categories (CategoryName) VALUES (@name)", conn);
            cmd.Parameters.AddWithValue("@name", name);

            conn.Open();
            cmd.ExecuteNonQuery();
            Console.WriteLine("Category add ho gayi!");
        }

        static void ViewCategories()
        {
            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("SELECT * FROM Categories", conn);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();

            Console.WriteLine("\n╔════════════════════════════════╗");
            Console.WriteLine("║     📂 ALL CATEGORIES          ║");
            Console.WriteLine("╠════╦════════════════════════════╣");
            Console.WriteLine("║ ID ║ Category Name              ║");
            Console.WriteLine("╠════╬════════════════════════════╣");

            bool hasData = false;
            while (reader.Read())
            {
                hasData = true;
                int id = (int)reader["CategoryId"];
                string name = reader["CategoryName"].ToString();
                Console.WriteLine($"║ {id:D2} ║ {name,-28} ║");
            }

            if (!hasData)
            {
                Console.WriteLine("║ -- ║ Koi category nahi hai !     ║");
            }

            Console.WriteLine("╚════╩════════════════════════════╝");
        }

        static void UpdateCategory()
        {
            Console.Write("Category ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Naya naam: ");
            string name = Console.ReadLine();

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand(
                "UPDATE Categories SET CategoryName = @name WHERE CategoryId = @id", conn);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@id", id);

            conn.Open();
            int rows = cmd.ExecuteNonQuery();
            Console.WriteLine(rows > 0 ? "Category update ho gayi!" : "Ye ID nahi mili.");
        }

        static void DeleteCategory()
        {
            Console.Write("Category ID: ");
            int id = int.Parse(Console.ReadLine());

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand(
                "DELETE FROM Categories WHERE CategoryId = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);

            conn.Open();
            try
            {
                int rows = cmd.ExecuteNonQuery();
                Console.WriteLine(rows > 0 ? "Category delete ho gayi!" : "Ye ID nahi mili.");
            }
            catch (SqlException)
            {
                Console.WriteLine("Is category mein products hain, pehle unhe delete karein.");
            }
        }

        static void AddProduct()
        {
            Console.Write("Product ka naam: ");
            string name = Console.ReadLine();
            Console.Write("Price: ");
            decimal price = decimal.Parse(Console.ReadLine());
            Console.Write("Category ID: ");
            int categoryId = int.Parse(Console.ReadLine());

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand(
                "INSERT INTO Products (ProductName, Price, CategoryId) VALUES (@name, @price, @cid)", conn);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.Parameters.AddWithValue("@cid", categoryId);

            conn.Open();
            cmd.ExecuteNonQuery();
            Console.WriteLine("Product add ho gaya!");
        }

        static void ViewProducts()
        {
            string query = @"SELECT p.ProductId, p.ProductName, p.Price, c.CategoryName
                             FROM Products p
                             JOIN Categories c ON p.CategoryId = c.CategoryId";

            using SqlConnection conn = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();

            Console.WriteLine("\n╔════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║               🛒 ALL PRODUCTS                                  ║");
            Console.WriteLine("╠════╦═══════════════════╦════════╦════════════════════════════╣");
            Console.WriteLine("║ ID ║ Product Name      ║ Price  ║ Category                   ║");
            Console.WriteLine("╠════╬═══════════════════╬════════╬════════════════════════════╣");

            bool hasData = false;
            while (reader.Read())
            {
                hasData = true;
                int id = (int)reader["ProductId"];
                string productName = reader["ProductName"].ToString();
                decimal price = (decimal)reader["Price"];
                string category = reader["CategoryName"].ToString();

                Console.WriteLine($"║ {id:D2} ║ {productName,-17} ║ {price:C2,-6} ║ {category,-28} ║");
            }

            if (!hasData)
            {
                Console.WriteLine("║ -- ║ Koi product nahi hai !                                            ║");
            }

            Console.WriteLine("╚════╩═══════════════════╩════════╩════════════════════════════╝");
        }

        static void CreateDatabase()
        {
            try
            {
                string masterConnection = "Server=localhost;Trusted_Connection=True;TrustServerCertificate=True;";

                using (SqlConnection conn = new SqlConnection(masterConnection))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'ShopDB') CREATE DATABASE ShopDB", conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                Console.WriteLine("✓ Database ready hai!");
            }
            catch
            {
                Console.WriteLine("Database create karte waqt error aya.");
            }
        }

        static void CreateTables()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Categories table
                    string categoriesTable = @"
                        IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Categories')
                        CREATE TABLE Categories (
                            CategoryId INT PRIMARY KEY IDENTITY(1,1),
                            CategoryName VARCHAR(100) NOT NULL
                        )";

                    using (SqlCommand cmd = new SqlCommand(categoriesTable, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // Products table
                    string productsTable = @"
                        IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Products')
                        CREATE TABLE Products (
                            ProductId INT PRIMARY KEY IDENTITY(1,1),
                            ProductName VARCHAR(100) NOT NULL,
                            Price DECIMAL(10,2) NOT NULL,
                            CategoryId INT NOT NULL,
                            FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId)
                        )";

                    using (SqlCommand cmd = new SqlCommand(productsTable, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                Console.WriteLine("✓ Tables ready hain!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Tables create karte waqt error: {ex.Message}");
            }
        }
    }
}
