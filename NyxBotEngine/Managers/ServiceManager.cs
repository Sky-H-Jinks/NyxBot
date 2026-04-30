using Microsoft.Extensions.DependencyInjection;

namespace NyxBotEngine.Managers
{
    internal static class ServiceManager
    {
        private static IServiceProvider? _serviceProvider;

        public static void SetProvider(IServiceCollection collection)
        {
            if (_serviceProvider == null)
            {
                _serviceProvider = collection.BuildServiceProvider();
                return;
            }

            // Prevents accidental overrides as should only be set once
            throw new InvalidOperationException($"{nameof(_serviceProvider)} is already set!");
        }

        public static T GetService<T>() where T : class => _serviceProvider?.GetService<T>()!;
    }
}
