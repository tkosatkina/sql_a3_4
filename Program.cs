/**
 * Project:     Assignment 3_4 Part 1
 * Prepared by: Tatiana Kosatkina (8914510)
 * Course:      SENG3070 - Advanced SQL
 * Date:        December 02, 2026
 * 
 * Description: This project is a Console Application that connects to SQL Server 
 *              and allows users to search for products in the Northwind database.
 * 
 * References:  To complete this assignment I used Visualization Demo project from Week 11 course content,
 *              and an AI tool to help with debugging end error handling
 **/

using System;
using System.Data;
using Microsoft.Data.SqlClient;
using ConsoleTables;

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
                            AND (@Discontinued = 1 OR P.Discontinued = 0)
                        ORDER BY ProductID";

        while (true)
        {
            // Create a DataTables to hold the sales data
            DataTable Products = new DataTable();

            try
            {
                // Get filtering parameters from user
                decimal minPrice = getPriceInput("Enter minimum price: ");
                decimal maxPrice = getPriceInput("Enter maximum price: ");

                // Chaeck that max price is not less that the min price
                while (maxPrice < minPrice)
                {
                    Console.WriteLine("Maximum price cannot be less than minimum price.");
                    maxPrice = getPriceInput("Enter maximum price: ");
                }

                // Display available categories
                displayCategories(connectionString);

                int categoryId = getCategoryInput("Enter category ID (0 for all): ");

                bool discontinued = getDiscontinuedInput("Include discontinued products (Y/N): ");

                // Connect to SQL Server
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    // Create the SQL command
                    using SqlCommand command = new SqlCommand(query, connection);

                    // Add filtering parameters
                    command.Parameters.Add("@MinPrice", SqlDbType.Money).Value = minPrice;
                    command.Parameters.Add("@MaxPrice", SqlDbType.Money).Value = maxPrice;
                    command.Parameters.Add("@CategoryId", SqlDbType.Int).Value = categoryId;
                    command.Parameters.Add("@Discontinued", SqlDbType.Bit).Value = discontinued;

                    // Open database connection
                    connection.Open();

                    // Execute query and load data
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        Products.Load(reader);
                    }
                }

                // Display the retrieved information
                if (Products.Rows.Count == 0)
                {
                    Console.WriteLine("No products match the entered filters. Please try different parameters.\n");
                    continue;
                }

                displayData(Products);

                break;

            }
            catch (SqlException ex)
            {
                Console.WriteLine("Database error: " + ex.Message);
                break;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error: " + ex.Message);
                break;
            }
        }
    }

    // Function to retrieve and display categories
    static void displayCategories(string connectionStr)
    {
        DataTable Categories = new DataTable();

        string query = @"SELECT CategoryID, CategoryName
                        FROM Categories
                        ORDER BY CategoryID";

        // Connect to SQL Server
        using (SqlConnection connection = new SqlConnection(connectionStr))
        {
            // Create the SQL command
            using SqlCommand command = new SqlCommand(query, connection);

            // Open database connection
            connection.Open();

            // Execute query and load data
            using (SqlDataReader reader = command.ExecuteReader())
            {
                Categories.Load(reader);
            }
        }

        Console.WriteLine("\nAvailable categories:");
        Console.WriteLine("0 - All categories");

        foreach (DataRow row in Categories.Rows)
        {
            Console.WriteLine(
            row["CategoryID"] + " - " +
            row["CategoryName"]);
        }

        Console.WriteLine();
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
    // Function to display data in formated table
    static void displayData(DataTable Products)
    { 
        var table = new ConsoleTable("Product ID", "Product Name", "Category", "Unit Price", "Discontinued");

        foreach (DataRow row in Products.Rows)
        {
            table.AddRow(
                        row["ProductID"],
                        row["ProductName"],
                        row["CategoryName"],
                        Convert.ToDecimal(row["UnitPrice"]).ToString("F2"),
                        Convert.ToBoolean(row["Discontinued"]) ? "Yes" : "No"
                        );
        }

        table.Write();
    }
}
