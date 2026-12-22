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
        /// <summary>
        /// Текст статуса при отсутствии ошибок.
        /// </summary>
        private const string DefaultStatusText =
            "Готово к построению";

        /// <summary>
        /// Текст статуса после успешного построения.
        /// </summary>
        private const string BuiltStatusText = "Модель построена";

        /// <summary>
        /// Текст статуса при ошибке обращения к САПР.
        /// </summary>
        private const string KompasErrorStatusText =
            "Ошибка обращения к «КОМПАС-3D»";

        /// <summary>
        /// Заголовок диалогового окна ошибки построения.
        /// </summary>
        private const string BuildErrorTitle =
            "Ошибка построения модели";

        /// <summary>
        /// Формат вывода числовых параметров.
        /// </summary>
        private const string NumberFormat = "0.###";

        /// <summary>
        /// Шаблон сообщения о некорректном числовом вводе.
        /// </summary>
        private const string InvalidNumberFormat =
            "Поле «{0}» пустое или содержит "
            + "нечисловые символы. Введите число "
            + "от {1} до {2} мм.";

        /// <summary>
        /// Цвет фона поля с ошибкой.
        /// </summary>
        private static readonly Color ErrorFieldColor =
            Color.LightPink;

        /// <summary>
        /// Цвет фона корректно заполненного поля.
        /// </summary>
        private static readonly Color NormalFieldColor =
            Color.White;

        /// <summary>
        /// Цвет строки состояния при наличии ошибок.
        /// </summary>
        private static readonly Color ErrorStatusColor =
            Color.MistyRose;

        /// <summary>
        /// Обычный цвет строки состояния.
        /// </summary>
        private static readonly Color NormalStatusColor =
            SystemColors.Control;

        /// <summary>
        /// Модель параметров табуретки.
        /// </summary>
        private readonly StoolParameters _parameters;

        /// <summary>
        /// Строитель трёхмерной модели табуретки.
        /// </summary>
        private readonly StoolBuilder _builder;

        /// <summary>
        /// Инициализирует форму, модель параметров и строитель.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
            _parameters = new StoolParameters();
            _builder = new StoolBuilder();
            LoadParametersToUI();
            SubscribeToEvents();
        }

        /// <summary>
        /// Считывает одно числовое поле и добавляет ошибку
        /// при некорректном формате ввода.
        /// </summary>
        /// <param name="textBox">Поле ввода значения.</param>
        /// <param name="title">Название параметра.</param>
        /// <param name="min">Минимальное значение, мм.</param>
        /// <param name="max">Максимальное значение, мм.</param>
        /// <param name="propertyName">Имя свойства модели.</param>
        /// <param name="apply">Действие записи значения.</param>
        /// <param name="errors">Словарь ошибок ввода.</param>
        private static void ReadNumericField(
            TextBox textBox,
            string title,
            double min,
            double max,
            string propertyName,
            Action<double> apply,
            IDictionary<string, string> errors)
        {
            if (!TryParseDouble(textBox.Text, out double value))
            {
                errors[propertyName] = string.Format(
                    CultureInfo.CurrentCulture,
                    InvalidNumberFormat,
                    title,
                    min,
                    max);
                return;
            }

            apply(value);
        }

        /// <summary>
        /// Формирует текст сообщения об ошибках валидации.
        /// </summary>
        /// <param name="errors">Словарь ошибок валидации.</param>
        /// <returns>Текст для диалогового окна.</returns>
        private static string BuildErrorMessage(
            IDictionary<string, string> errors)
        {
            if (errors.Count == 1)
            {
                return errors.Values.First()
                    + "\n\nИсправьте значение "
                    + "в подсвеченном поле.";
            }

            return "Обнаружены ошибки в нескольких полях:\n• "
                + string.Join("\n• ", errors.Values)
                + "\n\nИсправьте значения в подсвеченных полях "
                + "и повторите попытку.";
        }

        /// <summary>
        /// Форматирует числовое значение для интерфейса.
        /// </summary>
        /// <param name="value">Числовое значение.</param>
        /// <returns>Отформатированная строка.</returns>
        private static string FormatNumber(double value)
        {
            return value.ToString(
                NumberFormat,
                CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Форматирует диапазон значений с единицами измерения.
        /// </summary>
        /// <param name="min">Минимальное значение.</param>
        /// <param name="max">Максимальное значение.</param>
        /// <returns>Строка вида «min–max мм».</returns>
        private static string FormatRange(double min, double max)
        {
            return $"{FormatNumber(min)}–{FormatNumber(max)} мм";
        }

        /// <summary>
        /// Разбирает строку с числом в формате с точкой
        /// или запятой.
        /// </summary>
        /// <param name="input">Исходная строка.</param>
        /// <param name="value">Разобранное значение.</param>
        /// <returns>True при успешном разборе.</returns>
        private static bool TryParseDouble(
            string input,
            out double value)
        {
            string normalized = (input ?? string.Empty)
                .Trim()
                .Replace(',', '.');
            return double.TryParse(
                normalized,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out value);
        }

        /// <summary>
        /// Заполняет элементы формы значениями параметров.
        /// </summary>
        private void LoadParametersToUI()
        {
            _heightTextBox.Text =
                FormatNumber(_parameters.StoolHeight);
            _widthTextBox.Text =
                FormatNumber(_parameters.SeatWidth);
            _depthTextBox.Text =
                FormatNumber(_parameters.SeatDepth);
            _legTextBox.Text =
                FormatNumber(_parameters.LegDiameter);
            _thicknessTextBox.Text =
                FormatNumber(_parameters.SeatThickness);
            _stretcherHeightTextBox.Text =
                FormatNumber(_parameters.StretcherHeight);
            _stretcherThicknessTextBox.Text =
                FormatNumber(_parameters.StretcherThickness);
            _roundSectionRadioButton.Checked =
                _parameters.LegSection == LegSectionShape.Round;
            _squareSectionRadioButton.Checked =
                _parameters.LegSection == LegSectionShape.Square;
            _addStretchersCheckBox.Checked =
                _parameters.AddStretchers;
            UpdateLimitLabels();
            UpdateLegSectionLabels();
            UpdateStretcherFieldsState();
        }

        /// <summary>
        /// Подписывает обработчики на события элементов формы.
        /// </summary>
        private void SubscribeToEvents()
        {
            _heightTextBox.TextChanged += OnParameterTextChanged;
            _widthTextBox.TextChanged += OnParameterTextChanged;
            _depthTextBox.TextChanged += OnParameterTextChanged;
            _legTextBox.TextChanged += OnParameterTextChanged;
            _thicknessTextBox.TextChanged +=
                OnParameterTextChanged;
            _stretcherHeightTextBox.TextChanged +=
                OnParameterTextChanged;
            _stretcherThicknessTextBox.TextChanged +=
                OnParameterTextChanged;
            _roundSectionRadioButton.CheckedChanged +=
                OnLegSectionChanged;
            _squareSectionRadioButton.CheckedChanged +=
                OnLegSectionChanged;
            _addStretchersCheckBox.CheckedChanged +=
                OnAddStretchersChanged;
        }

        /// <summary>
        /// Задаёт подписи допустимых диапазонов параметров.
        /// </summary>
        private void UpdateLimitLabels()
        {
            _heightLimitLabel.Text = FormatRange(
                StoolParameters.MinStoolHeight,
                StoolParameters.MaxStoolHeight);
            _widthLimitLabel.Text = FormatRange(
                StoolParameters.MinSeatWidth,
                StoolParameters.MaxSeatWidth);
            _depthLimitLabel.Text = FormatRange(
                StoolParameters.MinSeatDepth,
                StoolParameters.MaxSeatDepth);
            _legLimitLabel.Text = FormatRange(
                StoolParameters.MinLegDiameter,
                StoolParameters.MaxLegDiameter)
                + $" (d ≥ H/{StoolParameters.HeightToDiameterRatio})";
            _thicknessLimitLabel.Text = FormatRange(
                StoolParameters.MinSeatThickness,
                StoolParameters.MaxSeatThickness);
            _stretcherHeightLimitLabel.Text = FormatRange(
                StoolParameters.MinStretcherHeight,
                StoolParameters.MaxStretcherHeight);
            _stretcherThicknessLimitLabel.Text = FormatRange(
                StoolParameters.MinStretcherThickness,
                StoolParameters.MaxStretcherThickness)
                + " (tc ≤ d)";
        }

        /// <summary>
        /// Обновляет подпись параметра d для выбранного сечения.
        /// </summary>
        private void UpdateLegSectionLabels()
        {
            _legNameLabel.Text =
                _squareSectionRadioButton.Checked
                    ? "Сторона ножки d:"
                    : "Диаметр ножки d:";
        }

        /// <summary>
        /// Включает или отключает поля параметров царг.
        /// </summary>
        private void UpdateStretcherFieldsState()
        {
            bool enabled = _addStretchersCheckBox.Checked;
            _stretcherHeightTextBox.Enabled = enabled;
            _stretcherHeightNameLabel.Enabled = enabled;
            _stretcherHeightLimitLabel.Enabled = enabled;
            _stretcherThicknessTextBox.Enabled = enabled;
            _stretcherThicknessNameLabel.Enabled = enabled;
            _stretcherThicknessLimitLabel.Enabled = enabled;
        }

        /// <summary>
        /// Обрабатывает изменение текста в поле параметра.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void OnParameterTextChanged(
            object sender,
            EventArgs e)
        {
            ValidateAndShowErrors();
        }

        /// <summary>
        /// Обрабатывает переключение формы сечения ножек.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void OnLegSectionChanged(object sender, EventArgs e)
        {
            UpdateLegSectionLabels();
            ValidateAndShowErrors();
        }

        /// <summary>
        /// Обрабатывает включение флажка добавления царг.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void OnAddStretchersChanged(
            object sender,
            EventArgs e)
        {
            UpdateStretcherFieldsState();
            ValidateAndShowErrors();
        }

        /// <summary>
        /// Запускает проверку параметров и обновляет индикацию.
        /// </summary>
        private void ValidateAndShowErrors()
        {
            Dictionary<string, string> errors =
                CollectAllErrors();
            ShowValidationErrors(errors);
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки «Построить».
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void BuildButton_Click(object sender, EventArgs e)
        {
            Dictionary<string, string> errors =
                CollectAllErrors();
            ShowValidationErrors(errors);

            if (errors.Count > 0)
            {
                MessageBox.Show(
                    BuildErrorMessage(errors),
                    BuildErrorTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            try
            {
                _builder.Build(_parameters);
                _statusLabel.Text = BuiltStatusText;
                _statusStrip.BackColor = NormalStatusColor;
            }
            catch (Exception ex)
            {
                _statusLabel.Text = KompasErrorStatusText;
                _statusStrip.BackColor = ErrorStatusColor;
                MessageBox.Show(
                    "Не удалось построить модель: " + ex.Message,
                    BuildErrorTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Считывает значения полей формы в модель параметров.
        /// </summary>
        /// <returns>
        /// Словарь ошибок формата ввода.
        /// </returns>
        private Dictionary<string, string> ReadParametersFromUI()
        {
            var errors = new Dictionary<string, string>();
            _parameters.LegSection =
                _squareSectionRadioButton.Checked
                    ? LegSectionShape.Square
                    : LegSectionShape.Round;
            _parameters.AddStretchers =
                _addStretchersCheckBox.Checked;

            ReadNumericField(
                _heightTextBox,
                "Высота табуретки H",
                StoolParameters.MinStoolHeight,
                StoolParameters.MaxStoolHeight,
                nameof(StoolParameters.StoolHeight),
                value => _parameters.StoolHeight = value,
                errors);
            ReadNumericField(
                _widthTextBox,
                "Ширина сиденья W",
                StoolParameters.MinSeatWidth,
                StoolParameters.MaxSeatWidth,
                nameof(StoolParameters.SeatWidth),
                value => _parameters.SeatWidth = value,
                errors);
            ReadNumericField(
                _depthTextBox,
                "Глубина сиденья D",
                StoolParameters.MinSeatDepth,
                StoolParameters.MaxSeatDepth,
                nameof(StoolParameters.SeatDepth),
                value => _parameters.SeatDepth = value,
                errors);
            ReadNumericField(
                _legTextBox,
                "Размер ножки d",
                StoolParameters.MinLegDiameter,
                StoolParameters.MaxLegDiameter,
                nameof(StoolParameters.LegDiameter),
                value => _parameters.LegDiameter = value,
                errors);
            ReadNumericField(
                _thicknessTextBox,
                "Толщина сиденья t",
                StoolParameters.MinSeatThickness,
                StoolParameters.MaxSeatThickness,
                nameof(StoolParameters.SeatThickness),
                value => _parameters.SeatThickness = value,
                errors);

            if (_parameters.AddStretchers)
            {
                ReadNumericField(
                    _stretcherHeightTextBox,
                    "Высота царги Hc",
                    StoolParameters.MinStretcherHeight,
                    StoolParameters.MaxStretcherHeight,
                    nameof(StoolParameters.StretcherHeight),
                    value => _parameters.StretcherHeight = value,
                    errors);
                ReadNumericField(
                    _stretcherThicknessTextBox,
                    "Толщина царги tc",
                    StoolParameters.MinStretcherThickness,
                    StoolParameters.MaxStretcherThickness,
                    nameof(StoolParameters.StretcherThickness),
                    value =>
                        _parameters.StretcherThickness = value,
                    errors);
            }

            return errors;
        }

        /// <summary>
        /// Объединяет ошибки ввода и ошибки модели.
        /// </summary>
        /// <returns>Полный словарь ошибок валидации.</returns>
        private Dictionary<string, string> CollectAllErrors()
        {
            Dictionary<string, string> errors =
                ReadParametersFromUI();
            Dictionary<string, string> modelErrors =
                _parameters.Validate();

            foreach (var pair in modelErrors)
            {
                if (!errors.ContainsKey(pair.Key))
                {
                    errors[pair.Key] = pair.Value;
                }
            }

            return errors;
        }

        /// <summary>
        /// Подсвечивает ошибочные поля и обновляет статус.
        /// </summary>
        /// <param name="errors">Словарь ошибок валидации.</param>
        private void ShowValidationErrors(
            IDictionary<string, string> errors)
        {
            (TextBox Field, string Property)[] fields =
            {
                (
                    _heightTextBox,
                    nameof(StoolParameters.StoolHeight)),
                (
                    _widthTextBox,
                    nameof(StoolParameters.SeatWidth)),
                (
                    _depthTextBox,
                    nameof(StoolParameters.SeatDepth)),
                (
                    _legTextBox,
                    nameof(StoolParameters.LegDiameter)),
                (
                    _thicknessTextBox,
                    nameof(StoolParameters.SeatThickness)),
                (
                    _stretcherHeightTextBox,
                    nameof(StoolParameters.StretcherHeight)),
                (
                    _stretcherThicknessTextBox,
                    nameof(StoolParameters.StretcherThickness)),
            };

            foreach (var item in fields)
            {
                bool hasError = errors.ContainsKey(item.Property);
                item.Field.BackColor = hasError
                    ? ErrorFieldColor
                    : NormalFieldColor;
            }

            if (errors.Count == 0)
            {
                _statusLabel.Text = DefaultStatusText;
                _statusStrip.BackColor = NormalStatusColor;
            }
            else if (errors.Count == 1)
            {
                _statusLabel.Text = errors.Values.First();
                _statusStrip.BackColor = ErrorStatusColor;
            }
            else
            {
                _statusLabel.Text =
                    $"Найдено ошибок: {errors.Count}. "
                    + $"Первая: {errors.Values.First()}";
                _statusStrip.BackColor = ErrorStatusColor;
            }
        }
    }
}
