namespace Wrapper
{
    using System;
    using System.Runtime.InteropServices;
    using Kompas6API5;
    using Kompas6Constants;
    using Kompas6Constants3D;

    /// <summary>
    /// Обёртка над COM API САПР «КОМПАС-3D».
    /// </summary>
    public class KompasWrapper
    {
        /// <summary>
        /// Идентификатор COM-приложения «КОМПАС-3D».
        /// </summary>
        private const string KompasProgId = "KOMPAS.Application.5";

        /// <summary>
        /// Индекс корневой детали в трёхмерном документе.
        /// </summary>
        private const short TopPartIndex = -1;

        /// <summary>
        /// Делитель для расчёта половинных размеров.
        /// </summary>
        private const double HalfDivisor = 2.0;

        /// <summary>
        /// Угол поворота прямоугольника эскиза, градусы.
        /// </summary>
        private const double RectangleAngle = 0.0;

        /// <summary>
        /// Режим отрисовки прямоугольника в эскизе.
        /// </summary>
        private const short RectangleMode = 0;

        /// <summary>
        /// Стиль линии геометрического примитива в эскизе.
        /// </summary>
        private const short ActiveLineStyle = 1;

        /// <summary>
        /// Признак построения в прямом направлении.
        /// </summary>
        private const bool ForwardSide = true;

        /// <summary>
        /// Признак построения в обратном направлении.
        /// </summary>
        private const bool ReverseSide = false;

        /// <summary>
        /// Угол уклона боковой поверхности при выдавливании.
        /// </summary>
        private const double SideParamAngle = 0.0;

        /// <summary>
        /// Признак отсутствия уклона при выдавливании.
        /// </summary>
        private const bool SideParamDraft = false;

        /// <summary>
        /// Режим команды показа всей модели в окне.
        /// </summary>
        private const short ZoomAllMode = 2;

        /// <summary>
        /// Индекс изометрической проекции в коллекции видов.
        /// </summary>
        private const int IsometricProjectionIndex = 7;

        /// <summary>
        /// COM-объект приложения «КОМПАС-3D».
        /// </summary>
        private KompasObject _kompas;

        /// <summary>
        /// Ссылка на активный трёхмерный документ детали.
        /// </summary>
        private dynamic _document;

        /// <summary>
        /// Ссылка на корневую деталь документа.
        /// </summary>
        private dynamic _part;

        /// <summary>
        /// Последняя созданная операция для массива.
        /// </summary>
        private dynamic _lastOperation;

        /// <summary>
        /// Инициализирует подключение к запущенному процессу
        /// «КОМПАС-3D» или запускает его.
        /// </summary>
        public KompasWrapper()
        {
            try
            {
                _kompas = (KompasObject)Marshal.GetActiveObject(
                    KompasProgId);
            }
            catch (COMException)
            {
                Type kompasType =
                    Type.GetTypeFromProgID(KompasProgId);
                if (kompasType == null)
                {
                    throw new InvalidOperationException(
                        "Не найден зарегистрированный COM-объект "
                        + "«КОМПАС-3D».");
                }

                _kompas = (KompasObject)Activator.CreateInstance(
                    kompasType);
            }

            _kompas.Visible = true;
            _kompas.ActivateControllerAPI();
        }

        /// <summary>
        /// Создаёт новый трёхмерный документ детали
        /// в «КОМПАС-3D».
        /// </summary>
        public void CreateDocument()
        {
            _document = _kompas.Document3D();
            if (!_document.Create(false, true))
            {
                throw new InvalidOperationException(
                    "КОМПАС отклонил операцию _document.Create");
            }

            _part = _document.GetPart(TopPartIndex);
        }

        /// <summary>
        /// Закрывает созданный документ без сохранения.
        /// </summary>
        public void CloseDocument()
        {
            if (_document != null && !_document.close())
            {
                throw new InvalidOperationException(
                    "Не удалось закрыть документ КОМПАСа.");
            }

            _lastOperation = null;
            _part = null;
            _document = null;
        }

