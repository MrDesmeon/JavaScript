using Microsoft.AspNetCore.Mvc;
using WebApplication6.Data;
using WebApplication6.Models;

namespace WebApplication6.Controllers
{
    [ApiController]
    [Route("api/heroes")]
    public class HeroesController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<Hero>> GetAll()
        {
            return Ok(GuildData.Heroes);
        }

        [HttpGet("{id:int}")]
        public ActionResult<Hero> GetById(int id)
        {
            var hero = GuildData.Heroes.FirstOrDefault(h => h.Id == id);
            if (hero is null)
            {
                return NotFound(new { message = "Герой не найден", id });
            }

            return Ok(hero);
        }

        [HttpGet("available")]
        public ActionResult<IEnumerable<Hero>> GetAvailable()
        {
            var available = GuildData.Heroes.Where(h => h.IsAvailable).ToList();
            return Ok(available);
        }

        [HttpGet("wounded")]
        public ActionResult<IEnumerable<Hero>> GetWounded()
        {
            var wounded = GuildData.Heroes.Where(h => h.Health < h.MaxHealth).ToList();
            return Ok(wounded);
        }

        [HttpGet("strongest")]
        public ActionResult<IEnumerable<object>> GetStrongest()
        {
            var strongest = GuildData.Heroes
                .OrderByDescending(h => h.GetCombatPower())
                .ThenByDescending(h => h.Level)
                .ThenBy(h => h.Id)
                .Take(3)
                .Select(h => new
                {
                    hero = h,
                    combatPower = h.GetCombatPower()
                })
                .ToList();

            return Ok(strongest);
        }

        [HttpGet("statistics")]
        public ActionResult<object> GetStatistics()
        {
            var heroes = GuildData.Heroes;

            if (heroes.Count == 0)
            {
                return Ok(new
                {
                    totalHeroes = 0,
                    availableHeroes = 0,
                    busyHeroes = 0,
                    woundedHeroes = 0,
                    averageLevel = 0.0,
                    mostCommonClass = "Нет данных",
                    totalCompletedQuests = 0
                });
            }

            var totalHeroes = heroes.Count;
            var availableHeroes = heroes.Count(h => h.IsAvailable);
            var busyHeroes = totalHeroes - availableHeroes;
            var woundedHeroes = heroes.Count(h => h.Health < h.MaxHealth);
            var averageLevel = Math.Round(heroes.Average(h => h.Level), 2);
            var mostCommonClass = heroes
                .GroupBy(h => h.Class)
                .OrderByDescending(g => g.Count())
                .ThenBy(g => g.Key)
                .First()
                .Key;
            var totalCompletedQuests = heroes.Sum(h => h.CompletedQuests);

            return Ok(new
            {
                totalHeroes,
                availableHeroes,
                busyHeroes,
                woundedHeroes,
                averageLevel,
                mostCommonClass,
                totalCompletedQuests
            });
        }
    }
}