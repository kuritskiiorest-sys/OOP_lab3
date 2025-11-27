namespace DuelingClubLab3.Entities
{
    // Зв'язок Many-to-Many між Wizards і Spells
    public class WizardSpellEntity
    {
        public int Id { get; set; }
        public int WizardId { get; set; }
        public int SpellId { get; set; }
    }
}