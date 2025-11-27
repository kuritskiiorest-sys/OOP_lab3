using DuelingClubLab3.Entities;
using DuelingClubLab3.Service.Views;

namespace DuelingClubLab3.Service.Mappers
{
    public static class DuelHistoryMapper
    {
        public static DuelHistoryDto ToDto(
            this DuelHistoryEntity entity,
            WizardEntity winner,
            WizardEntity loser)
        {
            return new DuelHistoryDto
            {
                Id = entity.Id,
                WinnerName = winner?.Name,
                LoserName = loser?.Name,
                TurnLog = entity.TurnLog
            };
        }
    }
}
