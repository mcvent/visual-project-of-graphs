using System.Globalization;

namespace ClassGraff_t1.Visual
{
    public class MainForm : Form
    {
        private Graph? _graph;
        private string _title = "";

        private readonly GraphPanel _panel = new();
        private readonly TextBox _log = new();
        private readonly ComboBox _cmbAlgo = new();
        private readonly ComboBox _cmbA = new();
        private readonly ComboBox _cmbB = new();
        private readonly TextBox _txtSet = new();
        private readonly Label _lblFile = new();
        private readonly SplitContainer _mainSplit = new();
        private readonly TextBox _txtSource = new();

        // Файл с примером графа, подходящий каждому алгоритму (индекс = SelectedIndex комбобокса)
        private static readonly string?[] AlgorithmFiles =
        {
            "input4.txt", "input7.txt", "input1.txt", "input9.txt", "input2.txt",
            "input3.txt", "input10.txt", "input8.txt", "input~11.txt", "input_dinic1.txt"
        };

        private const string HelpIntro =
            "Это приложение — творческое задание по курсу теории графов. " +
            "Оно визуализирует десять классических алгоритмов на графах: загружает граф " +
            "из текстового файла (вершины и рёбра), рисует его на панели, позволяет " +
            "перетаскивать вершины, редактировать описание графа в боковом поле и запускать " +
            "алгоритмы с подсветкой результата прямо на графе и выводом в журнал.\r\n\r\n" +
            "Ниже — условия задач, реализованных в программе:";

        // Условия задач из tz.txt, привязанные к индексам алгоритмов
        private static readonly (string Title, string Text)[] HelpTasks =
        {
            ("1. Вычисление степеней вершин графа",
             "Дан неориентированный граф G = (V, E), состоящий из N вершин и M рёбер. " +
             "Для каждой вершины графа необходимо вычислить и вывести её степень " +
             "(количество инцидентных ей рёбер)."),
            ("2. Поиск вершины по условию смежности",
             "Дан ориентированный граф G = (V, E) и две выделенные вершины u и v. Требуется определить, " +
             "существует ли в графе такая вершина w, в которую ведёт прямая дуга из вершины u (u → w), " +
             "но отсутствует прямая дуга из вершины v (v ↛ w). Если такая вершина существует, необходимо " +
             "вывести её (или любую из подходящих); в противном случае вывести соответствующее сообщение."),
            ("3. Дополнение орграфа до неориентированного графа",
             "Дан ориентированный граф G = (V, E). Требуется построить и вывести новый неориентированный граф G', " +
             "полученный путём симметричного замыкания исходного орграфа (добавления недостающих обратных дуг " +
             "для каждой существующей дуги и устранения кратных связей так, чтобы любая пара вершин, связанная " +
             "хотя бы в одном направлении, стала соединена неориентированным ребром)."),
            ("4. Определение корня в ориентированном ациклическом графе (DAG)",
             "Определение: корнем ориентированного ациклического графа (DAG) называется такая вершина u, " +
             "из которой существует хотя бы один ориентированный путь в каждую из остальных вершин графа.\r\n" +
             "Условие: дан ориентированный граф без циклов. Требуется определить, существует ли в нём " +
             "корневая вершина, и при её наличии вывести её номер."),
            ("5. Кратчайшие расстояния до заданного подмножества вершин (Multi-source BFS)",
             "Дан невзвешенный граф G = (V, E) и некоторое подмножество целевых вершин S ⊆ V. Для каждой " +
             "вершины v ∈ V требуется найти длину кратчайшего пути (измеряемого количеством рёбер) от неё " +
             "до ближайшей вершины из множества S."),
            ("6. Алгоритм Краскала (построение минимального остовного дерева)",
             "Дан связный взвешенный неориентированный граф G = (V, E), содержащий N вершин и M рёбер. Требуется " +
             "найти в нём остовное дерево (каркас) минимального суммарного веса, используя алгоритм Краскала " +
             "(с применением системы непересекающихся множеств — DSU). Вывести суммарный вес найденного остова " +
             "и список входящих в него рёбер."),
            ("7. Поиск кратчайшего пути между двумя вершинами",
             "Дан взвешенный граф G = (V, E) (без циклов отрицательного веса) и две вершины: стартовая u " +
             "и конечная v. Требуется найти минимальное расстояние между ними, а также восстановить и вывести " +
             "сам кратчайший путь в виде последовательности вершин от u до v."),
            ("8. Вычисление эксцентриситета вершин и радиуса графа",
             "Определение: эксцентриситетом вершины v называется максимальное из всех кратчайших расстояний " +
             "от других вершин графа до вершины v: ε(v) = max d(u, v). Радиусом графа называется минимальный " +
             "из эксцентриситетов всех его вершин: R(G) = min ε(v).\r\n" +
             "Условие: дан связный взвешенный граф. Требуется вычислить эксцентриситет для каждой вершины " +
             "и определить радиус заданного графа."),
            ("9. Поиск всех циклов отрицательного веса (*)",
             "Дан ориентированный взвешенный граф G = (V, E), в котором веса рёбер могут принимать отрицательные " +
             "значения. Требуется обнаружить и вывести все простые циклы, сумма весов дуг которых строго меньше " +
             "нуля (отрицательные циклы)."),
            ("10. Алгоритм Диница (поиск максимального потока в транспортной сети)",
             "Дана транспортная сеть — ориентированный граф G = (V, E), для каждой дуги которого задана её " +
             "пропускная способность c(u, v) ≥ 0, а также выделены исток S и сток T.\r\n" +
             "1. Реализовать нахождение величины максимального потока из S в T с помощью алгоритма Диница " +
             "(с построением слоистой сети и поиском блокирующего потока).\r\n" +
             "2. Подготовить набор тестовых примеров, наглядно демонстрирующих корректность и особенности работы " +
             "алгоритма в различных граничных и типовых случаях (несвязные исток и сток, сеть с узкими " +
             "«бутылочными горлышками», параллельные пути, откат потока по остаточным дугам).")
        };

