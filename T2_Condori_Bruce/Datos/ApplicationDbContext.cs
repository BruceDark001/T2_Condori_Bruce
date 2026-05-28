using Microsoft.EntityFrameworkCore;
using T2_Condori_Bruce.Models;

namespace T2_Condori_Bruce.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Distribuidor> Distribuidor { get; set; }
    }
}