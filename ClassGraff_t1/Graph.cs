using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ClassGraff_t1
{
    public partial class Graph
    {
        private Dictionary<string, Dictionary<string, double>> _adj;
        private bool _isDirected;
        private bool _isWeighted;
        
        public bool IsDirected => _isDirected;
        public bool IsWeighted => _isWeighted;
        public IReadOnlyCollection<string> Vertices => _adj.Keys;

        public Graph(bool isDirected = false, bool isWeighted = false)
        {
            _adj = new Dictionary<string, Dictionary<string, double>>();
            _isDirected = isDirected;
            _isWeighted = isWeighted;
        }

        public Graph(string filename) : this(false, false)
        {
            LoadFromFile(filename);
        }

        public Graph(Graph other)
        {
            _adj = new Dictionary<string, Dictionary<string, double>>();
            _isDirected = other._isDirected;
            _isWeighted = other._isWeighted;
            foreach (var v in other._adj)
            {
                _adj[v.Key] = new Dictionary<string, double>(v.Value);
            }
        }

        public void AddVertex(string v)
        {
            if (string.IsNullOrWhiteSpace(v))
            {
                Console.WriteLine("Ошибка: имя вершины пустое.");
                return;
            }
            if (_adj.ContainsKey(v))
            {
                Console.WriteLine($"Ошибка: вершина '{v}' уже существует.");
                return;
            }
            _adj[v] = new Dictionary<string, double>();
        }

        public void AddEdge(string from, string to, double weight = 1.0, bool silent = false)
        {
            if (!_adj.ContainsKey(from) || !_adj.ContainsKey(to))
            {
                if (!silent) Console.WriteLine("Ошибка: одна или обе вершины не существуют.");
                return;
            }
            if (_adj[from].ContainsKey(to))
            {
                if (!silent) Console.WriteLine($"Ошибка: ребро {from} -> {to} уже существует.");
                return;
            }

            // Для невзвешенного графа вес всегда 1
            if (!_isWeighted) weight = 1.0;

            _adj[from][to] = weight;
            if (!_isDirected && from != to)
            {
                _adj[to][from] = weight;
            }
        }

        public void RemoveVertex(string v)
        {
            if (!_adj.ContainsKey(v))
            {
                Console.WriteLine($"Ошибка: вершины '{v}' не существует.");
                return;
            }

            _adj.Remove(v);
            foreach (var vertex in _adj.Keys.ToList())
            {
                _adj[vertex].Remove(v);
            }
        }

        public void RemoveEdge(string from, string to)
        {
            if (!_adj.ContainsKey(from) || !_adj.ContainsKey(to))
            {
                Console.WriteLine("Ошибка: одна или обе вершины не существуют.");
                return;
            }
            if (!_adj[from].ContainsKey(to))
            {
                Console.WriteLine($"Ошибка: ребра {from} -> {to} не существует.");
                return;
            }

            _adj[from].Remove(to);
            if (!_isDirected && from != to)
            {
                _adj[to].Remove(from);
            }
        }

        public void SaveToFile(string filename)
        {
            using (var writer = new StreamWriter(filename))
            {
                writer.WriteLine(_isDirected ? "D" : "U");
                writer.WriteLine(_isWeighted ? "W" : "UW");

                // Сначала все вершины (включая изолированные)
                foreach (var v in _adj.Keys)
                {
                    writer.WriteLine($"V {v}");
                }

                if (_isWeighted)
                {
                    // взвешенный - список рёбер
                    var seen = new HashSet<(string, string)>();
                    foreach (var from in _adj)
                    {
                        foreach (var to in from.Value)
                        {
                            if (!_isDirected)
                            {
                                var key = string.Compare(from.Key, to.Key) < 0
                                    ? (from.Key, to.Key)
                                    : (to.Key, from.Key);
                                if (!seen.Add(key)) continue;
                            }
                            writer.WriteLine($"E {from.Key} {to.Key} {to.Value}");
                        }
                    }
                }
                else
                {
                    // невзвешенный - список смежности
                    foreach (var from in _adj)
                    {
                        string neighbors = string.Join(" ", from.Value.Keys);
                        writer.WriteLine($"{from.Key}: {neighbors}".TrimEnd());
                    }
                }
            }
            Console.WriteLine($"Граф сохранён в {filename}");
        }

        private void LoadFromFile(string filename)
        {
            if (!File.Exists(filename))
            {
                Console.WriteLine($"Файл {filename} не найден. Создан пустой граф.");
                return;
            }

            var lines = File.ReadAllLines(filename);
            if (lines.Length == 0) return;

            int lineIndex = 0;

            // Первая строка — направленность
            var first = lines[0].Trim().ToUpper();
            if (first == "D") { _isDirected = true; lineIndex++; }
            else if (first == "U") { _isDirected = false; lineIndex++; }

            // Вторая строка — взвешенность
            if (lineIndex < lines.Length)
            {
                var second = lines[lineIndex].Trim().ToUpper();
                if (second == "W") { _isWeighted = true; lineIndex++; }
                else if (second == "UW") { _isWeighted = false; lineIndex++; }
            }

            for (int i = lineIndex; i < lines.Length; i++)
            {
                var line = lines[i].Trim();
                if (string.IsNullOrEmpty(line)) continue;

                if (line.StartsWith("V "))
                {
                    AddVertex(line.Substring(2).Trim());
                }
                else if (line.StartsWith("E "))
                {
                    // Взвешенное ребро
                    var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 3)
                    {
                        double w = 1.0;
                        if (parts.Length >= 4) double.TryParse(parts[3], out w);
                        AddEdge(parts[1], parts[2], w);
                    }
                }
                else if (line.Contains(":"))
                {
                    // Невзвешенный формат: "A: B C D"
                    int colonPos = line.IndexOf(':');
                    string vertexName = line.Substring(0, colonPos).Trim();
                    string rest = line.Substring(colonPos + 1).Trim();

                    if (!_adj.ContainsKey(vertexName))
                        AddVertex(vertexName);

                    if (rest.Length > 0)
                    {
                        var neighbors = rest.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        foreach (var n in neighbors)
                        {
                            if (!_adj.ContainsKey(n))
                                AddVertex(n);
                            if (!_adj[vertexName].ContainsKey(n))
                                AddEdge(vertexName, n);
                        }
                    }
                }
            }
        }

        public void PrintAdjacencyList()
        {
            Console.WriteLine("\n--- Список смежности ---");
            if (_adj.Count == 0)
            {
                Console.WriteLine("(граф пуст)");
                return;
            }
            foreach (var vertex in _adj.OrderBy(v => v.Key))
            {
                string neighbors = vertex.Value.Count == 0
                    ? "(нет)"
                    : string.Join(", ", vertex.Value.Select(n => $"{n.Key}({n.Value})"));
                Console.WriteLine($"{vertex.Key} -> {neighbors}");
            }
            Console.WriteLine("------------------------\n");
        }

        public List<(string From, string To, double Weight)> GetEdges()
        {
            var edges = new List<(string, string, double)>();
            var seen = new HashSet<(string, string)>();
            foreach (var from in _adj)
            {
                foreach (var to in from.Value)
                {
                    if (!_isDirected)
                    {
                        var key = string.Compare(from.Key, to.Key) < 0
                            ? (from.Key, to.Key)
                            : (to.Key, from.Key);
                        if (!seen.Add(key)) continue;
                    }
                    edges.Add((from.Key, to.Key, to.Value));
                }
            }
            return edges;
        }
    }
}