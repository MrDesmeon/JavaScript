using Microsoft.AspNetCore.Mvc;
using WebA.Data;
using WebA.Models;

namespace WebA.Controllers
{
    [ApiController]
    [Route("api/games")]
    public class GamesController : ControllerBase
    {
        private static readonly string[] AllowedSortFields = { "title", "price", "rating", "releasedate" };
        private static readonly string[] AllowedSortOrders = { "asc", "desc" };

        [HttpGet]
        public ActionResult<IEnumerable<object>> GetCatalog(
            [FromQuery] string? search,
            [FromQuery] string? genre,
            [FromQuery] string? platform,
            [FromQuery] double? minPrice,
            [FromQuery] double? maxPrice,
            [FromQuery] double? minRating,
            [FromQuery] bool? onlyDiscounted,
            [FromQuery] bool? onlyAvailable,
            [FromQuery] string? sortBy,
            [FromQuery] string? sortOrder)
        {
            if (minPrice.HasValue && minPrice.Value < 0)
            {
                return BadRequest(new { message = "Минимальная стоимость не может быть отрицательной.", minPrice });
            }

            if (maxPrice.HasValue && maxPrice.Value < 0)
            {
                return BadRequest(new { message = "Максимальная стоимость не может быть отрицательной.", maxPrice });
            }

            if (minPrice.HasValue && maxPrice.HasValue && minPrice.Value > maxPrice.Value)
            {
                return BadRequest(new
                {
                    message = "Минимальная стоимость не может превышать максимальную.",
                    minPrice,
                    maxPrice
                });
            }

            if (minRating.HasValue && (minRating.Value < 0 || minRating.Value > 10))
            {
                return BadRequest(new { message = "Рейтинг должен находиться в диапазоне от 0 до 10.", minRating });
            }

            string? normalizedSortBy = null;
            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                normalizedSortBy = sortBy.Trim().ToLowerInvariant();
                if (!AllowedSortFields.Contains(normalizedSortBy))
                {
                    return BadRequest(new
                    {
                        message = "Неподдерживаемое поле сортировки.",
                        sortBy,
                        allowedValues = new[] { "title", "price", "rating", "releaseDate" }
                    });
                }
            }

            string normalizedSortOrder = "asc";
            if (!string.IsNullOrWhiteSpace(sortOrder))
            {
                normalizedSortOrder = sortOrder.Trim().ToLowerInvariant();
                if (!AllowedSortOrders.Contains(normalizedSortOrder))
                {
                    return BadRequest(new
                    {
                        message = "Неподдерживаемое направление сортировки.",
                        sortOrder,
                        allowedValues = AllowedSortOrders
                    });
                }
            }

            IEnumerable<Game> query = GameData.Games;

