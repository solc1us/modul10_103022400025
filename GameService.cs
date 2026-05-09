namespace modul10_103022400025
{
    public class GameService
    {
        // List untuk menyimpan data game
        public List<Game> games { get; } = new List<Game>();

        // Konstruktor untuk menginisialisasi data default game
        public GameService()
        {
            games.Add(new Game(1, "Valorant", "Riot Games", 2020, "FPS", 8.5, new string[] { "PC" }, new string[] { "Multiplayer" }, true, 0));
            games.Add(new Game(2, "GTA V", "Rockstar Games", 2013, "Open World", 9.5, new string[] { "PC", "PS4", "PS5", "Xbox" }, new string[] { "Singleplayer", "Multiplayer" }, true, 300000));
            games.Add(new Game(3, "The Witcher 3", "CD Projekt Red", 2015, "RPG", 9.7, new string[] { "PC", "PS4", "PS5", "Xbox", "Switch" }, new string[] { "Singleplayer" }, false, 250000));

        }


    }
}
