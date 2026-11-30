using System;
using System.Data;
using Microsoft.Data.SqlClient;
class Program
{
    static void Main()
    {
        // Connection string
        string connectionString =
        @"Server=localhost;Database=Northwind;Trusted_Connection=True;TrustServerCertificate=True;";

        // Create a DataTables to hold the sales data
        DataTable Products = new DataTable();

        // SQL query
        string query = @"SELECT P.ProductID, P.ProductName, C.CategoryName, P.Discontinued
                        FROM Products P
                            JOIN Categories C
                            ON P.CategoryID = C.CategoryID
                        ORDER BY ProductID";

        try
        {
            // Connect to SQL Server
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Create the SQL command
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

                // Fill the DataTable with the results
                adapter.Fill(Products);
            }
            // Display the retrieved information
            foreach (DataRow row in Products.Rows)
            {
                Console.WriteLine(
                row["ProductID"] + " - " +
                row["ProductName"] + " - " +
                row["CategoryName"] + " - " +
                row["Discontinued"]);
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine("Database error: " + ex.Message);
        }
        catch (Exception ex)
        { 
            Console.WriteLine("Unexpected error: " + ex.StackTrace); 
        }
    }
}
