using WebApplication6.Models;

namespace WebApplication6.Data
{
    public static class GuildData
    {
        public static List<Hero> Heroes { get; } = new()
        {
            new Hero { Id = 1, Name = "Артур", Class = "Warrior", Level = 12, Health = 220, MaxHealth = 220, AttackPower = 55, CompletedQuests = 14, IsAvailable = true },
            new Hero { Id = 2, Name = "Мерлин", Class = "Mage", Level = 15, Health = 140, MaxHealth = 140, AttackPower = 80, CompletedQuests = 20, IsAvailable = true },
            new Hero { Id = 3, Name = "Лира", Class = "Rogue", Level = 8, Health = 110, MaxHealth = 130, AttackPower = 48, CompletedQuests = 7, IsAvailable = true },
            new Hero { Id = 4, Name = "Торин", Class = "Warrior", Level = 10, Health = 180, MaxHealth = 200, AttackPower = 50, CompletedQuests = 9, IsAvailable = false },
            new Hero { Id = 5, Name = "Эльвира", Class = "Archer", Level = 6, Health = 90, MaxHealth = 120, AttackPower = 35, CompletedQuests = 4, IsAvailable = true },
            new Hero { Id = 6, Name = "Гендальф", Class = "Mage", Level = 18, Health = 160, MaxHealth = 160, AttackPower = 90, CompletedQuests = 25, IsAvailable = false },
            new Hero { Id = 7, Name = "Робин", Class = "Archer", Level = 4, Health = 100, MaxHealth = 100, AttackPower = 26, CompletedQuests = 2, IsAvailable = true },
            new Hero { Id = 8, Name = "Утер", Class = "Paladin", Level = 14, Health = 240, MaxHealth = 240, AttackPower = 60, CompletedQuests = 15, IsAvailable = true },
            new Hero { Id = 9, Name = "Клара", Class = "Cleric", Level = 7, Health = 80, MaxHealth = 130, AttackPower = 22, CompletedQuests = 6, IsAvailable = true },
            new Hero { Id = 10, Name = "Гаррет", Class = "Rogue", Level = 11, Health = 140, MaxHealth = 140, AttackPower = 62, CompletedQuests = 11, IsAvailable = true },
            new Hero { Id = 11, Name = "Бран", Class = "Warrior", Level = 3, Health = 70, MaxHealth = 110, AttackPower = 20, CompletedQuests = 1, IsAvailable = true },
            new Hero { Id = 12, Name = "Селена", Class = "Mage", Level = 9, Health = 125, MaxHealth = 125, AttackPower = 54, CompletedQuests = 8, IsAvailable = true },
            new Hero { Id = 13, Name = "Дункан", Class = "Paladin", Level = 12, Health = 200, MaxHealth = 200, AttackPower = 55, CompletedQuests = 14, IsAvailable = true },
            new Hero { Id = 14, Name = "Фенрис", Class = "Rogue", Level = 5, Health = 60, MaxHealth = 115, AttackPower = 38, CompletedQuests = 3, IsAvailable = false },
            new Hero { Id = 15, Name = "Аврора", Class = "Cleric", Level = 13, Health = 170, MaxHealth = 170, AttackPower = 45, CompletedQuests = 12, IsAvailable = true }
        };

        public static List<Quest> Quests { get; } = new()
        {
            new Quest { Id = 1, Title = "Очистка подвала от крыс", Description = "В таверне завелись гигантские крысы.", Difficulty = "Easy", MinLevel = 1, Reward = 50, Status = "Available", AssignedHeroId = null },
            new Quest { Id = 2, Title = "Сопровождение каравана", Description = "Доставить товары в соседний город.", Difficulty = "Easy", MinLevel = 3, Reward = 120, Status = "Available", AssignedHeroId = null },
            new Quest { Id = 3, Title = "Засада гоблинов", Description = "Разогнать лагерь гоблинов на тракте.", Difficulty = "Medium", MinLevel = 5, Reward = 300, Status = "InProgress", AssignedHeroId = 4 },
            new Quest { Id = 4, Title = "Пропавший артефакт", Description = "Найти украденный амулет в старых руинах.", Difficulty = "Medium", MinLevel = 6, Reward = 450, Status = "Available", AssignedHeroId = null },
            new Quest { Id = 5, Title = "Охота на грифона", Description = "Защитить фермы от свирепого грифона.", Difficulty = "Hard", MinLevel = 10, Reward = 800, Status = "Available", AssignedHeroId = null },
            new Quest { Id = 6, Title = "Штурм крепости орков", Description = "Зачистить передовой форпост орков.", Difficulty = "Hard", MinLevel = 11, Reward = 1100, Status = "InProgress", AssignedHeroId = 14 },
            new Quest { Id = 7, Title = "Проклятие некроманта", Description = "Остановить ритуал в заброшенном склепе.", Difficulty = "Hard", MinLevel = 12, Reward = 1350, Status = "Available", AssignedHeroId = null },
            new Quest { Id = 8, Title = "Логово древнего дракона", Description = "Сразиться с огненным драконом на вершине горы.", Difficulty = "Legendary", MinLevel = 14, Reward = 5000, Status = "Available", AssignedHeroId = null },
            new Quest { Id = 9, Title = "Тайна Забытого Храма", Description = "Победить стража древних врат.", Difficulty = "Legendary", MinLevel = 15, Reward = 4200, Status = "InProgress", AssignedHeroId = 6 },
            new Quest { Id = 10, Title = "Доставка посылки", Description = "Передать важное письмо страже.", Difficulty = "Easy", MinLevel = 1, Reward = 40, Status = "Completed", AssignedHeroId = 7 }
        };
    }
}
