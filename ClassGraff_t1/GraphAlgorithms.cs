using System;
using System.Collections.Generic;
using System.Linq;

namespace ClassGraff_t1
{
    public partial class Graph
    {
        // Задача 1. Вывести степени всех вершин
        public void PrintDegrees()
        {
            Console.WriteLine("\n--- Степени вершин ---");

            if (_adj.Count == 0)
            {
                Console.WriteLine("(граф пуст)");
                return;
            }

            if (_isDirected)
            {
                Console.WriteLine($"{"Вершина",-10} | {"Исходящая",-10} | {"Входящая",-9} | {"Общая",-6}");
                Console.WriteLine(new string('-', 50));

                foreach (var vertex in _adj.Keys.OrderBy(v => v))
                {
                    int outDeg = _adj[vertex].Count;

                    // Входящие считаем перебором всех списков смежности
                    int inDeg = 0;
                    foreach (var other in _adj)
                    {
                        if (other.Value.ContainsKey(vertex))
                            inDeg++;
                    }

                    Console.WriteLine($"{vertex,-10} | {outDeg,-10} | {inDeg,-9} | {outDeg + inDeg,-6}");
                }
            }
            else
            {
                Console.WriteLine($"{"Вершина",-10} | {"Степень",-8}");
                Console.WriteLine(new string('-', 25));

                foreach (var vertex in _adj.Keys.OrderBy(v => v))
                {
                    int deg = _adj[vertex].Count;

                    if (_adj[vertex].ContainsKey(vertex))
                        deg += 1;

                    Console.WriteLine($"{vertex,-10} | {deg,-8}");
                }
            }

            Console.WriteLine();
        }

        // Задача 2. Найти вершины, достижимые из u, но не из v
        public void FindVertexReachableFromUNotV(string u, string v)
        {
            Console.WriteLine($"\n--- Поиск вершин: дуга из \"{u}\", но нет из \"{v}\" ---");

            if (!_adj.ContainsKey(u) || !_adj.ContainsKey(v))
            {
                Console.WriteLine("Ошибка: одна или обе вершины не существуют.");
                return;
            }

            // Берём всех соседей u и оставляем тех, кого нет среди соседей v
            var result = _adj[u].Keys
                .Where(w => !_adj[v].ContainsKey(w))
                .OrderBy(w => w)
                .ToList();

            if (result.Count == 0)
            {
                Console.WriteLine($"Нет вершин, достижимых из \"{u}\", но не из \"{v}\".");
            }
            else
            {
                Console.WriteLine($"Найдено вершин: {result.Count}");
                foreach (var w in result)
                {
                    Console.WriteLine($"  {u} -> {w}");
                }
            }
        }

        // Задача 3. Дополнение орграфа до неориентированного
        public Graph ToUndirected()
        {
            if (!_isDirected)
            {
                Console.WriteLine("Граф уже неориентированный. Возвращена копия.");
                return new Graph(this);
            }

            var result = new Graph(isDirected: false, isWeighted: _isWeighted);

            // Копируем все вершины (в том числе изолированные).
            foreach (var v in _adj.Keys)
            {
                if (!result._adj.ContainsKey(v))
                    result._adj[v] = new Dictionary<string, double>();
            }

            // Копируем рёбра. Каждую дугу добавляем как ребро,
            // silent: true убирает сообщения "уже существует".
            foreach (var from in _adj)
            {
                foreach (var to in from.Value)
                {
                    result.AddEdge(from.Key, to.Key, to.Value, silent: true);
                }
            }

            return result;
        }


        // Задача 4. Корень ацикличного орграфа (через DFS)
        public string? FindRootDfs()
        {
            Console.WriteLine("\n--- Поиск корня ацикличного орграфа (DFS) ---");

            if (!_isDirected)
            {
                Console.WriteLine("Граф неориентированный. Задача имеет смысл только для орграфа.");
                return null;
            }

            if (_adj.Count == 0)
            {
                Console.WriteLine("(граф пуст)");
                return null;
            }

            // 1. Считаем входящие степени
            var inDegree = _adj.Keys.ToDictionary(v => v, v => 0);
            foreach (var from in _adj)
            foreach (var to in from.Value.Keys)
                inDegree[to]++;

            var candidates = inDegree
                .Where(kv => kv.Value == 0)
                .Select(kv => kv.Key)
                .OrderBy(v => v)
                .ToList();

            Console.WriteLine(
                $"Вершины с нулевой входящей степенью: {(candidates.Count == 0 ? "нет" : string.Join(", ", candidates))}");

            if (candidates.Count == 0)
            {
                Console.WriteLine("Корня нет.");
                return null;
            }

            if (candidates.Count > 1)
            {
                Console.WriteLine("Корня нет: больше одной вершины-источника.");
                return null;
            }

            // 2. DFS из единственного кандидата
            string root = candidates[0];
            var visited = new HashSet<string>();
            DfsRecursive(root, visited);

            Console.WriteLine($"DFS из {root} посетил {visited.Count} из {_adj.Count} вершин.");

            if (visited.Count == _adj.Count)
            {
                Console.WriteLine($"Корень графа: {root}");
                return root;
            }

            Console.WriteLine($"Вершина {root} не достигает всех — корня нет.");
            return null;
        }

