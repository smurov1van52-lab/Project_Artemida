

namespace Artemida
{
    internal static class MissionStorage
    {
        private const string DirectoryName = "mission_export";
        private const string FileName = "station_snapshot.txt";

        public static string Save(Station station)
        {
            ArgumentNullException.ThrowIfNull(station);

            string report = ReportBuilder.Build(station);

            DirectoryInfo directory = new DirectoryInfo(
                Path.Combine(
                    Directory.GetCurrentDirectory(),
                    DirectoryName));

            if (!directory.Exists)
                directory.Create();

            FileInfo file = new FileInfo(
                Path.Combine(directory.FullName, FileName));

            File.WriteAllText(file.FullName, report);

            file.Refresh();

            if (!file.Exists || file.Length == 0)
            {
                throw new IOException(
                    "Не удалось сохранить снимок станции.");
            }

            return file.Name;
        }
    }
}
