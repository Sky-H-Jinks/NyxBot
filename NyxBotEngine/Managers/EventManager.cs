using Discord;
using Discord.Rest;
using Discord.WebSocket;

namespace NyxBotEngine.Managers
{
    internal static class EventManager
    {
        public static void SetupEvents()
        {
            var client = ServiceManager.GetService<DiscordSocketClient>();
            client.Ready += OnReady;
            client.Disconnected += OnDisconnect;
            client.Log += LogMessage;
            client.UserJoined += UserJoined;
            client.SlashCommandExecuted += SlashCommandExecuted;
            client.Connected += OnConnected;
            client.PollVoteAdded += PollVoteAdded;
            client.PollVoteRemoved += PollVoteRemoved;
            client.ReactionAdded += ReactionAdded;
            client.ReactionRemoved += ReactionRemoved;
        }

        static async Task OnReady()
        {   
        }

        static async Task OnConnected()
        { 
        }

        static async Task OnDisconnect(Exception ex)
        { 
        }

        static async Task LogMessage(LogMessage log)
        {
        }

        static async Task UserJoined(SocketGuildUser user)
        { 
        }

        static async Task SlashCommandExecuted(SocketSlashCommand command)
        { 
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
