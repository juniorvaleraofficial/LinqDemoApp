using LinqDemoApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace LinqDemoApp
{
    public class AppDbContext : DbContext
    {
        // Cambia el nombre del servidor según tu entorno.
        private const string ConnectionString =
            "Server=.\\SQLEXPRESS;Database=LinqDemoDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public DbSet<Producto> Productos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(ConnectionString);
            }
        }
    }
}