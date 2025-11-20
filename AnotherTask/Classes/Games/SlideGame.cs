using AnotherTask.Classes.People;
using AnotherTask.Interfaces;

namespace AnotherTask.Classes.Games
{
    internal class SlideGame : IGame
    {
        public string Name => "Горка";

        public void Play(Team team)
        {
            Console.WriteLine($"Команда {team.Name} проходит игру {Name}!");
        }
    }
}