            if (!string.IsNullOrWhiteSpace(search))
            {
                string term = search.Trim();
                query = query.Where(g => g.Title!.Contains(term, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(genre))
            {
                string targetGenre = genre.Trim();
                query = query.Where(g => g.Genre!.Equals(targetGenre, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(platform))
            {
                string targetPlatform = platform.Trim();
                query = query.Where(g => g.Platforms!.Any(p => p.Equals(targetPlatform, StringComparison.OrdinalIgnoreCase)));
            }

            if (minPrice.HasValue)
            {
                query = query.Where(g => CalculateFinalPrice(g) >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(g => CalculateFinalPrice(g) <= maxPrice.Value);
            }

            if (minRating.HasValue)
            {
                query = query.Where(g => g.Rating >= minRating.Value);
            }

            if (onlyDiscounted == true)
            {
                query = query.Where(g => g.DiscountPercent > 0);
            }

            if (onlyAvailable == true)
            {
                query = query.Where(g => g.IsAvailable);
            }

            bool descending = normalizedSortOrder == "desc";

            if (normalizedSortBy is not null)
            {
                query = normalizedSortBy switch
                {
                    "title" => descending
                        ? query.OrderByDescending(g => g.Title, StringComparer.OrdinalIgnoreCase).ThenBy(g => g.Id)
                        : query.OrderBy(g => g.Title, StringComparer.OrdinalIgnoreCase).ThenBy(g => g.Id),
                    "price" => descending
                        ? query.OrderByDescending(CalculateFinalPrice).ThenBy(g => g.Id)
                        : query.OrderBy(CalculateFinalPrice).ThenBy(g => g.Id),
                    "rating" => descending
                        ? query.OrderByDescending(g => g.Rating).ThenBy(g => g.Id)
                        : query.OrderBy(g => g.Rating).ThenBy(g => g.Id),
                    "releasedate" => descending
                        ? query.OrderByDescending(g => g.ReleaseDate, StringComparer.Ordinal).ThenBy(g => g.Id)
                        : query.OrderBy(g => g.ReleaseDate, StringComparer.Ordinal).ThenBy(g => g.Id),
                    _ => query
                };
            }

            var result = query.Select(CreateGameDto).ToList();
            return Ok(result);
        }

        [HttpGet("count")]
        public ActionResult<object> GetCount()
        {
            return Ok(new { totalGames = GameData.Games.Length });
        }

        [HttpGet("{id}")]
        public ActionResult<object> GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Идентификатор игры должен быть положительным числом.", id });
            }

            var game = GameData.Games.FirstOrDefault(g => g.Id == id);
            if (game is null)
            {
                return NotFound(new { message = "Игра с указанным идентификатором не найдена.", id });
            }

            return Ok(CreateGameDto(game));
        }

        [HttpGet("statistics")]
        public ActionResult<object> GetStatistics()
        {
            var games = GameData.Games;

            if (games.Length == 0)
            {
                return Ok(new
                {
                    totalGames = 0,
                    availableGames = 0,
                    unavailableGames = 0,
                    discountedGames = 0,
                    averageRating = 0.0,
                    averageFinalPrice = 0.0,
                    cheapestGame = (object?)null,
                    mostExpensiveGame = (object?)null,
                    highestRatedGame = (object?)null,
                    gamesByGenre = Array.Empty<object>()
                });
            }

            int totalGames = games.Length;
            int availableGames = games.Count(g => g.IsAvailable);
            int unavailableGames = totalGames - availableGames;
            int discountedGames = games.Count(g => g.DiscountPercent > 0);
            double averageRating = Math.Round(games.Average(g => g.Rating), 2);
            double averageFinalPrice = Math.Round(games.Average(CalculateFinalPrice), 2, MidpointRounding.AwayFromZero);

            var cheapest = games.OrderBy(CalculateFinalPrice).ThenBy(g => g.Id).First();
            var mostExpensive = games.OrderByDescending(CalculateFinalPrice).ThenBy(g => g.Id).First();
            var highestRated = games.OrderByDescending(g => g.Rating).ThenBy(g => g.Id).First();

            var gamesByGenre = games
                .GroupBy(g => g.Genre, StringComparer.OrdinalIgnoreCase)
                .Select(group => new
                {
                    genre = group.First().Genre,
                    count = group.Count()
                })
                .OrderByDescending(x => x.count)
                .ThenBy(x => x.genre)
                .ToList();

            return Ok(new
            {
                totalGames,
                availableGames,
                unavailableGames,
                discountedGames,
                averageRating,
                averageFinalPrice,
                cheapestGame = new
                {
                    cheapest.Id,
                    cheapest.Title,
                    finalPrice = CalculateFinalPrice(cheapest)
                },
                mostExpensiveGame = new
                {
                    mostExpensive.Id,
                    mostExpensive.Title,
                    finalPrice = CalculateFinalPrice(mostExpensive)
                },
                highestRatedGame = new
                {
                    highestRated.Id,
                    highestRated.Title,
                    highestRated.Rating
                },
                gamesByGenre
            });
        }

        [HttpGet("compare")]
        public ActionResult<object> CompareGames([FromQuery] int? firstId, [FromQuery] int? secondId)
        {
            if (!firstId.HasValue || !secondId.HasValue)
            {
                return BadRequest(new { message = "Необходимо указать оба параметра: firstId и secondId." });
            }

            if (firstId.Value <= 0 || secondId.Value <= 0)
            {
                return BadRequest(new
                {
                    message = "Идентификаторы игр должны быть положительными числами.",
                    firstId,
                    secondId
                });
            }

            if (firstId.Value == secondId.Value)
            {
                return BadRequest(new
                {
                    message = "Нельзя сравнивать игру саму с собой. Укажите два разных идентификатора.",
                    id = firstId.Value
                });
            }

            var firstGame = GameData.Games.FirstOrDefault(g => g.Id == firstId.Value);
            var secondGame = GameData.Games.FirstOrDefault(g => g.Id == secondId.Value);

            if (firstGame is null || secondGame is null)
            {
                var missingIds = new List<int>();
                if (firstGame is null) missingIds.Add(firstId.Value);
                if (secondGame is null) missingIds.Add(secondId.Value);

                return NotFound(new
                {
                    message = "Одна или обе указанные игры не найдены.",
                    missingIds
                });
            }

            double firstFinalPrice = CalculateFinalPrice(firstGame);
            double secondFinalPrice = CalculateFinalPrice(secondGame);
            double priceDifference = Math.Round(Math.Abs(firstFinalPrice - secondFinalPrice), 2, MidpointRounding.AwayFromZero);
            double ratingDifference = Math.Round(Math.Abs(firstGame.Rating - secondGame.Rating), 2);

            var commonPlatforms = firstGame.Platforms!
                .Intersect(secondGame.Platforms!, StringComparer.OrdinalIgnoreCase)
                .ToArray();

            string cheaperGame = firstFinalPrice < secondFinalPrice
                ? firstGame.Title!
                : secondFinalPrice < firstFinalPrice
                    ? secondGame.Title!
                    : "Одинаковая итоговая стоимость";

            string higherRatedGame = firstGame.Rating > secondGame.Rating
                ? firstGame.Title!
                : secondGame.Rating > firstGame.Rating
                    ? secondGame.Title!
                    : "Одинаковый рейтинг";

            return Ok(new
            {
                firstGame = CreateGameDto(firstGame),
                secondGame = CreateGameDto(secondGame),
                comparison = new
                {
                    priceDifference,
                    ratingDifference,
                    commonPlatforms,
                    cheaperGame,
                    higherRatedGame
                }
            });
        }

        [HttpGet("{id}/recommendations")]
        public ActionResult<IEnumerable<object>> GetRecommendations(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { message = "Идентификатор игры должен быть положительным числом.", id });
            }

            var sourceGame = GameData.Games.FirstOrDefault(g => g.Id == id);
            if (sourceGame is null)
            {
                return NotFound(new { message = "Исходная игра не найдена.", id });
            }

            var recommendations = GameData.Games
                .Where(candidate => candidate.Id != sourceGame.Id && candidate.IsAvailable)
                .Select(candidate =>
                {
                    bool sameGenre = candidate.Genre!.Equals(sourceGame.Genre, StringComparison.OrdinalIgnoreCase);
                    var commonPlatforms = candidate.Platforms!
                        .Intersect(sourceGame.Platforms!, StringComparer.OrdinalIgnoreCase)
                        .ToArray();

                    if (!sameGenre && commonPlatforms.Length == 0)
                    {
                        return null;
                    }

                    double score = 0;
                    var reasons = new List<string>();

                    if (sameGenre)
                    {
                        score += 50;
                        reasons.Add($"Совпадает жанр ({candidate.Genre})");
                    }

                    if (commonPlatforms.Length > 0)
                    {
                        score += commonPlatforms.Length * 15;
                        reasons.Add($"Общие платформы: {string.Join(", ", commonPlatforms)}");
                    }

                    if (Math.Abs(candidate.Rating - sourceGame.Rating) <= 1.0)
                    {
                        score += 10;
                        reasons.Add("Близкий рейтинг");
                    }

                    score += candidate.Rating * 2;
                    score = Math.Round(score, 2);

                    return new
                    {
                        game = CreateGameDto(candidate),
                        similarityScore = score,
                        commonPlatforms,
                        reasons
                    };
                })
                .Where(item => item is not null)
                .OrderByDescending(item => item!.similarityScore)
                .ThenByDescending(item => item!.game.Rating)
                .ThenBy(item => item!.game.Id)
                .Take(5)
                .ToList();

            return Ok(recommendations);
        }

