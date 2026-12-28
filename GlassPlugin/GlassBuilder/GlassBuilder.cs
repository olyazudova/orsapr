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
        /// <summary>
        /// Толщина подставки, мм.
        /// </summary>
        private const double StandHeight = 1;

        /// <summary>
        /// Доля апофемы граней, в которую вписывается круглая
        /// ножка тела вращения под граненой ножкой.
        /// </summary>
        private const double InnerLegFactor = 0.5;

        /// <summary>
        /// Направление выдавливания граненой ножки от плоскости XOY.
        /// </summary>
        private const short LegExtrusionDirection =
            (short)Direction_Type.dtNormal;

        /// <summary>
        /// Объект связи с КОМПАС-3D.
        /// </summary>
        private readonly KompasConnector _connector;

        /// <summary>
        /// Инициализирует новый экземпляр класса
        /// <see cref="GlassBuilder"/>.
        /// </summary>
        /// <param name="connector">
        /// Объект связи с КОМПАС-3D.
        /// </param>
        public GlassBuilder(KompasConnector connector)
        {
            _connector = connector;
        }

        /// <summary>
        /// Строит 3D-модель на основе переданных параметров.
        /// </summary>
        /// <param name="parameters">Параметры бокала.</param>
        /// <exception cref="Exception">
        /// Не удалось выполнить операцию построения.
        /// </exception>
        public void Build(Parameters parameters)
        {
            _connector.Start();
            _connector.CreateDocument3D();
            _connector.ActivateDocument();

            BuildRevolvedBody(parameters);

            if (parameters.IsFaceted)
            {
                BuildFacetedLeg(parameters);
            }
        }

        /// <summary>
        /// Вычисляет радиус ножки для эскиза тела вращения.
        /// </summary>
        /// <param name="parameters">Параметры бокала.</param>
        /// <returns>Радиус ножки, мм.</returns>
        private double GetProfileLegRadius(
            Parameters parameters)
        {
            double legRadius = parameters.LegDiameter / 2.0;
            if (!parameters.IsFaceted)
            {
                return legRadius;
            }

            double apothem = legRadius
                * Math.Cos(Math.PI / parameters.FacetCount);
            return apothem * InnerLegFactor;
        }

        /// <summary>
        /// Строит правильный многоугольник в эскизе.
        /// </summary>
        /// <param name="sketch">Редактируемый эскиз.</param>
        /// <param name="radius">Радиус описанной окружности.</param>
        /// <param name="count">Количество сторон.</param>
        private void DrawRegularPolygon(
            ksDocument2D sketch, double radius, int count)
        {
            double step = 2 * Math.PI / count;
            double start = Math.PI / 2;

            for (int i = 0; i < count; i++)
            {
                double angle1 = start + (i * step);
                double angle2 = start + ((i + 1) * step);

                sketch.ksLineSeg(
                    radius * Math.Cos(angle1),
                    radius * Math.Sin(angle1),
                    radius * Math.Cos(angle2),
                    radius * Math.Sin(angle2),
                    1);
            }
        }

        /// <summary>
        /// Строит бокал операцией вращения профиля.
        /// </summary>
        /// <param name="parameters">Параметры бокала.</param>
        /// <exception cref="Exception">
        /// Не удалось выполнить операцию вращения.
        /// </exception>
        private void BuildRevolvedBody(Parameters parameters)
        {
            double standRadius = parameters.StandDiameter / 2.0;
            double legRadius = GetProfileLegRadius(parameters);
            double roundingRadius = parameters.RoundingDiameter / 2.0;
            double glassRadius = parameters.GlassDiameter / 2.0;
            double neckRadius = parameters.NeckDiameter / 2.0;
            double legHeight = parameters.LegHeight;
            double lowerHeight = parameters.LowerHeight;
            double upperHeight = parameters.UpperHeight;

            var planeXoz = _connector.GetPlaneXoz();
            var sketch = _connector.CreateSketchEntity();
            var definition =
                (ksSketchDefinition)sketch.GetDefinition();

            definition.SetPlane(planeXoz);
            sketch.Create();

            var edit = (ksDocument2D)definition.BeginEdit();

            // Подставка и ножка.
            double legTop = -(StandHeight + roundingRadius);
            double legBottom = -(StandHeight + legHeight);

            edit.ksLineSeg(0, 0, -standRadius, 0, 1);
            edit.ksLineSeg(
                -(legRadius + roundingRadius),
                -StandHeight,
                -standRadius,
                -StandHeight,
                1);
            edit.ksLineSeg(
                -standRadius, 0, -standRadius, -StandHeight, 1);
            edit.ksLineSeg(
                -legRadius, legTop, -legRadius, legBottom, 1);
            edit.ksLineSeg(0, legBottom, -legRadius, legBottom, 1);

            // Скругление.
            var supportingCurve = edit.ksCircle(
                -legRadius - roundingRadius,
                legTop,
                roundingRadius,
                1);
            edit.ksTrimmCurve(
                supportingCurve,
                -legRadius,
                legTop,
                -(legRadius + roundingRadius),
                -StandHeight,
                -legRadius,
                -StandHeight,
                1);

            // Нижняя часть бокала (NURBS).
            double lowerEnd = legBottom - lowerHeight;
            edit.ksNurbs(3, false, 1);
            edit.ksPoint(-legRadius, legBottom, 0);
            edit.ksPoint(
                -(glassRadius + legRadius) * 0.7,
                (legBottom - lowerHeight) * 0.7,
                0);
            edit.ksPoint(-glassRadius, lowerEnd, 0);
            edit.ksEndObj();

            // Верхняя часть бокала (NURBS).
            double upperEnd = lowerEnd - upperHeight;
            edit.ksNurbs(3, false, 1);
            edit.ksPoint(-glassRadius, lowerEnd, 0);
            edit.ksPoint(
                -(glassRadius + neckRadius) * 0.6,
                (legBottom - lowerHeight - upperHeight) * 0.8,
                0);
            edit.ksPoint(-neckRadius, upperEnd, 0);
            edit.ksEndObj();

            // Ось вращения.
            edit.ksLineSeg(0, 10, 0, upperEnd - 20, 3);

            definition.EndEdit();

            var rotated = _connector.CreateRotatedEntity();
            var rotatedDefinition =
                (ksBossRotatedDefinition)rotated.GetDefinition();
            var rotatedParam =
                (ksRotatedParam)rotatedDefinition.RotatedParam();

            rotatedParam.toroidShape = true;
            rotatedDefinition.SetThinParam(true);
            rotatedDefinition.toroidShapeType = true;
            rotatedDefinition.SetSketch(sketch);

            if (!rotated.Create())
            {
                throw new Exception(
                    "Не удалось выполнить операцию вращения. "
                    + "Проверьте, замкнут ли контур эскиза.");
            }
        }

        /// <summary>
        /// Строит граненую ножку выдавливанием многоугольника.
        /// </summary>
        /// <param name="parameters">Параметры бокала.</param>
        /// <exception cref="Exception">
        /// Не удалось выполнить операцию выдавливания.
        /// </exception>
        private void BuildFacetedLeg(Parameters parameters)
        {
            double radius = parameters.LegDiameter / 2.0;
            double depth = StandHeight + parameters.LegHeight;

            var planeXoy = _connector.GetPlaneXoy();
            var sketch = _connector.CreateSketchEntity();
            var definition =
                (ksSketchDefinition)sketch.GetDefinition();

            definition.SetPlane(planeXoy);
            sketch.Create();

            var edit = (ksDocument2D)definition.BeginEdit();
            DrawRegularPolygon(edit, radius, parameters.FacetCount);
            definition.EndEdit();

            var extrusion = _connector.CreateExtrusionEntity();
            var extrusionDefinition =
                (ksBossExtrusionDefinition)extrusion.GetDefinition();

            extrusionDefinition.directionType = LegExtrusionDirection;
            extrusionDefinition.SetSideParam(
                true, (short)End_Type.etBlind, depth, 0, false);
            extrusionDefinition.SetSketch(sketch);

            if (!extrusion.Create())
            {
                throw new Exception(
                    "Не удалось построить граненую ножку.");
            }
        }
    }
}