        private void DfsRecursive(string v, HashSet<string> visited)
        {
            if (!visited.Add(v)) return;
            foreach (var neighbor in _adj[v].Keys)
                DfsRecursive(neighbor, visited);
        }

        private IEnumerable<string> GetIncoming(string v)
        {
            if (!_isDirected)
                return _adj[v].Keys;

            var result = new List<string>();
            foreach (var from in _adj)
                if (from.Value.ContainsKey(v))
                    result.Add(from.Key);
            return result;
        }


        // Задача 5. Кратчайшее расстояние до ближайшей из множества (BFS)
        public Dictionary<string, int>? FindDistancesToSet(List<string> targets)
        {
            Console.WriteLine("\n--- Кратчайшие расстояния до множества (BFS) ---");
            Console.WriteLine($"Множество: {string.Join(", ", targets)}");

            // Проверка, что все целевые вершины существуют
            var validTargets = new List<string>();
            foreach (var t in targets)
            {
                if (_adj.ContainsKey(t)) validTargets.Add(t);
                else Console.WriteLine($"  Предупреждение: вершина \"{t}\" не существует, пропущена.");
            }

            if (validTargets.Count == 0)
            {
                Console.WriteLine("Нет ни одной корректной вершины множества. Выход.");
                return null;
            }

            // Инициализация
            var dist = new Dictionary<string, int>();
            foreach (var v in _adj.Keys) dist[v] = -1;

            var queue = new Queue<string>();
            foreach (var t in validTargets)
            {
                dist[t] = 0;
                queue.Enqueue(t);
            }

            // Multi-source BFS по обратным рёбрам
            while (queue.Count > 0)
            {
                string current = queue.Dequeue();
                foreach (var neighbor in GetIncoming(current))
                {
                    if (dist[neighbor] == -1)
                    {
                        dist[neighbor] = dist[current] + 1;
                        queue.Enqueue(neighbor);
                    }
                }
            }

            // Вывод
            Console.WriteLine($"{"Вершина",-10} | Расстояние");
            Console.WriteLine(new string('-', 25));
            foreach (var kv in dist.OrderBy(kv => kv.Key))
            {
                string d = kv.Value == -1 ? "недостижима" : kv.Value.ToString();
                Console.WriteLine($"{kv.Key,-10} | {d}");
            }
            return dist;
        }


        // Задача 6. Каркас минимального веса (Алгоритм Краскала)
        public Graph Kruskal()
        {
            Console.WriteLine("\n--- Каркас минимального веса (Алгоритм Краскала) ---");

            if (_isDirected)
            {
                Console.WriteLine("Ошибка: Алгоритм Краскала работает только для неориентированных графов.");
                return null;
            }

            if (!_isWeighted)
            {
                Console.WriteLine("Ошибка: Алгоритм Краскала работает только для взвешенных графов.");
                return null;
            }

            if (_adj.Count == 0)
            {
                Console.WriteLine("Граф пуст.");
                return null;
            }

            // Получаем все рёбра и сортируем по весу
            var edges = GetEdges();
            edges.Sort((e1, e2) => e1.Weight.CompareTo(e2.Weight));

            // Инициализация СНМ (Системы Непересекающихся Множеств) 
            // Изначально каждая вершина — сама себе группа
            var parent = new Dictionary<string, string>();
            foreach (var v in _adj.Keys)
            {
                parent[v] = v;
            }

            // Вспомогательная функция: найти "корень" группы для вершины v
            string Find(string v)
            {
                if (parent[v] == v) return v;
                return parent[v] = Find(parent[v]);
            }

            // Вспомогательная функция: объединить группы двух вершин. 
            // Возвращает true, если объединение удалось (вершины были в разных группах).
            // Возвращает false, если они уже в одной группе (значит, образуется цикл).
            bool Union(string u, string v)
            {
                string rootU = Find(u);
                string rootV = Find(v);
                if (rootU == rootV) return false; // Цикл

                parent[rootU] = rootV; // Объединяем
                return true;
            }

            // Построение каркаса
            var mstEdges = new List<(string From, string To, double Weight)>();
            double totalWeight = 0;

            foreach (var edge in edges)
            {
                // Если ребро не создает цикл — берем его
                if (Union(edge.From, edge.To))
                {
                    mstEdges.Add(edge);
                    totalWeight += edge.Weight;

                    // Если рёбер стало N-1, каркас построен
                    if (mstEdges.Count == _adj.Count - 1)
                        break;
                }
            }

            if (mstEdges.Count < _adj.Count - 1)
            {
                Console.WriteLine(
                    "Внимание: граф несвязный. Построен минимальный остовный лес (не все вершины соединены).");
            }

            Console.WriteLine($"Минимальный вес каркаса: {totalWeight}");
            Console.WriteLine("Рёбра каркаса (отсортированы по весу):");

            foreach (var edge in mstEdges)
            {
                Console.WriteLine($"  {edge.From} — {edge.To} (вес: {edge.Weight})");
            }
            var mstGraph = new Graph(isDirected: false, isWeighted: true);

            foreach (var v in _adj.Keys)
            {
                mstGraph.AddVertex(v);
            }

            foreach (var edge in mstEdges)
            {
                mstGraph.AddEdge(edge.From, edge.To, edge.Weight);
            }

            return mstGraph;
        }
        
