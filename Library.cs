using Microsoft.Data.Sqlite;
using System;

public class Library
{
    public static void Main(string[] args)
    {
        try
        {
            using var connection = new SqliteConnection(@"Data Source=C:\Users\moerm\Documents\APDA websites\Nieuwe map\sqlite-tools-win-x64-3510200\library.db");
            connection.Open();

            string createTableSql = @"CREATE TABLE IF NOT EXISTS books (
                                        id INTEGER PRIMARY KEY,
                                        title TEXT NOT NULL,
                                        author TEXT NOT NULL,
                                        price REAL
                                    )";
            using var createCommand = new SqliteCommand(createTableSql, connection);
            createCommand.ExecuteNonQuery();

            string insertSql = "INSERT INTO books (title, author, price) VALUES (@title, @author, @price)";
            using var insertCommand = new SqliteCommand(insertSql, connection);
            insertCommand.Parameters.AddWithValue("@title", "Harry Potter");
            insertCommand.Parameters.AddWithValue("@author", "J.K. Rowling");
            insertCommand.Parameters.AddWithValue("@price", 19.99);
            insertCommand.ExecuteNonQuery();

            string updateSql = "UPDATE books SET price = @price WHERE id = @id";
            using var updateCommand = new SqliteCommand(updateSql, connection);
            updateCommand.Parameters.AddWithValue("@price", 24.99);
            updateCommand.Parameters.AddWithValue("@id", 1);
            updateCommand.ExecuteNonQuery();

            
            int rowsUpdated = updateCommand.ExecuteNonQuery();
            Console.WriteLine($"{rowsUpdated} rij bijgewerkt.");
        }
        catch (SqliteException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}