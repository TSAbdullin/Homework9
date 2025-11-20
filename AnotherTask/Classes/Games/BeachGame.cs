using AnotherTask.Classes.People;
using AnotherTask.Interfaces;

namespace AnotherTask.Classes.Games
{
    internal class BeachGame : IGame
    {
        public string Name => "Пляж";

        public void Play(Team team)
        {
            Console.WriteLine($"Команда {team.Name} проходит игру {Name}!");
        }
    }
}
