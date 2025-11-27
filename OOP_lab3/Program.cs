using System;
using DuelingClubLab3.Database;
using DuelingClubLab3.Repository.Base;
using DuelingClubLab3.Repository.Impl;
using DuelingClubLab3.Service.Base;
using DuelingClubLab3.Service.Impl;

namespace DuelingClubLab3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // 1. Створюємо "БД"
            var db = new HogwartsDbContext();

            // 2. Створюємо репозиторії
            IWizardRepository wizardRepo = new WizardRepository(db);
            ISpellRepository spellRepo = new SpellRepository(db);
            IWizardSpellRepository wizardSpellRepo = new WizardSpellRepository(db);
            IDuelHistoryRepository duelHistoryRepo = new DuelHistoryRepository(db);

            // 3. Створюємо сервіси
            IWizardService wizardService = new WizardService(
                wizardRepo,
                wizardSpellRepo,
                spellRepo,
                db);

            IDuelService duelService = new DuelService(
                wizardRepo,
                wizardSpellRepo,
                spellRepo,
                duelHistoryRepo,
                db);

            // 4. Виводимо всіх чарівників
            Console.WriteLine("Список чарівників у базі:");
            foreach (var w in wizardService.GetAllWizards())
            {
                Console.WriteLine($"[{w.Id}] {w.Name} ({w.House}) — знає закляття: {string.Join(", ", w.KnownSpells.ConvertAll(s => s.Name))}");
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу, щоб провести дуель між 1 та 2...");
            Console.ReadKey();

            // 5. Проводимо дуель між Гаррі (1) та Драко (2)
            var duel = duelService.HostDuel(1, 2);

            Console.WriteLine("\n=== Результати дуелі ===");
            Console.WriteLine(duel.TurnLog);

            Console.WriteLine("\n=== Історія всіх дуелей у БД ===");
            foreach (var d in duelService.GetAllDuels())
            {
                Console.WriteLine($"\nДуель #{d.Id}");
                Console.WriteLine($"Переможець: {d.WinnerName}, Програв: {d.LoserName}");
                Console.WriteLine(d.TurnLog);
            }

            Console.WriteLine("\nГотово. Натисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}

