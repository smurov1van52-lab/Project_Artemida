using System.Text;

namespace Artemida
{
    internal static class ReportBuilder
    {
        public static string Build(Station station)
        {
            ArgumentNullException.ThrowIfNull(station);

            StringBuilder report = new StringBuilder();

            report.AppendLine("==================================");
            report.AppendLine("       ОТЧЁТ МИССИИ «АРТЕМИДА»");
            report.AppendLine("==================================");

            report.AppendLine($"Станция: {station.Name}");
            report.AppendLine($"Экипаж: {station.CrewCount}");
            report.AppendLine($"Текущий день: {station.CurrentDay}");
            report.AppendLine($"Следующий день: {station.CurrentDay + 1}");
            report.AppendLine();

            report.AppendLine("--- РЕСУРСЫ ---");
            report.AppendLine($"Энергия: {station.Energy}");
            report.AppendLine($"Кислород: {station.Oxygen}");
            report.AppendLine($"Еда: {station.Food}");
            report.AppendLine($"Наука: {station.Research}");
            report.AppendLine();

            report.AppendLine("--- СОСТОЯНИЕ МИССИИ ---");
            report.AppendLine($"Статус: {station.Status}");
            report.AppendLine($"Пылевая буря: {(station.IsDustStorm ? "Да" : "Нет")}");

            string result;

            if (station.IsVictory)
                result = "Победа";
            else if (station.IsDefeat)
                result = "Поражение";
            else
                result = "Миссия продолжается";

            report.AppendLine($"Результат: {result}");
            report.AppendLine($"Счёт: {station.Score}");
            report.AppendLine();

            report.AppendLine("--- МОДУЛИ СТАНЦИИ ---");

            foreach (StationModule module in station.Modules)
            {
                report.AppendLine(
                    $"{module.Name} | " +
                    $"Тип: {module.Kind} | " +
                    $"Онлайн: {module.IsOnline} | " +
                    $"Потребление энергии: {module.EnergyUse}");
            }

            report.AppendLine();

            report.AppendLine("--- ЖУРНАЛ СОБЫТИЙ ---");

            bool hasEvents = false;

            foreach (string entry in station.EventLog)
            {
                report.AppendLine(entry);
                hasEvents = true;
            }

            if (!hasEvents)
                report.AppendLine("Событий пока нет.");

            report.AppendLine("==================================");

            return report.ToString();
        }
    }
}
