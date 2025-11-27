namespace DuelingClubLab3.Entities
{
    // Таблиця "DuelHistories"
    public class DuelHistoryEntity
    {
        public int Id { get; set; }

        public int WinnerId { get; set; }
        public int LoserId { get; set; }

        // Тут зберігаємо повний текстовий лог дуелі
        public string TurnLog { get; set; }
    }
}
