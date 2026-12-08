namespace Builder
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using GlassParameters;
    using Kompas6API5;
    using Kompas6Constants3D;

    /// <summary>
    /// Класс построения 3D-модели бокала.
    /// </summary>
    public class GlassBuilder
    {
        private KompasConnector _connector;

        /// <summary>
        /// Параметризированный конструктор.
        /// </summary>
        /// <param name="connector">Объект связи с КОМПАС-3D.</param>
        public GlassBuilder(KompasConnector connector)
        {
            _connector = connector;
        }

        /// <summary>
        /// Строит 3D-модель на основе переданных параметров.
        /// </summary>
        /// <param name="parameters">Параметры бокала.</param>
        public void Build(Parameters parameters)
        {
            // 1. Запуск КОМПАСа и создание документа
            _connector.Start();
            _connector.CreateDocument3D();

            // 2. Вычисление радиусов из диаметров
            int standRadius = parameters.StandDiameter / 2;
            int legRadius = parameters.LegDiameter / 2;
            int roundingRadius = parameters.RoundingDiameter / 2;
            int legHeight = parameters.LegHeight;
            int glassRadius = parameters.GlassDiameter / 2;
            int lowerGlassHeight = parameters.LowerHeight;
            int glassNeckRadius = parameters.NeckDiameter / 2;
            int upperGlassHeight = parameters.UpperHeight;

            // 3. Создание эскиза (через методы Коннектора)
            var planeXOZ = _connector.GetPlaneXoz();
            var sketch = _connector.CreateSketchEntity();
            var definitionSketch = (ksSketchDefinition)sketch.GetDefinition();

            definitionSketch.SetPlane(planeXOZ);
            sketch.Create();

            // 4. Построение 2D эскиза
            var sketchEdit = (ksDocument2D)definitionSketch.BeginEdit();

            // Построение подставки и ножки
            sketchEdit.ksLineSeg(0, 0, -standRadius, 0, 1);
            sketchEdit.ksLineSeg(-(legRadius + roundingRadius), -5, -standRadius, -5, 1);
            sketchEdit.ksLineSeg(-standRadius, 0, -standRadius, -5, 1);
            sketchEdit.ksLineSeg(-legRadius, -(5 + roundingRadius), -legRadius, -(5 + legHeight), 1);
            sketchEdit.ksLineSeg(0, -(5 + legHeight), -legRadius, -(5 + legHeight), 1);

            // Скругление
            var supportingCurve = sketchEdit.ksCircle(-legRadius - roundingRadius, 
                -(5 + roundingRadius), roundingRadius, 1);
            sketchEdit.ksTrimmCurve(supportingCurve,
                -legRadius, -(5 + roundingRadius),
                -(legRadius + roundingRadius), -5,
                -(legRadius + roundingRadius - roundingRadius), -(5 + roundingRadius - roundingRadius), 1);

            // Построение нижнего бокала (NURBS)
            sketchEdit.ksNurbs(3, false, 1);
            sketchEdit.ksPoint(-legRadius, -(5 + legHeight), 0);
            sketchEdit.ksPoint(-(glassRadius + legRadius) * 0.7, -(5 + legHeight + lowerGlassHeight) * 0.7, 0);
            sketchEdit.ksPoint(-glassRadius, -(5 + lowerGlassHeight + legHeight), 0);
            sketchEdit.ksEndObj();

            // Построение верхнего бокала (NURBS)
            sketchEdit.ksNurbs(3, false, 1);
            sketchEdit.ksPoint(-glassRadius, -(5 + lowerGlassHeight + legHeight), 0);
            sketchEdit.ksPoint(-(glassRadius + glassNeckRadius) * 0.6, 
                -(5 + legHeight + lowerGlassHeight + upperGlassHeight) * 0.8, 0);
            sketchEdit.ksPoint(-glassNeckRadius, -(5 + legHeight + lowerGlassHeight + upperGlassHeight), 0);
            sketchEdit.ksEndObj();

            // Построение оси вращения
            double totalHeight = 5 + legHeight + lowerGlassHeight + upperGlassHeight;
            sketchEdit.ksLineSeg(0, 10, 0, -totalHeight - 20, 3);

            definitionSketch.EndEdit();

            // 5. Операция вращения (через методы Коннектора)
            var rotatedEntity = _connector.CreateRotatedEntity();
            var rotatedDefinition = (ksBossRotatedDefinition)rotatedEntity.GetDefinition();
            var rotatedParam = (ksRotatedParam)rotatedDefinition.RotatedParam();

            rotatedParam.toroidShape = true;
            rotatedDefinition.SetThinParam(true);
            rotatedDefinition.toroidShapeType = true;
            rotatedDefinition.SetSketch(sketch);

            if (!rotatedEntity.Create())
            {
                throw new Exception("Не удалось выполнить операцию вращения. " +
                    "Проверьте, замкнут ли контур эскиза.");
            }
        }
    }
}
