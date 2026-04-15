using Microsoft.EntityFrameworkCore;
using Prototipo.Models;

namespace Prototipo.DB_conntext
{
    public class AppDbContext : DbContext
    {
        public DbSet<UsuarioModel> Usuario { get; set; } // tabla en singular porque así está en MySQL

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString = "server=127.0.0.1;port=3306;database=jyp1;user=root;password=";
            optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
        }
    }
}


