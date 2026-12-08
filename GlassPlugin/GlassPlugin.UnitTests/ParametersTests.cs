namespace GlassPlugin.UnitTests
{
    using System;
    using GlassParameters;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    /// Класс модульных тестов для проверки класса Parameters.
    /// </summary>
    [TestClass]
    public class ParametersTests
    {
        private Parameters _parameters;

        /// <summary>
        /// Инициализация нового объекта параметров перед каждым тестом.
        /// </summary>
        [TestInitialize]
        public void InitParameters()
        {
            _parameters = new Parameters();
        }

        /// <summary>
        /// Проверяет, что при неверном значении D1 выбрасывается исключение.
        /// </summary>
        [TestMethod]
        [DataRow(39)]
        [DataRow(61)]
        [DataRow(0)]
        public void TestD1_SetArgumentException(int wrongValue)
        {
            Assert.ThrowsException<ArgumentException>(() => { _parameters.NeckDiameter = wrongValue; });
        }

        /// <summary>
        /// Проверяет, что верное значение D1 записывается и читается корректно.
        /// </summary>
        [TestMethod]
        public void TestD1_SetAndGetCorrectValue()
        {
            var expected = 50;
            _parameters.NeckDiameter = expected;
            var actual = _parameters.NeckDiameter;
            Assert.AreEqual(expected, actual, "Геттер NeckDiameter возвращает неправильное значение");
        }

        /// <summary>
        /// Проверяет, что верное значение D2 (зависящее от D1) записывается и читается корректно.
        /// </summary>
        [TestMethod]
        public void TestD2_SetAndGetCorrectValue()
        {
            _parameters.NeckDiameter = 50;

            var expected = 60;
            _parameters.GlassDiameter = expected;
            var actual = _parameters.GlassDiameter;
            Assert.AreEqual(expected, actual, "Геттер GlassDiameter возвращает неправильное значение");
        }

        /// <summary>
        /// Проверяет, что при неверном значении D2 выбрасывается исключение.
        /// </summary>
        [TestMethod]
        [DataRow(54)]
        [DataRow(71)]
        public void TestD2_SetArgumentException(int wrongValue)
        {
            _parameters.NeckDiameter = 50;
            Assert.ThrowsException<ArgumentException>(() => { _parameters.GlassDiameter = wrongValue; });
        }

        /// <summary>
        /// Проверяет, что при неверном значении D3 выбрасывается исключение.
        /// </summary>
        [TestMethod]
        [DataRow(6)]
        [DataRow(11)]
        public void TestD3_SetArgumentException(int wrongValue)
        {
            Assert.ThrowsException<ArgumentException>(() => { _parameters.LegDiameter = wrongValue; });
        }

        /// <summary>
        /// Проверяет, что верное значение D3 записывается и читается корректно.
        /// </summary>
        [TestMethod]
        public void TestD3_SetAndGetCorrectValue()
        {
            var expected = 8;
            _parameters.LegDiameter = expected;
            var actual = _parameters.LegDiameter;
            Assert.AreEqual(expected, actual, "Геттер LegDiameter возвращает неправильное значение");
        }

        /// <summary>
        /// Проверяет, что верное значение D4 записывается и читается корректно.
        /// </summary>
        [TestMethod]
        public void TestD4_SetAndGetCorrectValue()
        {
            _parameters.NeckDiameter = 50;
            var expected = 60;
            _parameters.StandDiameter = expected;
            var actual = _parameters.StandDiameter;
            Assert.AreEqual(expected, actual, "Геттер StandDiameter возвращает неправильное значение");
        }

        /// <summary>
        /// Проверяет, что при неверном значении D4 выбрасывается исключение.
        /// </summary>
        [TestMethod]
        [DataRow(54)]
        [DataRow(66)]
        public void TestD4_SetArgumentException(int wrongValue)
        {
            _parameters.NeckDiameter = 50;
            Assert.ThrowsException<ArgumentException>(() => { _parameters.StandDiameter = wrongValue; });
        }

        /// <summary>
        /// Проверяет, что при неверном значении D5 выбрасывается исключение.
        /// </summary>
        [TestMethod]
        [DataRow(6)]
        [DataRow(11)]
        public void TestD5_SetArgumentException(int wrongValue)
        {
            Assert.ThrowsException<ArgumentException>(() => { _parameters.RoundingDiameter = wrongValue; });
        }

        /// <summary>
        /// Проверяет, что верное значение D5 записывается и читается корректно.
        /// </summary>
        [TestMethod]
        public void TestD5_SetAndGetCorrectValue()
        {
            var expected = 8;
            _parameters.RoundingDiameter = expected;
            var actual = _parameters.RoundingDiameter;
            Assert.AreEqual(expected, actual, "Геттер RoundingDiameter возвращает неправильное значение");
        }

        /// <summary>
        /// Проверяет, что при неверном значении H1 выбрасывается исключение.
        /// </summary>
        [TestMethod]
        [DataRow(39)]
        [DataRow(81)]
        public void TestH1_SetArgumentException(int wrongValue)
        {
            Assert.ThrowsException<ArgumentException>(() => { _parameters.UpperHeight = wrongValue; });
        }

        /// <summary>
        /// Проверяет, что верное значение H1 записывается и читается корректно.
        /// </summary>
        [TestMethod]
        public void TestH1_SetAndGetCorrectValue()
        {
            var expected = 60;
            _parameters.UpperHeight = expected;
            var actual = _parameters.UpperHeight;
            Assert.AreEqual(expected, actual, "Геттер UpperHeight возвращает неправильное значение");
        }

        /// <summary>
        /// Проверяет, что при неверном значении H2 выбрасывается исключение.
        /// </summary>
        [TestMethod]
        [DataRow(39)]
        [DataRow(81)]
        public void TestH2_SetArgumentException(int wrongValue)
        {
            Assert.ThrowsException<ArgumentException>(() => { _parameters.LowerHeight = wrongValue; });
        }

        /// <summary>
        /// Проверяет, что верное значение H2 записывается и читается корректно.
        /// </summary>
        [TestMethod]
        public void TestH2_SetAndGetCorrectValue()
        {
            var expected = 60;
            _parameters.LowerHeight = expected;
            var actual = _parameters.LowerHeight;
            Assert.AreEqual(expected, actual, "Геттер LowerHeight возвращает неправильное значение");
        }

        /// <summary>
        /// Проверяет, что при неверном значении H3 выбрасывается исключение.
        /// </summary>
        [TestMethod]
        [DataRow(49)]
        [DataRow(91)]
        public void TestH3_SetArgumentException(int wrongValue)
        {
            Assert.ThrowsException<ArgumentException>(() => { _parameters.LegHeight = wrongValue; });
        }

        /// <summary>
        /// Проверяет, что верное значение H3 записывается и читается корректно.
        /// </summary>
        [TestMethod]
        public void TestH3_SetAndGetCorrectValue()
        {
            var expected = 70;
            _parameters.LegHeight = expected;
            var actual = _parameters.LegHeight;
            Assert.AreEqual(expected, actual, "Геттер LegHeight возвращает неправильное значение");
        }
    }
}
