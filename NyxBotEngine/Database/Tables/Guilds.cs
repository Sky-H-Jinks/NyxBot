using Discord.WebSocket;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NyxBotEngine.Database.Tables
{
    public class Guild
    {
        public ulong DiscordGuildID { get; set; }
        public string? GuildName { get; set; }
        public ulong GuildOwnerID { get; set; }
        public DateTime BotJoinGuildDate { get; set; }
        public bool IsInGuild { get; set; }

        public Users GuildOwner { get; set; }
        public List<GuildUsers> Users { get; set; } = [];

        public static async Task<bool> AddOrUpdateGuildAsync(SocketGuild? guild, DiscordSocketClient? client, NyxDbContext? context)
        {
            ArgumentNullException.ThrowIfNull(guild, nameof(guild));
            ArgumentNullException.ThrowIfNull(context, nameof(context));
            ArgumentNullException.ThrowIfNull(client, nameof(client));

            bool changesMade = false;

            Guild? _guild = await context.Guilds.FindAsync(guild.Id);
            if (_guild == null)
            {
                SocketGuildUser self = guild.GetUser(client.CurrentUser.Id);

                await context.Guilds.AddAsync(new Guild()
                {
                    DiscordGuildID = guild.Id,
                    BotJoinGuildDate = self.JoinedAt?.UtcDateTime ?? DateTime.UtcNow,
                    GuildName = guild.Name,
                    GuildOwnerID = guild.OwnerId,
                    IsInGuild = true,
                });

                changesMade = true;
            }
            else
            {
                if (string.Compare(_guild.GuildName, guild.Name, StringComparison.Ordinal) != 0)
                {
                    _guild.GuildName = guild.Name;
                    changesMade = true;
                }

                // incase of guild ownership being transferred
                if (_guild.GuildOwnerID != guild.OwnerId)
                {
                    _guild.GuildOwnerID = guild.OwnerId;
                    changesMade = true;
                }
            }

            return changesMade;
        }
    }

    public class GuildConfiguration : IEntityTypeConfiguration<Guild>
    {
        public void Configure(EntityTypeBuilder<Guild> builder)
        {
            builder.ToTable(nameof(Guild));

            builder.HasKey(g => g.DiscordGuildID);

            builder.Property(g => g.DiscordGuildID)
                .HasConversion<long>()
                .ValueGeneratedNever();

            builder.Property(g => g.GuildName)
                .HasMaxLength(100); // Discord's server name max length

            builder.Property(g => g.GuildOwnerID)
                .HasConversion<long>();

            // GuildOwnerID -> Users.DiscordID
            // Users doesn't need a "GuildsOwned" collection unless you need to query that way
            builder.HasOne(g => g.GuildOwner)
                .WithMany()
                .HasForeignKey(g => g.GuildOwnerID)
                .HasPrincipalKey(u => u.DiscordID)
                .OnDelete(DeleteBehavior.Restrict); // Don't cascade-delete guilds if a user is removed
        }
    }
}
