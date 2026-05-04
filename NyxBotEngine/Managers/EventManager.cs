using Discord;
using Discord.Rest;
using Discord.WebSocket;
using Microsoft.EntityFrameworkCore;
using NyxBotEngine.Database;
using NyxBotEngine.Database.Tables;

namespace NyxBotEngine.Managers
{
    internal static class EventManager
    {
        private static readonly DiscordSocketClient _client = ServiceManager.GetService<DiscordSocketClient>();

        public static void SetupEvents()
        {
            _client.Ready += OnReady;
            _client.Disconnected += OnDisconnect;
            _client.Log += LogMessage;
            _client.UserJoined += UserJoined;
            _client.SlashCommandExecuted += SlashCommandExecuted;
            _client.Connected += OnConnected;
            _client.PollVoteAdded += PollVoteAdded;
            _client.PollVoteRemoved += PollVoteRemoved;
            _client.ReactionAdded += ReactionAdded;
            _client.ReactionRemoved += ReactionRemoved;
            _client.JoinedGuild += JoinedGuild;
            _client.LeftGuild += LeftGuild;
            _client.GuildAvailable += GuildAvailable;
        }

        static async Task OnReady()
        {
        }

        static async Task OnConnected()
        { 
        }

        static async Task GuildAvailable(SocketGuild guild)
        {
            var factory = ServiceManager.GetService<IDbContextFactory<NyxDbContext>>();
            await using var db = await factory.CreateDbContextAsync();

            ArgumentNullException.ThrowIfNull(db, nameof(db));

            bool changesMade = false;

            // Owner must exist in Users before Guild can be inserted
            var owner = guild.GetUser(guild.OwnerId);
            if(owner != null)
                changesMade = await Users.AddOrUpdateUserAsync(owner, db) || changesMade;

            changesMade = await Guild.AddOrUpdateGuildAsync(guild, _client, db) || changesMade;

            foreach (var _user in guild.Users)
            {
                try
                {
                    changesMade = await Users.AddOrUpdateUserAsync(_user, db) || changesMade;
                    changesMade = await GuildUsers.AddOrUpdateGuildUserAsync(guild, _user, db) || changesMade;
                }
                catch (Exception ex)
                {
                    LogManager.LogError($"Erorr when attempting to parse the user within {nameof(GuildAvailable)}", ex, (long)guild.Id, (long)_user.Id);
                    db.ChangeTracker.Clear();
                    continue;
                }
            }

            if (changesMade)
                await db.SaveChangesAsync();
        }

        static async Task OnDisconnect(Exception ex)
        { 
        }

        static async Task LogMessage(LogMessage log)
        {
            switch (log.Severity)
            {
                case LogSeverity.Debug:
                    LogManager.LogDebug(log.Message);
                    break;
                case LogSeverity.Verbose:
                    LogManager.LogVerbose(log.Message);
                    break;
                case LogSeverity.Info:
                    LogManager.LogInformation(log.Message);
                    break;
                case LogSeverity.Warning:
                    LogManager.LogWarning(log.Message);
                    break;
                case LogSeverity.Error:
                    LogManager.LogError(log.Message, log.Exception);
                    break;
                case LogSeverity.Critical:
                    LogManager.LogFatal(log.Message, log.Exception);
                    break;
            }
        }

        static async Task UserJoined(SocketGuildUser user)
        {
            var factory = ServiceManager.GetService<IDbContextFactory<NyxDbContext>>();
            await using var db = await factory.CreateDbContextAsync();

            ArgumentNullException.ThrowIfNull(db, nameof(db));

            bool changesMade = false;
            try
            {
                changesMade = await Users.AddOrUpdateUserAsync(user, db) || changesMade;
                changesMade = await GuildUsers.AddOrUpdateGuildUserAsync(user.Guild, user, db) || changesMade;
            }
            catch (Exception ex)
            {
                LogManager.LogError("Unable to add new user that joined", ex, (long)user.Guild.Id, (long)user.Id);
                db.ChangeTracker.Clear();
                return;
            }

            if (changesMade)
                await db.SaveChangesAsync();
        }

        static async Task SlashCommandExecuted(SocketSlashCommand command)
        {
            if (command.ContextType != InteractionContextType.Guild)
            {
                await command.RespondAsync("Please use commands within a Server");
                return;
            }
        }

        static async Task JoinedGuild(SocketGuild guild) => await GuildAvailable(guild);

        static async Task LeftGuild(SocketGuild guild)
        {
            var factory = ServiceManager.GetService<IDbContextFactory<NyxDbContext>>();
            await using var db = await factory.CreateDbContextAsync();

            ArgumentNullException.ThrowIfNull(db, nameof(db));

            var _guild = await db.Guilds.FindAsync((long)guild.Id);
            if (_guild != null)
            {
                _guild.IsInGuild = false;
                await db.SaveChangesAsync();
            }
        }

        static async Task PollVoteAdded(Cacheable<IUser, ulong> cacheable1, Cacheable<ISocketMessageChannel, IRestMessageChannel, IMessageChannel, ulong> cacheable2, Cacheable<IUserMessage, ulong> cacheable3, Cacheable<SocketGuild, RestGuild, IGuild, ulong>? nullable, ulong arg5)
        { 
        }

        private static async Task PollVoteRemoved(Cacheable<IUser, ulong> cacheable1, Cacheable<ISocketMessageChannel, IRestMessageChannel, IMessageChannel, ulong> cacheable2, Cacheable<IUserMessage, ulong> cacheable3, Cacheable<SocketGuild, RestGuild, IGuild, ulong>? nullable, ulong arg5)
        {
        }

        private static async Task ReactionAdded(Cacheable<IUserMessage, ulong> cacheable1, Cacheable<IMessageChannel, ulong> cacheable2, SocketReaction reaction)
        {
        }

        private static async Task ReactionRemoved(Cacheable<IUserMessage, ulong> cacheable1, Cacheable<IMessageChannel, ulong> cacheable2, SocketReaction reaction)
        {
        }
    }
}