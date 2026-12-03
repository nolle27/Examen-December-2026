using Microsoft.Data.Sqlite;
using System;

public class Webshop
{
    public static void Man(string[] args)
    {
        string connectionString = @"Data Source=C:\Users\moerm\Documents\APDA websites\Nieuwe map\sqlite-tools-win-x64-3510200\webshop.db";

        try
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();

            string createTableSql = @"CREATE TABLE IF NOT EXISTS products (
                                        id INTEGER PRIMARY KEY,
                                        name TEXT NOT NULL,
                                        category TEXT NOT NULL,
                                        price REAL
                                    )";
            using var createCommand = new SqliteCommand(createTableSql, connection);
            createCommand.ExecuteNonQuery();

            string insertSql = "INSERT INTO products (name, category, price) VALUES (@name, @category, @price)";
            using var insertCommand = new SqliteCommand(insertSql, connection);
            insertCommand.Parameters.AddWithValue("@name", "Gaming Mouse");
            insertCommand.Parameters.AddWithValue("@category", "Elektronica");
            insertCommand.Parameters.AddWithValue("@price", 49.99);
            insertCommand.ExecuteNonQuery();

            string updateSql = "UPDATE products SET price = @price WHERE id = @id";
            using var updateCommand = new SqliteCommand(updateSql, connection);
            updateCommand.Parameters.AddWithValue("@price", 39.99);
            updateCommand.Parameters.AddWithValue("@id", 1);
            updateCommand.ExecuteNonQuery();

            Console.WriteLine("Alle opdrachten zijn succesvol uitgevoerd.");
        }
        catch (SqliteException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}