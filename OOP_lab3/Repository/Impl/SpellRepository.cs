using System.Collections.Generic;
using System.Linq;
using DuelingClubLab3.Database;
using DuelingClubLab3.Entities;
using DuelingClubLab3.Repository.Base;

namespace DuelingClubLab3.Repository.Impl
{
    public class SpellRepository : ISpellRepository
    {
        private readonly HogwartsDbContext _db;

        public SpellRepository(HogwartsDbContext db)
        {
            _db = db;
        }

        public SpellEntity GetById(int id) => _db.Spells.FirstOrDefault(s => s.Id == id);

        public IEnumerable<SpellEntity> GetAll() => _db.Spells;
    }
}
