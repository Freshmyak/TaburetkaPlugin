namespace Wrapper
{
    using Core;

    /// <summary>
    /// Строитель трёхмерной модели табуретки.
    /// </summary>
    public class StoolBuilder
    {
        private const short PlaneXoy = 1;
        private const int LegsCountX = 2;
        private const int LegsCountY = 2;

        private readonly KompasWrapper _wrapper;

        /// <summary>
        /// Инициализирует строитель и создаёт экземпляр обёртки API.
        /// </summary>
        public StoolBuilder()
        {
            _wrapper = new KompasWrapper();
        }

        /// <summary>
        /// Строит полную модель табуретки по заданным параметрам.
        /// </summary>
        /// <param name="parameters">Проверенные параметры табуретки.</param>
        public void Build(StoolParameters parameters)
        {
            _wrapper.CreateDocument();
            BuildSeat(parameters);
            BuildLeg(parameters);
            BuildLegsArray(parameters);
        }

        private void BuildSeat(StoolParameters parameters)
        {
            dynamic sketch = _wrapper.CreateSketchOnPlane(PlaneXoy);
            _wrapper.DrawRectangle(sketch, parameters.SeatWidth, parameters.SeatDepth);
            _wrapper.Extrude(sketch, parameters.SeatThickness);
        }

        private void BuildLeg(StoolParameters parameters)
        {
            dynamic sketch = _wrapper.CreateSketchOnPlane(PlaneXoy);
            double legCenterX = (-parameters.SeatWidth / 2.0) + parameters.OffsetX;
            double legCenterY = (-parameters.SeatDepth / 2.0) + parameters.OffsetY;

            _wrapper.CreateCylinder(
                sketch,
                legCenterX,
                legCenterY,
                parameters.LegDiameter,
                parameters.LegLength);
        }

        private void BuildLegsArray(StoolParameters parameters)
        {
            _wrapper.CreateArray(
                LegsCountX,
                LegsCountY,
                parameters.ArrayStepX,
                parameters.ArrayStepY);
        }
    }
}
