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

            PackComponents(pos, vertices, edges, w, h);
            return pos;
        }

        // Собирает обособленные компоненты связности рядом с основным (самым большим) графом,
        // чтобы изолированные вершины не разъезжались по углам панели
        private static void PackComponents(
            Dictionary<string, PointF> pos,
            IReadOnlyCollection<string> vertices,
            List<(string From, string To, double Weight)> edges,
            float w, float h)
        {
            var parent = vertices.ToDictionary(v => v, v => v);
            string Find(string x) => parent[x] == x ? x : parent[x] = Find(parent[x]);
            void Union(string a, string b) { parent[Find(a)] = Find(b); }

            foreach (var (a, b, _) in edges)
                if (a != b && parent.ContainsKey(a) && parent.ContainsKey(b)) Union(a, b);

            var comps = vertices.GroupBy(Find)
                .Select(g => g.ToList())
                .OrderByDescending(c => c.Count)
                .ToList();
            if (comps.Count < 2) return;

            var main = comps[0];
            (float MinX, float MinY, float MaxX, float MaxY) Bounds(List<string> comp)
            {
                float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
                foreach (var v in comp)
                {
                    var p = pos[v];
                    minX = Math.Min(minX, p.X); maxX = Math.Max(maxX, p.X);
                    minY = Math.Min(minY, p.Y); maxY = Math.Max(maxY, p.Y);
                }
                return (minX, minY, maxX, maxY);
            }

            var mb = Bounds(main);
            var rnd = new Random();
            foreach (var comp in comps.Skip(1))
            {
                var cb = Bounds(comp);
                float cx = (cb.MinX + cb.MaxX) / 2, cy = (cb.MinY + cb.MaxY) / 2;

                // ближайшая точка основного графа к центру компоненты
                float nx = Math.Clamp(cx, mb.MinX, mb.MaxX);
                float ny = Math.Clamp(cy, mb.MinY, mb.MaxY);
                float dx = cx - nx, dy = cy - ny;
                double len = Math.Sqrt(dx * dx + dy * dy);
                if (len < 1)
                {
                    double ang = rnd.NextDouble() * 2 * Math.PI;
                    dx = (float)Math.Cos(ang); dy = (float)Math.Sin(ang); len = 1;
                }

                // ставим компоненту рядом с основным графом, с зазором и небольшим случайным отклонением
                float radius = Math.Max((cb.MaxX - cb.MinX) / 2, (cb.MaxY - cb.MinY) / 2);
                double dist = radius + 70 + rnd.Next(-15, 16);
                float ux = (float)(dx / len), uy = (float)(dy / len);
                float shiftX = nx + ux * (float)dist - cx;
                float shiftY = ny + uy * (float)dist - cy;

                foreach (var v in comp)
                {
                    var p = pos[v];
                    pos[v] = new PointF(
                        Math.Clamp(p.X + shiftX, 30, w - 30),
                        Math.Clamp(p.Y + shiftY, 30, h - 30));
                }

                // основной граф "растёт" за счёт присоединённой компоненты
                mb.MinX = Math.Min(mb.MinX, Math.Clamp(cb.MinX + shiftX, 30, w - 30));
                mb.MaxX = Math.Max(mb.MaxX, Math.Clamp(cb.MaxX + shiftX, 30, w - 30));
                mb.MinY = Math.Min(mb.MinY, Math.Clamp(cb.MinY + shiftY, 30, h - 30));
                mb.MaxY = Math.Max(mb.MaxY, Math.Clamp(cb.MaxY + shiftY, 30, h - 30));
            }
        }
    }
}
