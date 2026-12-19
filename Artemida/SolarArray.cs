
namespace Artemida
{
    internal class SolarArray : StationModule
    {
        public override string Kind => "Solar";
        public int Panels { get; private set; }

        public SolarArray(string name, ResourceBank resources, int panels)
            : base(name)
        {
            ArgumentNullException.ThrowIfNull(resources);
            _resources = resources;
            if (panels <= 0)
                throw new ArgumentOutOfRangeException(nameof(panels), 
                    "Значение не может быть отрицательным");
            Panels = panels;
        }

        private readonly ResourceBank _resources;
        private const int DayEnergy = 15;

        public override void RunDay()
        {
            if (IsOnline)
                _resources.AddEnergy(DayEnergy);
        }
    }
}