        // Задача 7. Кратчайший путь из u в v (Алгоритм Дейкстры)
        public List<string>? DijkstraPath(string start, string end)
        {
            Console.WriteLine($"\n--- Кратчайший путь из {start} в {end} (Дейкстра) ---");

            if (!_adj.ContainsKey(start) || !_adj.ContainsKey(end))
            {
                Console.WriteLine("Ошибка: начальная или конечная вершина не существует.");
                return null;
            }

            var dist = new Dictionary<string, double>();
            var parent = new Dictionary<string, string>();
            var unvisited = new HashSet<string>();

            foreach (var v in _adj.Keys)
            {
                dist[v] = double.PositiveInfinity;
                unvisited.Add(v);
            }
            dist[start] = 0;

            while (unvisited.Count > 0)
            {
                // Ищем непосещенную вершину с минимальным расстоянием
                string? current = null;
                double minDist = double.PositiveInfinity;
                foreach (var v in unvisited)
                {
                    if (dist[v] < minDist)
                    {
                        minDist = dist[v];
                        current = v;
                    }
                }

                if (current == null || double.IsPositiveInfinity(dist[current])) break; // остальные недостижимы
                if (current == end) break; // дошли до конца
    
                unvisited.Remove(current);

                // Обновляем расстояния для соседей
                foreach (var neighbor in _adj[current])
                {
                    if (unvisited.Contains(neighbor.Key))
                    {
                        double newDist = dist[current] + neighbor.Value;
                        if (newDist < dist[neighbor.Key])
                        {
                            dist[neighbor.Key] = newDist;
                            parent[neighbor.Key] = current;
                        }
                    }
                }
            }

            if (double.IsPositiveInfinity(dist[end]))
            {
                Console.WriteLine($"Пути из {start} в {end} не существует.");
                return null;
            }

            // Восстанавливаем путь
            var path = new List<string>();
            string? step = end;
            while (step != null)
            {
                path.Add(step);
                if (step == start) break;
                parent.TryGetValue(step, out step);
            }
            path.Reverse();

            Console.WriteLine($"Кратчайшее расстояние: {dist[end]}");
            Console.WriteLine($"Путь: {string.Join(" -> ", path)}");
            return path;
        }
        
        
        public (double Radius, List<string> Centers)? FloydEccentricityAndRadius()
            {
                Console.WriteLine("\n--- Эксцентриситеты и радиус графа (Флойд-Уоршелл) ---");

                if (!_isDirected)
                {
                    bool hasNegativeWeight = false;
                    foreach (var from in _adj)
                    {
                        foreach (var to in from.Value)
                        {
                            if (to.Value < 0)
                            {
                                hasNegativeWeight = true;
                                break;
                            }
                        }
                        if (hasNegativeWeight) break;
                    }

                    if (hasNegativeWeight)
                    {
                        Console.WriteLine("Ошибка: неориентированный граф содержит ребро отрицательного веса.");
                        return null;
                    }
                }

                // 1. Инициализация матрицы расстояний
                var dist = new Dictionary<string, Dictionary<string, double>>();
                foreach (var from in _adj.Keys)
                {
                    dist[from] = new Dictionary<string, double>();
                    foreach (var to in _adj.Keys)
                    {
                        dist[from][to] = (from == to) ? 0 : double.PositiveInfinity;
                    }
                }

                // Заполняем реальными весами
                foreach (var from in _adj)
                {
                    foreach (var to in from.Value)
                    {
                        if (to.Value < dist[from.Key][to.Key])
                            dist[from.Key][to.Key] = to.Value;
                    }
                }

                // 2. Тройной цикл Флойда
                foreach (var k in _adj.Keys)
                {
                    foreach (var i in _adj.Keys)
                    {
                        foreach (var j in _adj.Keys)
                        {
                            if (dist[i][k] != double.PositiveInfinity && dist[k][j] != double.PositiveInfinity)
                            {
                                if (dist[i][k] + dist[k][j] < dist[i][j])
                                {
                                    dist[i][j] = dist[i][k] + dist[k][j];
                                }
                            }
                        }
                    }
                }

                // Проверка на отрицательный цикл (работает для орграфов)
                foreach (var v in _adj.Keys)
                {
                    if (dist[v][v] < 0)
                    {
                        Console.WriteLine($"Ошибка: в графе обнаружен отрицательный цикл (через вершину {v})!");
                        Console.WriteLine("Понятия радиуса и эксцентриситета для такого графа не определены.");
                        return null;
                    }
                }
                
                // 3. Вычисление эксцентриситетов
                var eccentricities = new Dictionary<string, double>();
                foreach (var v in _adj.Keys)
                {
                    double maxDist = 0;
                    foreach (var i in _adj.Keys)
                    {
                        double d = dist[i][v];
        
                        if (d == double.PositiveInfinity) 
                        { 
                            maxDist = double.PositiveInfinity; 
                            break; 
                        }
                        if (Math.Abs(d) > maxDist) maxDist = d;
                    }
                    eccentricities[v] = maxDist;
                    string eccStr = double.IsPositiveInfinity(maxDist) ? "∞ (граф несвязный)" : maxDist.ToString();
                    Console.WriteLine($"Эксцентриситет вершины {v}: {eccStr}");
                }

                // 4. Нахождение радиуса
                double radius = double.PositiveInfinity;
                foreach (var ecc in eccentricities.Values)
                {
                    if (ecc < radius) radius = ecc;
                }

                var centerList = eccentricities.Where(x => x.Value == radius).Select(x => x.Key).ToList();
                if (double.IsPositiveInfinity(radius))
                    Console.WriteLine("Радиус графа: ∞ (граф несвязный)");
                else
                {
                    Console.WriteLine($"\nРадиус графа: {radius}");
                    Console.WriteLine($"Центральные вершины (радиус = {radius}): {string.Join(", ", centerList)}");
                }
                return (radius, centerList);
            }
        
