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
        /// Минимальный диаметр ножки, мм.
        /// </summary>
        public const double MinLegDiameter = 33.4;

        /// <summary>
        /// Максимальный диаметр ножки, мм.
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

        private const double HeightToDiameterRatio = 12.0;
        private const double OffsetDivisor = 10.0;

        private double _stoolHeight;
        private double _seatWidth;
        private double _seatDepth;
        private double _legDiameter;
        private double _seatThickness;

        /// <summary>
        /// Инициализирует параметры табуретки значениями по умолчанию.
        /// </summary>
        public StoolParameters()
        {
            _stoolHeight = 450.0;
            _seatWidth = 400.0;
            _seatDepth = 400.0;
            _legDiameter = 40.0;
            _seatThickness = 30.0;
        }

        /// <summary>
        /// Получает или задаёт высоту табуретки H, мм.
        /// </summary>
        public double StoolHeight
        {
            get
            {
                return _stoolHeight;
            }

            set
            {
                _stoolHeight = value;
            }
        }

        /// <summary>
        /// Получает или задаёт ширину сиденья W, мм.
        /// </summary>
        public double SeatWidth
        {
            get
            {
                return _seatWidth;
            }

            set
            {
                _seatWidth = value;
            }
        }

        /// <summary>
        /// Получает или задаёт глубину сиденья D, мм.
        /// </summary>
        public double SeatDepth
        {
            get
            {
                return _seatDepth;
            }

            set
            {
                _seatDepth = value;
            }
        }

        /// <summary>
        /// Получает или задаёт диаметр ножки d, мм.
        /// </summary>
        public double LegDiameter
        {
            get
            {
                return _legDiameter;
            }

            set
            {
                _legDiameter = value;
            }
        }

        /// <summary>
        /// Получает или задаёт толщину сиденья t, мм.
        /// </summary>
        public double SeatThickness
        {
            get
            {
                return _seatThickness;
            }

            set
            {
                _seatThickness = value;
            }
        }

        /// <summary>
        /// Получает вычисленную длину ножки L = H - t, мм.
        /// </summary>
        public double LegLength
        {
            get
            {
                return _stoolHeight - _seatThickness;
            }
        }

        /// <summary>
        /// Получает отступ от края сиденья до центра ножки по оси X, мм.
        /// </summary>
        public double OffsetX
        {
            get
            {
                return _seatWidth / OffsetDivisor;
            }
        }

        /// <summary>
        /// Получает отступ от края сиденья до центра ножки по оси Y, мм.
        /// </summary>
        public double OffsetY
        {
            get
            {
                return _seatDepth / OffsetDivisor;
            }
        }

        /// <summary>
        /// Получает шаг массива ножек по оси X, мм.
        /// </summary>
        public double ArrayStepX
        {
            get
            {
                return _seatWidth - (2.0 * OffsetX);
            }
        }

        /// <summary>
        /// Получает шаг массива ножек по оси Y, мм.
        /// </summary>
        public double ArrayStepY
        {
            get
            {
                return _seatDepth - (2.0 * OffsetY);
            }
        }

        /// <summary>
        /// Проверяет диапазоны и зависимости параметров модели.
        /// </summary>
        /// <returns>Словарь ошибок, где ключ — имя свойства, значение — описание.</returns>
        public Dictionary<string, string> Validate()
        {
            var errors = ValidateRanges();
            var dependentErrors = ValidateDependent();

            foreach (var pair in dependentErrors)
            {
                if (!errors.ContainsKey(pair.Key))
                {
                    errors[pair.Key] = pair.Value;
                }
            }

            return errors;
        }

        private Dictionary<string, string> ValidateRanges()
        {
            var errors = new Dictionary<string, string>();

            if (_stoolHeight < MinStoolHeight || _stoolHeight > MaxStoolHeight)
            {
                errors[nameof(StoolHeight)] =
                    $"Высота табуретки H: введите значение от {MinStoolHeight} до "
                    + $"{MaxStoolHeight} мм.";
            }

            if (_seatWidth < MinSeatWidth || _seatWidth > MaxSeatWidth)
            {
                errors[nameof(SeatWidth)] =
                    $"Ширина сиденья W: введите значение от {MinSeatWidth} до "
                    + $"{MaxSeatWidth} мм.";
            }

            if (_seatDepth < MinSeatDepth || _seatDepth > MaxSeatDepth)
            {
                errors[nameof(SeatDepth)] =
                    $"Глубина сиденья D: введите значение от {MinSeatDepth} до "
                    + $"{MaxSeatDepth} мм.";
            }

            if (_legDiameter < MinLegDiameter || _legDiameter > MaxLegDiameter)
            {
                errors[nameof(LegDiameter)] =
                    $"Диаметр ножки d: введите значение от {MinLegDiameter} до "
                    + $"{MaxLegDiameter} мм.";
            }

            if (_seatThickness < MinSeatThickness || _seatThickness > MaxSeatThickness)
            {
                errors[nameof(SeatThickness)] =
                    $"Толщина сиденья t: введите значение от {MinSeatThickness} до "
                    + $"{MaxSeatThickness} мм.";
            }

            return errors;
        }

        private Dictionary<string, string> ValidateDependent()
        {
            var errors = new Dictionary<string, string>();
            double minAllowedDiameter = Math.Round(_stoolHeight / HeightToDiameterRatio, 1);

            if (_legDiameter < _stoolHeight / HeightToDiameterRatio)
            {
                errors[nameof(LegDiameter)] =
                    $"При высоте H = {_stoolHeight} мм диаметр ножки d должен быть не менее "
                    + $"{minAllowedDiameter} мм (d >= H / 12).";
            }

            return errors;
        }
    }
}
