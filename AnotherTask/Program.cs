using AnotherTask.Classes;
using AnotherTask.Classes.Games;
using AnotherTask.Classes.People;

class StartProgram
{
    public static void Main(string[] args)
    {
        var show = new BigRaceShow();

        
        var russia = new Team("Россия"); // команды
        var france = new Team("Франция"); 
        var china = new Team("Китай");
        var kazakhstan = new Team("Казахстан");

        var num = 15;

        
        for (int i = 1; i <= num; i++) // добавляем по 15 участников в команды
        {
            russia.AddPlayer(new Player($"Русский {i}"));
            france.AddPlayer(new Player($"Француз {i}"));
            china.AddPlayer(new Player($"Китаец {i}"));
            kazakhstan.AddPlayer(new Player($"Казах {i}"));
        }

        
        show.AddTeam(russia); // добавляем команды в состязание
        show.AddTeam(france);
        show.AddTeam(china);
        show.AddTeam(kazakhstan);

       
        show.AddGame(new BeachGame());  // добавляем 6 игр в состязание
        show.AddGame(new MousetrapGame());
        show.AddGame(new SeaGame());
        show.AddGame(new FishingGame());
        show.AddGame(new PostmenGame());
        show.AddGame(new SlideGame());

        show.StartGame();
    }
}