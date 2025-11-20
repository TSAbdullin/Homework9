using AnotherTask.Classes.People;

namespace AnotherTask.Interfaces
{
    public interface IGame
    {
        string Name { get; }

        void Play(Team team);
    }
}
