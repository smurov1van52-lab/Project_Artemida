

namespace Artemida
{
    internal static class Program
    {
        private const int DefaultSeed = 20260309;

        private static int Main(string[] args)
        {
            try
            {
                if (args.Length > 0 && args[0] == "--demo")
                {
                    if (args.Length != 1)
                    {
                        throw new ArgumentException(
                            "Режим --demo не принимает дополнительные аргументы.");
                    }

                    RunDemo();
                    return 0;
                }

                int seed = ParseSeed(args);

                RunGame(seed);

                return 0;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка запуска: {ex.Message}");
                return 1;
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Ошибка запуска: {ex.Message}");
                return 1;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Ошибка работы с файлами: {ex.Message}");
                return 1;
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Нет доступа: {ex.Message}");
                return 1;
            }
        }

        private static int ParseSeed(string[] args)
        {
            if (args.Length == 0)
                return DefaultSeed;

            if (args.Length != 2 || args[0] != "--seed")
                throw new ArgumentException(
                    "Использование: dotnet run -- --seed <число> или dotnet run -- --demo");

            if (!int.TryParse(args[1], out int seed))
                throw new ArgumentException(
                    "Seed должен быть целым числом.");

            return seed;
        }

        private static void RunGame(int seed)
        {
            MissionOptions options = new MissionOptions
            {
                StationName = "Артемида",
                CrewCount = 4,
                Days = 5,
                DustStormOnDayThree = true
            };

            ResourceBank resources = new ResourceBank(
                energy: 100,
                oxygen: 100,
                food: 60,
                research: 0);

            GameEventDirector eventDirector = new GameEventDirector(seed);

            Station station = new Station(options, resources, eventDirector);

            AddInitialModules(station, resources, options.CrewCount);

            MissionGame game = new MissionGame(station);

            GameCommandProcessor processor = new GameCommandProcessor(game, station);

            Console.WriteLine($@"======================================
          ЛУННАЯ СТАНЦИЯ
             {options.StationName.ToUpperInvariant()}
======================================
Станция: {options.StationName}
Экипаж: {options.CrewCount}
Продолжительность: {options.Days} дней
Seed: {seed}

Бортовой ИИ готов к работе.
Введите help для просмотра команд.");

            bool exitRequested = false;

            while (!game.IsFinished && !exitRequested)
            {
                Console.Write("\nИИ> ");

                string? command = Console.ReadLine();

                if (command is null)
                {
                    Console.WriteLine("Ввод завершён.");
                    break;
                }

                if (game.IsExitCommand(command))
                {
                    Console.WriteLine("Досрочное завершение миссии.");
                    exitRequested = true;
                    break;
                }

                string response = processor.Execute(command);

                Console.WriteLine(response);
            }

            Console.WriteLine();
            Console.WriteLine("======================================");

            if (game.IsFinished)
                Console.WriteLine(game.GetFinishMessage());
            else if (exitRequested)
                Console.WriteLine("Миссия завершена досрочно.");
            else
                Console.WriteLine("Игровой цикл остановлен.");

            Console.WriteLine($"Итоговый счёт: {station.Score}");
            Console.WriteLine("======================================");
        }

        private static void AddInitialModules(Station station, ResourceBank resources,
            int crewCount)
        {
            StationModule solar = new SolarArray("Солнечное поле", resources, 4);

            StationModule habitat = new HabitatModule("Жилой отсек", resources, crewCount);

            StationModule greenhouse = new GreenhouseModule("Оранжерея", resources);

            StationModule laboratory = new LaboratoryModule("Лаборатория", resources);

            solar.TurnOn();
            habitat.TurnOn();
            greenhouse.TurnOn();
            laboratory.TurnOn();

            station.AddModule(solar);
            station.AddModule(habitat);
            station.AddModule(greenhouse);
            station.AddModule(laboratory);
        }

        private static void RunDemo()
        {
            Console.WriteLine($@"======================================
     ДЕМО-РЕЖИМ «АРТЕМИДА»
======================================");

            MissionOptions options = new MissionOptions
            {
                StationName = "Артемида",
                CrewCount = 4,
                Days = 5,
                DustStormOnDayThree = true
            };

            ResourceBank resources = new ResourceBank(
                energy: 100,
                oxygen: 100,
                food: 60,
                research: 0);

            GameEventDirector eventDirector = new GameEventDirector(DefaultSeed);

            Station station = new Station(
                options,
                resources,
                eventDirector,
                useEvents: false);

            AddInitialModules(station, resources, options.CrewCount);

            Console.WriteLine();
            Console.WriteLine("День | Буря | Энергия | Кислород | Еда | Наука");

            while (!station.IsVictory && !station.IsDefeat)
            {
                station.AdvanceDay();

                Console.WriteLine(
                    $"{station.CurrentDay,4} | " +
                    $"{(station.IsDustStorm ? "Да" : "Нет"),4} | " +
                    $"{station.Energy,7} | " +
                    $"{station.Oxygen,8} | " +
                    $"{station.Food,3} | " +
                    $"{station.Research,5}");
            }

            Console.WriteLine();
            Console.WriteLine(ReportBuilder.Build(station));

            Console.WriteLine(
                $"Создано станций: {Station.CreatedStations}");
        }
    }
}
