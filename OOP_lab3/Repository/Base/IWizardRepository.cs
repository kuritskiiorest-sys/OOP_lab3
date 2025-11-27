using System.Collections.Generic;
using DuelingClubLab3.Entities;

namespace DuelingClubLab3.Repository.Base
{
    public interface IWizardRepository
    {
        WizardEntity GetById(int id);
        IEnumerable<WizardEntity> GetAll();
        WizardEntity Create(WizardEntity wizard);
        void Update(WizardEntity wizard);
        void Delete(int id);
    }
}