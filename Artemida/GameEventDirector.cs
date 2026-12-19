

namespace Artemida
{
    internal class GameEventDirector
    {
        private readonly Random _random;

        public GameEventDirector(int seed)
        {
            _random = new Random(seed);
        }

        public string GenerateEvent(ResourceBank resource)
        {
            ArgumentNullException.ThrowIfNull(resource);

            var choice = _random.Next(0, 5);

            switch (choice)
            {
                case 0: ApplyEvent(choice, resource); return "Спокойный день";
                case 1: ApplyEvent(choice, resource); return "Утечка кислорода";
                case 2: ApplyEvent(choice, resource); return "Метеоритный дождь";
                case 3: ApplyEvent(choice, resource); return "Пополнение запасов";
                case 4: ApplyEvent(choice, resource); return "Научная находка";
                default: throw new ArgumentException("Неверное значение");
            }
        }

        public void ApplyEvent(int eventNum, ResourceBank resource)
        {
            ArgumentNullException.ThrowIfNull(resource);
            switch (eventNum)
            {
                case 0: break;
                case 1: resource.ConsumeOxygen(8); break;
                case 2: resource.ConsumeEnergy(10); break;
                case 3: resource.AddLifeSupport(10, 10); break;
                case 4: resource.AddResearch(5); break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(eventNum));
            }
        }
    }
}
