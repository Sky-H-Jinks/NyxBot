using Serilog;
using Serilog.Core;
using Serilog.Events;
using Serilog.Sinks.MSSqlServer;
using System.Collections.ObjectModel;
using System.Data;

namespace NyxBotEngine.Managers
{
    internal static class LogManager
    {
        private static readonly LoggingLevelSwitch _levelSwitch = new LoggingLevelSwitch(LogEventLevel.Information);
        public static bool IsDebugEnabled => _levelSwitch.MinimumLevel == LogEventLevel.Debug;

        public const string GuildIDColumn = "GuildID";
        public const string UserIDColumn = "UserID";
        public const string CommandNameColumn = "CommandName";
        public const string ChannelIDColumn = "ChannelID";

        public static void Initialize()
        {
            var connStr = ConfigManager.GetConfigValue(ConfigManager.ConfigKeys.ck_LogsConnectionString);

            ArgumentNullException.ThrowIfNullOrEmpty(connStr, nameof(connStr));

            var options = new ColumnOptions();
            options.Store.Remove(StandardColumn.Properties);
            options.Store.Remove(StandardColumn.MessageTemplate);

            options.AdditionalColumns = new Collection<SqlColumn>
            {
                new SqlColumn { ColumnName = GuildIDColumn,     DataType = SqlDbType.BigInt,    AllowNull = true },
                new SqlColumn { ColumnName = UserIDColumn,      DataType = SqlDbType.BigInt,    AllowNull = true },
                new SqlColumn { ColumnName = CommandNameColumn, DataType = SqlDbType.NVarChar,  DataLength = 100, AllowNull = true },
                new SqlColumn { ColumnName = ChannelIDColumn,   DataType = SqlDbType.BigInt,    AllowNull = true },
            };

            var sqlSinkOptions = new MSSqlServerSinkOptions()
            {
                TableName = "Logs",
                AutoCreateSqlDatabase = true,
                AutoCreateSqlTable = true,
            };

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.ControlledBy(_levelSwitch)
                .Enrich.FromLogContext()
                .WriteTo.Console()
                .WriteTo.MSSqlServer(
                    connectionString: connStr,
                    sinkOptions: sqlSinkOptions,
                    columnOptions: options
                )
                .CreateLogger();
        }

        public static void SetDebuggingLevel(bool enabled)
        {
            _levelSwitch.MinimumLevel = enabled ? LogEventLevel.Debug : LogEventLevel.Information;
            LogInformation($"Debug logging {(enabled ? "enabled" : "disabled")}");
        }

        public static void LogWarning(string message, long? guildId = null, long? userId = null, long? channelId = null, string? commandName = null, params object?[] args)
        {
            AddContext(guildId, userId, channelId, commandName)
                .Warning(message, args);
        }

        public static void LogDebug(string message, long? guildId = null, long? userId = null, long? channelId = null, string? commandName = null, params object?[] args)
        {
            AddContext(guildId, userId, channelId, commandName)
                .Debug(message, args);
        }

        public static void LogInformation(string message, long? guildId = null, long? userId = null, long? channelId = null, string? commandName = null, params object?[] args)
        {
            AddContext(guildId, userId, channelId, commandName)
                .Information(message, args);
        }

        public static void LogError(string message, Exception? ex = null, long? guildId = null, long? userId = null, long? channelId = null, string? commandName = null, params object?[] args)
        {
            AddContext(guildId, userId, channelId, commandName)
                .Error(ex, message, args);
        }

        public static void LogVerbose(string message, long? guildId = null, long? userId = null, long? channelId = null, string? commandName = null, params object?[] args)
        {
            AddContext(guildId, userId, channelId, commandName)
                .Verbose(message, args);
        }

        public static void LogFatal(string message, Exception? ex = null, long? guildId = null, long? userId = null, long? channelId = null, string? commandName = null, params object?[] args)
        {
            AddContext(guildId, userId, channelId, commandName)
                .Fatal(ex, message, args);
        }

        private static ILogger AddContext(long? guildId, long? userId, long? channelId, string? commandName)
        {
            var logger = Log.Logger;

            if (guildId.HasValue) 
                logger = logger.ForContext(GuildIDColumn, guildId.Value);

            if (userId.HasValue) 
                logger = logger.ForContext(UserIDColumn, userId.Value);

            if (channelId.HasValue) 
                logger = logger.ForContext(ChannelIDColumn, channelId.Value);

            if (!string.IsNullOrEmpty(commandName)) 
                logger = logger.ForContext(CommandNameColumn, commandName);

            return logger;
        }
    }
}
