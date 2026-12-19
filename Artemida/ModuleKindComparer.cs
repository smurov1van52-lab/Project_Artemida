

namespace Artemida
{
    internal sealed class ModuleKindComparer : IComparer<StationModule>
    {
        public int Compare(StationModule? x, StationModule? y)
        {
            if (ReferenceEquals(x, y))
                return 0;

            if (x is null)
                return -1;

            if (y is null)
                return 1;

            int kindComparison = string.Compare(
                x.Kind,
                y.Kind,
                StringComparison.Ordinal);

            if (kindComparison != 0)
                return kindComparison;

            return string.Compare(
                x.Name,
                y.Name,
                StringComparison.Ordinal);
        }
    }
}
