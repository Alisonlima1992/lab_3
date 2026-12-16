using System.Windows;
using System.Windows.Media;

namespace EnemyEditor
{
    public class CCooldownBoostSphere : CCollectable
    {
        private const double Multiplier = 0.5;
        private const double Duration = 10;

        public CCooldownBoostSphere(Point position, double size, double lifetime)
            : base(position, size, lifetime)
        {
            sprite.Fill = Brushes.DeepSkyBlue;
        }

        public override string? onClick(CGame game, Point mousePosition)
        {
            if (!isMouseOnObject(mousePosition))
                return null;

            game.AddBonus(new CActiveBonus("Перезарядка x0.5", 1.0, Multiplier, Duration));
            return $"Бонус: перезарядка в 2 раза быстрее на {Duration} с";
        }
    }
}