        /// <summary>
        /// Создаёт эскиз на указанной базовой плоскости.
        /// </summary>
        /// <param name="planeType">
        /// Идентификатор плоскости (1 — XOY, 2 — XOZ, 3 — YOZ).
        /// </param>
        /// <returns>Интерфейс созданного эскиза.</returns>
        public dynamic CreateSketchOnPlane(short planeType)
        {
            dynamic sketchEntity = _part.NewEntity(
                (short)Obj3dType.o3d_sketch);
            dynamic sketchDef = sketchEntity.GetDefinition();
            dynamic basePlane = _part.GetDefaultEntity(planeType);
            sketchDef.SetPlane(basePlane);
            if (!sketchEntity.Create())
            {
                throw new InvalidOperationException(
                    "КОМПАС отклонил операцию sketchEntity.Create");
            }

            return sketchEntity;
        }

        /// <summary>
        /// Рисует прямоугольник с заданным центром на эскизе.
        /// </summary>
        /// <param name="sketch">Сущность эскиза.</param>
        /// <param name="centerX">Координата X центра, мм.</param>
        /// <param name="centerY">Координата Y центра, мм.</param>
        /// <param name="width">Ширина прямоугольника, мм.</param>
        /// <param name="height">Высота прямоугольника, мм.</param>
        public void DrawRectangle(
            dynamic sketch,
            double centerX,
            double centerY,
            double width,
            double height)
        {
            dynamic sketchDef = sketch.GetDefinition();
            dynamic sketchEdit = sketchDef.BeginEdit();
            short rectangleParamType =
                (short)StructType2DEnum.ko_RectangleParam;
            dynamic rectParam =
                _kompas.GetParamStruct(rectangleParamType);
            rectParam.x = centerX - (width / HalfDivisor);
            rectParam.y = centerY - (height / HalfDivisor);
            rectParam.width = width;
            rectParam.height = height;
            rectParam.ang = RectangleAngle;
            rectParam.style = ActiveLineStyle;
            sketchEdit.ksRectangle(rectParam, RectangleMode);
            sketchDef.EndEdit();
        }

        /// <summary>
        /// Выполняет выдавливание эскиза в прямом направлении.
        /// </summary>
        /// <param name="sketch">Сущность эскиза.</param>
        /// <param name="depth">Глубина выдавливания, мм.</param>
        public void Extrude(dynamic sketch, double depth)
        {
            dynamic extrEntity = _part.NewEntity(
                (short)Obj3dType.o3d_baseExtrusion);
            dynamic extrDef = extrEntity.GetDefinition();
            extrDef.directionType =
                (short)Direction_Type.dtNormal;
            extrDef.SetSideParam(
                ForwardSide,
                (short)End_Type.etBlind,
                depth,
                SideParamAngle,
                SideParamDraft);
            extrDef.SetSketch(sketch);
            if (!extrEntity.Create())
            {
                throw new InvalidOperationException(
                    "КОМПАС отклонил операцию extrEntity.Create");
            }

            _lastOperation = extrEntity;
        }

        /// <summary>
        /// Создаёт цилиндр (круглую ножку) в заданной точке
        /// эскиза и выдавливает его вниз.
        /// </summary>
        /// <param name="sketch">Сущность эскиза.</param>
        /// <param name="centerX">Координата X центра, мм.</param>
        /// <param name="centerY">Координата Y центра, мм.</param>
        /// <param name="diameter">Диаметр окружности, мм.</param>
        /// <param name="height">Высота выдавливания, мм.</param>
        public void CreateCylinder(
            dynamic sketch,
            double centerX,
            double centerY,
            double diameter,
            double height)
        {
            dynamic sketchDef = sketch.GetDefinition();
            dynamic sketchEdit = sketchDef.BeginEdit();
            sketchEdit.ksCircle(
                centerX,
                centerY,
                diameter / HalfDivisor,
                ActiveLineStyle);
            sketchDef.EndEdit();
            ExtrudeBoss(sketch, height);
        }

