using System.Collections.Generic;
using DuelingClubLab3.Entities;

namespace DuelingClubLab3.Repository.Base
{
    public interface IWizardSpellRepository
    {
        IEnumerable<WizardSpellEntity> GetByWizardId(int wizardId);
        void Add(WizardSpellEntity ws);
    }
}
