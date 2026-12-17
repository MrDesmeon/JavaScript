namespace WebA.Models
{
    public class Game
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Genre { get; set; }
        public string? Developer { get; set; }
        public double Price { get; set; }
        public int DiscountPercent { get; set; }
        public double Rating { get; set; }
        public string? ReleaseDate { get; set; }
        public string[]? Platforms { get; set; }
        public bool IsAvailable { get; set; }
    }
}
