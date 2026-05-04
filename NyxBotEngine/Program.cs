using Discord;
using Discord.WebSocket;
using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NyxBotEngine.Database;
using NyxBotEngine.Managers;

namespace NyxBotEngine
{
    internal class Program
    {
        static async Task Main()
        {
            Env.Load();
            LogManager.Initialize();
            SetupServices();

            var _client = ServiceManager.GetService<DiscordSocketClient>();

            EventManager.SetupEvents();

            await _client.LoginAsync(TokenType.Bot, ConfigManager.GetConfigValue(ConfigManager.ConfigKeys.ck_DiscordToken));
            await _client.StartAsync();

            await Task.Delay(-1);
        }

        static void SetupServices()
        {
            ServiceCollection serviceCollection = new ServiceCollection();
            serviceCollection.AddSingleton(new DiscordSocketClient(new DiscordSocketConfig()
            {
                GatewayIntents = GatewayIntents.All,
                AlwaysDownloadUsers = true,
            }));

            serviceCollection.AddDbContextFactory<NyxDbContext>(options =>
                options.UseSqlServer(ConfigManager.GetConfigValue(ConfigManager.ConfigKeys.ck_ConnectionString)));

            ServiceManager.SetProvider(serviceCollection);
        }
    }
}