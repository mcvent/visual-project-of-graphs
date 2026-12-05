using System;

namespace ClassGraff_t1
{
    class Program
    {
        static void Main()
        {
            Graph? graph = null;

            // Меню создания графа
            while (graph == null)
            {
                Console.WriteLine("\n=== Создание графа ===");
                Console.WriteLine("1. Создать пустой граф");
                Console.WriteLine("2. Загрузить граф из файла");
                Console.WriteLine("3. Запустить демонстрацию методов");
                Console.WriteLine("0. Выход");
                Console.Write("Выбор: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        Console.Write("Граф ориентированный? (y/n): ");
                        bool isDirected = (Console.ReadLine() ?? "").Trim().ToLower() == "y";
                        Console.Write("Граф взвешенный? (y/n): ");
                        bool isWeighted = (Console.ReadLine() ?? "").Trim().ToLower() == "y";

                        graph = new Graph(isDirected, isWeighted);
                        Console.WriteLine($"Создан {(isDirected ? "ориентированный" : "неориентированный")}, " +
                                          $"{(isWeighted ? "взвешенный" : "невзвешенный")} граф.");
                        break;

                    case "2":
                        Console.Write("Имя файла: ");
                        string file = Console.ReadLine() ?? "input1.txt";
                        graph = new Graph(file);
                        break;

                    case "3":
                        Demo.Run();
                        Console.WriteLine("Нажмите Enter, чтобы вернуться...");
                        Console.ReadLine();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Неверный выбор.");
                        break;
                }
            }

            // Основное меню
            while (true)
            {
                Console.WriteLine("\n=== МЕНЮ ===");
                Console.WriteLine("1. Добавить вершину");
                Console.WriteLine("2. Добавить ребро");
                Console.WriteLine("3. Удалить вершину");
                Console.WriteLine("4. Удалить ребро");
                Console.WriteLine("5. Показать список смежности");
                Console.WriteLine("6. Сохранить в файл");
                Console.WriteLine("7. Вывести степени всех вершин");
                Console.WriteLine("8. Вершина, достижимая из u, но не из v");
                Console.WriteLine("9. Дополнение орграфа до неориентированного");
                Console.WriteLine("10. Найти корень ацикличного орграфа (DFS)");
                Console.WriteLine("11. Кратчайшие расстояния до множества (BFS)");
                Console.WriteLine("12. Каркас минимального веса (Краскал)");
                Console.WriteLine("13. Кратчайший путь (Дейкстра)");
                Console.WriteLine("14. Радиус и эксцентриситеты (Флойд)");
                Console.WriteLine("15. Поиск отрицательного цикла (Беллман-Форд)");
                Console.WriteLine("16. Максимальный поток (Диниц)");
                Console.WriteLine("0. Выход");
                Console.Write("Выбор: ");

                string? choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        Console.Write("Имя вершины: ");
                        graph.AddVertex(Console.ReadLine() ?? "");
                        break;
                    case "2":
                        Console.Write("Откуда: ");
                        string? from = Console.ReadLine();
                        Console.Write("Куда: ");
                        string? to = Console.ReadLine();

                        double w = 1.0;  // по умолчанию вес = 1
                        if (graph.IsWeighted)
                        {
                            Console.Write("Вес: ");
                            string? wStr = Console.ReadLine();
                            if (!string.IsNullOrWhiteSpace(wStr))
                            {
                                if (!double.TryParse(wStr, out w))
                                {
                                    Console.WriteLine("Ошибка: вес должен быть числом. Ребро не добавлено.");
                                    break;
                                }
                            }
                        }

                        graph.AddEdge(from ?? "", to ?? "", w);
                        break;
                    case "3":
                        Console.Write("Имя вершины: ");
                        graph.RemoveVertex(Console.ReadLine() ?? "");
                        break;
                    case "4":
                        Console.Write("Откуда: ");
                        string? rf = Console.ReadLine();
                        Console.Write("Куда: ");
                        string? rt = Console.ReadLine();
                        graph.RemoveEdge(rf ?? "", rt ?? "");
                        break;
                    case "5":
                        graph.PrintAdjacencyList();
                        break;
                    case "6":
                        Console.Write("Имя файла: ");
                        graph.SaveToFile(Console.ReadLine() ?? "output.txt");
                        break;
                    case "7":
                        graph.PrintDegrees();
                        break;

                    case "8":
                        Console.Write("Вершина u: ");
                        string? u = Console.ReadLine();
                        Console.Write("Вершина v: ");
                        string? v = Console.ReadLine();
                        graph.FindVertexReachableFromUNotV(u ?? "", v ?? "");
                        break;

                    case "9":
                        var undirected = graph.ToUndirected();
                        Console.WriteLine("Результат дополнения до неориентированного:");
                        undirected.PrintAdjacencyList();
                        Console.Write("Сохранить результат в файл? (y/n): ");
                        if ((Console.ReadLine() ?? "").ToLower() == "y")
                        {
                            Console.Write("Имя файла: ");
                            undirected.SaveToFile(Console.ReadLine() ?? "undirected_output.txt");
                        }
                        break;
                    case "10":
                        graph.FindRootDfs();
                        break;

                    case "11":
                        Console.Write("Введите вершины множества через пробел: ");
                        string? line = Console.ReadLine();
                        var targets = (line ?? "")
                            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                            .ToList();
                        if (targets.Count == 0)
                            Console.WriteLine("Множество пустое.");
                        else
                            graph.FindDistancesToSet(targets);
                        break;
                    case "12":
                        Graph mst = graph.Kruskal();
                        if (mst != null)
                        {
                            Console.WriteLine("\n--- Список смежности нового графа (Каркаса) ---");
                            mst.PrintAdjacencyList();
        
                            Console.Write("Сохранить каркас в файл? (y/n): ");
                            if ((Console.ReadLine() ?? "").ToLower() == "y")
                            {
                                Console.Write("Имя файла: ");
                                mst.SaveToFile(Console.ReadLine() ?? "mst_output.txt");
                            }
                        }
                        break;
                    case "13":
                        Console.Write("Начальная вершина u: ");
                        string? uDij = Console.ReadLine();
                        Console.Write("Конечная вершина v: ");
                        string? vDij = Console.ReadLine();
                        graph.DijkstraPath(uDij ?? "", vDij ?? "");
                        break;

                    case "14":
                        graph.FloydEccentricityAndRadius();
                        break;

                    case "15":
                        graph.FindNegativeCycleBellmanFord();
                        break;
                    case "16":
                        Console.Write("Вершина-источник (S): ");
                        string? src = Console.ReadLine();
                        Console.Write("Вершина-сток (T): ");
                        string? snk = Console.ReadLine();
                        graph.FindMaxFlowDinic(src ?? "", snk ?? "");
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор.");
                        break;
                }
            }
        }
    }
}