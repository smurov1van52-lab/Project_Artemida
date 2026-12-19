

namespace Artemida
{
    internal class GameCommandProcessor
    {
        private readonly MissionGame _game;
        private readonly Station _station;

        public GameCommandProcessor(MissionGame game, Station station)
        {
            ArgumentNullException.ThrowIfNull(game);
            ArgumentNullException.ThrowIfNull(station);

            _game = game;
            _station = station;
        }

        public string Execute(string command)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(command))
                    return "Введите команду. Для списка команд напишите help.";

                string[] parts = command.Split(' ', StringSplitOptions.RemoveEmptyEntries |
                    StringSplitOptions.TrimEntries);

                if (parts.Length == 0)
                    return "Введите команду.";

                string action = NormalizeAction(parts[0]);

                if (action == "build")
                    return ExecuteBuild(parts);

                if (action == "on" || action == "off")
                    return ExecuteModuleSwitch(parts, action);

                if (parts.Length > 1)
                    return "Эта команда не принимает дополнительные аргументы.";

                return action switch
                {
                    "help" => GetHelp(),
                    "status" => GetStatus(),
                    "list" => GetModuleList(),
                    "next" => NextDay(),
                    "report" => GetReport(),
                    "save" => Save(),
                    "exit" => "Выход из игры.",
                    _ => "Неизвестная команда. Введите help / помощь."
                };
            }
            catch (ArgumentException ex)
            {
                return $"Ошибка: {ex.Message}";
            }
            catch (InvalidOperationException ex)
            {
                return $"Ошибка: {ex.Message}";
            }
            catch (FormatException ex)
            {
                return $"Ошибка: {ex.Message}";
            }
            catch (IOException ex)
            {
                return $"Ошибка: {ex.Message}";
            }
            catch (UnauthorizedAccessException ex)
            {
                return $"Ошибка: {ex.Message}";
            }
        }

        private static string NormalizeAction(string action)
        {
            string value = action.ToLowerInvariant();

            return value switch
            {
                "h" or "help" or "п" or "помощь" or "команды" => "help",

                "st" or "status" or "с" or "статус" or "состояние" => "status",

                "l" or "list" or "список" or "модули" => "list",

                "n" or "next" or "д" or "далее" or "следующий" => "next",

                "on" or "вкл" or "включить" or "запустить" => "on",

                "off" or "выкл" or "выключить" or "остановить" => "off",

                "build" or "построить" or "стройка" => "build",

                "r" or "report" or "отчет" or "отчёт" or "доклад" => "report",

                "s" or "save" or "сохранить" or "записать" => "save",

                "q" or "exit" or "quit" or "выход" => "exit",

                _ => value
            };
        }

        private string GetHelp()
        {
            return """
                   Команды бортового ИИ:

                   help / помощь (h, п) — список команд.
                   status / статус (st, с) — состояние станции.
                   list / список (l) — список модулей.
                   next / далее (n, д) — завершить день.
                   on / вкл <имя> — включить модуль.
                   off / выкл <имя> — выключить модуль.

                   Строительство:
                   build solar <имя> <панели> — солнечное поле, 10 науки.
                   build habitat <имя> — жилой отсек, 15 науки.
                   build greenhouse <имя> — оранжерея, 15 науки.
                   build laboratory <имя> — лаборатория, 25 науки.

                   Также можно писать:
                   построить solar Резерв 2
                   solar Резерв 2 build

                   report / отчёт (r) — полный отчёт.
                   save / сохранить (s) — сохранить снимок станции.
                   exit / выход (q) — завершить игру.
                   """;
        }

        private string GetStatus()
        {
            return
                $"Станция: {_station.Name}\n" +
                $"День: {_station.CurrentDay}\n" +
                $"Экипаж: {_station.CrewCount}\n" +
                $"Энергия: {_station.Energy}\n" +
                $"Кислород: {_station.Oxygen}\n" +
                $"Еда: {_station.Food}\n" +
                $"Наука: {_station.Research}\n" +
                $"Пылевая буря: {(_station.IsDustStorm ? "Да" : "Нет")}\n" +
                $"Статус: {_station.Status}\n" +
                $"Счёт: {_station.Score}";
        }

        private string GetModuleList()
        {
            if (!_station.Modules.Any())
                return "На станции пока нет модулей.";

            var lines = new List<string>
            {
                "Модули станции:"
            };

            foreach (StationModule module in _station.Modules)
            {
                lines.Add(
                    $"{module.Name} | " +
                    $"Тип: {module.Kind} | " +
                    $"Онлайн: {module.IsOnline} | " +
                    $"Потребление: {module.EnergyUse}");
            }

            return string.Join(Environment.NewLine, lines);
        }

        private string NextDay()
        {
            if (_game.IsFinished)
                return _game.GetFinishMessage();

            _game.NextDay();

            string result =
                $"День завершён.\n" +
                $"Энергия: {_station.Energy}\n" +
                $"Кислород: {_station.Oxygen}\n" +
                $"Еда: {_station.Food}\n" +
                $"Наука: {_station.Research}";

            if (_game.IsFinished)
                result += "\n" + _game.GetFinishMessage();

            return result;
        }

        private string ExecuteModuleSwitch(
            string[] parts,
            string action)
        {
            if (parts.Length < 2)
                return "Укажите название модуля.";

            string name = string.Join(" ", parts.Skip(1));

            StationModule? module = _station.Modules.FindByName(name);

            if (module is null)
                return $"Модуль «{name}» не найден.";

            if (action == "on")
            {
                module.TurnOn();
                return $"Модуль «{name}» включён.";
            }

            module.TurnOff();
            return $"Модуль «{name}» выключен.";
        }

        private string ExecuteBuild(string[] parts)
        {
            string[] tokens = parts.Skip(1).ToArray();

            if (tokens.Length == 0)
                return "Укажите тип модуля и его название.";

            string[] moduleTypes =
            {
                "solar", "солнечное",
                "habitat", "жилой",
                "greenhouse", "оранжерея",
                "laboratory", "лаборатория"
            };

            int typeIndex = Array.FindIndex(
                tokens,
                token => moduleTypes.Contains(
                    token.ToLowerInvariant()));

            if (typeIndex < 0)
                return "Неизвестный тип модуля.";

            string type = tokens[typeIndex].ToLowerInvariant();

            string normalizedType = type switch
            {
                "solar" or "солнечное" => "Solar",
                "habitat" or "жилой" => "Habitat",
                "greenhouse" or "оранжерея" => "Greenhouse",
                "laboratory" or "лаборатория" => "Laboratory",
                _ => throw new ArgumentException("Неизвестный тип модуля.")
            };

            List<string> arguments = tokens
                .Where((_, index) => index != typeIndex)
                .ToList();

            if (arguments.Count == 0)
                return "Укажите название нового модуля.";

            int panels = 0;

            if (normalizedType == "Solar")
            {
                if (!int.TryParse(arguments[^1], out panels) || panels <= 0)
                    return "Для солнечного поля укажите положительное количество панелей.";

                arguments.RemoveAt(arguments.Count - 1);
            }

            if (arguments.Count == 0)
                return "Укажите название нового модуля.";

            string name = string.Join(" ", arguments);

            string moduleDescription = normalizedType == "Solar"
                ? $"{normalizedType};{name};{panels}"
                : $"{normalizedType};{name}";

            _station.BuildModule(moduleDescription);

            return $"Модуль «{name}» успешно построен.";
        }

        private string GetReport()
        {
            return ReportBuilder.Build(_station);
        }

        private string Save()
        {
            string fileName = MissionStorage.Save(_station);
            return $"Снимок станции сохранён: {fileName}";
        }
    }
}
