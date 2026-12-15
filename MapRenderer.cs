#nullable disable

using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic; // Make sure this is also here for List<T>

namespace FifthFrontierWar
{
    public class HexHoverEventArgs : EventArgs
    {
        public string Hex { get; set; }
        public Point Position { get; set; }

        public HexHoverEventArgs(string hex, Point position)
        {
            Hex = hex;
            Position = position;
        }
    }

    public class MapRenderer : Control
    {
        private float zoom = 1.0f;
        private Point pan = new Point(0, 0);
        private List<Hexagon> hexagons = new List<Hexagon>();

        public event EventHandler<HexHoverEventArgs> HexHover;

        public MapRenderer()
        {
            this.DoubleBuffered = true;
            this.Paint += (object sender, PaintEventArgs e) => MapRenderer_Paint(sender, e);
            this.MouseMove += (object sender, MouseEventArgs e) => MapRenderer_MouseMove(sender, e);
        }

        private void MapRenderer_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.TranslateTransform(pan.X, pan.Y);
            e.Graphics.ScaleTransform(zoom, zoom);

            foreach (var hexagon in hexagons)
            {
                hexagon.Draw(e.Graphics);
            }
        }

        private void MapRenderer_MouseMove(object sender, MouseEventArgs e)
        {
            Point mousePos = e.Location;
            Point worldPos = new Point((int)(mousePos.X / zoom - pan.X), (int)(mousePos.Y / zoom - pan.Y));

            // Assuming hexagon size is 50x50 pixels
            int hexSize = 50;
            int hexHeight = (int)(hexSize * Math.Sqrt(3) / 2);
            int hexWidth = hexSize;

            int row = worldPos.Y / hexHeight;
            int col = worldPos.X / hexWidth;

            string hex = $"{row},{col}";

            HexHover.Invoke(this, new HexHoverEventArgs(hex, worldPos));
        }

        public void AddHexagon(Hexagon hexagon)
        {
            hexagons.Add(hexagon);
            this.Invalidate();
        }

        public void Zoom(float factor)
        {
            zoom *= factor;
            this.Invalidate();
        }

        public void Pan(int dx, int dy)
        {
            pan.X += dx;
            pan.Y += dy;
            this.Invalidate();
        }
    }

    public class Hexagon
    {
        public Point Center { get; set; }
        public int Size { get; set; }

        public Hexagon(Point center, int size)
        {
            Center = center;
            Size = size;
        }

        public void Draw(Graphics g)
        {
            int hexHeight = (int)(Size * Math.Sqrt(3) / 2);
            int hexWidth = Size;

            Point[] points = new Point[6];
            points[0] = new Point(Center.X, Center.Y - hexHeight / 2);
            points[1] = new Point(Center.X + hexWidth / 2, Center.Y - hexHeight / 4);
            points[2] = new Point(Center.X + hexWidth / 2, Center.Y + hexHeight / 4);
            points[3] = new Point(Center.X, Center.Y + hexHeight / 2);
            points[4] = new Point(Center.X - hexWidth / 2, Center.Y + hexHeight / 4);
            points[5] = new Point(Center.X - hexWidth / 2, Center.Y - hexHeight / 4);

            g.FillPolygon(Brushes.LightGray, points);
            g.DrawPolygon(Pens.Black, points);
        }
    }
}
