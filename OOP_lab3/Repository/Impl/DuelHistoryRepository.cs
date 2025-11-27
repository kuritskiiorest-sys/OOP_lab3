using System.Collections.Generic;
using System.Linq;
using DuelingClubLab3.Database;
using DuelingClubLab3.Entities;
using DuelingClubLab3.Repository.Base;

namespace DuelingClubLab3.Repository.Impl
{
    public class DuelHistoryRepository : IDuelHistoryRepository
    {
        private readonly HogwartsDbContext _db;

        public DuelHistoryRepository(HogwartsDbContext db)
        {
            _db = db;
        }

        public DuelHistoryEntity Create(DuelHistoryEntity duel)
        {
            duel.Id = _db.DuelHistories.Count > 0 ? _db.DuelHistories.Max(d => d.Id) + 1 : 1;
            _db.DuelHistories.Add(duel);
            return duel;
        }

        public IEnumerable<DuelHistoryEntity> GetAll() => _db.DuelHistories;
    }
}
