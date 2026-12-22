namespace Wrapper
{
    using Core;
    using Kompas6Constants3D;

    /// <summary>
    /// Строитель трёхмерной модели табуретки.
    /// </summary>
    public class StoolBuilder
    {
        /// <summary>
        /// Идентификатор горизонтальной базовой плоскости XOZ.
        /// </summary>
        private const short PlaneXoz =
            (short)Obj3dType.o3d_planeXOZ;

        /// <summary>
        /// Количество ножек в массиве по оси X.
        /// </summary>
        private const int LegsCountX = 2;

        /// <summary>
        /// Количество ножек в массиве по оси Y.
        /// </summary>
        private const int LegsCountY = 2;

        /// <summary>
        /// Нулевая координата центра элемента, мм.
        /// </summary>
        private const double CenterCoordinate = 0.0;

        /// <summary>
        /// Обёртка над COM API «КОМПАС-3D».
        /// </summary>
        private readonly KompasWrapper _wrapper;

        /// <summary>
        /// Инициализирует строитель и создаёт обёртку API.
        /// </summary>
        public StoolBuilder()
        {
            _wrapper = new KompasWrapper();
        }

        /// <summary>
        /// Строит полную модель табуретки по заданным
        /// параметрам.
        /// </summary>
        /// <param name="parameters">
        /// Проверенные параметры табуретки.
        /// </param>
        public void Build(StoolParameters parameters)
        {
            _wrapper.CreateDocument();
            BuildSeat(parameters);
            BuildLeg(parameters);
            BuildLegsArray(parameters);

            if (parameters.AddStretchers)
            {
                BuildStretchers(parameters);
            }

            _wrapper.FitView();
        }

        /// <summary>
        /// Строит прямоугольное сиденье табуретки.
        /// </summary>
        /// <param name="parameters">Параметры табуретки.</param>
        private void BuildSeat(StoolParameters parameters)
        {
            dynamic sketch = _wrapper.CreateSketchOnPlane(PlaneXoz);
            _wrapper.DrawRectangle(
                sketch,
                CenterCoordinate,
                CenterCoordinate,
                parameters.SeatWidth,
                parameters.SeatDepth);
            _wrapper.Extrude(sketch, parameters.SeatThickness);
        }

        /// <summary>
        /// Строит одну ножку выбранной формы сечения.
        /// </summary>
        /// <param name="parameters">Параметры табуретки.</param>
        private void BuildLeg(StoolParameters parameters)
        {
            dynamic sketch = _wrapper.CreateSketchOnPlane(PlaneXoz);
            double legCenterX = -parameters.LegCenterOffsetX;
            double legCenterY = parameters.LegCenterOffsetY;

            if (parameters.LegSection == LegSectionShape.Square)
            {
                _wrapper.CreateBox(
                    sketch,
                    legCenterX,
                    legCenterY,
                    parameters.LegDiameter,
                    parameters.LegDiameter,
                    parameters.LegLength);
            }
            else
            {
                _wrapper.CreateCylinder(
                    sketch,
                    legCenterX,
                    legCenterY,
                    parameters.LegDiameter,
                    parameters.LegLength);
            }
        }

        /// <summary>
        /// Размножает ножку прямоугольным массивом 2×2.
        /// </summary>
        /// <param name="parameters">Параметры табуретки.</param>
        private void BuildLegsArray(StoolParameters parameters)
        {
            _wrapper.CreateArray(
                LegsCountX,
                LegsCountY,
                parameters.ArrayStepX,
                parameters.ArrayStepY);
        }

        /// <summary>
        /// Строит четыре царги между соседними ножками
        /// под нижней плоскостью сиденья.
        /// </summary>
        /// <param name="parameters">Параметры табуретки.</param>
        private void BuildStretchers(StoolParameters parameters)
        {
            double offsetX = parameters.LegCenterOffsetX;
            double offsetY = parameters.LegCenterOffsetY;

            BuildStretcherX(parameters, offsetY);
            BuildStretcherX(parameters, -offsetY);
            BuildStretcherY(parameters, offsetX);
            BuildStretcherY(parameters, -offsetX);
        }

        /// <summary>
        /// Строит царгу, направленную вдоль оси X.
        /// </summary>
        /// <param name="parameters">Параметры табуретки.</param>
        /// <param name="centerY">Координата Y центра, мм.</param>
        private void BuildStretcherX(
            StoolParameters parameters,
            double centerY)
        {
            dynamic sketch = _wrapper.CreateSketchOnPlane(PlaneXoz);
            _wrapper.CreateBox(
                sketch,
                CenterCoordinate,
                centerY,
                parameters.StretcherLengthX,
                parameters.StretcherThickness,
                parameters.StretcherHeight);
        }

        /// <summary>
        /// Строит царгу, направленную вдоль оси Y.
        /// </summary>
        /// <param name="parameters">Параметры табуретки.</param>
        /// <param name="centerX">Координата X центра, мм.</param>
        private void BuildStretcherY(
            StoolParameters parameters,
            double centerX)
        {
            dynamic sketch = _wrapper.CreateSketchOnPlane(PlaneXoz);
            _wrapper.CreateBox(
                sketch,
                centerX,
                CenterCoordinate,
                parameters.StretcherThickness,
                parameters.StretcherLengthY,
                parameters.StretcherHeight);
        }
    }
}
