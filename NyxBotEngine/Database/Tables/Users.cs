using Discord.WebSocket;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace NyxBotEngine.Database.Tables
{
    public class Users
    {
        public ulong DiscordID { get; set; }
        public string? PublicUsername { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastUpdatedAt { get; set; }

        public List<GuildUsers> GuildsInsideOf { get; set; } = [];

        internal static async Task<bool> AddOrUpdateUserAsync(SocketGuild? guild, SocketGuildUser? user, NyxDbContext? context)
        {
            ArgumentNullException.ThrowIfNull(guild, nameof(guild));
            ArgumentNullException.ThrowIfNull(user, nameof(user));
            ArgumentNullException.ThrowIfNull(context, nameof(context));

            bool changesMade = false;

            Users? _user = await context.Users.FindAsync(user.Id);
            if (_user == null)
            {
                await context.Users.AddAsync(new Users()
                {
                    DiscordID = user.Id,
                    PublicUsername = user.Username,
                    CreatedAt = DateTime.UtcNow,
                    LastUpdatedAt = DateTime.UtcNow,
                });

                changesMade = true;
            }
            else
            {
                if (string.Compare(_user.PublicUsername, user.Username, StringComparison.Ordinal) != 0)
                {
                    _user.PublicUsername = user.Username;
                    _user.LastUpdatedAt = DateTime.UtcNow;

                    changesMade = true;
                }
            }

            return changesMade;
        }
    }

    public class UsersConfiguration : IEntityTypeConfiguration<Users>
    {
        public void Configure(EntityTypeBuilder<Users> builder)
        {
            builder.ToTable(nameof(Users));

            builder.HasKey(u => u.DiscordID);

            builder.Property(u => u.DiscordID)
                .HasConversion<long>() // ulong -> bigint in SQL Server
                .ValueGeneratedNever();

            builder.Property(u => u.PublicUsername)
                .HasMaxLength(32); // Discord's current username max length

            builder.Property(u => u.CreatedAt)
                .IsRequired();

            builder.Property(u => u.LastUpdatedAt)
                .IsRequired();
        }
    }
}