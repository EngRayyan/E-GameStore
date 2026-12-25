using BCryptNet;
using E_GameStore.Context;
using E_GameStore.Dtos;
using E_GameStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration.UserSecrets;

namespace E_GameStore.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class GameController : ControllerBase // This class is used to handle the requests related to the games. It contains the methods to get all the games, get a game by filtering, create a game, delete a game, and update a game.
    {
        private readonly DataContext _dBCotext;
        public GameController(DataContext dBCotext)
        {
            _dBCotext = dBCotext;
        }

        [HttpGet("AllGames")]
        public IActionResult GetGames()
        {
            var games = _dBCotext.Games.ToList();
            return Ok(games);
        }
        [HttpGet("GetGameByFiltering")]
        public IActionResult GetGameByFiltering([FromQuery] SearchGameDto searched)
        {
            var game = from g in _dBCotext.Games
                       from u in _dBCotext.Users.Where(u => u.Id == g.userId).DefaultIfEmpty()
                       from lookup in _dBCotext.LookUps.Where(l => l.Id == g.categoryId).DefaultIfEmpty()
                       where (searched.QRCode == 0 || g.QRCode == searched.QRCode) &&
                             (string.IsNullOrEmpty(searched.gameName) || g.gameName.ToUpper().Contains(searched.gameName.ToUpper())) &&
                             (searched.price == 0 || g.price == searched.price)

                       select new GameDto
                       {
                           QRCode = g.QRCode,
                           gameName = g.gameName,
                           price = g.price,
                           username = u.username,
                           category = lookup.name
                       };
            if (game == null)
            {
                return NotFound();
            }
            return Ok(game);
        }
        [HttpPost("CreateGame")]
        public IActionResult CreateGame([FromBody] CreateGameDto gameDto)
        {
            var game = new Game
            {
                gameName = gameDto.gameName,
                price = gameDto.price,
                userId = gameDto.userId,
                categoryId = gameDto.categoryId
            };
            if (game == null)
            {
                return BadRequest();
            }
            if(gameDto.userId == 0)
            {
                game.userId = null;

            }
            _dBCotext.Games.Add(game);
            _dBCotext.SaveChanges();
            return CreatedAtAction(nameof(GetGames), game);
        }
        [HttpDelete("DeleteGame:{QRCode}")]
        public IActionResult DeleteGame(int QRCode)
        {
            var game = _dBCotext.Games.FirstOrDefault(g => g.QRCode == QRCode);
            if (game == null)
            {
                return NotFound();
            }
            _dBCotext.Games.Remove(game);
            _dBCotext.SaveChanges();
            return NoContent();
        }
        [HttpPut("UpdateGame:{QRCode}")]
        public IActionResult UpdateGame(int QRCode, [FromBody] CreateGameDto gameDto)
        {
            var game = _dBCotext.Games.FirstOrDefault(g => g.QRCode == QRCode);
            if (game == null)
            {
                return NotFound();
            }
            game.gameName = gameDto.gameName;
            game.price = gameDto.price;
            game.userId = gameDto.userId;
            game.categoryId = gameDto.categoryId;
            _dBCotext.SaveChanges();
            return Ok(game);
        }
    }
}
