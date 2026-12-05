namespace ClassGraff_t1.Visual
{
    // Силовая раскладка графа (модель Фрухтермана-Рейнгольда):
    // вершины отталкиваются друг от друга, рёбра притягивают свои концы
    public static class ForceLayout
    {
        public static Dictionary<string, PointF> Compute(
            IReadOnlyCollection<string> vertices,
            List<(string From, string To, double Weight)> edges,
            SizeF area)
        {
            float w = Math.Max(area.Width, 200);
            float h = Math.Max(area.Height, 200);

            var pos = new Dictionary<string, PointF>();
            var rnd = new Random();
            foreach (var v in vertices)
            {
                pos[v] = new PointF(
                    (float)(rnd.NextDouble() * w * 0.8 + w * 0.1),
                    (float)(rnd.NextDouble() * h * 0.8 + h * 0.1));
            }

            int n = Math.Max(vertices.Count, 1);
            double k = Math.Sqrt(w * h / n) * 0.9; // оптимальное расстояние между вершинами
            double temp = Math.Min(w, h) / 4;      // "температура" — макс. сдвиг за итерацию

            var names = vertices.ToList();
            var disp = new Dictionary<string, PointF>();

            for (int iter = 0; iter < 500 && temp > 0.5; iter++)
            {
                foreach (var v in names) disp[v] = new PointF(0, 0);

                // Отталкивание всех пар вершин
                for (int i = 0; i < names.Count; i++)
                {
                    for (int j = i + 1; j < names.Count; j++)
                    {
                        var a = names[i];
                        var b = names[j];
                        float dx = pos[a].X - pos[b].X, dy = pos[a].Y - pos[b].Y;
                        double d = Math.Max(Math.Sqrt(dx * dx + dy * dy), 0.01);
                        double f = k * k / d;
                        float fx = (float)(dx / d * f), fy = (float)(dy / d * f);
                        disp[a] = new PointF(disp[a].X + fx, disp[a].Y + fy);
                        disp[b] = new PointF(disp[b].X - fx, disp[b].Y - fy);
                    }
                }

                // Притяжение вдоль рёбер
                foreach (var (a, b, _) in edges)
                {
                    if (a == b || !pos.ContainsKey(a) || !pos.ContainsKey(b)) continue;
                    float dx = pos[a].X - pos[b].X, dy = pos[a].Y - pos[b].Y;
                    double d = Math.Max(Math.Sqrt(dx * dx + dy * dy), 0.01);
                    double f = d * d / k;
                    float fx = (float)(dx / d * f), fy = (float)(dy / d * f);
                    disp[a] = new PointF(disp[a].X - fx, disp[a].Y - fy);
                    disp[b] = new PointF(disp[b].X + fx, disp[b].Y + fy);
                }

                // Сдвиг с ограничением по температуре и границам области
                foreach (var v in names)
                {
                    var d = disp[v];
                    double len = Math.Max(Math.Sqrt(d.X * d.X + d.Y * d.Y), 0.01);
                    float nx = pos[v].X + (float)(d.X / len * Math.Min(len, temp));
                    float ny = pos[v].Y + (float)(d.Y / len * Math.Min(len, temp));
                    pos[v] = new PointF(Math.Clamp(nx, 30, w - 30), Math.Clamp(ny, 30, h - 30));
                }

                temp *= 0.97;
            }
            return pos;
        }
    }
}
