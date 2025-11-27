using System.Collections.Generic;
using System.Linq;
using DuelingClubLab3.Database;
using DuelingClubLab3.Entities;
using DuelingClubLab3.Repository.Base;

namespace DuelingClubLab3.Repository.Impl
{
    public class WizardSpellRepository : IWizardSpellRepository
    {
        private readonly HogwartsDbContext _db;

        public WizardSpellRepository(HogwartsDbContext db)
        {
            _db = db;
        }

        public IEnumerable<WizardSpellEntity> GetByWizardId(int wizardId)
        {
            return _db.WizardSpells.Where(ws => ws.WizardId == wizardId);
        }

        public void Add(WizardSpellEntity ws)
        {
            ws.Id = _db.WizardSpells.Count > 0 ? _db.WizardSpells.Max(x => x.Id) + 1 : 1;
            _db.WizardSpells.Add(ws);
        }
    }
}