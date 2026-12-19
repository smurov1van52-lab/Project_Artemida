

namespace Artemida
{
    internal class LaboratoryModule : StationModule
    {
        public override string Kind => "Laboratory";

        public LaboratoryModule(string name, ResourceBank resources)
            : base(name)
        {
            ArgumentNullException.ThrowIfNull(resources);

            _resources = resources;
        }

        private readonly ResourceBank _resources;

        public override int EnergyUse => 8;

        private const int ResearchPerDay = 3;

        public override void RunDay()
        {
            if (IsOnline)
            {
                _resources.ConsumeEnergy(EnergyUse);
                _resources.AddResearch(ResearchPerDay);
            }
        }
    }
}
