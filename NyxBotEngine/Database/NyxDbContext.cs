using Microsoft.EntityFrameworkCore;
using NyxBotEngine.Database.Tables;
using System.Reflection;

namespace NyxBotEngine.Database
{
    public class NyxDbContext : DbContext
    {
        public DbSet<Guild> Guilds { get; set; }
        public DbSet<GuildUsers> GuildUsers { get; set; }
        public DbSet<Users> Users { get; set; }

        public NyxDbContext(DbContextOptions<NyxDbContext> options) : base(options)
        { 
        
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}