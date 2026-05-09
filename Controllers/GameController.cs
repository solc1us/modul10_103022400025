using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace modul10_103022400025.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class GameController : ControllerBase
    {
        private readonly GameService _gameService;

        // Konstruktor untuk menginisialisasi GameService
        public GameController(GameService gameService)
        {
            _gameService = gameService;
        }

        // GET: /Game
        // Endpoint untuk mendapatkan semua game
        [HttpGet(Name = "GetGames")]
        public IEnumerable<Game> Get()
        {
            // Langsung kembalikan daftar game dari list yang ada di GameService
            return _gameService.games;
        }

        // GET: /Game/{id}
        // Endpoint untuk mendapatkan game berdasarkan ID
        [HttpGet("{id}", Name = "GetGameById")]
        public ActionResult<Game> GetGameById(int id)
        {
            // Cari game berdasarkan ID
            var game = _gameService.games.FirstOrDefault(g => g.id == id);
            if (game == null)
            {
                // Jika game tidak ditemukan, kembalikan status 404 Not Found dengan pesan error
                return NotFound(new { message = $"Game dengan ID {id} tidak ditemukan." });
            }
            return Ok(game);
        }

        // POST: /Game
        // Endpoint untuk menambahkan game baru
        [HttpPost(Name = "AddGame")]
        public ActionResult<Game> AddGame([FromBody] Game newGame)
        {
            // Validasi data game yang diterima
            if (newGame == null)
            {
                // Jika data game yang dikirimkan tidak valid, kembalikan status 400 Bad Request dengan pesan error
                return BadRequest(new { message = "Data game tidak valid." });
            }
            // Cek apakah ID sudah ada
            if (_gameService.games.Any(g => g.id == newGame.id))
            {
                // Jika ID sudah ada, kembalikan status 409 Conflict dengan pesan error
                return Conflict(new { message = $"Game dengan ID {newGame.id} sudah ada." });
            }
            // Tambahkan game baru ke list
            _gameService.games.Add(newGame);
            return Ok(new { message = "Game telah ditambahkan." });
        }

        // PUT: /Game/{id}
        // Endpoint untuk memperbarui game berdasarkan ID
        [HttpPut("{id}", Name = "UpdateGame")]
        public ActionResult<Game> UpdateGame(int id, [FromBody] Game updatedGame)
        {
            var existingGame = _gameService.games.FirstOrDefault(g => g.id == id);
            if (existingGame == null)
            {
                return NotFound(new { message = $"Game dengan ID {id} tidak ditemukan." });
            }
            // Update properti game
            existingGame.name = updatedGame.name;
            existingGame.developer = updatedGame.developer;
            existingGame.tahunRilis = updatedGame.tahunRilis;
            existingGame.genre = updatedGame.genre;
            existingGame.rating = updatedGame.rating;
            existingGame.platform = updatedGame.platform;
            existingGame.mode = updatedGame.mode;
            existingGame.isOnline = updatedGame.isOnline;
            existingGame.harga = updatedGame.harga;
            return Ok(new { message = "Game telah di update."});
        }

        // DELETE: /Game/{id}
        // Endpoint untuk menghapus game berdasarkan ID
        [HttpDelete("{id}", Name = "DeleteGame")]
        public ActionResult DeleteGame(int id)
        {
            // Cari game berdasarkan ID
            var game = _gameService.games.FirstOrDefault(g => g.id == id);
            if (game == null)
            {
                // Jika game tidak ditemukan, kembalikan status 404 Not Found dengan pesan error
                return NotFound(new { message = $"Game dengan ID {id} tidak ditemukan." });
            }
            // Hapus game dari list
            _gameService.games.Remove(game);
            return Ok(new { message = $"Game dengan ID {id} telah dihapus."});
        }
    }
}