        public MainForm()
        {
            Text = "Визуализация алгоритмов на графах";
            Font = new Font("Segoe UI", 10f);
            Width = 1200;
            Height = 750;
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;

            var row1 = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, WrapContents = false, Padding = new Padding(6, 6, 6, 0) };
            var row2 = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, WrapContents = false, Padding = new Padding(6, 0, 6, 4) };

            var btnOpen = new Button { Text = "Открыть файл…", AutoSize = true };
            btnOpen.Click += OpenFile;
            var btnDemo = new Button { Text = "Демо-граф", AutoSize = true };
            btnDemo.Click += (_, _) => LoadDemo();
            var btnRelayout = new Button { Text = "Перерасположить", AutoSize = true };
            btnRelayout.Click += (_, _) => Relayout();
            var btnAddV = new Button { Text = "+ Вершина", AutoSize = true };
            btnAddV.Click += (_, _) => AddVertex();
            var btnAddE = new Button { Text = "+ Ребро", AutoSize = true };
            btnAddE.Click += (_, _) => AddEdge();
            var btnDelV = new Button { Text = "− Вершина", AutoSize = true };
            btnDelV.Click += (_, _) => RemoveVertex();
            var btnDelE = new Button { Text = "− Ребро", AutoSize = true };
            btnDelE.Click += (_, _) => RemoveEdge();
            var btnSave = new Button { Text = "Сохранить в файл…", AutoSize = true };
            btnSave.Click += SaveFile;
            var btnHelp = new Button { Text = "Справка", AutoSize = true };
            btnHelp.Click += (_, _) => ShowHelp();

            _lblFile.Text = "(граф не загружен)";
            _lblFile.AutoSize = true;
            _lblFile.Margin = new Padding(10, 8, 3, 3);
            _lblFile.ForeColor = Color.DimGray;