        // Задача 9. Поиск отрицательного цикла (Алгоритм Беллмана-Форда)
        public List<string>? FindNegativeCycleBellmanFord()
        {
            Console.WriteLine("\n--- Поиск отрицательного цикла (Беллман-Форд) ---");

            var dist = new Dictionary<string, double>();
            var parent = new Dictionary<string, string>();

            foreach (var v in _adj.Keys)
            {
                dist[v] = 0;
            }

            var edges = GetEdges();
            int n = _adj.Count;
            string? cycleStart = null;

            for (int i = 0; i < n - 1; i++)
            {
                foreach (var edge in edges)
                {
                    if (dist[edge.From] + edge.Weight < dist[edge.To])
                    {
                        dist[edge.To] = dist[edge.From] + edge.Weight;
                        parent[edge.To] = edge.From;
                    }
                }
            }

            // Проверка на отрицательный цикл (V-й шаг)
            foreach (var edge in edges)
            {
                if (dist[edge.From] + edge.Weight < dist[edge.To])
                {
                    parent[edge.To] = edge.From;
                    cycleStart = edge.To;
                    break;
                }
            }

            if (cycleStart == null)
            {
                Console.WriteLine("Отрицательных циклов не обнаружено.");
                return null;
            }

            // Восстановление цикла: отступаем на n шагов назад, чтобы точно попасть внутрь цикла
            string curr = cycleStart;
            for (int i = 0; i < n; i++)
            {
                curr = parent[curr];
            }

            // curr точно в цикле. Идем по родителям, пока не вернемся к curr
            var cycle = new List<string>();
            string node = curr;
            do
            {
                cycle.Add(node);
                node = parent[node];
            } while (node != curr);

            cycle.Add(curr); // Замыкаем
            cycle.Reverse();

            Console.WriteLine("Обнаружен отрицательный цикл:");
            Console.WriteLine(string.Join(" -> ", cycle));
            return cycle;
        }
        
