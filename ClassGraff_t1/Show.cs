using System;

namespace ClassGraff_t1
{
    public static class Demo
    {
        public static void Run()
        {
            // ---------- 1. Конструктор по умолчанию ----------
            Console.WriteLine("--- 1. Конструктор по умолчанию (пустой граф) ---");
            var g1 = new Graph(isDirected: false, isWeighted: false);
            g1.PrintAdjacencyList();

            // ---------- 2. Добавление вершин и рёбер ----------
            Console.WriteLine("--- 2. Добавление вершин и рёбер ---");
            g1.AddVertex("X");
            g1.AddVertex("Y");
            g1.AddVertex("Z");
            g1.AddEdge("X", "Y");
            g1.AddEdge("Y", "Z");
            g1.AddEdge("Z", "Z");  // петля
            g1.PrintAdjacencyList();

            // ---------- 3. Ошибочные операции ----------
            Console.WriteLine("--- 3. Попытки некорректных операций ---");
            g1.AddVertex("X");                 // уже существует
            g1.AddVertex("");                  // пустое имя
            g1.AddEdge("X", "W");                // W нет
            g1.RemoveVertex("Q");              // Q нет
            g1.RemoveEdge("X", "Z");             // ребра X-Z нет
            g1.PrintAdjacencyList();

            // ---------- 4. Удаление ребра ----------
            Console.WriteLine("--- 4. Удаление ребра Y-Z ---");
            g1.RemoveEdge("Y", "Z");
            g1.PrintAdjacencyList();

            // ---------- 5. Удаление вершины ----------
            Console.WriteLine("--- 5. Удаление вершины Y ---");
            g1.RemoveVertex("Y");
            g1.PrintAdjacencyList();

            // ---------- 6. Конструктор из файла ----------
            Console.WriteLine("--- 6. Конструктор из файла input1.txt ---");
            var g2 = new Graph("input1.txt");
            g2.PrintAdjacencyList();

            // ---------- 7. Конструктор-копия  ----------
            Console.WriteLine("--- 7. Конструктор-копия. Меняем копию ---");
            var g3 = new Graph(g2);
            g3.RemoveVertex("A");
            g3.AddVertex("NEW");
            Console.WriteLine("Оригинал g2 (не должен поменяться):");
            g2.PrintAdjacencyList();
            Console.WriteLine("Копия g3 (должна отличаться):");
            g3.PrintAdjacencyList();

            // ---------- 8. Список рёбер ----------
            Console.WriteLine("--- 8. Преобразование списка смежности в список рёбер ---");
            var edges = g2.GetEdges();
            Console.WriteLine($"Всего рёбер: {edges.Count}");
            foreach (var e in edges)
            {
                Console.WriteLine($"  {e.From} -> {e.To} (вес {e.Weight})");
            }

            // ---------- 9. Сохранение в файл ----------
            Console.WriteLine("\n--- 9. Сохранение g2 в файл output_demo.txt ---");
            g2.SaveToFile("output_demo.txt");

            // ---------- 10. Проверка: сохранили и прочитали обратно ----------
            Console.WriteLine("--- 10. Читаем output_demo.txt обратно ---");
            var g4 = new Graph("output_demo.txt");
            g4.PrintAdjacencyList();

            // ---------- 11. Ориентированный взвешенный граф ----------
            Console.WriteLine("--- 11. Ориентированный взвешенный граф ---");
            var g5 = new Graph(isDirected: true, isWeighted: true);
            g5.AddVertex("A");
            g5.AddVertex("B");
            g5.AddVertex("C");
            g5.AddEdge("A", "B", 5.0);
            g5.AddEdge("B", "A", 3.0);   // обратное ребро
            g5.AddEdge("B", "C", 2.5);
            g5.PrintAdjacencyList();
        }
    }
}