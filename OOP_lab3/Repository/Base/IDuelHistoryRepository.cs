using System.Collections.Generic;
using DuelingClubLab3.Entities;

namespace DuelingClubLab3.Repository.Base
{
    public interface IDuelHistoryRepository
    {
        DuelHistoryEntity Create(DuelHistoryEntity duel);
        IEnumerable<DuelHistoryEntity> GetAll();
    }
}
