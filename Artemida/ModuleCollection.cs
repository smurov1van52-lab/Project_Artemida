using System.Collections;

namespace Artemida
{
    internal class ModuleCollection : IEnumerable<StationModule>
    {
        private readonly List<StationModule> _stationModules;

        public int Count => _stationModules.Count;

        public ModuleCollection()
        {
            _stationModules = new List<StationModule>();
        }

        public void Add(StationModule module)
        {
            ArgumentNullException.ThrowIfNull(module, nameof(module));

            foreach (var m in _stationModules)
            {
                if (string.Equals(module.Name, m.Name, StringComparison.Ordinal))
                    throw new ArgumentException(
                        "Нельзя добавлять два модуля с одинаковым названием", nameof(module));
            }

            _stationModules.Add(module);
        }

        public StationModule[] ToArray() => _stationModules.ToArray();

        public IEnumerator<StationModule> GetEnumerator() => _stationModules.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
