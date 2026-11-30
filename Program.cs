using System;
using System.Data;
using Azure;
using Microsoft.Data.SqlClient;
class Program
{
    static void Main()
    {
        // Connection string
        string connectionString = @"Server=localhost;Database=Northwind;Trusted_Connection=True;TrustServerCertificate=True;";

        // SQL query
        string query = @"SELECT P.ProductID, P.ProductName, C.CategoryName, P.UnitPrice, P.Discontinued
                        FROM Products P
                            JOIN Categories C
                            ON P.CategoryID = C.CategoryID
                        WHERE P.UnitPrice BETWEEN @MinPrice AND @MaxPrice
                            AND (@CategoryId = 0 OR P.CategoryID = @CategoryId)
                            AND P.Discontinued = @Discontinued
                        ORDER BY ProductID";

        while (true)
        {
            // Create a DataTables to hold the sales data
            DataTable Products = new DataTable();

            // Get filtering parameters from user
            decimal minPrice = getPriceInput("Enter minimum price: ");
            decimal maxPrice = getPriceInput("Enter maximum price: ");

            // Chaeck that max price is not less that the min price
            while (maxPrice < minPrice)
            {
                Console.WriteLine("Maximum price cannot be less than minimum price.");
                maxPrice = getPriceInput("Enter maximum price: ");
            }

            int categoryId = getCategoryInput("Enter category ID (0 for all): ");

            bool discontinued = getDiscontinuedInput("Discontinued (Y/N): ");

            try
            {
                // Connect to SQL Server
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    // Create the SQL command
                    SqlCommand command = new SqlCommand(query, connection);

                    // Add filtering parameters
                    command.Parameters.Add("@MinPrice", SqlDbType.Money).Value = minPrice;
                    command.Parameters.Add("@MaxPrice", SqlDbType.Money).Value = maxPrice;
                    command.Parameters.Add("@CategoryId", SqlDbType.Int).Value = categoryId;
                    command.Parameters.Add("@Discontinued", SqlDbType.Bit).Value = discontinued;

                    // Create SQL adapter and fill datatable with the results
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(Products);
                }

                // Display the retrieved information
                if (Products.Rows.Count == 0)
                {
                    Console.WriteLine("No products match the entered filters. Please try different parameters.\n");
                    continue;
                }

                foreach (DataRow row in Products.Rows)
                {
                    Console.WriteLine(
                    row["ProductID"] + " - " +
                    row["ProductName"] + " - " +
                    row["CategoryName"] + " - " +
                    row["UnitPrice"] + " - " +
                    row["Discontinued"]);
                }

                Console.WriteLine("Total number of products found: " + Products.Rows.Count);

                break;

            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database error: " + ex.Message);
                break;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error: " + ex.StackTrace);
                break;
            }
        }
    }

    // Function to get and validate price as decimal value from user
    static decimal getPriceInput(string filter)
    {
        while (true)
        {
            Console.WriteLine(filter);

            // Validate the input
            if (decimal.TryParse(Console.ReadLine(), out decimal response) && response >= 0)
            {
                return response;
            }

            Console.WriteLine("Invalid input. Please enter a numeric value.");
        }
    }

    // Function to get and validate category ID as a whole number
    static int getCategoryInput(string filter)
    {
        while(true)
        {
            Console.WriteLine(filter);

            // Validate the input
            if (int.TryParse(Console.ReadLine(), out int response) && response >= 0 && response <= 8)
            {
                return response;
            }
 
            Console.WriteLine("Invalid input. Please enter a category ID from 0 to 8.");
        }
    }

    // Function to get and validate discontinued status
    static bool getDiscontinuedInput(string filter)
    {
        while (true)
        {
            Console.WriteLine(filter);
            string? response = Console.ReadLine()?.Trim().ToUpper();

            // Validate the input
            if(response == "Y")
            {
                return true;
            } else if(response == "N")
            {
                return false;
            }

            Console.WriteLine("Invalid input. Please enter Y or N.");
        }
    }
}
