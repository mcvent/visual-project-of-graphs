using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace ClassGraff_t1.Visual
{
    // Панель для отрисовки графа: вершины, рёбра, стрелки, веса, подсветка результатов
    public class GraphPanel : Panel
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Graph? Graph { get; set; }
        public Dictionary<string, PointF> Positions { get; } = new();
        public HashSet<(string A, string B)> HighlightEdges { get; } = new();
        public HashSet<string> HighlightVertices { get; } = new();
        public Dictionary<string, string> VertexLabels { get; } = new();
        public Dictionary<(string From, string To), string> EdgeLabels { get; } = new();

        private const float Radius = 20f;

        private string? _dragVertex;

        public GraphPanel()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
        }

        public void ClearHighlights()
        {
            HighlightEdges.Clear();
            HighlightVertices.Clear();
            VertexLabels.Clear();
            EdgeLabels.Clear();
        }

        private bool IsHighlighted(string a, string b) =>
            HighlightEdges.Contains((a, b)) || HighlightEdges.Contains((b, a));

        private string? HitVertex(Point p)
        {
            if (Graph == null) return null;
            foreach (var v in Graph.Vertices)
            {
                if (!Positions.TryGetValue(v, out var pos)) continue;
                float dx = p.X - pos.X, dy = p.Y - pos.Y;
                if (dx * dx + dy * dy <= Radius * Radius) return v;
            }
            return null;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
                _dragVertex = HitVertex(e.Location);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_dragVertex != null)
            {
                float x = Math.Clamp(e.X, Radius, Width - Radius);
                float y = Math.Clamp(e.Y, Radius, Height - Radius);
                Positions[_dragVertex] = new PointF(x, y);
                Invalidate();
            }
            else
            {
                Cursor = HitVertex(e.Location) != null ? Cursors.Hand : Cursors.Default;
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _dragVertex = null;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (Graph == null || Graph.Vertices.Count == 0)
            {
                TextRenderer.DrawText(g, "Загрузите граф из файла или нажмите «Демо-граф»",
                    Font, ClientRectangle, Color.Gray,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            using var edgePen = new Pen(Color.FromArgb(130, 130, 130), 2f);
            using var hlPen = new Pen(Color.OrangeRed, 3.5f);
            using var font = new Font("Segoe UI", 10.5f);
            using var nameFont = new Font("Segoe UI", 11.5f, FontStyle.Bold);
            using var labelBack = new SolidBrush(Color.FromArgb(225, 255, 255, 255));

            foreach (var (from, to, weight) in Graph.GetEdges())
            {
                if (!Positions.TryGetValue(from, out var p1) ||
                    !Positions.TryGetValue(to, out var p2)) continue;

                var pen = IsHighlighted(from, to) ? hlPen : edgePen;

                if (from == to)
                {
                    var loop = new RectangleF(p1.X - Radius * 0.7f, p1.Y - Radius * 2.4f,
                        Radius * 1.4f, Radius * 1.4f);
                    g.DrawEllipse(pen, loop);
                    DrawEdgeLabel(g, from, to, weight, new PointF(p1.X, loop.Top - 8), font, labelBack);
                    continue;
                }

                float dx = p2.X - p1.X, dy = p2.Y - p1.Y;
                float len = MathF.Sqrt(dx * dx + dy * dy);
                if (len < 1) continue;
                float ux = dx / len, uy = dy / len;

                var start = new PointF(p1.X + ux * Radius, p1.Y + uy * Radius);
                var tip = new PointF(p2.X - ux * Radius, p2.Y - uy * Radius);

                if (Graph.IsDirected)
                {
                    var lineEnd = new PointF(tip.X - ux * 8, tip.Y - uy * 8);
                    g.DrawLine(pen, start, lineEnd);
                    DrawArrow(g, pen.Color, tip, ux, uy);
                }
                else
                {
                    g.DrawLine(pen, start, tip);
                }

                DrawEdgeLabel(g, from, to, weight,
                    new PointF((p1.X + p2.X) / 2, (p1.Y + p2.Y) / 2), font, labelBack);
            }

            using var fillBrush = new SolidBrush(Color.FromArgb(173, 216, 255));
            using var hlFill = new SolidBrush(Color.Gold);
            using var borderPen = new Pen(Color.FromArgb(40, 60, 120), 2f);

            foreach (var v in Graph.Vertices)
            {
                if (!Positions.TryGetValue(v, out var p)) continue;
                var rect = new RectangleF(p.X - Radius, p.Y - Radius, Radius * 2, Radius * 2);
                g.FillEllipse(HighlightVertices.Contains(v) ? hlFill : fillBrush, rect);
                g.DrawEllipse(borderPen, rect);

                TextRenderer.DrawText(g, v, nameFont,
                    Rectangle.Round(rect), Color.Black,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                if (VertexLabels.TryGetValue(v, out var lbl))
                {
                    var sz = TextRenderer.MeasureText(lbl, font);
                    var r = new Rectangle((int)(p.X - sz.Width / 2), (int)(p.Y + Radius + 2),
                        sz.Width, sz.Height);
                    g.FillRectangle(labelBack, r);
                    TextRenderer.DrawText(g, lbl, font, r, Color.DarkBlue);
                }
            }
        }

        private void DrawEdgeLabel(Graphics g, string from, string to, double weight,
            PointF center, Font font, Brush back)
        {
            string? text;
            if (!EdgeLabels.TryGetValue((from, to), out text))
                text = Graph!.IsWeighted ? weight.ToString("0.##") : null;
            if (text == null) return;

            var sz = TextRenderer.MeasureText(text, font);
            var r = new Rectangle((int)(center.X - sz.Width / 2), (int)(center.Y - sz.Height / 2),
                sz.Width, sz.Height);
            g.FillRectangle(back, r);
            TextRenderer.DrawText(g, text, font, r, Color.Black);
        }

        private static void DrawArrow(Graphics g, Color color, PointF tip, float ux, float uy)
        {
            const float size = 9f;
            float px = -uy, py = ux;
            var p1 = new PointF(tip.X - ux * size + px * size * 0.5f, tip.Y - uy * size + py * size * 0.5f);
            var p2 = new PointF(tip.X - ux * size - px * size * 0.5f, tip.Y - uy * size - py * size * 0.5f);
            using var brush = new SolidBrush(color);
            g.FillPolygon(brush, new[] { tip, p1, p2 });
        }
    }
}
