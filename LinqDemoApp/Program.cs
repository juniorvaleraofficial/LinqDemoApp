using LinqDemoApp;
using LinqDemoApp.Models;
using System;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== DEMO LINQ + SQL Server ===\n");

        using var context = new AppDbContext();

        // Verificar conexión rápida
        Console.WriteLine("Productos en la base de datos:");
        foreach (var p in context.Productos)
        {
            Console.WriteLine($"#{p.Id} - {p.Nombre} ({p.Categoria}) - {p.Precio} - En stock: {p.EnStock}");
        }

        Console.WriteLine("\n--- EJEMPLOS LINQ ---\n");

        // 1) Expositor 1 – Filtro sencillo (Where)
        Console.WriteLine("1) Productos más caros de 5,000 (Where):");
        var caros = context.Productos
            .Where(p => p.Precio > 5000);

        foreach (var p in caros)
        {
            Console.WriteLine($"{p.Nombre} - {p.Precio}");
        }

        // 2) Expositor 2 – Select + OrderBy
        Console.WriteLine("\n2) Nombres de productos ordenados por precio (Select + OrderBy):");
        var nombresOrdenados = context.Productos
            .OrderBy(p => p.Precio)
            .Select(p => new { p.Nombre, p.Precio });

        foreach (var item in nombresOrdenados)
        {
            Console.WriteLine($"{item.Nombre} - {item.Precio}");
        }

        // 3) Expositor 3 – GroupBy + ejecución diferida
        Console.WriteLine("\n3) Productos agrupados por categoría (GroupBy):");

        var gruposPorCategoria = context.Productos
            .GroupBy(p => p.Categoria);

        // Aquí recién se ejecuta cuando recorremos los grupos
        foreach (var grupo in gruposPorCategoria)
        {
            Console.WriteLine($"\nCategoría: {grupo.Key}");

            foreach (var prod in grupo)
            {
                Console.WriteLine($"   - {prod.Nombre} ({prod.Precio})");
            }
        }

        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}