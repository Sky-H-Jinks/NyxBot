namespace NyxBotEngine.Managers
{
    public static class ConfigManager
    {
        public static class ConfigKeys
        {
            internal const string ck_DiscordToken = "discord_token";
            internal const string ck_ConnectionString = "db_conn_str";
        }

        internal static string? GetConfigValue(string key) => Environment.GetEnvironmentVariable(key);
    }
}
