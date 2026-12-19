

namespace Artemida
{
    internal static class ModuleExtensions
    {
        public static int CountOnline(
            this IEnumerable<StationModule> modules)
        {
            ArgumentNullException.ThrowIfNull(modules);

            int count = 0;

            foreach (StationModule module in modules)
            {
                if (module.IsOnline)
                    count++;
            }

            return count;
        }

        public static int CountOffline(
            this IEnumerable<StationModule> modules)
        {
            ArgumentNullException.ThrowIfNull(modules);

            int count = 0;

            foreach (StationModule module in modules)
            {
                if (!module.IsOnline)
                    count++;
            }

            return count;
        }

        public static StationModule? FindByName(
            this IEnumerable<StationModule> modules,
            string name)
        {
            ArgumentNullException.ThrowIfNull(modules);

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException(
                    "Название модуля не может быть пустым.",
                    nameof(name));

            foreach (StationModule module in modules)
            {
                if (string.Equals(
                    module.Name,
                    name,
                    StringComparison.Ordinal))
                {
                    return module;
                }
            }

            return null;
        }
    }
}
