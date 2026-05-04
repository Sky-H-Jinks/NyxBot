using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using NyxBotEngine.Managers;

namespace NyxBotEngine.Database
{
    internal class NyxDbContextFactory : IDesignTimeDbContextFactory<NyxDbContext>
    {
        public NyxDbContext CreateDbContext(string[] args)
        {
            Env.Load();

            var connStr = ConfigManager.GetConfigValue(ConfigManager.ConfigKeys.ck_ConnectionString);
            ArgumentNullException.ThrowIfNullOrEmpty(connStr, nameof(connStr));

            var optionsBuilder = new DbContextOptionsBuilder<NyxDbContext>();
            optionsBuilder.UseSqlServer(connStr);

            return new NyxDbContext(optionsBuilder.Options);
        }
    }
}