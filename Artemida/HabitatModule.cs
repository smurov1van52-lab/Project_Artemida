

namespace Artemida
{
    internal class HabitatModule : StationModule
    {
        public override string Kind => "Habitat";

        public HabitatModule(string name, ResourceBank resources, int crewCount)
            : base(name)
        {
            ArgumentNullException.ThrowIfNull(resources);
            if (crewCount < 0 ) 
                throw new ArgumentOutOfRangeException(nameof(crewCount), 
                    "Количество экипажа не может быть отрицательным");

            _resources = resources;
            _crewCount = crewCount;
        }

        private readonly ResourceBank _resources;
        private readonly int _crewCount;

        public override int EnergyUse => 5;

        public override void RunDay()
        {
            if (IsOnline)
            {
                _resources.ConsumeEnergy(EnergyUse);
                _resources.ConsumeLifeSupport(2 * _crewCount, _crewCount);
            }
        }
    }
}
