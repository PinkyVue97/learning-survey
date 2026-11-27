using Microsoft.EntityFrameworkCore;
using Http01StartingSetup.Api.Models;

/* All'interno della cartella Data conterranno le classi C# che si occupano dell'accesso ai dati, come ad esempio la classe AppDbContext.cs */

namespace Http01StartingSetup.Api.Data
{
    /* AppDbContext.cs è la classe C# che eredita dalla classe DbContext fornita da Entity Framework Core */
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Survey> Surveys { get; set; }
    }
}
