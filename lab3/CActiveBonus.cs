namespace EnemyEditor
{
    public class CActiveBonus
    {
        private readonly CCountdownTimer timer;

        public string Name { get; }
        public double DamageMultiplier { get; }
        public double CooldownMultiplier { get; }

        public CActiveBonus(string name, double damageMultiplier, double cooldownMultiplier, double duration)
        {
            Name = name;
            DamageMultiplier = damageMultiplier;
            CooldownMultiplier = cooldownMultiplier;
            timer = new CCountdownTimer();
            timer.start(duration);
        }

        public void Update(double delta) => timer.update(delta);

        public bool IsExpired => timer.isFinished();

        public double TimeLeft => timer.getTime();
    }
}
