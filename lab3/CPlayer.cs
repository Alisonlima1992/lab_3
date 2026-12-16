namespace EnemyEditor
{
    public class CPlayer
    {
        public BigNumber Gold { get; private set; }
        public BigNumber Damage { get; private set; }
        public BigNumber UpgradeCost { get; private set; }

        public double DamageModifier { get; private set; }

        public double UpgradeModifier { get; private set; }

        public int UpgradeLevel { get; private set; }

        public CPlayer()
        {
            Gold = new BigNumber(0);
            Damage = new BigNumber(1);
            UpgradeCost = new BigNumber(100);
            DamageModifier = 1.2;
            UpgradeModifier = 1.2;
            UpgradeLevel = 1;
        }

        public void AddGold(BigNumber amount)
        {
            Gold = Gold + amount;
        }
        public bool TryUpgrade()
        {
            if (Gold < UpgradeCost)
                return false;

            Gold = Gold - UpgradeCost;
            BigNumber newDamage = Damage * DamageModifier;
            if (newDamage <= Damage)
                newDamage = Damage + new BigNumber(1);
            Damage = newDamage;

            UpgradeCost = UpgradeCost * (UpgradeModifier * UpgradeLevel);
            UpgradeLevel++;

            return true;
        }
    }
}
