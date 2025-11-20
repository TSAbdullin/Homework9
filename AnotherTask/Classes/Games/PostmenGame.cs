using AnotherTask.Classes.People;
using AnotherTask.Interfaces;

namespace AnotherTask.Classes.Games
{
    internal class PostmenGame : IGame
    {
        public string Name => "Почтальоны";

        public void Play(Team team)
        {
            Console.WriteLine($"Команда {team.Name} проходит игру {Name}!");
        }
    }
}
