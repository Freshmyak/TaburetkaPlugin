namespace StoolPlugin
{
    using System.Drawing;
    using System.Windows.Forms;
    using System.Windows.Forms.VisualStyles;

    /// <summary>
    /// Группа, заголовок которой при необходимости
    /// переносится на две строки.
    /// </summary>
    public class WrappedHeaderGroupBox : GroupBox
    {
        /// <summary>
        /// Горизонтальный отступ текста заголовка, пиксели.
        /// </summary>
        private const int TextPadding = 8;

        /// <summary>
        /// Смещение второй строки заголовка по вертикали.
        /// </summary>
        private const int SecondLineTop = 16;

        /// <summary>
        /// Рисует рамку группы и заголовок в одну или две строки.
        /// </summary>
        /// <param name="e">Аргументы отрисовки.</param>
        protected override void OnPaint(PaintEventArgs e)
        {
            string[] lines = SplitHeader(Text);
            Color textColor = Enabled
                ? SystemColors.ControlText
                : SystemColors.GrayText;
            GroupBoxState state = Enabled
                ? GroupBoxState.Normal
                : GroupBoxState.Disabled;
            GroupBoxRenderer.DrawGroupBox(
                e.Graphics,
                ClientRectangle,
                lines[0],
                Font,
                textColor,
                TextFormatFlags.Left,
                state);

            if (lines.Length > 1)
            {
                TextRenderer.DrawText(
                    e.Graphics,
                    lines[1],
                    Font,
                    new Point(TextPadding, SecondLineTop),
                    textColor,
                    TextFormatFlags.Left);
            }
        }

        /// <summary>
        /// Соединяет часть слов заголовка через пробел.
        /// </summary>
        /// <param name="words">Слова заголовка.</param>
        /// <param name="start">Первый индекс.</param>
        /// <param name="end">Индекс после последнего слова.</param>
        /// <returns>Строка из выбранных слов.</returns>
        private static string JoinWords(
            string[] words,
            int start,
            int end)
        {
            return string.Join(
                " ",
                words,
                start,
                end - start);
        }

        /// <summary>
        /// Разбивает заголовок на строки так, чтобы каждая
        /// помещалась по ширине группы.
        /// </summary>
        /// <param name="text">Исходный заголовок.</param>
        /// <returns>Одна или две строки заголовка.</returns>
        private string[] SplitHeader(string text)
        {
            string source = (text ?? string.Empty).Trim();
            string[] words = source.Split(' ');
            if (words.Length < 2)
            {
                return new[] { source };
            }

            int maxWidth = ClientSize.Width - (2 * TextPadding);
            int bestIndex = -1;
            int bestWidth = int.MaxValue;
            for (int index = 1; index < words.Length; index++)
            {
                string firstLine = JoinWords(words, 0, index);
                string secondLine = JoinWords(
                    words,
                    index,
                    words.Length);
                int firstWidth = TextRenderer.MeasureText(
                    firstLine,
                    Font).Width;
                int secondWidth = TextRenderer.MeasureText(
                    secondLine,
                    Font).Width;
                int width = System.Math.Max(
                    firstWidth,
                    secondWidth);
                if (width <= maxWidth && width < bestWidth)
                {
                    bestWidth = width;
                    bestIndex = index;
                }
            }

            if (bestIndex < 0)
            {
                return new[] { source };
            }

            return new[]
            {
                JoinWords(words, 0, bestIndex),
                JoinWords(words, bestIndex, words.Length),
            };
        }
    }
}
