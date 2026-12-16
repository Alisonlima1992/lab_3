using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace EnemyEditor
{
    public abstract class CCollectable
    {
        private readonly Point position;
        protected Size size;
        private double lifetime;
        protected Ellipse sprite;

        protected CCollectable(Point position, double size, double lifetime)
        {
            this.position = position;
            this.size = new Size(size, size);
            this.lifetime = lifetime;

            sprite = new Ellipse
            {
                Fill = Brushes.Gold,
                Stroke = Brushes.Black,
                StrokeThickness = 2,
                Width = size,
                Height = size,
                RenderTransform = new TranslateTransform(position.X, position.Y)
            };
        }

        public Ellipse getSprite() => sprite;

        public bool isMouseOnObject(Point mousePosition)
        {
            double radius = size.Width / 2;
            double dx = mousePosition.X - (position.X + radius);
            double dy = mousePosition.Y - (position.Y + radius);
            return dx * dx + dy * dy <= radius * radius;
        }

        public bool updateLifetime(double delta)
        {
            lifetime -= delta;
            return lifetime <= 0;
        }

        public abstract string? onClick(CGame game, Point mousePosition);
    }
}
