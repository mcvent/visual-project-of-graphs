namespace ClassGraff_t1.Visual
{
    // Простейший диалог ввода строки (имя вершины, вес ребра).
    public static class InputDialog
    {
        public static string? Show(IWin32Window owner, string title, string label, string defaultValue)
        {
            using var form = new Form
            {
                Text = title,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(360, 150),
                MaximizeBox = false,
                MinimizeBox = false,
                Font = new Font("Segoe UI", 10f)
            };

            var lbl = new Label { Text = label, Left = 12, Top = 14, AutoSize = true };
            var txt = new TextBox { Left = 12, Top = 42, Width = 336, Text = defaultValue };
            var ok = new Button { Text = "ОК", DialogResult = DialogResult.OK, Left = 190, Top = 92, Width = 75, Height = 28 };
            var cancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Left = 273, Top = 92, Width = 75, Height = 28 };

            form.Controls.AddRange(new Control[] { lbl, txt, ok, cancel });
            form.AcceptButton = ok;
            form.CancelButton = cancel;
            txt.SelectAll();

            return form.ShowDialog(owner) == DialogResult.OK ? txt.Text : null;
        }
    }
}
