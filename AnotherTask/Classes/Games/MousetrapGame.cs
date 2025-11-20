using AnotherTask.Classes.People;
using AnotherTask.Interfaces;

namespace AnotherTask.Classes.Games
{
    internal class MousetrapGame : IGame
    {
        public string Name => "Мышеловка";

        public void Play(Team team)
        {
            Console.WriteLine($"Команда {team.Name} проходит игру {Name}!");
        }
    }
}
