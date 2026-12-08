namespace StoolPlugin
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Globalization;
    using System.Linq;
    using System.Windows.Forms;
    using Core;
    using Wrapper;

    /// <summary>
    /// Главное окно плагина построения табуретки.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly StoolParameters _parameters;
        private readonly StoolBuilder _builder;

        /// <summary>
        /// Инициализирует форму, модель параметров и строитель модели.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
            _parameters = new StoolParameters();
            _builder = new StoolBuilder();

            _heightTextBox.Text = _parameters.StoolHeight.ToString(CultureInfo.CurrentCulture);
            _widthTextBox.Text = _parameters.SeatWidth.ToString(CultureInfo.CurrentCulture);
            _depthTextBox.Text = _parameters.SeatDepth.ToString(CultureInfo.CurrentCulture);
            _diameterTextBox.Text = _parameters.LegDiameter.ToString(CultureInfo.CurrentCulture);
            _thicknessTextBox.Text = _parameters.SeatThickness.ToString(
                CultureInfo.CurrentCulture);

            _heightTextBox.TextChanged += OnParameterTextChanged;
            _widthTextBox.TextChanged += OnParameterTextChanged;
            _depthTextBox.TextChanged += OnParameterTextChanged;
            _diameterTextBox.TextChanged += OnParameterTextChanged;
            _thicknessTextBox.TextChanged += OnParameterTextChanged;
        }

        private void OnParameterTextChanged(object sender, EventArgs e)
        {
            Dictionary<string, string> errors = CollectAllErrors();
            ShowValidationErrors(errors);
        }

        private void BuildButton_Click(object sender, EventArgs e)
        {
            Dictionary<string, string> errors = CollectAllErrors();
            ShowValidationErrors(errors);

            if (errors.Count > 0)
            {
                string message = errors.Count == 1
                    ? errors.Values.First() + "\n\nИсправьте значение в подсвеченном поле."
                    : "Обнаружены ошибки в нескольких полях:\n• "
                      + string.Join("\n• ", errors.Values)
                      + "\n\nИсправьте значения в подсвеченных полях и повторите попытку.";

                MessageBox.Show(
                    message,
                    "Ошибка построения модели",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            _builder.Build(_parameters);
        }

        private Dictionary<string, string> ReadParametersFromUI()
        {
            var errors = new Dictionary<string, string>();

            if (!TryParseDouble(_heightTextBox.Text, out double stoolHeight))
            {
                errors[nameof(StoolParameters.StoolHeight)] =
                    "Поле «Высота табуретки H» пустое или содержит нечисловые символы. "
                    + "Введите число от 400 до 500 мм.";
            }
            else
            {
                _parameters.StoolHeight = stoolHeight;
            }

            if (!TryParseDouble(_widthTextBox.Text, out double seatWidth))
            {
                errors[nameof(StoolParameters.SeatWidth)] =
                    "Поле «Ширина сиденья W» пустое или содержит нечисловые символы. "
                    + "Введите число от 350 до 450 мм.";
            }
            else
            {
                _parameters.SeatWidth = seatWidth;
            }

            if (!TryParseDouble(_depthTextBox.Text, out double seatDepth))
            {
                errors[nameof(StoolParameters.SeatDepth)] =
                    "Поле «Глубина сиденья D» пустое или содержит нечисловые символы. "
                    + "Введите число от 350 до 450 мм.";
            }
            else
            {
                _parameters.SeatDepth = seatDepth;
            }

            if (!TryParseDouble(_diameterTextBox.Text, out double legDiameter))
            {
                errors[nameof(StoolParameters.LegDiameter)] =
                    "Поле «Диаметр ножки d» пустое или содержит нечисловые символы. "
                    + "Введите число от 33,4 до 50 мм.";
            }
            else
            {
                _parameters.LegDiameter = legDiameter;
            }

            if (!TryParseDouble(_thicknessTextBox.Text, out double seatThickness))
            {
                errors[nameof(StoolParameters.SeatThickness)] =
                    "Поле «Толщина сиденья t» пустое или содержит нечисловые символы. "
                    + "Введите число от 20 до 40 мм.";
            }
            else
            {
                _parameters.SeatThickness = seatThickness;
            }

            return errors;
        }

        private Dictionary<string, string> CollectAllErrors()
        {
            Dictionary<string, string> errors = ReadParametersFromUI();
            Dictionary<string, string> modelErrors = _parameters.Validate();

            foreach (var pair in modelErrors)
            {
                if (!errors.ContainsKey(pair.Key))
                {
                    errors[pair.Key] = pair.Value;
                }
            }

            return errors;
        }

        private void ShowValidationErrors(Dictionary<string, string> errors)
        {
            _heightTextBox.BackColor = errors.ContainsKey(nameof(StoolParameters.StoolHeight))
                ? Color.LightPink
                : Color.White;
            _widthTextBox.BackColor = errors.ContainsKey(nameof(StoolParameters.SeatWidth))
                ? Color.LightPink
                : Color.White;
            _depthTextBox.BackColor = errors.ContainsKey(nameof(StoolParameters.SeatDepth))
                ? Color.LightPink
                : Color.White;
            _diameterTextBox.BackColor = errors.ContainsKey(nameof(StoolParameters.LegDiameter))
                ? Color.LightPink
                : Color.White;
            _thicknessTextBox.BackColor = errors.ContainsKey(nameof(StoolParameters.SeatThickness))
                ? Color.LightPink
                : Color.White;

            if (errors.Count == 0)
            {
                _statusLabel.Text = "Готово к построению";
                _statusStrip.BackColor = SystemColors.Control;
            }
            else if (errors.Count == 1)
            {
                _statusLabel.Text = errors.Values.First();
                _statusStrip.BackColor = Color.MistyRose;
            }
            else
            {
                _statusLabel.Text =
                    $"Найдено ошибок: {errors.Count}. Первая: {errors.Values.First()}";
                _statusStrip.BackColor = Color.MistyRose;
            }
        }

        private bool TryParseDouble(string input, out double value)
        {
            string normalized = (input ?? string.Empty).Trim().Replace(',', '.');
            return double.TryParse(
                normalized,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out value);
        }
    }
}
