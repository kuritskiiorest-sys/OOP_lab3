using System.Collections.Generic;
using DuelingClubLab3.Entities;

namespace DuelingClubLab3.Repository.Base
{
    public interface ISpellRepository
    {
        SpellEntity GetById(int id);
        IEnumerable<SpellEntity> GetAll();
    }
}
