namespace GlassParameters
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Класс, содержащий параметры бокала и логику их валидации.
    /// </summary>
    public class Parameters
    {
        private int _neckDiameter = 50;
        private int _glassDiameter = 60;
        private int _legDiameter = 8;
        private int _standDiameter = 60;
        private int _roundingDiameter = 8;
        private int _upperHeight = 60;
        private int _lowerHeight = 60;
        private int _legHeight = 70;

        /// <summary>
        /// Словарь для сбора текстов ошибок, где ключ - идентификатор поля.
        /// </summary>
        public Dictionary<string, string> Errors { get; } = new Dictionary<string, string>();

        /// <summary>
        /// Диаметр верхней части (D1).
        /// </summary>
        public int NeckDiameter
        {
            get => _neckDiameter;
            set => _neckDiameter = Condition(value, 40, 60, "\"диаметр верхней части D1\"");
        }

        /// <summary>
        /// Диаметр бокала (D2).
        /// </summary>
        public int GlassDiameter
        {
            get
            {
                return _glassDiameter;
            }

            set
            {
                if (value < 1.1 * _neckDiameter || value > 1.4 * _neckDiameter)
                {
                    throw new ArgumentException($"Значение параметра \"диаметр бокала D2\" должно быть " +
                        $"от {1.1 * _neckDiameter:F1} до {1.4 * _neckDiameter:F1} мм");
                }

                _glassDiameter = value;
            }
        }

        /// <summary>
        /// Диаметр ножки (D3).
        /// </summary>
        public int LegDiameter
        {
            get => _legDiameter;
            set => _legDiameter = Condition(value, 7, 10, "\"диаметр ножки D3\"");
        }

        /// <summary>
        /// Диаметр подставки (D4).
        /// </summary>
        public int StandDiameter
        {
            get
            {
                return _standDiameter;
            }

            set
            {
                if (value < 1.1 * _neckDiameter || value > 1.3 * _neckDiameter)
                {
                    throw new ArgumentException($"Значение параметра \"диаметр подставки D4\" должно быть " +
                        $"от {1.1 * _neckDiameter:F1} до {1.3 * _neckDiameter:F1} мм");
                }

                _standDiameter = value;
            }
        }

        /// <summary>
        /// Диаметр скругления (D5).
        /// </summary>
        public int RoundingDiameter
        {
            get => _roundingDiameter;
            set => _roundingDiameter = Condition(value, 7, 10, "\"диаметр скругления D5\"");
        }

        /// <summary>
        /// Расстояние между диаметрами верхней части и широкой части (H1).
        /// </summary>
        public int UpperHeight
        {
            get => _upperHeight;
            set => _upperHeight = Condition(value, 40, 80, "\"расстояние H1\"");
        }

        /// <summary>
        /// Расстояние между диаметрами широкой части и верхней части ножки (H2).
        /// </summary>
        public int LowerHeight
        {
            get => _lowerHeight;
            set => _lowerHeight = Condition(value, 40, 80, "\"расстояние H2\"");
        }

        /// <summary>
        /// Высота ножки (H3).
        /// </summary>
        public int LegHeight
        {
            get => _legHeight;
            set => _legHeight = Condition(value, 50, 90, "\"высота ножки H3\"");
        }

        /// <summary>
        /// Проверка значения на соответствие диапазону.
        /// </summary>
        private int Condition(int parameter, int minValue, int maxValue, string name)
        {
            if (parameter < minValue || parameter > maxValue)
            {
                throw new ArgumentException("Значение параметра " + name + " должно быть " +
                    "от " + minValue + " до " + maxValue + " мм");
            }

            return parameter;
        }
    }
}
