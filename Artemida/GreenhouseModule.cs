

namespace Artemida
{
    internal class GreenhouseModule : StationModule
    {
        public override string Kind => "Greenhouse";

        public GreenhouseModule(string name, ResourceBank resources) 
            : base(name)
        {
            ArgumentNullException.ThrowIfNull(resources);

            _resources = resources;
        }

        private readonly ResourceBank _resources;

        public override int EnergyUse => 4;

        private const int FoodPerDay = 5;
        private const int OxygenPerDay = 3;

        public override void RunDay()
        {
            if (IsOnline)
            {
                _resources.ConsumeEnergy(EnergyUse);
                _resources.AddLifeSupport(OxygenPerDay, FoodPerDay);
            }
        }
    }
}
