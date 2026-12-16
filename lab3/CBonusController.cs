using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace EnemyEditor
{
    public class CBonusController
    {
        private const double MinSpawnInterval = 3;
        private const double MaxSpawnInterval = 6;
        private const double SphereLifetime = 3;
        private const double MinSize = 30;
        private const double MaxSize = 42;

        private readonly List<CCollectable> spheres = new List<CCollectable>();
        private readonly Random rng = new Random();
        private readonly CGame game;
        private double timeToNextSpawn;

        private readonly Canvas scene;
        private readonly ListBox log;

        public CBonusController(CGame game, Canvas scene, ListBox log)
        {
            this.game = game;
            this.scene = scene;
            this.log = log;
            timeToNextSpawn = NextInterval();
        }

        private double NextInterval() => rng.NextDouble() * (MaxSpawnInterval - MinSpawnInterval) + MinSpawnInterval;

        public void Update(double delta)
        {
            timeToNextSpawn -= delta;
            if (timeToNextSpawn <= 0)
            {
                SpawnSphere();
                timeToNextSpawn = NextInterval();
            }

            for (int i = spheres.Count - 1; i >= 0; i--)
            {
                if (spheres[i].updateLifetime(delta))
                    RemoveSphere(spheres[i]);
            }
        }

        private void SpawnSphere()
        {
            double width = scene.ActualWidth;
            double height = scene.ActualHeight;
            if (width <= MaxSize || height <= MaxSize)
                return;

            double size = rng.NextDouble() * (MaxSize - MinSize) + MinSize;
            var position = new Point(rng.NextDouble() * (width - size), rng.NextDouble() * (height - size));

            CCollectable sphere = rng.Next(3) switch
            {
                0 => new CDamageBoostSphere(position, size, SphereLifetime),
                1 => new CCooldownBoostSphere(position, size, SphereLifetime),
                _ => new CGoldSphere(position, size, SphereLifetime)
            };

            spheres.Add(sphere);
            scene.Children.Add(sphere.getSprite());
        }

        private void RemoveSphere(CCollectable sphere)
        {
            scene.Children.Remove(sphere.getSprite());
            spheres.Remove(sphere);
        }

        public bool MouseClick(Point mousePosition)
        {
            for (int i = spheres.Count - 1; i >= 0; i--)
            {
                string? message = spheres[i].onClick(game, mousePosition);
                if (message != null)
                {
                    RemoveSphere(spheres[i]);
                    log.Items.Insert(0, message);
                    return true;
                }
            }
            return false;
        }
    }
}
