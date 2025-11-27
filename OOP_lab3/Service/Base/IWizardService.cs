using System.Collections.Generic;
using DuelingClubLab3.Service.Views;

namespace DuelingClubLab3.Service.Base
{
    public interface IWizardService
    {
        IEnumerable<WizardDto> GetAllWizards();
        WizardDto GetWizardById(int id);
    }
}
