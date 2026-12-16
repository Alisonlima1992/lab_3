using System;

namespace EnemyEditor
{
    public class CPlayer
    {
        private const double MinCooldown = 0.1;

        private readonly CCountdownTimer attackTimer;

        public BigNumber Gold { get; private set; }
        public BigNumber Damage { get; private set; }
        public BigNumber UpgradeCost { get; private set; }
        public double DamageModifier { get; private set; }
        public double UpgradeModifier { get; private set; }
        public int UpgradeLevel { get; private set; }
        public double AttackCooldown { get; private set; }
        public BigNumber CooldownUpgradeCost { get; private set; }
        public double CooldownModifier { get; private set; }
        public int CooldownLevel { get; private set; }

        public CPlayer()
        {
            Gold = new BigNumber(0);
            Damage = new BigNumber(1);
            UpgradeCost = new BigNumber(100);
            DamageModifier = 1.2;
            UpgradeModifier = 1.2;
            UpgradeLevel = 1;

            AttackCooldown = 0.6;
            CooldownUpgradeCost = new BigNumber(50);
            CooldownModifier = 0.85;
            CooldownLevel = 1;

            attackTimer = new CCountdownTimer();
        }

        public bool CanAttack => attackTimer.isFinished();
        public double CooldownLeft => attackTimer.getTime();
        public double CooldownProgress => attackTimer.getProgress();

        public bool TryStartAttack(double cooldownMultiplier)
        {
            if (!CanAttack)
                return false;

            attackTimer.start(AttackCooldown * cooldownMultiplier);
            return true;
        }

        public void Update(double delta)
        {
            attackTimer.update(delta);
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

        public bool TryUpgradeCooldown()
        {
            if (AttackCooldown <= MinCooldown)
                return false;
            if (Gold < CooldownUpgradeCost)
                return false;

            Gold = Gold - CooldownUpgradeCost;
            AttackCooldown = Math.Max(MinCooldown, AttackCooldown * CooldownModifier);
            CooldownUpgradeCost = CooldownUpgradeCost * (UpgradeModifier * CooldownLevel);
            CooldownLevel++;
            return true;
        }

        public bool IsCooldownMaxed => AttackCooldown <= MinCooldown;
    }
}
