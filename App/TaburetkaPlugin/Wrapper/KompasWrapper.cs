namespace Wrapper
{
    using System;
    using System.Runtime.InteropServices;
    using Kompas6API5;
    using Kompas6Constants3D;

    /// <summary>
    /// Обёртка над COM API САПР «КОМПАС-3D».
    /// </summary>
    public class KompasWrapper
    {
        private const string KompasProgId = "KOMPAS.Application.5";
        private const short AxisOx = 4;
        private const short AxisOy = 5;
        private const short SketchType = 5;
        private const short BaseExtrusionType = 24;
        private const short BossExtrusionType = 25;
        private const short MeshCopyType = 35;
        private const short RectangleParamStruct = 91;
        private const short TopPart = -1;
        private const short NormalDirection = 0;
        private const short ReverseDirection = 1;
        private const short BlindEndType = 0;

        private KompasObject _kompas;
        private dynamic _document;
        private dynamic _part;
        private dynamic _lastOperation;

        /// <summary>
        /// Инициализирует подключение к запущенному процессу «КОМПАС-3D» или запускает его.
        /// </summary>
        public KompasWrapper()
        {
            try
            {
                _kompas = (KompasObject)Marshal.GetActiveObject(KompasProgId);
            }
            catch (COMException)
            {
                Type kompasType = Type.GetTypeFromProgID(KompasProgId);
                if (kompasType == null)
                {
                    throw new InvalidOperationException(
                        "Не найден зарегистрированный COM-объект «КОМПАС-3D».");
                }

                _kompas = (KompasObject)Activator.CreateInstance(kompasType);
            }

            _kompas.Visible = true;
            _kompas.ActivateControllerAPI();
        }

        /// <summary>
        /// Создаёт новый трёхмерный документ детали в «КОМПАС-3D».
        /// </summary>
        public void CreateDocument()
        {
            _document = _kompas.Document3D();
            _document.Create(false, true);
            _part = _document.GetPart(TopPart);
        }

        /// <summary>
        /// Создаёт эскиз на указанной базовой плоскости.
        /// </summary>
        /// <param name="planeType">Идентификатор плоскости (1 — XOY, 2 — XOZ, 3 — YOZ).</param>
        /// <returns>Интерфейс созданного эскиза.</returns>
        public dynamic CreateSketchOnPlane(short planeType)
        {
            dynamic sketchEntity = _part.NewEntity(SketchType);
            dynamic sketchDef = sketchEntity.GetDefinition();
            dynamic basePlane = _part.GetDefaultEntity(planeType);
            sketchDef.SetPlane(basePlane);
            sketchEntity.Create();
            return sketchEntity;
        }

        /// <summary>
        /// Рисует прямоугольник с центром в начале координат эскиза.
        /// </summary>
        /// <param name="sketch">Сущность эскиза.</param>
        /// <param name="width">Ширина прямоугольника, мм.</param>
        /// <param name="height">Высота прямоугольника, мм.</param>
        public void DrawRectangle(dynamic sketch, double width, double height)
        {
            dynamic sketchDef = sketch.GetDefinition();
            dynamic sketchEdit = sketchDef.BeginEdit();
            dynamic rectParam = _kompas.GetParamStruct(RectangleParamStruct);
            rectParam.x = -width / 2.0;
            rectParam.y = -height / 2.0;
            rectParam.width = width;
            rectParam.height = height;
            rectParam.ang = 0.0;
            rectParam.style = 1;
            sketchEdit.ksRectangle(rectParam, 0);
            sketchDef.EndEdit();
        }

        /// <summary>
        /// Выполняет выдавливание эскиза на заданную глубину.
        /// </summary>
        /// <param name="sketch">Сущность эскиза.</param>
        /// <param name="depth">Глубина выдавливания, мм.</param>
        public void Extrude(dynamic sketch, double depth)
        {
            dynamic extrEntity = _part.NewEntity(BaseExtrusionType);
            dynamic extrDef = extrEntity.GetDefinition();
            extrDef.directionType = NormalDirection;
            extrDef.SetSideParam(true, BlindEndType, depth, 0, false);
            extrDef.SetSketch(sketch);
            extrEntity.Create();
            _lastOperation = extrEntity;
        }

        /// <summary>
        /// Создаёт цилиндр (ножку) в заданной точке эскиза и выдавливает его.
        /// </summary>
        /// <param name="sketch">Сущность эскиза.</param>
        /// <param name="centerX">Координата X центра окружности, мм.</param>
        /// <param name="centerY">Координата Y центра окружности, мм.</param>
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
            sketchEdit.ksCircle(centerX, centerY, diameter / 2.0, 1);
            sketchDef.EndEdit();

            dynamic bossEntity = _part.NewEntity(BossExtrusionType);
            dynamic bossDef = bossEntity.GetDefinition();
            bossDef.directionType = ReverseDirection;
            bossDef.SetSideParam(false, BlindEndType, height, 0, false);
            bossDef.SetSketch(sketch);
            bossEntity.Create();
            _lastOperation = bossEntity;
        }

        /// <summary>
        /// Размножает последнюю созданную операцию прямоугольным массивом.
        /// </summary>
        /// <param name="countX">Количество элементов по оси X.</param>
        /// <param name="countY">Количество элементов по оси Y.</param>
        /// <param name="stepX">Шаг по оси X, мм.</param>
        /// <param name="stepY">Шаг по оси Y, мм.</param>
        public void CreateArray(int countX, int countY, double stepX, double stepY)
        {
            ksEntity arrayEntity = (ksEntity)_part.NewEntity((short)Obj3dType.o3d_meshCopy);
            ksMeshCopyDefinition arrayDef = (ksMeshCopyDefinition)arrayEntity.GetDefinition();
            arrayDef.count1 = countX;
            arrayDef.count2 = countY;
            arrayDef.step1 = stepX;
            arrayDef.step2 = stepY;

            ksEntity axisX = (ksEntity)_part.GetDefaultEntity((short)Obj3dType.o3d_axisOX);
            ksEntity axisY = (ksEntity)_part.GetDefaultEntity((short)Obj3dType.o3d_axisOY);
            arrayDef.SetAxis1(axisX);
            arrayDef.SetAxis2(axisY);

            ksEntityCollection opArray = (ksEntityCollection)arrayDef.OperationArray();
            opArray.Add(_lastOperation);
            arrayEntity.Create();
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
    }
}
