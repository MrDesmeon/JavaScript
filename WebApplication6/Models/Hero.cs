namespace WebApplication6.Models
{
    public class Hero
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Class { get; set; } = string.Empty;
        public int Level { get; set; }
        public int Health { get; set; }
        public int MaxHealth { get; set; }
        public int AttackPower { get; set; }
        public int CompletedQuests { get; set; }
        public bool IsAvailable { get; set; }

        public double GetCombatPower()
        {
            double healthRatio = MaxHealth > 0 ? (double)Health / MaxHealth : 0;
            return Math.Round(AttackPower * 2 + Level * 10 + healthRatio * 20 + CompletedQuests * 5, 2);
        }
    }
}
