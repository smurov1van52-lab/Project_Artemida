

namespace Artemida
{
    internal class ResourceBank
    {
        private const int MaxEnergy = 200;
        private const int MaxOxygen = 150;
        private const int MaxFood = 150;
        private const int MaxResearch = 100;

        public int Energy { get; private set; }
        public int Oxygen { get; private set; }
        public int Food { get; private set; }
        public int Research { get; private set; }

        public ResourceBank(int energy, int oxygen, int food, int research)
        {
            if (energy < 0 || energy > MaxEnergy)
                throw new ArgumentOutOfRangeException(nameof(energy), 
                    "Недопустимое значение");
            if (oxygen < 0 || oxygen > MaxOxygen)
                throw new ArgumentOutOfRangeException(nameof(oxygen),
                    "Недопустимое значение");
            if (food < 0 || food > MaxFood)
                throw new ArgumentOutOfRangeException(nameof(food),
                    "Недопустимое значение");
            if (research < 0 || research > MaxResearch)
                throw new ArgumentOutOfRangeException(nameof(research),
                    "Недопустимое значение");

            Energy = energy;
            Oxygen = oxygen;
            Food = food;
            Research = research;
        }

        public void AddEnergy(int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), 
                    "Нельзя добавлять отрицательное значение энергии");

            Energy = Math.Min(Energy + amount, MaxEnergy);
        }

        public void ConsumeEnergy(int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount),
                    "Нельзя расходовать отрицательное значение энергии");
            if (amount > Energy)
                throw new InvalidOperationException("Значение превышает возможности");

            Energy -= amount;
        }

        public void ConsumeLifeSupport(int oxygen, int food)
        {
            if (oxygen < 0)
                throw new ArgumentOutOfRangeException(nameof(oxygen), 
                    "Нельзя расходовать отрицательное значение кислорода");
            if (food < 0)
                throw new ArgumentOutOfRangeException(nameof(food),
                    "Нельзя расходовать отрицательное значение еды");
            if (oxygen > Oxygen || food > Food)
                throw new InvalidOperationException("Значение превышает возможности");
            
            Oxygen -= oxygen;
            Food -= food;
        }

        public void AddLifeSupport(int oxygen, int food)
        {
            if (oxygen < 0)
                throw new ArgumentOutOfRangeException(nameof(oxygen),
                    "Нельзя добавлять отрицательные значения кислорода");
            if (food < 0)
                throw new ArgumentOutOfRangeException(nameof(food),
                    "Нельзя добавлять отрицательные значения еды");

            Oxygen = Math.Min(Oxygen + oxygen, MaxOxygen);
            Food = Math.Min(Food + food, MaxFood);
        }

        public void ConsumeOxygen(int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount),
                    "Нельзя расходовать отрицательное значение кислорода");
            if (amount > Oxygen)
                throw new InvalidOperationException("Значение превышает возможности");

            Oxygen -= amount;
        }

        public void AddResearch(int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount),
                    "Нельзя добавлять отрицательное значение науки");

            Research = Math.Min(Research + amount, MaxResearch);
        }

        public void ConsumeResearch(int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount),
                    "Нельзя расходовать отрицательное значение науки");
            if (amount > Research)
                throw new InvalidOperationException("Значение превышает возможности");

            Research -= amount;
        }
    }
}
