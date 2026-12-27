namespace Core.Tests
{
    using System.Collections.Generic;
    using NUnit.Framework;

    [TestFixture]
    public class StoolParametersTests
    {
        /// <summary>
        /// Шаг выхода за границу допустимого диапазона, мм.
        /// </summary>
        private const double OutOfRangeStep = 0.1;

        /// <summary>
        /// Высота табуретки для проверки вычисляемых свойств, мм.
        /// </summary>
        private const double TestHeight = 500.0;

        /// <summary>
        /// Ширина сиденья для проверки вычисляемых свойств, мм.
        /// </summary>
        private const double TestWidth = 400.0;

        /// <summary>
        /// Глубина сиденья для проверки вычисляемых свойств, мм.
        /// </summary>
        private const double TestDepth = 350.0;

        /// <summary>
        /// Толщина сиденья для проверки вычисляемых свойств, мм.
        /// </summary>
        private const double TestThickness = 40.0;

        /// <summary>
        /// Размер ножки для проверки длин царг, мм.
        /// </summary>
        private const double TestLegDiameter = 40.0;

        /// <summary>
        /// Ожидаемая длина ножки, мм.
        /// </summary>
        private const double ExpectedLegLength = 460.0;

        /// <summary>
        /// Ожидаемый отступ центра ножки по оси X, мм.
        /// </summary>
        private const double ExpectedOffsetX = 40.0;

        /// <summary>
        /// Ожидаемый отступ центра ножки по оси Y, мм.
        /// </summary>
        private const double ExpectedOffsetY = 35.0;

        /// <summary>
        /// Ожидаемый шаг массива ножек по оси X, мм.
        /// </summary>
        private const double ExpectedArrayStepX = 320.0;

        /// <summary>
        /// Ожидаемый шаг массива ножек по оси Y, мм.
        /// </summary>
        private const double ExpectedArrayStepY = 280.0;

        /// <summary>
        /// Ожидаемое смещение центра крайней ножки по X, мм.
        /// </summary>
        private const double ExpectedCenterOffsetX = 160.0;

        /// <summary>
        /// Ожидаемое смещение центра крайней ножки по Y, мм.
        /// </summary>
        private const double ExpectedCenterOffsetY = 140.0;

        /// <summary>
        /// Ожидаемая длина царги вдоль оси X для
        /// контрольного примера 400 × 350 мм, мм.
        /// </summary>
        private const double ExpectedStretcherLengthX = 320.0;

        /// <summary>
        /// Ожидаемая длина царги вдоль оси Y для
        /// контрольного примера 400 × 350 мм, мм.
        /// </summary>
        private const double ExpectedStretcherLengthY = 280.0;

        /// <summary>
        /// Ожидаемая длина царги для стандартного
        /// сиденья 400 × 400 мм, мм.
        /// </summary>
        private const double ExpectedStandardStretcherLength = 320.0;

        /// <summary>
        /// Ожидаемая длина царги для минимального
        /// сиденья 350 × 350 мм, мм.
        /// </summary>
        private const double ExpectedMinStretcherLength = 280.0;

        /// <summary>
        /// Ожидаемая длина царги для максимального
        /// сиденья 450 × 450 мм, мм.
        /// </summary>
        private const double ExpectedMaxStretcherLength = 360.0;

        /// <summary>
        /// Высота для проверки зависимости размера ножки, мм.
        /// </summary>
        private const double DependentHeight =
            StoolParameters.HeightToDiameterRatio * 40.0;

        /// <summary>
        /// Минимально допустимый размер ножки
        /// для DependentHeight, мм.
        /// </summary>
        private const double DependentMinSize = 40.0;

        /// <summary>
        /// Размер ножки меньше зависимого минимума, мм.
        /// </summary>
        private const double DependentSmallSize = 35.0;

        [TestCase(
            TestName = "Конструктор: значения по умолчанию",
            Description = "Проверяет поля после создания объекта.")]
        public void Constructor_DefaultValues_AreValid()
        {
            var parameters = new StoolParameters();

            Assert.Multiple(() =>
            {
                Assert.That(
                    parameters.StoolHeight,
                    Is.EqualTo(
                        StoolParameters.DefaultStoolHeight));
                Assert.That(
                    parameters.SeatWidth,
                    Is.EqualTo(StoolParameters.DefaultSeatWidth));
                Assert.That(
                    parameters.SeatDepth,
                    Is.EqualTo(StoolParameters.DefaultSeatDepth));
                Assert.That(
                    parameters.LegDiameter,
                    Is.EqualTo(
                        StoolParameters.DefaultLegDiameter));
                Assert.That(
                    parameters.SeatThickness,
                    Is.EqualTo(
                        StoolParameters.DefaultSeatThickness));
                Assert.That(
                    parameters.LegSection,
                    Is.EqualTo(StoolParameters.DefaultLegSection));
                Assert.That(
                    parameters.AddStretchers,
                    Is.EqualTo(
                        StoolParameters.DefaultAddStretchers));
                Assert.That(
                    parameters.StretcherHeight,
                    Is.EqualTo(
                        StoolParameters.DefaultStretcherHeight));
                Assert.That(
                    parameters.StretcherThickness,
                    Is.EqualTo(
                        StoolParameters.DefaultStretcherThickness));
                Assert.That(parameters.Validate(), Is.Empty);
            });
        }

        [TestCase(
            TestName = "Свойства: расчёт размеров и смещений",
            Description = "Сверяет вычисляемые размеры модели.")]
        public void ComputedProperties_ReturnExpectedValues()
        {
            var parameters = new StoolParameters
            {
                StoolHeight = TestHeight,
                SeatWidth = TestWidth,
                SeatDepth = TestDepth,
                SeatThickness = TestThickness,
            };

            Assert.Multiple(() =>
            {
                Assert.That(
                    parameters.LegLength,
                    Is.EqualTo(ExpectedLegLength));
                Assert.That(
                    parameters.OffsetX,
                    Is.EqualTo(ExpectedOffsetX));
                Assert.That(
                    parameters.OffsetY,
                    Is.EqualTo(ExpectedOffsetY));
                Assert.That(
                    parameters.ArrayStepX,
                    Is.EqualTo(ExpectedArrayStepX));
                Assert.That(
                    parameters.ArrayStepY,
                    Is.EqualTo(ExpectedArrayStepY));
                Assert.That(
                    parameters.LegCenterOffsetX,
                    Is.EqualTo(ExpectedCenterOffsetX));
                Assert.That(
                    parameters.LegCenterOffsetY,
                    Is.EqualTo(ExpectedCenterOffsetY));
                Assert.That(
                    parameters.StretcherLengthX,
                    Is.EqualTo(ExpectedStretcherLengthX));
                Assert.That(
                    parameters.StretcherLengthY,
                    Is.EqualTo(ExpectedStretcherLengthY));
            });
        }

        [TestCase(
            StoolParameters.MinStoolHeight,
            StoolParameters.MinSeatWidth,
            StoolParameters.MinSeatDepth,
            StoolParameters.MinLegDiameter,
            StoolParameters.MinSeatThickness,
            TestName = "Диапазоны: минимальные значения")]
        [TestCase(
            StoolParameters.MaxStoolHeight,
            StoolParameters.MaxSeatWidth,
            StoolParameters.MaxSeatDepth,
            StoolParameters.MaxLegDiameter,
            StoolParameters.MaxSeatThickness,
            TestName = "Диапазоны: максимальные значения")]
        public void Validate_BoundaryValidValues_ReturnsNoErrors(
            double height,
            double width,
            double depth,
            double legSize,
            double thickness)
        {
            var parameters = new StoolParameters
            {
                StoolHeight = height,
                SeatWidth = width,
                SeatDepth = depth,
                LegDiameter = legSize,
                SeatThickness = thickness,
            };

            Dictionary<string, string> errors = parameters.Validate();

            Assert.That(errors, Is.Empty);
        }

        [TestCase(
            StoolParameters.MinStoolHeight - OutOfRangeStep,
            TestName = "Высота: ниже минимума")]
        [TestCase(
            StoolParameters.MaxStoolHeight + OutOfRangeStep,
            TestName = "Высота: выше максимума")]
        public void Validate_InvalidStoolHeight_ReturnsHeightError(
            double height)
        {
            var parameters = new StoolParameters
            {
                StoolHeight = height,
            };

            Dictionary<string, string> errors = parameters.Validate();

            Assert.That(
                errors.ContainsKey(
                    nameof(StoolParameters.StoolHeight)),
                Is.True);
        }

        [TestCase(
            StoolParameters.MinSeatWidth - OutOfRangeStep,
            TestName = "Ширина: ниже минимума")]
        [TestCase(
            StoolParameters.MaxSeatWidth + OutOfRangeStep,
            TestName = "Ширина: выше максимума")]
        public void Validate_InvalidSeatWidth_ReturnsWidthError(
            double width)
        {
            var parameters = new StoolParameters
            {
                SeatWidth = width,
            };

            Dictionary<string, string> errors = parameters.Validate();

            Assert.That(
                errors.ContainsKey(
                    nameof(StoolParameters.SeatWidth)),
                Is.True);
        }

        [TestCase(
            StoolParameters.MinSeatDepth - OutOfRangeStep,
            TestName = "Глубина: ниже минимума")]
        [TestCase(
            StoolParameters.MaxSeatDepth + OutOfRangeStep,
            TestName = "Глубина: выше максимума")]
        public void Validate_InvalidSeatDepth_ReturnsDepthError(
            double depth)
        {
            var parameters = new StoolParameters
            {
                SeatDepth = depth,
            };

            Dictionary<string, string> errors = parameters.Validate();

            Assert.That(
                errors.ContainsKey(
                    nameof(StoolParameters.SeatDepth)),
                Is.True);
        }

        [TestCase(
            StoolParameters.MinLegDiameter - OutOfRangeStep,
            TestName = "Круглая ножка: диаметр ниже минимума")]
        [TestCase(
            StoolParameters.MaxLegDiameter + OutOfRangeStep,
            TestName = "Круглая ножка: диаметр выше максимума")]
        public void Validate_InvalidLegDiameterRange_ReturnsError(
            double legSize)
        {
            var parameters = new StoolParameters
            {
                LegDiameter = legSize,
            };

            Dictionary<string, string> errors = parameters.Validate();

            Assert.Multiple(() =>
            {
                Assert.That(
                    errors.ContainsKey(
                        nameof(StoolParameters.LegDiameter)),
                    Is.True);
                Assert.That(
                    errors[nameof(StoolParameters.LegDiameter)],
                    Does.Contain("Диаметр ножки d"));
            });
        }

        [TestCase(
            TestName = "Квадратная ножка: сторона вне диапазона")]
        public void Validate_SquareLegOutOfRange_ReturnsSideError()
        {
            var parameters = new StoolParameters
            {
                LegSection = LegSectionShape.Square,
                LegDiameter =
                    StoolParameters.MinLegDiameter - OutOfRangeStep,
            };

            Dictionary<string, string> errors = parameters.Validate();

            Assert.Multiple(() =>
            {
                Assert.That(
                    errors.ContainsKey(
                        nameof(StoolParameters.LegDiameter)),
                    Is.True);
                Assert.That(
                    errors[nameof(StoolParameters.LegDiameter)],
                    Does.Contain("Сторона ножки d"));
            });
        }

        [TestCase(
            StoolParameters.MinSeatThickness - OutOfRangeStep,
            TestName = "Толщина сиденья: ниже минимума")]
        [TestCase(
            StoolParameters.MaxSeatThickness + OutOfRangeStep,
            TestName = "Толщина сиденья: выше максимума")]
        public void Validate_InvalidSeatThickness_ReturnsError(
            double thickness)
        {
            var parameters = new StoolParameters
            {
                SeatThickness = thickness,
            };

            Dictionary<string, string> errors = parameters.Validate();

            Assert.That(
                errors.ContainsKey(
                    nameof(StoolParameters.SeatThickness)),
                Is.True);
        }

        [TestCase(
            TestName = "Зависимость d ≥ H/12: размер ножки мал")]
        public void Validate_DependentConstraint_ReturnsLegError()
        {
            var parameters = new StoolParameters
            {
                StoolHeight = DependentHeight,
                LegDiameter = DependentSmallSize,
            };

            Dictionary<string, string> errors = parameters.Validate();

            Assert.Multiple(() =>
            {
                Assert.That(
                    errors.ContainsKey(
                        nameof(StoolParameters.LegDiameter)),
                    Is.True);
                Assert.That(
                    errors[nameof(StoolParameters.LegDiameter)],
                    Does.Contain(
                        DependentMinSize.ToString(
                            System.Globalization
                                .CultureInfo.InvariantCulture)));
                Assert.That(
                    errors[nameof(StoolParameters.LegDiameter)],
                    Does.Contain("H /"));
            });
        }

        [TestCase(
            TestName = "Царги отключены: поля царг не проверяются")]
        public void Validate_StretchersDisabled_SkipsStretcherRanges()
        {
            var parameters = new StoolParameters
            {
                AddStretchers = false,
                StretcherHeight =
                    StoolParameters.MinStretcherHeight
                    - OutOfRangeStep,
                StretcherThickness =
                    StoolParameters.MaxStretcherThickness
                    + OutOfRangeStep,
            };

            Dictionary<string, string> errors = parameters.Validate();

            Assert.That(errors, Is.Empty);
        }

        [TestCase(
            StoolParameters.MinStretcherHeight,
            StoolParameters.MinStretcherThickness,
            TestName = "Царги: минимальные допустимые размеры")]
        [TestCase(
            StoolParameters.MaxStretcherHeight,
            StoolParameters.MaxStretcherThickness,
            TestName = "Царги: максимальные допустимые размеры")]
        public void Validate_BoundaryStretcherValues_ReturnsNoErrors(
            double height,
            double thickness)
        {
            var parameters = new StoolParameters
            {
                AddStretchers = true,
                StretcherHeight = height,
                StretcherThickness = thickness,
            };

            Dictionary<string, string> errors = parameters.Validate();

            Assert.That(errors, Is.Empty);
        }

        [TestCase(
            StoolParameters.MinStretcherHeight - OutOfRangeStep,
            TestName = "Царги: высота ниже минимума")]
        [TestCase(
            StoolParameters.MaxStretcherHeight + OutOfRangeStep,
            TestName = "Царги: высота выше максимума")]
        public void Validate_InvalidStretcherHeight_ReturnsError(
            double height)
        {
            var parameters = new StoolParameters
            {
                AddStretchers = true,
                StretcherHeight = height,
            };

            Dictionary<string, string> errors = parameters.Validate();

            Assert.That(
                errors.ContainsKey(
                    nameof(StoolParameters.StretcherHeight)),
                Is.True);
        }

        [TestCase(
            StoolParameters.MinStretcherThickness - OutOfRangeStep,
            TestName = "Царги: толщина ниже минимума")]
        [TestCase(
            StoolParameters.MaxStretcherThickness + OutOfRangeStep,
            TestName = "Царги: толщина выше максимума")]
        public void Validate_InvalidStretcherThickness_ReturnsError(
            double thickness)
        {
            var parameters = new StoolParameters
            {
                AddStretchers = true,
                StretcherThickness = thickness,
            };

            Dictionary<string, string> errors = parameters.Validate();

            Assert.That(
                errors.ContainsKey(
                    nameof(StoolParameters.StretcherThickness)),
                Is.True);
        }

        [TestCase(
            LegSectionShape.Round,
            TestName = "Длина царг: 400 × 400, круглые ножки")]
        [TestCase(
            LegSectionShape.Square,
            TestName = "Длина царг: 400 × 400, квадратные ножки")]
        public void StretcherLengths_StandardSeat_EqualArrayStep(
            LegSectionShape legSection)
        {
            var parameters = new StoolParameters
            {
                LegSection = legSection,
                SeatWidth = TestWidth,
                SeatDepth = TestWidth,
                LegDiameter = TestLegDiameter,
            };

            Assert.Multiple(() =>
            {
                Assert.That(
                    parameters.StretcherLengthX,
                    Is.EqualTo(parameters.ArrayStepX));
                Assert.That(
                    parameters.StretcherLengthY,
                    Is.EqualTo(parameters.ArrayStepY));
                Assert.That(
                    parameters.StretcherLengthX,
                    Is.EqualTo(ExpectedStandardStretcherLength));
                Assert.That(
                    parameters.StretcherLengthY,
                    Is.EqualTo(ExpectedStandardStretcherLength));
            });
        }

        [TestCase(
            LegSectionShape.Round,
            TestName = "Длина царг: 350 × 350, круглые ножки")]
        [TestCase(
            LegSectionShape.Square,
            TestName = "Длина царг: 350 × 350, квадратные ножки")]
        public void StretcherLengths_MinimalSeat_EqualArrayStep(
            LegSectionShape legSection)
        {
            var parameters = new StoolParameters
            {
                LegSection = legSection,
                StoolHeight = StoolParameters.MinStoolHeight,
                SeatWidth = StoolParameters.MinSeatWidth,
                SeatDepth = StoolParameters.MinSeatDepth,
                LegDiameter = StoolParameters.MinLegDiameter,
            };

            Assert.Multiple(() =>
            {
                Assert.That(
                    parameters.StretcherLengthX,
                    Is.EqualTo(parameters.ArrayStepX));
                Assert.That(
                    parameters.StretcherLengthY,
                    Is.EqualTo(parameters.ArrayStepY));
                Assert.That(
                    parameters.StretcherLengthX,
                    Is.EqualTo(ExpectedMinStretcherLength));
                Assert.That(
                    parameters.StretcherLengthY,
                    Is.EqualTo(ExpectedMinStretcherLength));
            });
        }

        [TestCase(
            LegSectionShape.Round,
            TestName = "Длина царг: 450 × 450, круглые ножки")]
        [TestCase(
            LegSectionShape.Square,
            TestName = "Длина царг: 450 × 450, квадратные ножки")]
        public void StretcherLengths_MaximalSeat_EqualArrayStep(
            LegSectionShape legSection)
        {
            var parameters = new StoolParameters
            {
                LegSection = legSection,
                StoolHeight = StoolParameters.MaxStoolHeight,
                SeatWidth = StoolParameters.MaxSeatWidth,
                SeatDepth = StoolParameters.MaxSeatDepth,
                LegDiameter = StoolParameters.MaxLegDiameter,
            };

            Assert.Multiple(() =>
            {
                Assert.That(
                    parameters.StretcherLengthX,
                    Is.EqualTo(parameters.ArrayStepX));
                Assert.That(
                    parameters.StretcherLengthY,
                    Is.EqualTo(parameters.ArrayStepY));
                Assert.That(
                    parameters.StretcherLengthX,
                    Is.EqualTo(ExpectedMaxStretcherLength));
                Assert.That(
                    parameters.StretcherLengthY,
                    Is.EqualTo(ExpectedMaxStretcherLength));
            });
        }
    }
}
