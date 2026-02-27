using System;
using Proyecto.Services;

class Program
{
    static void Main()
    {
        string dbPath = @"C:\Users\arcomus\Desktop\DAM\Desarrollo de interfaces\Avalonia\avalonia_biblioteca\DumpDb\test_db.db";
        Console.WriteLine("Creando db...");
        var service = new BibliotecaService(dbPath);
        
        var arts = service.ObtenerTodos();
        Console.WriteLine($"Arts: {arts.Count}");
        
        foreach (var a in arts) {
            var val = service.ObtenerValoraciones(a.Id!.Value);
            Console.WriteLine($" - {a.Titulo} -> {val.Count} valoraciones");
        }
    }
}
