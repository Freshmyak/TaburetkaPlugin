namespace Core.Tests
{
    using System.Collections.Generic;
    using NUnit.Framework;

    /// <summary>
    /// Модульные тесты для проверки бизнес-логики класса StoolParameters.
    /// </summary>
    [TestFixture]
    public class StoolParametersTests
    {
        /// <summary>
        /// Проверяет значения по умолчанию при создании объекта.
        /// </summary>
        [Test]
        public void Constructor_DefaultValues_AreValid()
        {
            var parameters = new StoolParameters();

            Assert.Multiple(() =>
            {
                Assert.That(parameters.StoolHeight, Is.EqualTo(450.0));
                Assert.That(parameters.SeatWidth, Is.EqualTo(400.0));
                Assert.That(parameters.SeatDepth, Is.EqualTo(400.0));
                Assert.That(parameters.LegDiameter, Is.EqualTo(40.0));
                Assert.That(parameters.SeatThickness, Is.EqualTo(30.0));
                Assert.That(parameters.Validate(), Is.Empty);
            });
        }

        /// <summary>
        /// Проверяет вычисляемые свойства модели.
        /// </summary>
        [Test]
        public void ComputedProperties_ValidInputs_ReturnExpectedValues()
        {
            var parameters = new StoolParameters
            {
                StoolHeight = 500.0,
                SeatWidth = 400.0,
                SeatDepth = 350.0,
                SeatThickness = 40.0
            };

            Assert.Multiple(() =>
            {
                Assert.That(parameters.LegLength, Is.EqualTo(460.0));
                Assert.That(parameters.OffsetX, Is.EqualTo(40.0));
                Assert.That(parameters.OffsetY, Is.EqualTo(35.0));
                Assert.That(parameters.ArrayStepX, Is.EqualTo(320.0));
                Assert.That(parameters.ArrayStepY, Is.EqualTo(280.0));
            });
        }

        /// <summary>
        /// Проверяет граничные допустимые значения параметров.
        /// </summary>
        [TestCase(400.0, 350.0, 350.0, 33.4, 20.0)]
        [TestCase(500.0, 450.0, 450.0, 50.0, 40.0)]
        public void Validate_BoundaryValidValues_ReturnsNoErrors(
            double height,
            double width,
            double depth,
            double diameter,
            double thickness)
        {
            var parameters = new StoolParameters
            {
                StoolHeight = height,
                SeatWidth = width,
                SeatDepth = depth,
                LegDiameter = diameter,
                SeatThickness = thickness
            };

            Dictionary<string, string> errors = parameters.Validate();
            Assert.That(errors, Is.Empty);
        }

        /// <summary>
        /// Проверяет ошибку при выходе высоты за диапазон.
        /// </summary>
        [TestCase(399.9, nameof(StoolParameters.StoolHeight))]
        [TestCase(500.1, nameof(StoolParameters.StoolHeight))]
        public void Validate_InvalidStoolHeight_ReturnsHeightError(
            double height,
            string expectedKey)
        {
            var parameters = new StoolParameters { StoolHeight = height };
            Dictionary<string, string> errors = parameters.Validate();

            Assert.That(errors.ContainsKey(expectedKey), Is.True);
        }

        /// <summary>
        /// Проверяет ошибку при выходе ширины за диапазон.
        /// </summary>
        [TestCase(349.9, nameof(StoolParameters.SeatWidth))]
        [TestCase(450.1, nameof(StoolParameters.SeatWidth))]
        public void Validate_InvalidSeatWidth_ReturnsWidthError(
            double width,
            string expectedKey)
        {
            var parameters = new StoolParameters { SeatWidth = width };
            Dictionary<string, string> errors = parameters.Validate();

            Assert.That(errors.ContainsKey(expectedKey), Is.True);
        }

        /// <summary>
        /// Проверяет ошибку при выходе глубины за диапазон.
        /// </summary>
        [TestCase(349.9, nameof(StoolParameters.SeatDepth))]
        [TestCase(450.1, nameof(StoolParameters.SeatDepth))]
        public void Validate_InvalidSeatDepth_ReturnsDepthError(
            double depth,
            string expectedKey)
        {
            var parameters = new StoolParameters { SeatDepth = depth };
            Dictionary<string, string> errors = parameters.Validate();

            Assert.That(errors.ContainsKey(expectedKey), Is.True);
        }

        /// <summary>
        /// Проверяет ошибку при выходе диаметра ножки за диапазон.
        /// </summary>
        [TestCase(33.3, nameof(StoolParameters.LegDiameter))]
        [TestCase(50.1, nameof(StoolParameters.LegDiameter))]
        public void Validate_InvalidLegDiameterRange_ReturnsDiameterError(
            double diameter,
            string expectedKey)
        {
            var parameters = new StoolParameters { LegDiameter = diameter };
            Dictionary<string, string> errors = parameters.Validate();

            Assert.That(errors.ContainsKey(expectedKey), Is.True);
        }

        /// <summary>
        /// Проверяет ошибку при выходе толщины сиденья за диапазон.
        /// </summary>
        [TestCase(19.9, nameof(StoolParameters.SeatThickness))]
        [TestCase(40.1, nameof(StoolParameters.SeatThickness))]
        public void Validate_InvalidSeatThickness_ReturnsThicknessError(
            double thickness,
            string expectedKey)
        {
            var parameters = new StoolParameters { SeatThickness = thickness };
            Dictionary<string, string> errors = parameters.Validate();

            Assert.That(errors.ContainsKey(expectedKey), Is.True);
        }

        /// <summary>
        /// Проверяет нарушение зависимости d >= H / 12 при допустимом диапазоне d.
        /// </summary>
        [Test]
        public void Validate_DependentConstraintViolated_ReturnsLegDiameterError()
        {
            var parameters = new StoolParameters
            {
                StoolHeight = 480.0,
                LegDiameter = 35.0
            };

            Dictionary<string, string> errors = parameters.Validate();

            Assert.Multiple(() =>
            {
                Assert.That(errors.ContainsKey(nameof(StoolParameters.LegDiameter)), Is.True);
                Assert.That(errors[nameof(StoolParameters.LegDiameter)], Does.Contain("40"));
            });
        }
    }
}
