using Discord.WebSocket;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NyxBotEngine.Database.Tables
{
    public class GuildUsers
    {
        public ulong UserID { get; set; }   // FK -> Users.DiscordID, part of composite PK
        public ulong GuildID { get; set; }  // FK -> Guild.DiscordGuildID, part of composite PK
        public DateTime? JoinedGuildDate { get; set; }
        public string? GuildNickname { get; set; }

        public Guild Guild { get; set; }
        public Users User { get; set; }

        public static async Task<bool> AddOrUpdateGuildUserAsync(SocketGuild? guild, SocketGuildUser? user, NyxDbContext? context)
        {
            ArgumentNullException.ThrowIfNull(guild, nameof(guild));
            ArgumentNullException.ThrowIfNull(user, nameof(user));
            ArgumentNullException.ThrowIfNull(context, nameof(context));

            bool changesMade = false;

            GuildUsers? _user = await context.GuildUsers.FindAsync(user.Id, user.Guild.Id);
            if (_user == null)
            {
                await context.GuildUsers.AddAsync(new GuildUsers()
                {
                    JoinedGuildDate = user.JoinedAt?.UtcDateTime ?? DateTime.UtcNow,
                    GuildID = guild.Id,
                    GuildNickname = user.Nickname,
                    UserID = user.Id,
                });

                changesMade = true;
            }
            else
            {
                if (string.Compare(user.Nickname, _user.GuildNickname, StringComparison.Ordinal) != 0)
                {
                    _user.GuildNickname = user.Nickname;

                    changesMade = true;
                }
            }

            return changesMade;
        }
    }

    public class GuildUsersConfiguration : IEntityTypeConfiguration<GuildUsers>
    {
        public void Configure(EntityTypeBuilder<GuildUsers> builder)
        {
            builder.ToTable(nameof(GuildUsers));

            // Composite PK
            builder.HasKey(gu => new { gu.UserID, gu.GuildID });

            builder.Property(gu => gu.UserID)
                .HasConversion<long>();

            builder.Property(gu => gu.GuildID)
                .HasConversion<long>();

            builder.Property(gu => gu.GuildNickname)
                .HasMaxLength(32); // Discord's nickname max length

            // UserID -> Users.DiscordID
            builder.HasOne(gu => gu.User)
                .WithMany(u => u.GuildsInsideOf)
                .HasForeignKey(gu => gu.UserID)
                .HasPrincipalKey(u => u.DiscordID)
                .OnDelete(DeleteBehavior.Cascade);

            // GuildID -> Guild.DiscordGuildID
            builder.HasOne(gu => gu.Guild)
                .WithMany(g => g.Users)
                .HasForeignKey(gu => gu.GuildID)
                .HasPrincipalKey(g => g.DiscordGuildID)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
