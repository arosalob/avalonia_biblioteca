using System;
using Microsoft.Data.Sqlite;

class Program
{
    static void Main()
    {
        string dbPath = @"C:\Users\arcomus\Desktop\DAM\Desarrollo de interfaces\Avalonia\avalonia_biblioteca\Proyecto\bin\Debug\net8.0\biblioteca.db";
        using var conn = new SqliteConnection($"Data Source={dbPath}");
        conn.Open();

        using var cmd1 = conn.CreateCommand();
        cmd1.CommandText = "SELECT COUNT(*) FROM articulos";
        Console.WriteLine($"Total articles: {cmd1.ExecuteScalar()}");

        using var cmd2 = conn.CreateCommand();
        cmd2.CommandText = "SELECT COUNT(*) FROM valoraciones";
        Console.WriteLine($"Total valoraciones: {cmd2.ExecuteScalar()}");

        using var cmd3 = conn.CreateCommand();
        cmd3.CommandText = "SELECT * FROM valoraciones LIMIT 10";
        using var reader = cmd3.ExecuteReader();
        while(reader.Read()) {
            Console.WriteLine($"{reader[0]} | {reader[1]} | {reader[2]} | {reader[3]} | {reader[4]} | {reader[5]}");
        }
    }
}
