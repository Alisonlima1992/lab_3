using System;
using System.Collections.Generic;
using System.Linq;

namespace EnemyEditor
{
    public class CGame
    {
        private readonly List<CEnemyTemplate> templates;
        private readonly Random random = new Random();
        private readonly List<CActiveBonus> activeBonuses = new List<CActiveBonus>();

        public CPlayer Player { get; private set; }
        public CEnemyTemplate? CurrentEnemy { get; private set; }
        public BigNumber EnemyHealth { get; private set; }
        public BigNumber EnemyMaxHealth { get; private set; }
        public BigNumber EnemyGold { get; private set; }
        public int EnemiesKilled { get; private set; }

        public CGame(List<CEnemyTemplate> templates)
        {
            this.templates = templates ?? new List<CEnemyTemplate>();
            Player = new CPlayer();
            EnemyHealth = new BigNumber();
            EnemyMaxHealth = new BigNumber();
            EnemyGold = new BigNumber();

            SpawnNext();
        }

        public IReadOnlyList<CActiveBonus> ActiveBonuses => activeBonuses;

        public void AddBonus(CActiveBonus bonus)
        {
            activeBonuses.Add(bonus);
        }

        public double DamageMultiplier => activeBonuses.Aggregate(1.0, (m, b) => m * b.DamageMultiplier);

        public double CooldownMultiplier => activeBonuses.Aggregate(1.0, (m, b) => m * b.CooldownMultiplier);

        public BigNumber CurrentDamage => Player.Damage * DamageMultiplier;

        public void Update(double delta)
        {
            Player.Update(delta);

            foreach (var bonus in activeBonuses)
                bonus.Update(delta);
            activeBonuses.RemoveAll(b => b.IsExpired);
        }

        public void SpawnNext()
        {
            CurrentEnemy = ChooseTemplate();
            if (CurrentEnemy == null)
            {
                EnemyHealth = new BigNumber();
                EnemyMaxHealth = new BigNumber();
                EnemyGold = new BigNumber();
                return;
            }

            BigNumber life = new BigNumber(CurrentEnemy.BaseLife);
            BigNumber gold = new BigNumber(CurrentEnemy.BaseGold);
            for (int i = 0; i < EnemiesKilled; i++)
            {
                life = life * CurrentEnemy.LifeModifier;
                gold = gold * CurrentEnemy.GoldModifier;
            }

            if (life.IsZero)
                life = new BigNumber(1);

            EnemyMaxHealth = life;
            EnemyHealth = life;
            EnemyGold = gold;
        }

        private CEnemyTemplate? ChooseTemplate()
        {
            if (templates.Count == 0)
                return null;

            double sum = templates.Sum(t => t.SpawnChance);
            if (sum <= 0)
                return templates[random.Next(templates.Count)];

            double roll = random.NextDouble() * sum;
            double accumulated = 0;
            foreach (var t in templates)
            {
                accumulated += t.SpawnChance;
                if (roll < accumulated)
                    return t;
            }
            return templates[templates.Count - 1];
        }

        public bool Hit()
        {
            if (CurrentEnemy == null || EnemyHealth.IsZero)
                return false;

            if (!Player.TryStartAttack(CooldownMultiplier))
                return false;

            BigNumber damage = CurrentDamage;
            if (damage >= EnemyHealth)
            {
                Player.AddGold(EnemyGold);
                EnemiesKilled++;
                SpawnNext();
            }
            else
            {
                EnemyHealth = EnemyHealth - damage;
            }
            return true;
        }

        public bool TryUpgrade() => Player.TryUpgrade();

        public bool TryUpgradeCooldown() => Player.TryUpgradeCooldown();
    }
}
