namespace modul10_103022400025
{
    public class Game
    {
        // Properti untuk menyimpan informasi tentang game
        public int id { get; set; }
        public string name { get; set; }
        public string developer { get; set; }
        public int tahunRilis { get; set; }
        public string genre { get; set; }
        public double rating { get; set; }
        public string[] platform { get; set; }
        public string[] mode { get; set; }
        public Boolean isOnline { get; set; }
        public int harga { get; set; }

        // Konstruktor untuk menginisialisasi properti game
        public Game(int id, string name, string developer, int tahunRilis, string genre, double rating, string[] platform, string[] mode, Boolean isOnline, int harga)
        {
            this.id = id;
            this.name = name;
            this.developer = developer;
            this.tahunRilis = tahunRilis;
            this.genre = genre;
            this.rating = rating;
            this.platform = platform;
            this.mode = mode;
            this.isOnline = isOnline;
            this.harga = harga;
        }

        public Game ()
        {

        }
    }
}
