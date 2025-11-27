using System.Collections.Generic;
using DuelingClubLab3.Service.Views;

namespace DuelingClubLab3.Service.Base
{
    public interface IDuelService
    {
        DuelHistoryDto HostDuel(int wizard1Id, int wizard2Id);
        IEnumerable<DuelHistoryDto> GetAllDuels();
    }
}
