

namespace Artemida
{
    internal class MissionGame
    {
        private readonly Station _station;

        public MissionGame(Station station)
        {
            ArgumentNullException.ThrowIfNull(station);
            _station = station;
        }

        public bool IsFinished => _station.IsVictory || _station.IsDefeat;

        public void NextDay()
        {
            if (IsFinished)
                throw new InvalidOperationException("Миссия уже завершена");
            _station.AdvanceDay();
        }

        public string GetFinishMessage()
        {
            if (_station.IsVictory)
                return $"Миссия успешно завершена! \nИтоговый счет: {_station.Score}";
            if (_station.IsDefeat)
                return $"Миссия провалена, на станции произошла авария \nИтоговый счет: {_station.Score}";
            return "Миссия не завершена";
        }

        public bool IsExitCommand(string command)
        {
            if (string.IsNullOrWhiteSpace(command))
                return false;
            var normalCommand = command.Trim();
            if (string.Compare(normalCommand, "exit", StringComparison.OrdinalIgnoreCase) == 0 ||
                string.Compare(normalCommand, "quit", StringComparison.OrdinalIgnoreCase) == 0 ||
                string.Compare(normalCommand, "выход", StringComparison.OrdinalIgnoreCase) == 0)
                return true;
            return false;
        }
    }
}
