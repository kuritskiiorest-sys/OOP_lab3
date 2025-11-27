using DuelingClubLab3.Entities;
using DuelingClubLab3.Service.Views;

namespace DuelingClubLab3.Service.Mappers
{
    public static class SpellMapper
    {
        public static SpellDto ToDto(this SpellEntity entity)
        {
            return new SpellDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Damage = entity.Damage
            };
        }
    }
}

