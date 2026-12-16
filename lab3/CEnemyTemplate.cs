using System;
using System.Text.Json.Serialization;

namespace EnemyEditor
{
    public class CEnemyTemplate
    {
        [JsonInclude]
        public string Name { get; private set; }

        [JsonInclude]
        public string IconName { get; private set; }

        [JsonInclude]
        public int BaseLife { get; private set; }

        [JsonInclude]
        public double LifeModifier { get; private set; }

        [JsonInclude]
        public int BaseGold { get; private set; }

        [JsonInclude]
        public double GoldModifier { get; private set; }

        [JsonInclude]
        public double SpawnChance { get; private set; }

        public CEnemyTemplate(string name, string iconName, int baseLife,
            double lifeModifier, int baseGold,
            double goldModifier, double spawnChance)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя противника не может быть пустым.");
            if (baseLife <= 0)
                throw new ArgumentException("BaseLife должно быть больше 0.");
            if (lifeModifier < 1)
                throw new ArgumentException("LifeModifier должен быть не меньше 1.");
            if (baseGold < 0)
                throw new ArgumentException("BaseGold не может быть отрицательным.");
            if (goldModifier < 1)
                throw new ArgumentException("GoldModifier должен быть не меньше 1.");
            if (spawnChance < 0)
                throw new ArgumentException("SpawnChance не может быть отрицательным.");

            Name = name.Trim();
            IconName = iconName ?? "";
            BaseLife = baseLife;
            LifeModifier = lifeModifier;
            BaseGold = baseGold;
            GoldModifier = goldModifier;
            SpawnChance = spawnChance;
        }
    }
}
