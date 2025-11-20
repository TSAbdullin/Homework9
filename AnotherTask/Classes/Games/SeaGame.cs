using AnotherTask.Classes.People;
using AnotherTask.Interfaces;

namespace AnotherTask.Classes.Games
{
    internal class SeaGame : IGame
    {
        public string Name => "Море";

        public void Play(Team team)
        {
            Console.WriteLine($"Команда {team.Name} проходит игру {Name}!");
        }
    }
}