        private static double CalculateFinalPrice(Game game)
        {
            double discountMultiplier = (100.0 - game.DiscountPercent) / 100.0;
            return Math.Round(game.Price * discountMultiplier, 2, MidpointRounding.AwayFromZero);
        }

        private static double CalculateSavings(Game game, double finalPrice)
        {
            return Math.Round(game.Price - finalPrice, 2, MidpointRounding.AwayFromZero);
        }

        private static GameResponseDto CreateGameDto(Game game)
        {
            double originalPrice = Math.Round(game.Price, 2, MidpointRounding.AwayFromZero);
            double finalPrice = CalculateFinalPrice(game);
            double savings = CalculateSavings(game, finalPrice);

            return new GameResponseDto
            {
                Id = game.Id,
                Title = game.Title!,
                Description = game.Description!,
                Genre = game.Genre!,
                Developer = game.Developer!,
                OriginalPrice = originalPrice,
                DiscountPercent = game.DiscountPercent,
                FinalPrice = finalPrice,
                Savings = savings,
                Rating = game.Rating,
                ReleaseDate = game.ReleaseDate!,
                Platforms = game.Platforms!,
                IsAvailable = game.IsAvailable
            };
        }

        private sealed class GameResponseDto
        {
            public int Id { get; set; }
            public string Title { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public string Genre { get; set; } = string.Empty;
            public string Developer { get; set; } = string.Empty;
            public double OriginalPrice { get; set; }
            public int DiscountPercent { get; set; }
            public double FinalPrice { get; set; }
            public double Savings { get; set; }
            public double Rating { get; set; }
            public string ReleaseDate { get; set; } = string.Empty;
            public string[] Platforms { get; set; } = Array.Empty<string>();
            public bool IsAvailable { get; set; }
        }
    }
}
