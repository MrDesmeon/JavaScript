using Microsoft.AspNetCore.Mvc;
using WebApplication6.Data;
using WebApplication6.Models;

namespace WebApplication6.Controllers
{
    [ApiController]
    [Route("api/quests")]
    public class QuestsController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<Quest>> GetAll()
        {
            return Ok(GuildData.Quests);
        }

        [HttpGet("{id:int}")]
        public ActionResult<Quest> GetById(int id)
        {
            var quest = GuildData.Quests.FirstOrDefault(q => q.Id == id);
            if (quest is null)
            {
                return NotFound(new { message = "Задание не найдено", id });
            }

            return Ok(quest);
        }

        [HttpGet("available")]
        public ActionResult<IEnumerable<Quest>> GetAvailable()
        {
            var available = GuildData.Quests
                .Where(q => q.Status == "Available")
                .ToList();

            return Ok(available);
        }

        [HttpGet("profitable")]
        public ActionResult<IEnumerable<Quest>> GetProfitable()
        {
            var profitable = GuildData.Quests
                .OrderByDescending(q => q.Reward)
                .ThenBy(q => q.Id)
                .Take(3)
                .ToList();

            return Ok(profitable);
        }

        [HttpGet("{id:int}/heroes")]
        public ActionResult<IEnumerable<object>> GetSuitableHeroes(int id)
        {
            var quest = GuildData.Quests.FirstOrDefault(q => q.Id == id);
            if (quest is null)
            {
                return NotFound(new { message = "Задание не найдено", id });
            }

            var suitableHeroes = GuildData.Heroes
                .Where(h =>
                    h.Level >= quest.MinLevel &&
                    h.IsAvailable &&
                    h.MaxHealth > 0 &&
                    (double)h.Health / h.MaxHealth >= 0.7 &&
                    MeetsDifficultyRequirements(h, quest.Difficulty))
                .OrderByDescending(h => h.GetCombatPower())
                .ThenByDescending(h => h.Level)
                .ThenBy(h => h.Id)
                .Select(h => new
                {
                    hero = h,
                    combatPower = h.GetCombatPower()
                })
                .ToList();

            return Ok(suitableHeroes);
        }

        private static bool MeetsDifficultyRequirements(Hero hero, string difficulty)
        {
            return difficulty switch
            {
                "Easy" => true,
                "Medium" => hero.AttackPower >= 25 && hero.CompletedQuests >= 2,
                "Hard" => hero.AttackPower >= 45 && hero.CompletedQuests >= 5,
                "Legendary" => hero.AttackPower >= 70 && hero.CompletedQuests >= 10,
                _ => false
            };
        }
    }
}
