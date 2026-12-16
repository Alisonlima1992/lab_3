using System;

namespace EnemyEditor
{
    public class CCountdownTimer
    {
        private double targetTime;
        private double elapsed;

        public CCountdownTimer()
        {
            targetTime = 0;
            elapsed = 0;
        }

        public void start(double duration)
        {
            targetTime = Math.Max(0, duration);
            elapsed = 0;
        }

        public void update(double delta)
        {
            if (!isFinished())
                elapsed = Math.Min(targetTime, elapsed + delta);
        }

        public double getTime()
        {
            return targetTime - elapsed;
        }

        public bool isFinished()
        {
            return elapsed >= targetTime;
        }

        public double getProgress()
        {
            return targetTime <= 0 ? 1 : elapsed / targetTime;
        }
    }
}