            row1.Controls.AddRange(new Control[]
                { btnOpen, btnDemo, btnRelayout, btnAddV, btnAddE, btnDelV, btnDelE, btnSave, btnHelp, _lblFile });

            _cmbAlgo.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbAlgo.Width = 300;
            _cmbAlgo.Items.AddRange(new object[]
            {
                "Степени вершин",
                "Достижимые из A, но не из B",
                "Дополнение орграфа до неориентированного",
                "Корень ацикличного орграфа (DFS)",
                "Расстояния до множества (BFS)",
                "Каркас минимального веса (Краскал)",
                "Кратчайший путь A → B (Дейкстра)",
                "Эксцентриситеты и радиус (Флойд)",
                "Отрицательный цикл (Беллман-Форд)",
                "Максимальный поток A → B (Диниц)"
            });
            _cmbAlgo.SelectedIndex = 6;
            _cmbAlgo.SelectedIndexChanged += (_, _) => AutoPickFile();

            _cmbA.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbA.Width = 80;
            _cmbB.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbB.Width = 80;
            _txtSet.Width = 130;

            var btnRun = new Button { Text = "Запустить", AutoSize = true, BackColor = Color.Honeydew };
            btnRun.Click += (_, _) => RunAlgorithm();

            row2.Controls.AddRange(new Control[]
            {
                _cmbAlgo,
                Lbl("A:"), _cmbA,
                Lbl("B:"), _cmbB,
                Lbl("Множество:"), _txtSet,
                btnRun
            });

            _panel.Dock = DockStyle.Fill;
            _log.Dock = DockStyle.Fill;
            _log.Multiline = true;
            _log.ReadOnly = true;
            _log.ScrollBars = ScrollBars.Vertical;
            _log.Font = new Font("Consolas", 11f);
            _log.BackColor = Color.White;

            // Журнал — внизу на всю ширину окна, с разделителем для изменения высоты
            var logPanel = new Panel { Dock = DockStyle.Bottom, Height = 220 };
            logPanel.Controls.Add(_log);
            var logSplitter = new Splitter { Dock = DockStyle.Bottom, Height = 4 };

