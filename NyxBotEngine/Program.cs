using Discord;
using Discord.WebSocket;
using DotNetEnv;
using Microsoft.Extensions.DependencyInjection;
using NyxBotEngine.Managers;

namespace NyxBotEngine
{
    internal class Program
    {
        internal static class ConfigKeys
        {
            internal const string ck_DiscordToken = "discord_token";
        }

        static string? GetConfigValue(string key) => Environment.GetEnvironmentVariable(key);

        static async Task Main()
        {
            Env.Load();
            SetupServices();

            var _client = ServiceManager.GetService<DiscordSocketClient>();

            _client = new DiscordSocketClient();
            _client.Log += Log;

            await _client.LoginAsync(TokenType.Bot, GetConfigValue(ConfigKeys.ck_DiscordToken));
            await _client.StartAsync();

            await Task.Delay(-1);
        }

        static void SetupServices()
        {
            ServiceCollection serviceCollection = new ServiceCollection();
            serviceCollection.AddSingleton(typeof(DiscordSocketClient));

            ServiceManager.SetProvider(serviceCollection);
        }

        static Task Log(LogMessage log)
        {
            Console.WriteLine(log.ToString());
            return Task.CompletedTask;
        }
    }
}