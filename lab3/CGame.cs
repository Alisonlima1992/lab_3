using System;
using System.Collections.Generic;
using System.Linq;

namespace EnemyEditor
{
    public class CGame
    {
        private readonly List<CEnemyTemplate> templates;
        private readonly Random random = new Random();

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

        public void Hit()
        {
            if (CurrentEnemy == null || EnemyHealth.IsZero)
                return;

            if (Player.Damage >= EnemyHealth)
            {
                Player.AddGold(EnemyGold);
                EnemiesKilled++;
                SpawnNext();
            }
            else
            {
                EnemyHealth = EnemyHealth - Player.Damage;
            }
        }

        public bool TryUpgrade()
        {
            return Player.TryUpgrade();
        }
    }
}
