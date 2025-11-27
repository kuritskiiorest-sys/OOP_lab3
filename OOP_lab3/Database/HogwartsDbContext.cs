using System.Collections.Generic;
using DuelingClubLab3.Entities;

namespace DuelingClubLab3.Database
{
    public class HogwartsDbContext
    {
        public List<WizardEntity> Wizards { get; set; }
        public List<SpellEntity> Spells { get; set; }
        public List<WizardSpellEntity> WizardSpells { get; set; }
        public List<DuelHistoryEntity> DuelHistories { get; set; }

        public HogwartsDbContext()
        {
            Wizards = new List<WizardEntity>();
            Spells = new List<SpellEntity>();
            WizardSpells = new List<WizardSpellEntity>();
            DuelHistories = new List<DuelHistoryEntity>();

            SeedData();
        }

        private void SeedData()
        {
            // Чарівники
            Wizards.Add(new WizardEntity { Id = 1, Name = "Гаррі Поттер", House = "Гріффіндор" });
            Wizards.Add(new WizardEntity { Id = 2, Name = "Драко Мелфой", House = "Слизерин" });

            // Закляття
            Spells.Add(new SpellEntity { Id = 1, Name = "Експеліармус", Damage = 15 });
            Spells.Add(new SpellEntity { Id = 2, Name = "Ступефай", Damage = 20 });
            Spells.Add(new SpellEntity { Id = 3, Name = "Петрифікус Тоталус", Damage = 25 });

            // Зв'язок чарівників і заклять
            WizardSpells.Add(new WizardSpellEntity { Id = 1, WizardId = 1, SpellId = 1 }); // Гаррі знає Експеліармус
            WizardSpells.Add(new WizardSpellEntity { Id = 2, WizardId = 1, SpellId = 2 }); // Гаррі знає Ступефай

            WizardSpells.Add(new WizardSpellEntity { Id = 3, WizardId = 2, SpellId = 2 }); // Драко знає Ступефай
            WizardSpells.Add(new WizardSpellEntity { Id = 4, WizardId = 2, SpellId = 3 }); // Драко знає Петрифікус
        }
    }
}
