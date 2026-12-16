using System.Windows;
using System.Windows.Media;

namespace EnemyEditor
{
    public class CGoldSphere : CCollectable
    {
        public CGoldSphere(Point position, double size, double lifetime)
            : base(position, size, lifetime)
        {
            sprite.Fill = Brushes.Gold;
        }

        public override string? onClick(CGame game, Point mousePosition)
        {
            if (!isMouseOnObject(mousePosition))
                return null;

            BigNumber gold = game.EnemyGold * new BigNumber(2);
            BigNumber minimum = new BigNumber(10);
            if (gold < minimum)
                gold = minimum;

            game.Player.AddGold(gold);
            return $"Бонус: +{gold} золота";
        }
    }
}
