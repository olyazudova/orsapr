namespace GlassParameters
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Параметры бокала и логика их валидации.
    /// </summary>
    public class Parameters
    {
        /// <summary>
        /// Диаметр верхней части (D1).
        /// </summary>
        private int _neckDiameter = 50;

        /// <summary>
        /// Диаметр бокала (D2).
        /// </summary>
        private int _glassDiameter = 60;

        /// <summary>
        /// Диаметр ножки (D3).
        /// </summary>
        private int _legDiameter = 8;

        /// <summary>
        /// Диаметр подставки (D4).
        /// </summary>
        private int _standDiameter = 60;

        /// <summary>
        /// Диаметр скругления (D5).
        /// </summary>
        private int _roundingDiameter = 8;

        /// <summary>
        /// Расстояние H1.
        /// </summary>
        private int _upperHeight = 60;

        /// <summary>
        /// Расстояние H2.
        /// </summary>
        private int _lowerHeight = 60;

        /// <summary>
        /// Высота ножки (H3).
        /// </summary>
        private int _legHeight = 70;

        /// <summary>
        /// Количество граней ножки.
        /// </summary>
        private int _facetCount = 6;

        /// <summary>
        /// Признак граненой ножки.
        /// </summary>
        private bool _isFaceted;

        /// <summary>
        /// Возвращает или задает диаметр верхней части (D1).
        /// </summary>
        /// <value>Диаметр от 40 до 60 мм.</value>
        /// <exception cref="ArgumentException">
        /// Значение вне допустимого диапазона.
        /// </exception>
        public int NeckDiameter
        {
            get => _neckDiameter;
            set => _neckDiameter = Condition(
                value, 40, 60, "\"диаметр верхней части D1\"");
        }

        /// <summary>
        /// Возвращает или задает диаметр бокала (D2).
        /// </summary>
        /// <value>Диаметр от 1,1 * D1 до 1,4 * D1 мм.</value>
        /// <exception cref="ArgumentException">
        /// Значение вне допустимого диапазона.
        /// </exception>
        public int GlassDiameter
        {
            get => _glassDiameter;
            set => _glassDiameter = RelativeCondition(
                value, 11, 14, "\"диаметр бокала D2\"");
        }

        /// <summary>
        /// Возвращает или задает диаметр ножки (D3).
        /// </summary>
        /// <value>Диаметр от 7 до 10 мм.</value>
        /// <exception cref="ArgumentException">
        /// Значение вне допустимого диапазона.
        /// </exception>
        public int LegDiameter
        {
            get => _legDiameter;
            set => _legDiameter = Condition(
                value, 7, 10, "\"диаметр ножки D3\"");
        }

        /// <summary>
        /// Возвращает или задает диаметр подставки (D4).
        /// </summary>
        /// <value>Диаметр от 1,1 * D1 до 1,3 * D1 мм.</value>
        /// <exception cref="ArgumentException">
        /// Значение вне допустимого диапазона.
        /// </exception>
        public int StandDiameter
        {
            get => _standDiameter;
            set => _standDiameter = RelativeCondition(
                value, 11, 13, "\"диаметр подставки D4\"");
        }

        /// <summary>
        /// Возвращает или задает диаметр скругления (D5).
        /// </summary>
        /// <value>Диаметр от 7 до 10 мм.</value>
        /// <exception cref="ArgumentException">
        /// Значение вне допустимого диапазона.
        /// </exception>
        public int RoundingDiameter
        {
            get => _roundingDiameter;
            set => _roundingDiameter = Condition(
                value, 7, 10, "\"диаметр скругления D5\"");
        }

        /// <summary>
        /// Возвращает или задает расстояние между диаметрами
        /// верхней части и широкой части (H1).
        /// </summary>
        /// <value>Расстояние от 40 до 80 мм.</value>
        /// <exception cref="ArgumentException">
        /// Значение вне допустимого диапазона.
        /// </exception>
        public int UpperHeight
        {
            get => _upperHeight;
            set => _upperHeight = Condition(
                value, 40, 80, "\"расстояние H1\"");
        }

        /// <summary>
        /// Возвращает или задает расстояние между диаметрами
        /// широкой части и верхней части ножки (H2).
        /// </summary>
        /// <value>Расстояние от 40 до 80 мм.</value>
        /// <exception cref="ArgumentException">
        /// Значение вне допустимого диапазона.
        /// </exception>
        public int LowerHeight
        {
            get => _lowerHeight;
            set => _lowerHeight = Condition(
                value, 40, 80, "\"расстояние H2\"");
        }

        /// <summary>
        /// Возвращает или задает высоту ножки (H3).
        /// </summary>
        /// <value>Высота от 50 до 90 мм.</value>
        /// <exception cref="ArgumentException">
        /// Значение вне допустимого диапазона.
        /// </exception>
        public int LegHeight
        {
            get => _legHeight;
            set => _legHeight = Condition(
                value, 50, 90, "\"высота ножки H3\"");
        }

        /// <summary>
        /// Возвращает или задает количество граней ножки.
        /// </summary>
        /// <value>Количество граней от 3 до 8.</value>
        /// <remarks>
        /// Учитывается только для граненой ножки.
        /// </remarks>
        /// <exception cref="ArgumentException">
        /// Значение вне допустимого диапазона.
        /// </exception>
        public int FacetCount
        {
            get => _facetCount;
            set => _facetCount = Condition(
                value, 3, 8, "\"количество граней\"", string.Empty);
        }

        /// <summary>
        /// Возвращает или задает признак граненой ножки.
        /// </summary>
        /// <value>
        /// <c>true</c> для граненой ножки, <c>false</c> для круглой.
        /// </value>
        public bool IsFaceted
        {
            get => _isFaceted;
            set => _isFaceted = value;
        }

        /// <summary>
        /// Проверяет, что значение попадает в диапазон.
        /// </summary>
        /// <param name="value">Проверяемое значение.</param>
        /// <param name="minValue">Минимум (включительно).</param>
        /// <param name="maxValue">Максимум (включительно).</param>
        /// <param name="name">Название параметра для ошибки.</param>
        /// <param name="unit">Единица измерения для ошибки.</param>
        /// <returns>Проверенное значение.</returns>
        /// <exception cref="ArgumentException">
        /// Значение вне допустимого диапазона.
        /// </exception>
        private int Condition(
            int value,
            int minValue,
            int maxValue,
            string name,
            string unit = " мм")
        {
            if (value < minValue || value > maxValue)
            {
                throw new ArgumentException(
                    $"Значение параметра {name} должно быть "
                    + $"от {minValue} до {maxValue}{unit}");
            }

            return value;
        }

        /// <summary>
        /// Проверяет значение, диапазон которого задан в долях D1.
        /// </summary>
        /// <param name="value">Проверяемое значение.</param>
        /// <param name="minTenths">
        /// Минимум в десятых долях D1 (11 означает 1,1 * D1).
        /// </param>
        /// <param name="maxTenths">
        /// Максимум в десятых долях D1 (14 означает 1,4 * D1).
        /// </param>
        /// <param name="name">Название параметра для ошибки.</param>
        /// <returns>Проверенное значение.</returns>
        /// <exception cref="ArgumentException">
        /// Значение вне допустимого диапазона.
        /// </exception>
        private int RelativeCondition(
            int value, int minTenths, int maxTenths, string name)
        {
            int minValue = ((_neckDiameter * minTenths) + 9) / 10;
            int maxValue = (_neckDiameter * maxTenths) / 10;
            return Condition(value, minValue, maxValue, name);
        }
    }
}
