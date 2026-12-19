

namespace Artemida
{
    internal class Station
    {
        private readonly ResourceBank _resources;
        private readonly ModuleCollection _stationModules;
        private readonly List<string> _eventLog;
        private readonly bool _dustStormOnDayThree;
        private readonly GameEventDirector _eventDirector;
        private readonly bool _useEvents;

        private string name = "";

        public string Name
        {
            get => name;
            init
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        "Название не может быть пустым");

                name = value;
            }
        }

        public int CrewCount { get; private set; }
        public int CurrentDay { get; private set; }
        public int Days { get; private set; }
        public bool IsDustStorm { get; private set; }

        public bool Emergency => _resources.Energy == 0 ||
            _resources.Oxygen == 0 || _resources.Food == 0;

        public bool IsVictory => !Emergency && CurrentDay >= Days;

        public bool IsDefeat => Emergency;

        public int Score => _resources.Research * 10 + _resources.Energy +
            _resources.Oxygen + _resources.Food;

        public string Status
        {
            get
            {
                if (IsDefeat)
                    return "Авария";

                if (IsVictory)
                    return "Миссия завершена успешно";

                return "Миссия выполняется";
            }
        }

        private static int _createdStations;

        public static int CreatedStations => _createdStations;

        public int Energy => _resources.Energy;
        public int Oxygen => _resources.Oxygen;
        public int Food => _resources.Food;
        public int Research => _resources.Research;

        public IEnumerable<StationModule> Modules => _stationModules;

        public IEnumerable<string> EventLog => _eventLog.AsReadOnly();

        public Station(MissionOptions options, ResourceBank resources,
            GameEventDirector eventDirector, bool useEvents = true)
        {
            ArgumentNullException.ThrowIfNull(options);
            ArgumentNullException.ThrowIfNull(resources);
            ArgumentNullException.ThrowIfNull(eventDirector);

            Name = options.StationName;
            CrewCount = options.CrewCount;
            Days = options.Days;
            _resources = resources;
            _stationModules = new ModuleCollection();
            _eventLog = new List<string>();
            _dustStormOnDayThree = options.DustStormOnDayThree;
            _eventDirector = eventDirector;
            _useEvents = useEvents;
            CurrentDay = 0;
            IsDustStorm = false;
            _createdStations++;
        }

        private void Log(string message)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(message);
            _eventLog.Add(message);
        }

        public void AddModule(StationModule module)
        {
            ArgumentNullException.ThrowIfNull(module);

            _stationModules.Add(module);
            Log($"Модуль {module.Name} успешно добавлен на станцию");
        }

        public void TurnModuleOn(string moduleName)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(moduleName);

            StationModule? module = _stationModules.FindByName(moduleName);

            if (module is null)
                throw new KeyNotFoundException($"Модуль {moduleName} не найден");

            module.TurnOn();
            Log($"Модуль {module.Name} включен");
        }

        public void TurnModuleOff(string moduleName)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(moduleName);

            StationModule? module = _stationModules.FindByName(moduleName);

            if (module is null)
                throw new KeyNotFoundException($"Модуль {moduleName} не найден");

            module.TurnOff();
            Log($"Модуль {module.Name} выключен");
        }

        public void AdvanceDay()
        {
            if (IsVictory)
                throw new InvalidOperationException("Миссия уже завершена");

            if (IsDefeat)
                throw new InvalidOperationException("Станция потерпела поражение");

            CurrentDay++;
            Log($"Начался день {CurrentDay}");

            ApplyDustStorm();

            if (IsDefeat)
            {
                Log("Авария: недостаточно ресурсов");
                return;
            }

            foreach (StationModule module in _stationModules)
            {
                module.RunDay();

                if (IsDefeat)
                {
                    Log("Авария: ресурсы станции исчерпаны");
                    return;
                }
            }

            if (_useEvents)
            {
                string eventName = _eventDirector.GenerateEvent(_resources);
                Log($"Событие дня: {eventName}");
            }

            if (IsDefeat)
            {
                Log("Авария: ресурсы станции исчерпаны");
                return;
            }

            Log($"Завершен день {CurrentDay}");
        }

        private void ApplyDustStorm()
        {
            const int stormEnergyConsumption = 25;

            if (_dustStormOnDayThree && CurrentDay == 3)
            {
                IsDustStorm = true;

                int consumedEnergy = Math.Min(stormEnergyConsumption, _resources.Energy);
                _resources.ConsumeEnergy(consumedEnergy);
                Log($"Началась пылевая буря. Потеряно энергии: {consumedEnergy}");
            }
            else
            {
                if (IsDustStorm)
                    Log("Буря закончилась");

                IsDustStorm = false;
            }
        }

        public void ApplyEvent(int eventNumber) => _eventDirector.ApplyEvent(eventNumber, _resources);

        public void BuildModule(string line)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(line);

            StationModule module = ModuleFactory.Parse(line, _resources, CrewCount);
            int cost = GetModuleCost(module);

            if (_resources.Research < cost)
                throw new InvalidOperationException($"Недостаточно науки. Требуется {cost}, доступно {_resources.Research}");

            AddModule(module);

            _resources.ConsumeResearch(cost);

            Log($"За строительство модуля {module.Name} потрачено {cost} науки");
        }

        private int GetModuleCost(StationModule module)
        {
            ArgumentNullException.ThrowIfNull(module);

            return module.Kind switch
            {
                "Solar" => 10,
                "Habitat" => 15,
                "Greenhouse" => 15,
                "Laboratory" => 25,
                _ => throw new ArgumentException(
                    "Неизвестный тип модуля")
            };
        }
    }
}
