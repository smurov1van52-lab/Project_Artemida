

namespace Artemida
{
    internal static class ModuleFactory
    {
        public static StationModule Parse(string line, ResourceBank resources, int crewCount)
        {
            ArgumentNullException.ThrowIfNull(resources);
            if (string.IsNullOrWhiteSpace(line))
                throw new ArgumentException("Строка не может быть пустой", nameof(line));

            var parts = line.Split(';');

            if (parts.Length != 2 && parts.Length != 3)
                throw new FormatException(nameof(line));

            var kind = parts[0].Trim();
            var name = parts[1].Trim();

            if (string.IsNullOrWhiteSpace(kind))
                throw new FormatException("Не указан тип модуля");

            if (string.IsNullOrWhiteSpace(name))
                throw new FormatException("Не указано название модуля");

            int panels = 0;

            if (kind == "Solar")
            {
                if (parts.Length != 3)
                    throw new FormatException(nameof(line));
                if (!int.TryParse(parts[2].Trim(), out panels) || panels <= 0)
                    throw new ArgumentException("Значение должнобыть натуральным числом");
            }
            else
            {
                if (parts.Length != 2)
                    throw new FormatException(nameof(line));
                if (kind is not "Habitat" && kind is not "Greenhouse" && kind is not "Laboratory")
                    throw new ArgumentException("Неверный тип модуля");
            }

            return kind switch
            {
                "Solar" => new SolarArray(name, resources, panels),
                "Habitat" => new HabitatModule(name, resources, crewCount),
                "Greenhouse" => new GreenhouseModule(name, resources),
                "Laboratory" => new LaboratoryModule(name, resources),
                _ => throw new ArgumentException("Неизвестный тип модуля")

            };
        }
    }
}
