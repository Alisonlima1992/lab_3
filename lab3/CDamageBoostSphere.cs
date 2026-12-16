using System.Windows;
using System.Windows.Media;

namespace EnemyEditor
{
    public class CDamageBoostSphere : CCollectable
    {
        private const double Multiplier = 2.0;
        private const double Duration = 10;

        public CDamageBoostSphere(Point position, double size, double lifetime)
            : base(position, size, lifetime)
        {
            sprite.Fill = Brushes.OrangeRed;
        }

        public override string? onClick(CGame game, Point mousePosition)
        {
            if (!isMouseOnObject(mousePosition))
                return null;

            game.AddBonus(new CActiveBonus($"Урон x{Multiplier}", Multiplier, 1.0, Duration));
            return $"Бонус: урон x{Multiplier} на {Duration} с";
        }
    }
}
