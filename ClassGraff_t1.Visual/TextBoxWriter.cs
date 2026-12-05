using System.Text;

namespace ClassGraff_t1.Visual
{
    // Перенаправляет вывод Console.WriteLine существующих алгоритмов в текстовое поле журнала.
    public class TextBoxWriter : TextWriter
    {
        private readonly TextBox _box;

        public TextBoxWriter(TextBox box) => _box = box;

        public override Encoding Encoding => Encoding.UTF8;

        public override void Write(string? value) => Append(value);
        public override void WriteLine(string? value) => Append(value + Environment.NewLine);
        public override void WriteLine() => Append(Environment.NewLine);

        private void Append(string? s)
        {
            if (string.IsNullOrEmpty(s)) return;
            if (_box.InvokeRequired) _box.Invoke(() => _box.AppendText(s));
            else _box.AppendText(s);
        }
    }
}
