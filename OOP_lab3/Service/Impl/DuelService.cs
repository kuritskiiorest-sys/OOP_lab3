using System;
using System.Collections.Generic;
using System.Linq;
using DuelingClubLab3.Database;
using DuelingClubLab3.Entities;
using DuelingClubLab3.Repository.Base;
using DuelingClubLab3.Service.Base;
using DuelingClubLab3.Service.Mappers;
using DuelingClubLab3.Service.Views;

namespace DuelingClubLab3.Service.Impl
{
    public class DuelService : IDuelService
    {
        private readonly IWizardRepository _wizardRepo;
        private readonly IWizardSpellRepository _wizardSpellRepo;
        private readonly ISpellRepository _spellRepo;
        private readonly IDuelHistoryRepository _duelHistoryRepo;
        private readonly HogwartsDbContext _db;
        private readonly Random _rand = new Random();

        public DuelService(
            IWizardRepository wizardRepo,
            IWizardSpellRepository wizardSpellRepo,
            ISpellRepository spellRepo,
            IDuelHistoryRepository duelHistoryRepo,
            HogwartsDbContext db)
        {
            _wizardRepo = wizardRepo;
            _wizardSpellRepo = wizardSpellRepo;
            _spellRepo = spellRepo;
            _duelHistoryRepo = duelHistoryRepo;
            _db = db;
        }

        public DuelHistoryDto HostDuel(int wizard1Id, int wizard2Id)
        {
            var w1 = _wizardRepo.GetById(wizard1Id);
            var w2 = _wizardRepo.GetById(wizard2Id);

            if (w1 == null || w2 == null)
                throw new ArgumentException("Невірні ідентифікатори чарівників для дуелі.");

            int hp1 = 100;
            int hp2 = 100;

            var logLines = new List<string>();

            logLines.Add($"Початок дуелі між {w1.Name} ({w1.House}) та {w2.Name} ({w2.House})!");
            
            // Отримуємо закляття, які знають чарівники
            var w1Spells = _wizardSpellRepo.GetByWizardId(w1.Id).ToList();
            var w2Spells = _wizardSpellRepo.GetByWizardId(w2.Id).ToList();

            if (!w1Spells.Any() || !w2Spells.Any())
            {
                logLines.Add("Один з чарівників не знає заклять. Дуель неможлива.");
            }
            else
            {
                while (hp1 > 0 && hp2 > 0)
                {
                    // Хід 1 чарівника
                    var s1 = GetRandomSpell(w1Spells);
                    hp2 -= s1.Damage;
                    if (hp2 < 0) hp2 = 0;

                    logLines.Add($"{w1.Name} використовує {s1.Name} ({s1.Damage} шкоди). {w2.Name}: {hp2} HP");

                    if (hp2 <= 0) break;

                    // Хід 2 чарівника
                    var s2 = GetRandomSpell(w2Spells);
                    hp1 -= s2.Damage;
                    if (hp1 < 0) hp1 = 0;

                    logLines.Add($"{w2.Name} використовує {s2.Name} ({s2.Damage} шкоди). {w1.Name}: {hp1} HP");
                }
            }

            var winner = hp1 > 0 ? w1 : w2;
            var loser = hp1 > 0 ? w2 : w1;

            logLines.Add($"Переможець: {winner.Name}, Переможений: {loser.Name}");

            var duelEntity = new DuelHistoryEntity
            {
                WinnerId = winner.Id,
                LoserId = loser.Id,
                TurnLog = string.Join(Environment.NewLine, logLines)
            };

            duelEntity = _duelHistoryRepo.Create(duelEntity);

            return duelEntity.ToDto(winner, loser);
        }

        public IEnumerable<DuelHistoryDto> GetAllDuels()
        {
            var duels = _duelHistoryRepo.GetAll().ToList();
            var wizards = _db.Wizards.ToDictionary(w => w.Id, w => w);

            foreach (var duel in duels)
            {
                wizards.TryGetValue(duel.WinnerId, out var win);
                wizards.TryGetValue(duel.LoserId, out var lose);

                yield return duel.ToDto(win, lose);
            }
        }

        private SpellEntity GetRandomSpell(IEnumerable<WizardSpellEntity> wizardSpells)
        {
            var list = wizardSpells.ToList();
            var ws = list[_rand.Next(list.Count)];
            return _spellRepo.GetById(ws.SpellId);
        }
    }
}
