using System.Collections.Generic;

namespace DuelingClubLab3.Service.Views
{
    public class WizardDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string House { get; set; }
        public List<SpellDto> KnownSpells { get; set; } = new();
    }
}