        /// <summary>
        /// Создаёт прямоугольный брусок (квадратную ножку
        /// или царгу) и выдавливает его вниз.
        /// </summary>
        /// <param name="sketch">Сущность эскиза.</param>
        /// <param name="centerX">Координата X центра, мм.</param>
        /// <param name="centerY">Координата Y центра, мм.</param>
        /// <param name="width">Размер вдоль оси X, мм.</param>
        /// <param name="height">Размер вдоль оси Y, мм.</param>
        /// <param name="extrusionHeight">Высота, мм.</param>
        public void CreateBox(
            dynamic sketch,
            double centerX,
            double centerY,
            double width,
            double height,
            double extrusionHeight)
        {
            DrawRectangle(
                sketch,
                centerX,
                centerY,
                width,
                height);
            ExtrudeBoss(sketch, extrusionHeight);
        }

        /// <summary>
        /// Размножает последнюю созданную операцию
        /// прямоугольным массивом в горизонтальной плоскости.
        /// </summary>
        /// <param name="countX">Число элементов по X.</param>
        /// <param name="countY">
        /// Число элементов по направлению глубины.
        /// </param>
        /// <param name="stepX">Шаг по оси X, мм.</param>
        /// <param name="stepY">
        /// Шаг по направлению глубины, мм.
        /// </param>
        public void CreateArray(
            int countX,
            int countY,
            double stepX,
            double stepY)
        {
            ksEntity arrayEntity = (ksEntity)_part.NewEntity(
                (short)Obj3dType.o3d_meshCopy);
            ksMeshCopyDefinition arrayDef =
                (ksMeshCopyDefinition)arrayEntity.GetDefinition();
            arrayDef.count1 = countX;
            arrayDef.count2 = countY;
            arrayDef.step1 = stepX;
            arrayDef.step2 = stepY;

            ksEntity axisX = (ksEntity)_part.GetDefaultEntity(
                (short)Obj3dType.o3d_axisOX);
            ksEntity axisZ = (ksEntity)_part.GetDefaultEntity(
                (short)Obj3dType.o3d_axisOZ);
            arrayDef.SetAxis1(axisX);
            arrayDef.SetAxis2(axisZ);

            ksEntityCollection opArray =
                (ksEntityCollection)arrayDef.OperationArray();
            opArray.Add(_lastOperation);
            if (!arrayEntity.Create())
            {
                throw new InvalidOperationException(
                    "КОМПАС отклонил операцию arrayEntity.Create");
            }
        }

        /// <summary>
        /// Показывает всю построенную модель в окне документа
        /// в изометрической проекции.
        /// </summary>
        public void FitView()
        {
            SetIsometricProjection();
            _document.ZoomPrevNextOrAll(ZoomAllMode);
        }

        /// <summary>
        /// Завершает редактирование указанного эскиза.
        /// </summary>
        /// <param name="sketch">Сущность эскиза.</param>
        public void EndEdit(dynamic sketch)
        {
            dynamic sketchDef = sketch.GetDefinition();
            sketchDef.EndEdit();
        }

        /// <summary>
        /// Устанавливает изометрическую проекцию вида.
        /// </summary>
        private void SetIsometricProjection()
        {
            dynamic projections =
                _document.GetViewProjectionCollection();
            dynamic isometric =
                projections.GetByIndex(IsometricProjectionIndex);
            isometric.SetCurrent();
        }

        /// <summary>
        /// Выполняет выдавливание эскиза в обратном
        /// направлении (вниз от плоскости эскиза).
        /// </summary>
        /// <param name="sketch">Сущность эскиза.</param>
        /// <param name="height">Высота выдавливания, мм.</param>
        private void ExtrudeBoss(dynamic sketch, double height)
        {
            dynamic bossEntity = _part.NewEntity(
                (short)Obj3dType.o3d_bossExtrusion);
            dynamic bossDef = bossEntity.GetDefinition();
            bossDef.directionType =
                (short)Direction_Type.dtReverse;
            bossDef.SetSideParam(
                ReverseSide,
                (short)End_Type.etBlind,
                height,
                SideParamAngle,
                SideParamDraft);
            bossDef.SetSketch(sketch);
            if (!bossEntity.Create())
            {
                throw new InvalidOperationException(
                    "КОМПАС отклонил операцию bossEntity.Create");
            }

            _lastOperation = bossEntity;
        }
    }
}
