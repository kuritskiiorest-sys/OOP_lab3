using System.Collections.Generic;
using System.Linq;
using DuelingClubLab3.Database;
using DuelingClubLab3.Entities;
using DuelingClubLab3.Repository.Base;

namespace DuelingClubLab3.Repository.Impl
{
    public class WizardRepository : IWizardRepository
    {
        private readonly HogwartsDbContext _db;

        public WizardRepository(HogwartsDbContext db)
        {
            _db = db;
        }

        public WizardEntity GetById(int id) => _db.Wizards.FirstOrDefault(w => w.Id == id);

        public IEnumerable<WizardEntity> GetAll() => _db.Wizards;

        public WizardEntity Create(WizardEntity wizard)
        {
            wizard.Id = _db.Wizards.Count > 0 ? _db.Wizards.Max(w => w.Id) + 1 : 1;
            _db.Wizards.Add(wizard);
            return wizard;
        }

        public void Update(WizardEntity wizard)
        {
            var existing = GetById(wizard.Id);
            if (existing == null) return;

            existing.Name = wizard.Name;
            existing.House = wizard.House;
        }

        public void Delete(int id)
        {
            var existing = GetById(id);
            if (existing != null)
            {
                _db.Wizards.Remove(existing);
            }
        }
    }
}