        // Задача 10. Максимальный поток (Алгоритм Диница)
        public Dictionary<(string From, string To), (double Flow, double Capacity)>? FindMaxFlowDinic(string source, string sink)
        {
            Console.WriteLine($"\n--- Максимальный поток из \"{source}\" в \"{sink}\" (Алгоритм Диница) ---");
            
            if (!_isDirected)
            {
                Console.WriteLine("Ошибка: сеть потоков должна быть ориентированным графом.");
                return null;
            }
            if (!_isWeighted)
            {
                Console.WriteLine("Ошибка: для сети потоков граф должен быть взвешенным.");
                return null;
            }
            if (!_adj.ContainsKey(source) || !_adj.ContainsKey(sink))
            {
                Console.WriteLine("Ошибка: источник или сток не существуют в графе.");
                return null;
            }
            if (source == sink)
            {
                Console.WriteLine("Ошибка: источник и сток должны быть разными вершинами.");
                return null;
            }

            // Проверка на отрицательные пропускные способности
            foreach (var from in _adj)
            {
                foreach (var to in from.Value)
                {
                    if (to.Value < 0)
                    {
                        Console.WriteLine("Ошибка: пропускная способность ребра не может быть отрицательной.");
                        return null;
                    }
                }
            }

            // Построение остаточной сети
            var resCap = new Dictionary<string, Dictionary<string, double>>();
            foreach (var u in _adj.Keys)
            {
                resCap[u] = new Dictionary<string, double>();
                foreach (var v in _adj.Keys)
                {
                    resCap[u][v] = 0.0;
                }
            }
            foreach (var u in _adj.Keys)
            {
                foreach (var edge in _adj[u])
                {
                    resCap[u][edge.Key] = edge.Value;
                }
            }

            double maxFlow = 0.0;

            // Основной цикл алгоритма Диница
            while (true)
            {
                // Шаг 1: Построение слоистой сети с помощью BFS
                var level = new Dictionary<string, int>();
                foreach (var v in _adj.Keys)
                {
                    level[v] = -1;
                }
                level[source] = 0;
                var queue = new Queue<string>();
                queue.Enqueue(source);

                while (queue.Count > 0)
                {
                    string u = queue.Dequeue();
                    foreach (var v in resCap[u].Keys)
                    {
                        if (level[v] == -1 && resCap[u][v] > 0)
                        {
                            level[v] = level[u] + 1;
                            queue.Enqueue(v);
                        }
                    }
                }

                // Если сток недостижим — поток максимален
                if (level[sink] == -1)
                    break;

                // Шаг 2: Поиск блокирующего потока с помощью DFS
                var ptr = new Dictionary<string, int>();
                foreach (var v in _adj.Keys)
                {
                    ptr[v] = 0;
                }

                double Dfs(string u, double pushed)
                {
                    if (pushed == 0) return 0;
                    if (u == sink) return pushed;

                    var vertices = resCap[u].Keys.ToList();
                    for (int cid = ptr[u]; cid < vertices.Count; ++cid)
                    {
                        string v = vertices[cid];
                        ptr[u] = cid + 1;
                        
                        if (level[v] != level[u] + 1 || resCap[u][v] == 0) 
                            continue;
                        
                        double tr = Dfs(v, Math.Min(pushed, resCap[u][v]));
                        if (tr == 0) 
                            continue;
                        
                        resCap[u][v] -= tr;
                        resCap[v][u] += tr;
                        return tr;
                    }
                    return 0;
                }

                while (true)
                {
                    double pushed = Dfs(source, double.PositiveInfinity);
                    if (pushed == 0)
                        break;
                    maxFlow += pushed;
                }
            }

            // Вывод результатов
            Console.WriteLine($"\nМаксимальный поток из \"{source}\" в \"{sink}\": {maxFlow}");
            
            Console.WriteLine("\nФактическое распределение потока по рёбрам:");
            var flowResult = new Dictionary<(string, string), (double, double)>();
            bool hasFlow = false;
            foreach (var u in _adj.Keys.OrderBy(k => k))
            {
                foreach (var edge in _adj[u].OrderBy(e => e.Key))
                {
                    double originalCap = edge.Value;
                    double residual = resCap[u][edge.Key];
                    double flow = originalCap - residual;

                    if (flow > 0)
                    {
                        Console.WriteLine($"  {u} -> {edge.Key}: поток {flow} (из {originalCap})");
                        hasFlow = true;
                    }
                    flowResult[(u, edge.Key)] = (flow, originalCap);
                }
            }
            if (!hasFlow) Console.WriteLine("  (поток не распределён)");

            Console.WriteLine();
            return flowResult;
        }
    }
}