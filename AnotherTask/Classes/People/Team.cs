namespace AnotherTask.Classes.People
{
    public class Team
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string Name { get; set; }
        public List<Player> Players { get; }

        public Team(string name)
        {
            Name = name;
            Players = new List<Player>();
        }

        /// <summary>
        /// Добавить игрока в команду
        /// </summary>
        /// <param name="player"></param>
        public void AddPlayer(Player player)
        {
            Players.Add(player);
        }
    }
}
