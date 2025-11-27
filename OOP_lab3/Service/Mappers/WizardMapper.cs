using System.Collections.Generic;
using System.Linq;
using DuelingClubLab3.Entities;
using DuelingClubLab3.Service.Views;

namespace DuelingClubLab3.Service.Mappers
{
    public static class WizardMapper
    {
        public static WizardDto ToDto(
            this WizardEntity entity,
            IEnumerable<WizardSpellEntity> wizardSpells,
            IEnumerable<SpellEntity> allSpells)
        {
            var dto = new WizardDto
            {
                Id = entity.Id,
                Name = entity.Name,
                House = entity.House
            };

            var spellIds = wizardSpells.Where(ws => ws.WizardId == entity.Id)
                .Select(ws => ws.SpellId)
                .ToList();

            dto.KnownSpells = allSpells
                .Where(s => spellIds.Contains(s.Id))
                .Select(s => s.ToDto())
                .ToList();

            return dto;
        }
    }
}