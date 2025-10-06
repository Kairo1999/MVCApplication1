using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace MVCApplication.Data
{
    /// <summary>
    /// EF Core používá tuto třídu, když nemá přístup ke konfiguraci z programu.cs
    /// </summary>
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                // cesta pro soubory projektu
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json") // načte soubor
                .Build(); // vytvoří konfiguraci

            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            //vrátí nový kontext připravený pro použití
            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
    

}
