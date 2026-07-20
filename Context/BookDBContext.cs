using Book_Management.Models;
using Microsoft.EntityFrameworkCore;

namespace Book_Management.Context
{
    public class BookDBContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var configBuilder = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json").Build();
            var configSection = configBuilder.GetSection("ConnectionStrings");
            var connectionString = configSection["SQLServerConnection"] ?? null;
            optionsBuilder.UseSqlServer(connectionString);
        }
        public DbSet<BookProduct> BookProduct { get; set; }
        public DbSet<Author> Author { get; set; }
    }
}
