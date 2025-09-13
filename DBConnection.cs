// DBConnection.cs
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using POS_Product;

namespace POS_SQLServer
{
    public static class DBConnection
    {
        public static SqlConnection DataCon { get; set; }

        public static void Connect(string serverName, string dbName)
        {
            string connectionString = $"Server={serverName};Database={dbName};Trusted_Connection=True;TrustServerCertificate=True;";
            DataCon = new SqlConnection(connectionString);
            DataCon.Open();
        }

        public static void Connect(string serverName, string dbName, string userName, string pass)
        {
            string connectionString = $"Server={serverName};Database={dbName};User Id={userName};Password={pass};TrustServerCertificate=True;";
            DataCon = new SqlConnection(connectionString);
            DataCon.Open();
        }

        public static List<Product> GetAllProducts()
        {
            List<Product> products = new List<Product>();
            string query = "SELECT * FROM tblProduct;";
            using (SqlCommand command = new SqlCommand(query, DataCon))
            {
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        // Only assign id if you use it, otherwise remove the variable
                        // int id = reader.GetInt32(0); // Not used, so removed

                        products.Add(new Product(
                            reader.GetInt32(0),
                            reader.GetString(1),
                            reader.GetSqlMoney(2).ToDouble(),
                            reader.GetInt32(3),
                            Image.FromStream(reader.GetStream(4)),
                            reader.GetInt32(5))
                        );
                    }
                }
            }
            return products;
        }


    }
}