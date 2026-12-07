namespace WebApplication6.Models
{
    public class Quest
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Difficulty { get; set; } = string.Empty;
        public int MinLevel { get; set; }
        public int Reward { get; set; }
        public string Status { get; set; } = string.Empty;
        public int? AssignedHeroId { get; set; }
    }
}
