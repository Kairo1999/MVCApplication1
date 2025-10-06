using Microsoft.EntityFrameworkCore;
using MVCApplication.Models;

namespace MVCApplication.Data
{
    public class ApplicationDbContext : DbContext 
    {
        //DBcontextOption obsahuje nastavení k SQL
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }

        public DbSet<User> Uzivatele { get; set; }
    }
}
