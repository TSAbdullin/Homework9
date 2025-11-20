using AnotherTask.Classes.People;
using AnotherTask.Interfaces;

namespace AnotherTask.Classes
{
    public class BigRaceShow
    {
        private List<Team> _teams = new();
        private List<IGame> _games = new();

        /// <summary>
        /// Добавить команду в _teams
        /// </summary>
        /// <param name="team"></param>
        public void AddTeam(Team team)
        {
            _teams.Add(team);
            Console.WriteLine($"Команда {team.Name} успешно добавлена!");
        }

        /// <summary>
        /// Добавить игру в _games
        /// </summary>
        /// <param name="game"></param>
        public void AddGame(IGame game)
        {
            _games.Add(game);
            Console.WriteLine($"Игра {game.Name} добавлена!");
        }

        /// <summary>
        /// Запускать игры
        /// </summary>
        public void StartGame()
        {
            Console.WriteLine("Начало больших гонок!");

            foreach (var game in _games)
                foreach (var team in _teams)
                    game.Play(team);

            Console.WriteLine("Конец!");
        }
    }
}
