namespace Core
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Хранит параметры модели табуретки и выполняет их валидацию.
    /// </summary>
    public class StoolParameters
    {
        /// <summary>
        /// Минимальная высота табуретки, мм.
        /// </summary>
        public const double MinStoolHeight = 400.0;

        /// <summary>
        /// Максимальная высота табуретки, мм.
        /// </summary>
        public const double MaxStoolHeight = 500.0;

        /// <summary>
        /// Минимальная ширина сиденья, мм.
        /// </summary>
        public const double MinSeatWidth = 350.0;

        /// <summary>
        /// Максимальная ширина сиденья, мм.
        /// </summary>
        public const double MaxSeatWidth = 450.0;

        /// <summary>
        /// Минимальная глубина сиденья, мм.
        /// </summary>
        public const double MinSeatDepth = 350.0;

        /// <summary>
        /// Максимальная глубина сиденья, мм.
        /// </summary>
        public const double MaxSeatDepth = 450.0;

        /// <summary>
        /// Минимальный диаметр (сторона) ножки, мм.
        /// </summary>
        public const double MinLegDiameter = 33.4;

        /// <summary>
        /// Максимальный диаметр (сторона) ножки, мм.
        /// </summary>
        public const double MaxLegDiameter = 50.0;

        /// <summary>
        /// Минимальная толщина сиденья, мм.
        /// </summary>
        public const double MinSeatThickness = 20.0;

        /// <summary>
        /// Максимальная толщина сиденья, мм.
        /// </summary>
        public const double MaxSeatThickness = 40.0;

        /// <summary>
        /// Минимальная высота царги, мм.
        /// </summary>
        public const double MinStretcherHeight = 40.0;

        /// <summary>
        /// Максимальная высота царги, мм.
        /// </summary>
        public const double MaxStretcherHeight = 80.0;

        /// <summary>
        /// Минимальная толщина царги, мм.
        /// </summary>
        public const double MinStretcherThickness = 15.0;

        /// <summary>
        /// Максимальная толщина царги, мм.
        /// </summary>
        public const double MaxStretcherThickness = 30.0;

        /// <summary>
        /// Значение высоты табуретки по умолчанию, мм.
        /// </summary>
        public const double DefaultStoolHeight = 450.0;

        /// <summary>
        /// Значение ширины сиденья по умолчанию, мм.
        /// </summary>
        public const double DefaultSeatWidth = 400.0;

        /// <summary>
        /// Значение глубины сиденья по умолчанию, мм.
        /// </summary>
        public const double DefaultSeatDepth = 400.0;

        /// <summary>
        /// Значение диаметра (стороны) ножки по умолчанию, мм.
        /// </summary>
        public const double DefaultLegDiameter = 40.0;

        /// <summary>
        /// Значение толщины сиденья по умолчанию, мм.
        /// </summary>
        public const double DefaultSeatThickness = 30.0;

        /// <summary>
        /// Значение высоты царги по умолчанию, мм.
        /// </summary>
        public const double DefaultStretcherHeight = 60.0;

        /// <summary>
        /// Значение толщины царги по умолчанию, мм.
        /// </summary>
        public const double DefaultStretcherThickness = 20.0;

        /// <summary>
        /// Форма сечения ножки по умолчанию.
        /// </summary>
        public const LegSectionShape DefaultLegSection =
            LegSectionShape.Round;

        /// <summary>
        /// Значение флага добавления царг по умолчанию.
        /// </summary>
        public const bool DefaultAddStretchers = false;

        /// <summary>
        /// Коэффициент зависимости размера ножки от высоты.
        /// </summary>
        public const double HeightToDiameterRatio = 12.0;

        /// <summary>
        /// Делитель для расчёта отступа от края сиденья.
        /// </summary>
        public const double OffsetDivisor = 10.0;

        /// <summary>
        /// Делитель для расчёта половинных размеров.
        /// </summary>
        private const double HalfDivisor = 2.0;

        /// <summary>
        /// Количество знаков после запятой в сообщении
        /// о минимальном допустимом размере ножки.
        /// </summary>
        private const int DiameterRoundDigits = 1;

        /// <summary>
        /// Инициализирует параметры значениями по умолчанию.
        /// </summary>
        public StoolParameters()
        {
            StoolHeight = DefaultStoolHeight;
            SeatWidth = DefaultSeatWidth;
            SeatDepth = DefaultSeatDepth;
            LegDiameter = DefaultLegDiameter;
            SeatThickness = DefaultSeatThickness;
            LegSection = DefaultLegSection;
            AddStretchers = DefaultAddStretchers;
            StretcherHeight = DefaultStretcherHeight;
            StretcherThickness = DefaultStretcherThickness;
        }

        /// <summary>
        /// Получает или задаёт высоту табуретки H, мм.
        /// </summary>
        public double StoolHeight { get; set; }

        /// <summary>
        /// Получает или задаёт ширину сиденья W, мм.
        /// </summary>
        public double SeatWidth { get; set; }

        /// <summary>
        /// Получает или задаёт глубину сиденья D, мм.
        /// </summary>
        public double SeatDepth { get; set; }

        /// <summary>
        /// Получает или задаёт диаметр (сторону) ножки d, мм.
        /// </summary>
        public double LegDiameter { get; set; }

        /// <summary>
        /// Получает или задаёт толщину сиденья t, мм.
        /// </summary>
        public double SeatThickness { get; set; }

        /// <summary>
        /// Получает или задаёт форму сечения ножек.
        /// </summary>
        public LegSectionShape LegSection { get; set; }

        /// <summary>
        /// Получает или задаёт значение, добавлять ли царги.
        /// </summary>
        public bool AddStretchers { get; set; }

        /// <summary>
        /// Получает или задаёт высоту царги Hc, мм.
        /// </summary>
        public double StretcherHeight { get; set; }

        /// <summary>
        /// Получает или задаёт толщину царги tc, мм.
        /// </summary>
        public double StretcherThickness { get; set; }

        /// <summary>
        /// Получает вычисленную длину ножки L = H - t, мм.
        /// </summary>
        public double LegLength
        {
            get
            {
                return StoolHeight - SeatThickness;
            }
        }

        /// <summary>
        /// Получает отступ от края сиденья до центра ножки
        /// по оси X, мм.
        /// </summary>
        public double OffsetX
        {
            get
            {
                return SeatWidth / OffsetDivisor;
            }
        }

        /// <summary>
        /// Получает отступ от края сиденья до центра ножки
        /// по оси Y, мм.
        /// </summary>
        public double OffsetY
        {
            get
            {
                return SeatDepth / OffsetDivisor;
            }
        }

        /// <summary>
        /// Получает шаг массива ножек по оси X, мм.
        /// </summary>
        public double ArrayStepX
        {
            get
            {
                return SeatWidth - (HalfDivisor * OffsetX);
            }
        }

        /// <summary>
        /// Получает шаг массива ножек по оси Y, мм.
        /// </summary>
        public double ArrayStepY
        {
            get
            {
                return SeatDepth - (HalfDivisor * OffsetY);
            }
        }

        /// <summary>
        /// Получает расстояние от оси Y до центра крайней
        /// ножки, мм.
        /// </summary>
        public double LegCenterOffsetX
        {
            get
            {
                return ArrayStepX / HalfDivisor;
            }
        }

        /// <summary>
        /// Получает расстояние от оси X до центра крайней
        /// ножки, мм.
        /// </summary>
        public double LegCenterOffsetY
        {
            get
            {
                return ArrayStepY / HalfDivisor;
            }
        }

        /// <summary>
        /// Получает длину царги вдоль оси X, мм.
        /// Для круглых ножек царга доходит до центра
        /// соседней ножки, для квадратных - до её
        /// внешней грани.
        /// </summary>
        public double StretcherLengthX
        {
            get
            {
                return LegSection == LegSectionShape.Round
                    ? ArrayStepX
                    : ArrayStepX + LegDiameter;
            }
        }

        /// <summary>
        /// Получает длину царги вдоль оси Y, мм.
        /// Для круглых ножек царга доходит до центра
        /// соседней ножки, для квадратных - до её
        /// внешней грани.
        /// </summary>
        public double StretcherLengthY
        {
            get
            {
                return LegSection == LegSectionShape.Round
                    ? ArrayStepY
                    : ArrayStepY + LegDiameter;
            }
        }

        /// <summary>
        /// Получает название размера ножки для сообщений
        /// об ошибках с учётом формы сечения.
        /// </summary>
        private string LegSizeTitle
        {
            get
            {
                return LegSection == LegSectionShape.Square
                    ? "Сторона ножки d"
                    : "Диаметр ножки d";
            }
        }

        /// <summary>
        /// Проверяет диапазоны и зависимости параметров модели.
        /// </summary>
        /// <returns>
        /// Словарь ошибок, где ключ — имя свойства,
        /// значение — описание ошибки.
        /// </returns>
        public Dictionary<string, string> Validate()
        {
            var errors = ValidateRanges();
            MergeErrors(errors, ValidateDependent());
            return errors;
        }

        /// <summary>
        /// Добавляет ошибку, если значение выходит за диапазон.
        /// </summary>
        /// <param name="errors">Словарь ошибок.</param>
        /// <param name="propertyName">Имя свойства.</param>
        /// <param name="title">Название параметра.</param>
        /// <param name="value">Проверяемое значение.</param>
        /// <param name="min">Минимальное значение.</param>
        /// <param name="max">Максимальное значение.</param>
        private static void AddRangeError(
            IDictionary<string, string> errors,
            string propertyName,
            string title,
            double value,
            double min,
            double max)
        {
            if (value < min || value > max)
            {
                errors[propertyName] = $"{title}: введите значение "
                    + $"от {min} до {max} мм.";
            }
        }

        /// <summary>
        /// Добавляет в целевой словарь отсутствующие ошибки
        /// из исходного словаря.
        /// </summary>
        /// <param name="target">Целевой словарь ошибок.</param>
        /// <param name="source">Источник ошибок.</param>
        private static void MergeErrors(
            IDictionary<string, string> target,
            IDictionary<string, string> source)
        {
            foreach (var pair in source)
            {
                if (!target.ContainsKey(pair.Key))
                {
                    target[pair.Key] = pair.Value;
                }
            }
        }

        /// <summary>
        /// Проверяет попадание параметров в допустимые диапазоны.
        /// </summary>
        /// <returns>Словарь ошибок диапазонов.</returns>
        private Dictionary<string, string> ValidateRanges()
        {
            var errors = new Dictionary<string, string>();

            AddRangeError(
                errors,
                nameof(StoolHeight),
                "Высота табуретки H",
                StoolHeight,
                MinStoolHeight,
                MaxStoolHeight);
            AddRangeError(
                errors,
                nameof(SeatWidth),
                "Ширина сиденья W",
                SeatWidth,
                MinSeatWidth,
                MaxSeatWidth);
            AddRangeError(
                errors,
                nameof(SeatDepth),
                "Глубина сиденья D",
                SeatDepth,
                MinSeatDepth,
                MaxSeatDepth);
            AddRangeError(
                errors,
                nameof(LegDiameter),
                LegSizeTitle,
                LegDiameter,
                MinLegDiameter,
                MaxLegDiameter);
            AddRangeError(
                errors,
                nameof(SeatThickness),
                "Толщина сиденья t",
                SeatThickness,
                MinSeatThickness,
                MaxSeatThickness);

            if (AddStretchers)
            {
                AddRangeError(
                    errors,
                    nameof(StretcherHeight),
                    "Высота царги Hc",
                    StretcherHeight,
                    MinStretcherHeight,
                    MaxStretcherHeight);
                AddRangeError(
                    errors,
                    nameof(StretcherThickness),
                    "Толщина царги tc",
                    StretcherThickness,
                    MinStretcherThickness,
                    MaxStretcherThickness);
            }

            return errors;
        }

        /// <summary>
        /// Проверяет зависимость размера ножки от высоты.
        /// </summary>
        /// <returns>Словарь ошибок зависимостей.</returns>
        private Dictionary<string, string> ValidateDependent()
        {
            var errors = new Dictionary<string, string>();
            double minAllowedDiameter = Math.Round(
                StoolHeight / HeightToDiameterRatio,
                DiameterRoundDigits);

            if (LegDiameter < StoolHeight / HeightToDiameterRatio)
            {
                errors[nameof(LegDiameter)] =
                    $"При высоте H = {StoolHeight} мм "
                    + "размер ножки d должен быть не менее "
                    + $"{minAllowedDiameter} мм "
                    + $"(d >= H / {HeightToDiameterRatio}).";
            }

            return errors;
        }
    }
}
