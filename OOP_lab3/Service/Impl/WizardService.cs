using System.Collections.Generic;
using System.Linq;
using DuelingClubLab3.Database;
using DuelingClubLab3.Repository.Base;
using DuelingClubLab3.Service.Base;
using DuelingClubLab3.Service.Mappers;
using DuelingClubLab3.Service.Views;

namespace DuelingClubLab3.Service.Impl
{
    public class WizardService : IWizardService
    {
        private readonly IWizardRepository _wizardRepo;
        private readonly IWizardSpellRepository _wizardSpellRepo;
        private readonly ISpellRepository _spellRepo;
        private readonly HogwartsDbContext _db;

        public WizardService(
            IWizardRepository wizardRepo,
            IWizardSpellRepository wizardSpellRepo,
            ISpellRepository spellRepo,
            HogwartsDbContext db)
        {
            _wizardRepo = wizardRepo;
            _wizardSpellRepo = wizardSpellRepo;
            _spellRepo = spellRepo;
            _db = db;
        }

        public IEnumerable<WizardDto> GetAllWizards()
        {
            var wizards = _wizardRepo.GetAll();
            var allSpells = _spellRepo.GetAll();
            var allWizardSpells = _db.WizardSpells;

            return wizards.Select(w => w.ToDto(allWizardSpells, allSpells));
        }

        public WizardDto GetWizardById(int id)
        {
            var wizard = _wizardRepo.GetById(id);
            if (wizard == null) return null;

            var allSpells = _spellRepo.GetAll();
            var allWizardSpells = _db.WizardSpells;

            return wizard.ToDto(allWizardSpells, allSpells);
        }
    }
}