            // Боковая панель: текстовое описание графа с возможностью правки
            var editor = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10, 0, 0, 0) };
            var lblSource = new Label
            {
                Text = "Описание графа:",
                Dock = DockStyle.Top,
                Height = 28, // текст сверху, снизу остаётся зазор до поля
                TextAlign = ContentAlignment.TopLeft
            };
            var btnApply = new Button
            {
                Text = "Перестроить граф из текста",
                Dock = DockStyle.Bottom,
                Height = 32
            };
            btnApply.Click += ApplySource;
            _txtSource.Dock = DockStyle.Fill;
            _txtSource.Multiline = true;
            _txtSource.ScrollBars = ScrollBars.Vertical;
            _txtSource.Font = new Font("Consolas", 11f);
            _txtSource.AcceptsReturn = true;
            editor.Controls.Add(_txtSource);
            editor.Controls.Add(btnApply);
            editor.Controls.Add(lblSource);

            _mainSplit.Dock = DockStyle.Fill;
            _mainSplit.Orientation = Orientation.Vertical;
            _mainSplit.FixedPanel = FixedPanel.Panel2; // редактор держит ширину при ресайзе окна
            _mainSplit.Panel1.Controls.Add(_panel);
            _mainSplit.Panel2.Controls.Add(editor);

            Controls.Add(_mainSplit);
            Controls.Add(logSplitter);
            Controls.Add(logPanel);
            Controls.Add(row2);
            Controls.Add(row1);

            _panel.Resize += (_, _) => Relayout();
            Shown += (_, _) =>
            {
                _mainSplit.SplitterDistance = _mainSplit.Width - 320;
                LoadDemo();
            };
        }

        private static Label Lbl(string t) =>
            new() { Text = t, AutoSize = true, Margin = new Padding(10, 8, 2, 3) };

        // При смене алгоритма автоматически загружает файл с подходящим примером графа
        private void AutoPickFile()
        {
            int i = _cmbAlgo.SelectedIndex;
            if (i < 0 || i >= AlgorithmFiles.Length) return;
            string? name = AlgorithmFiles[i];
            if (name == null) return;

            string path = Path.Combine(AppContext.BaseDirectory, name);
            if (!File.Exists(path)) path = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "ClassGraff_t1", name);
            if (!File.Exists(path))
            {
                _lblFile.Text = $"файл {name} не найден";
                return;
            }

            _log.Clear();
            WithLog(() =>
            {
                SetGraph(new Graph(path), Path.GetFileName(path));
                _txtSource.Text = File.ReadAllText(path);
            });
        }

        private void ShowHelp()
        {
            using var form = new Form
            {
                Text = "Справка",
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(720, 540),
                MinimizeBox = false,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                BackColor = Color.White
            };
            var root = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(28) };
            form.Controls.Add(root);

            var titleFont = new Font("Segoe UI", 16f, FontStyle.Bold);
            var textFont = new Font("Segoe UI", 10.5f);

            void ShowIntro()
            {
                root.Controls.Clear();
                var layout = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White };
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // заголовок
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // описание
                layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f)); // кнопки

                layout.Controls.Add(new Label
                {
                    Text = "Визуализация алгоритмов на графах",
                    Font = titleFont,
                    AutoSize = true,
                    Anchor = AnchorStyles.Top
                }, 0, 0);

                layout.Controls.Add(new Label
                {
                    Text = HelpIntro,
                    Font = textFont,
                    AutoSize = true,
                    MaximumSize = new Size(root.Width - 70, 0),
                    ForeColor = Color.FromArgb(60, 60, 60),
                    Anchor = AnchorStyles.Top
                }, 0, 1);

                // кнопки по центру, с отступами между собой
                var buttons = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    FlowDirection = FlowDirection.TopDown,
                    WrapContents = false,
                    AutoScroll = true,
                    BackColor = Color.White,
                    Padding = new Padding(0, 12, 0, 0)
                };
                int i = 0;
                foreach (var (t, body) in HelpTasks)
                {
                    string title = t, text = body;
                    var btn = new Button
                    {
                        Text = title,
                        Width = 460,
                        Height = 38,
                        Margin = new Padding(0, 0, 0, 10),
                        Font = new Font("Segoe UI", 10f),
                        TextAlign = ContentAlignment.MiddleCenter,
                        Anchor = AnchorStyles.None // центрируется в ячейке TableLayoutPanel
                    };
                    int idx = i++;
                    btn.Click += (_, _) => ShowTask(idx);
                    buttons.Controls.Add(btn);
                }
                var cell = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White };
                cell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
                cell.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
                cell.Controls.Add(buttons, 0, 0);
                layout.Controls.Add(cell, 0, 2);

                root.Controls.Add(layout);
            }

            void ShowTask(int idx)
            {
                root.Controls.Clear();
                var (title, body) = HelpTasks[idx];

                var layout = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White };
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

                layout.Controls.Add(new Label
                {
                    Text = title,
                    Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                    AutoSize = true,
                    MaximumSize = new Size(root.Width - 70, 0)
                }, 0, 0);

                layout.Controls.Add(new Label
                {
                    Text = body,
                    Font = textFont,
                    AutoSize = true,
                    MaximumSize = new Size(root.Width - 70, 0),
                    ForeColor = Color.FromArgb(45, 45, 45)
                }, 0, 1);

                var back = new Button
                {
                    Text = "← Вернуться к списку",
                    AutoSize = true,
                    Height = 34,
                    Padding = new Padding(12, 0, 12, 0),
                    Font = new Font("Segoe UI", 10f),
                    Anchor = AnchorStyles.None,
                    Margin = new Padding(0, 10, 0, 0)
                };
                back.Click += (_, _) => ShowIntro();
                var cell = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White };
                cell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
                cell.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
                cell.Controls.Add(back, 0, 0);
                layout.Controls.Add(cell, 0, 2);

                root.Controls.Add(layout);
            }

            ShowIntro();
            form.ShowDialog(this);
        }

        private void OpenFile(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Filter = "Файлы графов (*.txt)|*.txt|Все файлы|*.*",
                InitialDirectory = AppContext.BaseDirectory
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            _log.Clear();
            WithLog(() =>
            {
                SetGraph(new Graph(dlg.FileName), Path.GetFileName(dlg.FileName));
                _txtSource.Text = File.ReadAllText(dlg.FileName);
            });
        }

        // Выполняет действие, направляя вывод Console.WriteLine в журнал
        private void WithLog(Action action)
        {
            var oldOut = Console.Out;
            Console.SetOut(new TextBoxWriter(_log));
            try { action(); }
            finally { Console.SetOut(oldOut); }
        }

        private void SaveFile(object? sender, EventArgs e)
        {
            if (_graph == null) return;
            using var dlg = new SaveFileDialog
            {
                Filter = "Файлы графов (*.txt)|*.txt|Все файлы|*.*",
                FileName = "graph.txt",
                InitialDirectory = AppContext.BaseDirectory
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            WithLog(() => _graph.SaveToFile(dlg.FileName));
            try { _txtSource.Text = File.ReadAllText(dlg.FileName); } catch { /* не критично */ }
        }

        // Обновление интерфейса после ручной правки графа (без перераскладки)
        private void AfterEdit()
        {
            UpdateGraphInfo();
            RefreshVertexCombos();
            _panel.Invalidate();
        }

        private void AddVertex()
        {
            if (_graph == null) return;
            string? name = InputDialog.Show(this, "Добавить вершину", "Имя вершины:", "");
            if (string.IsNullOrWhiteSpace(name)) return;
            name = name.Trim();
            WithLog(() => _graph.AddVertex(name));
            if (_graph.Vertices.Contains(name) && !_panel.Positions.ContainsKey(name))
            {
                var rnd = new Random();
                float x = Math.Clamp(_panel.Width / 2f + rnd.Next(-100, 100), 25, Math.Max(_panel.Width - 25, 25));
                float y = Math.Clamp(_panel.Height / 2f + rnd.Next(-100, 100), 25, Math.Max(_panel.Height - 25, 25));
                _panel.Positions[name] = new PointF(x, y);
            }
            AfterEdit();
        }

        private void AddEdge()
        {
            if (_graph == null) return;
            string? from = InputDialog.Show(this, "Добавить ребро", "Откуда:", _cmbA.SelectedItem?.ToString() ?? "");
            if (string.IsNullOrWhiteSpace(from)) return;
            string? to = InputDialog.Show(this, "Добавить ребро", "Куда:", _cmbB.SelectedItem?.ToString() ?? "");
            if (string.IsNullOrWhiteSpace(to)) return;

            double w = 1.0;
            if (_graph.IsWeighted)
            {
                string? ws = InputDialog.Show(this, "Добавить ребро", $"Вес ребра {from.Trim()} → {to.Trim()}:", "1");
                if (ws == null) return;
                if (!double.TryParse(ws.Replace(',', '.'), NumberStyles.Any,
                        CultureInfo.InvariantCulture, out w))
                {
                    MessageBox.Show(this, "Вес должен быть числом.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            WithLog(() => _graph.AddEdge(from.Trim(), to.Trim(), w));
            AfterEdit();
        }

        private void RemoveVertex()
        {
            if (_graph == null) return;
            string? name = InputDialog.Show(this, "Удалить вершину", "Имя вершины:", _cmbA.SelectedItem?.ToString() ?? "");
            if (string.IsNullOrWhiteSpace(name)) return;
            name = name.Trim();
            WithLog(() => _graph.RemoveVertex(name));
            _panel.Positions.Remove(name);
            _panel.ClearHighlights();
            AfterEdit();
        }

        private void RemoveEdge()
        {
            if (_graph == null) return;
            string? from = InputDialog.Show(this, "Удалить ребро", "Откуда:", _cmbA.SelectedItem?.ToString() ?? "");
            if (string.IsNullOrWhiteSpace(from)) return;
            string? to = InputDialog.Show(this, "Удалить ребро", "Куда:", _cmbB.SelectedItem?.ToString() ?? "");
            if (string.IsNullOrWhiteSpace(to)) return;
            WithLog(() => _graph.RemoveEdge(from.Trim(), to.Trim()));
            _panel.ClearHighlights();
            AfterEdit();
        }

        private void ApplySource(object? sender, EventArgs e)
        {
            string tmp = Path.GetTempFileName();
            try
            {
                _log.Clear();
                File.WriteAllText(tmp, _txtSource.Text);
                WithLog(() => SetGraph(new Graph(tmp), "(из редактора)"));
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Не удалось построить граф: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                File.Delete(tmp);
            }
        }

        private void ShowSource(Graph g)
        {
            string tmp = Path.GetTempFileName();
            try
            {
                var oldOut = Console.Out;
                Console.SetOut(TextWriter.Null); // не засорять журнал сообщением о сохранении
                try { g.SaveToFile(tmp); }
                finally { Console.SetOut(oldOut); }
                _txtSource.Text = File.ReadAllText(tmp);
            }
            finally
            {
                File.Delete(tmp);
            }
        }

        private void LoadDemo()
        {
            var g = new Graph(isDirected: false, isWeighted: true);
            foreach (var v in "A B C D E F G H".Split(' '))
                g.AddVertex(v);
            g.AddEdge("A", "B", 4, silent: true);
            g.AddEdge("A", "C", 2, silent: true);
            g.AddEdge("B", "C", 1, silent: true);
            g.AddEdge("B", "D", 5, silent: true);
            g.AddEdge("C", "D", 8, silent: true);
            g.AddEdge("C", "E", 10, silent: true);
            g.AddEdge("D", "E", 2, silent: true);
            g.AddEdge("D", "F", 6, silent: true);
            g.AddEdge("E", "F", 3, silent: true);
            g.AddEdge("E", "G", 4, silent: true);
            g.AddEdge("F", "G", 1, silent: true);
            g.AddEdge("G", "H", 2, silent: true);
            g.AddEdge("F", "H", 7, silent: true);
            _log.Clear();
            WithLog(() =>
            {
                SetGraph(g, "(демо-граф)");
                ShowSource(g);
            });
        }

        private void SetGraph(Graph g, string title)
        {
            _graph = g;
            _panel.Graph = g;
            _panel.ClearHighlights();
            _title = title;
            UpdateGraphInfo();
            RefreshVertexCombos();
            Relayout();
        }

        private void UpdateGraphInfo()
        {
            if (_graph == null) return;
            _lblFile.Text = $"{_title} — {(_graph.IsDirected ? "ориентированный" : "неориентированный")}, " +
                            $"{(_graph.IsWeighted ? "взвешенный" : "невзвешенный")}, вершин: {_graph.Vertices.Count}";
        }

        private void RefreshVertexCombos()
        {
            if (_graph == null) return;
            string? prevA = _cmbA.SelectedItem?.ToString();
            string? prevB = _cmbB.SelectedItem?.ToString();
            _cmbA.Items.Clear();
            _cmbB.Items.Clear();
            foreach (var v in _graph.Vertices.OrderBy(v => v))
            {
                _cmbA.Items.Add(v);
                _cmbB.Items.Add(v);
            }
            if (prevA != null && _cmbA.Items.Contains(prevA)) _cmbA.SelectedItem = prevA;
            else if (_cmbA.Items.Count > 0) _cmbA.SelectedIndex = 0;
            if (prevB != null && _cmbB.Items.Contains(prevB)) _cmbB.SelectedItem = prevB;
            else if (_cmbB.Items.Count > 1) _cmbB.SelectedIndex = 1;
            else if (_cmbB.Items.Count > 0) _cmbB.SelectedIndex = 0;
        }

        private void Relayout()
        {
            if (_graph == null || _panel.ClientSize.Width < 50) return;
            var pos = ForceLayout.Compute(_graph.Vertices, _graph.GetEdges(), _panel.ClientSize);
            _panel.Positions.Clear();
            foreach (var kv in pos) _panel.Positions[kv.Key] = kv.Value;
            _panel.Invalidate();
        }

        private void RunAlgorithm()
        {
            if (_graph == null) return;

            _panel.ClearHighlights();
            _log.Clear();

            var oldOut = Console.Out;
            Console.SetOut(new TextBoxWriter(_log));
            try
            {
                ExecuteSelected();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            finally
            {
                Console.SetOut(oldOut);
            }
            _panel.Invalidate();
        }

        private void ExecuteSelected()
        {
            string a = _cmbA.SelectedItem?.ToString() ?? "";
            string b = _cmbB.SelectedItem?.ToString() ?? "";

            switch (_cmbAlgo.SelectedIndex)
            {
                case 0:
                    _graph!.PrintDegrees();
                    break;

                case 1:
                    _graph!.FindVertexReachableFromUNotV(a, b);
                    break;

                case 2:
                    var undirected = _graph!.ToUndirected();
                    if (_graph.IsDirected)
                    {
                        _graph = undirected;
                        _panel.Graph = undirected;
                        Console.WriteLine("Граф заменён на неориентированное дополнение");
                        Relayout();
                    }
                    undirected.PrintAdjacencyList();
                    break;

                case 3:
                    var root = _graph!.FindRootDfs();
                    if (root != null) _panel.HighlightVertices.Add(root);
                    break;

                case 4:
                    var targets = _txtSet.Text
                        .Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                        .ToList();
                    if (targets.Count == 0 && a.Length > 0) targets.Add(a);
                    var dist = _graph!.FindDistancesToSet(targets);
                    if (dist != null)
                    {
                        foreach (var t in targets) _panel.HighlightVertices.Add(t);
                        foreach (var kv in dist)
                            _panel.VertexLabels[kv.Key] = kv.Value == -1 ? "∞" : kv.Value.ToString();
                    }
                    break;

                case 5:
                    var mst = _graph!.Kruskal();
                    if (mst != null)
                        foreach (var e in mst.GetEdges())
                            _panel.HighlightEdges.Add((e.From, e.To));
                    break;

                case 6:
                    var path = _graph!.DijkstraPath(a, b);
                    if (path != null)
                    {
                        foreach (var v in path) _panel.HighlightVertices.Add(v);
                        for (int i = 0; i + 1 < path.Count; i++)
                            _panel.HighlightEdges.Add((path[i], path[i + 1]));
                    }
                    break;

                case 7:
                    var res = _graph!.FloydEccentricityAndRadius();
                    if (res != null && !double.IsPositiveInfinity(res.Value.Radius))
                        foreach (var c in res.Value.Centers)
                            _panel.HighlightVertices.Add(c);
                    break;

                case 8:
                    var cycle = _graph!.FindNegativeCycleBellmanFord();
                    if (cycle != null)
                    {
                        foreach (var v in cycle) _panel.HighlightVertices.Add(v);
                        for (int i = 0; i + 1 < cycle.Count; i++)
                            _panel.HighlightEdges.Add((cycle[i], cycle[i + 1]));
                    }
                    break;

                case 9:
                    var flows = _graph!.FindMaxFlowDinic(a, b);
                    if (flows != null)
                    {
                        _panel.HighlightVertices.Add(a);
                        _panel.HighlightVertices.Add(b);
                        foreach (var kv in flows)
                        {
                            _panel.EdgeLabels[kv.Key] =
                                $"{kv.Value.Flow:0.##}/{kv.Value.Capacity:0.##}";
                            if (kv.Value.Flow > 0)
                                _panel.HighlightEdges.Add(kv.Key);
                        }
                    }
                    break;
            }
        }
    }
}
