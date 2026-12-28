namespace GlassPlugin.UnitTests
{
    using System;
    using GlassParameters;
    using NUnit.Framework;

    /// <summary>
    /// Модульные тесты класса <see cref="Parameters"/>.
    /// </summary>
    [TestFixture(Description = "Тесты класса Parameters")]
    public class ParametersTests
    {
        //TODO: Убрать setup из теста, переделать на свойство с генерацией нового объекта
        /// <summary>
        /// Возвращает новый объект параметров для теста.
        /// </summary>
        /// <value>Новый объект <see cref="Parameters"/>.</value>
        private Parameters NewParameters => new Parameters();

        [TestCase(
            TestName = "Значения по умолчанию",
            Description = "Значения всех параметров при создании")]
        public void TestDefaults_CorrectValues()
        {
            Parameters parameters = NewParameters;

            Assert.Multiple(() =>
            {
                Assert.That(
                    parameters.NeckDiameter, Is.EqualTo(50));
                Assert.That(
                    parameters.GlassDiameter, Is.EqualTo(60));
                Assert.That(
                    parameters.LegDiameter, Is.EqualTo(8));
                Assert.That(
                    parameters.StandDiameter, Is.EqualTo(60));
                Assert.That(
                    parameters.RoundingDiameter, Is.EqualTo(8));
                Assert.That(
                    parameters.UpperHeight, Is.EqualTo(60));
                Assert.That(
                    parameters.LowerHeight, Is.EqualTo(60));
                Assert.That(
                    parameters.LegHeight, Is.EqualTo(70));
                Assert.That(
                    parameters.FacetCount, Is.EqualTo(6));
                Assert.That(parameters.IsFaceted, Is.False);
            });
        }

        [TestCase(40, TestName = "D1: нижняя граница")]
        [TestCase(50, TestName = "D1: середина диапазона")]
        [TestCase(60, TestName = "D1: верхняя граница")]
        public void TestD1_SetAndGetCorrectValue(int value)
        {
            Parameters parameters = NewParameters;

            parameters.NeckDiameter = value;
            Assert.That(
                parameters.NeckDiameter,
                Is.EqualTo(value),
                "Геттер NeckDiameter вернул неверное значение");
        }

        [TestCase(39, TestName = "D1: меньше минимума")]
        [TestCase(61, TestName = "D1: больше максимума")]
        [TestCase(0, TestName = "D1: ноль")]
        public void TestD1_SetArgumentException(int wrongValue)
        {
            Parameters parameters = NewParameters;

            Assert.Throws<ArgumentException>(
                () => parameters.NeckDiameter = wrongValue);
        }

        [TestCase(
            TestName = "D1: сообщение содержит диапазон",
            Description = "Текст ошибки D1 называет границы")]
        public void TestD1_ExceptionMessageContainsRange()
        {
            Parameters parameters = NewParameters;

            var exception = Assert.Throws<ArgumentException>(
                () => parameters.NeckDiameter = 39);
            Assert.That(
                exception.Message,
                Does.Contain("от 40 до 60 мм"));
        }

        [TestCase(50, 55, TestName = "D2: минимум при D1 = 50")]
        [TestCase(50, 60, TestName = "D2: середина при D1 = 50")]
        [TestCase(50, 70, TestName = "D2: максимум при D1 = 50")]
        [TestCase(40, 44, TestName = "D2: минимум при D1 = 40")]
        [TestCase(40, 56, TestName = "D2: максимум при D1 = 40")]
        [TestCase(45, 50, TestName = "D2: минимум при D1 = 45")]
        [TestCase(45, 63, TestName = "D2: максимум при D1 = 45")]
        public void TestD2_SetAndGetCorrectValue(int neck, int value)
        {
            Parameters parameters = NewParameters;

            parameters.NeckDiameter = neck;
            parameters.GlassDiameter = value;
            Assert.That(
                parameters.GlassDiameter,
                Is.EqualTo(value),
                "Геттер GlassDiameter вернул неверное значение");
        }

        [TestCase(50, 54, TestName = "D2: меньше минимума")]
        [TestCase(50, 71, TestName = "D2: больше максимума")]
        [TestCase(40, 43, TestName = "D2: ниже минимума, D1 = 40")]
        [TestCase(40, 57, TestName = "D2: выше максимума, D1 = 40")]
        [TestCase(45, 49, TestName = "D2: ниже минимума, D1 = 45")]
        [TestCase(45, 64, TestName = "D2: выше максимума, D1 = 45")]
        public void TestD2_SetArgumentException(
            int neck, int wrongValue)
        {
            Parameters parameters = NewParameters;

            parameters.NeckDiameter = neck;
            Assert.Throws<ArgumentException>(
                () => parameters.GlassDiameter = wrongValue);
        }

        [TestCase(7, TestName = "D3: нижняя граница")]
        [TestCase(8, TestName = "D3: середина диапазона")]
        [TestCase(10, TestName = "D3: верхняя граница")]
        public void TestD3_SetAndGetCorrectValue(int value)
        {
            Parameters parameters = NewParameters;

            parameters.LegDiameter = value;
            Assert.That(
                parameters.LegDiameter,
                Is.EqualTo(value),
                "Геттер LegDiameter вернул неверное значение");
        }

        [TestCase(6, TestName = "D3: меньше минимума")]
        [TestCase(11, TestName = "D3: больше максимума")]
        public void TestD3_SetArgumentException(int wrongValue)
        {
            Parameters parameters = NewParameters;

            Assert.Throws<ArgumentException>(
                () => parameters.LegDiameter = wrongValue);
        }

        [TestCase(50, 55, TestName = "D4: минимум при D1 = 50")]
        [TestCase(50, 60, TestName = "D4: середина при D1 = 50")]
        [TestCase(50, 65, TestName = "D4: максимум при D1 = 50")]
        [TestCase(40, 44, TestName = "D4: минимум при D1 = 40")]
        [TestCase(40, 52, TestName = "D4: максимум при D1 = 40")]
        [TestCase(45, 50, TestName = "D4: минимум при D1 = 45")]
        [TestCase(45, 58, TestName = "D4: максимум при D1 = 45")]
        public void TestD4_SetAndGetCorrectValue(int neck, int value)
        {
            Parameters parameters = NewParameters;

            parameters.NeckDiameter = neck;
            parameters.StandDiameter = value;
            Assert.That(
                parameters.StandDiameter,
                Is.EqualTo(value),
                "Геттер StandDiameter вернул неверное значение");
        }

        [TestCase(50, 54, TestName = "D4: меньше минимума")]
        [TestCase(50, 66, TestName = "D4: больше максимума")]
        [TestCase(40, 43, TestName = "D4: ниже минимума, D1 = 40")]
        [TestCase(40, 53, TestName = "D4: выше максимума, D1 = 40")]
        [TestCase(45, 49, TestName = "D4: ниже минимума, D1 = 45")]
        [TestCase(45, 59, TestName = "D4: выше максимума, D1 = 45")]
        public void TestD4_SetArgumentException(
            int neck, int wrongValue)
        {
            Parameters parameters = NewParameters;

            parameters.NeckDiameter = neck;
            Assert.Throws<ArgumentException>(
                () => parameters.StandDiameter = wrongValue);
        }

        [TestCase(7, TestName = "D5: нижняя граница")]
        [TestCase(8, TestName = "D5: середина диапазона")]
        [TestCase(10, TestName = "D5: верхняя граница")]
        public void TestD5_SetAndGetCorrectValue(int value)
        {
            Parameters parameters = NewParameters;

            parameters.RoundingDiameter = value;
            Assert.That(
                parameters.RoundingDiameter,
                Is.EqualTo(value),
                "Геттер RoundingDiameter вернул неверное значение");
        }

        [TestCase(6, TestName = "D5: меньше минимума")]
        [TestCase(11, TestName = "D5: больше максимума")]
        public void TestD5_SetArgumentException(int wrongValue)
        {
            Parameters parameters = NewParameters;

            Assert.Throws<ArgumentException>(
                () => parameters.RoundingDiameter = wrongValue);
        }

        [TestCase(40, TestName = "H1: нижняя граница")]
        [TestCase(60, TestName = "H1: середина диапазона")]
        [TestCase(80, TestName = "H1: верхняя граница")]
        public void TestH1_SetAndGetCorrectValue(int value)
        {
            Parameters parameters = NewParameters;

            parameters.UpperHeight = value;
            Assert.That(
                parameters.UpperHeight,
                Is.EqualTo(value),
                "Геттер UpperHeight вернул неверное значение");
        }

        [TestCase(39, TestName = "H1: меньше минимума")]
        [TestCase(81, TestName = "H1: больше максимума")]
        public void TestH1_SetArgumentException(int wrongValue)
        {
            Parameters parameters = NewParameters;

            Assert.Throws<ArgumentException>(
                () => parameters.UpperHeight = wrongValue);
        }

        [TestCase(40, TestName = "H2: нижняя граница")]
        [TestCase(60, TestName = "H2: середина диапазона")]
        [TestCase(80, TestName = "H2: верхняя граница")]
        public void TestH2_SetAndGetCorrectValue(int value)
        {
            Parameters parameters = NewParameters;

            parameters.LowerHeight = value;
            Assert.That(
                parameters.LowerHeight,
                Is.EqualTo(value),
                "Геттер LowerHeight вернул неверное значение");
        }

        [TestCase(39, TestName = "H2: меньше минимума")]
        [TestCase(81, TestName = "H2: больше максимума")]
        public void TestH2_SetArgumentException(int wrongValue)
        {
            Parameters parameters = NewParameters;

            Assert.Throws<ArgumentException>(
                () => parameters.LowerHeight = wrongValue);
        }

        [TestCase(50, TestName = "H3: нижняя граница")]
        [TestCase(70, TestName = "H3: середина диапазона")]
        [TestCase(90, TestName = "H3: верхняя граница")]
        public void TestH3_SetAndGetCorrectValue(int value)
        {
            Parameters parameters = NewParameters;

            parameters.LegHeight = value;
            Assert.That(
                parameters.LegHeight,
                Is.EqualTo(value),
                "Геттер LegHeight вернул неверное значение");
        }

        [TestCase(49, TestName = "H3: меньше минимума")]
        [TestCase(91, TestName = "H3: больше максимума")]
        public void TestH3_SetArgumentException(int wrongValue)
        {
            Parameters parameters = NewParameters;

            Assert.Throws<ArgumentException>(
                () => parameters.LegHeight = wrongValue);
        }

        [TestCase(3, TestName = "Грани: нижняя граница")]
        [TestCase(6, TestName = "Грани: середина диапазона")]
        [TestCase(8, TestName = "Грани: верхняя граница")]
        public void TestFacetCount_SetAndGetCorrectValue(int value)
        {
            Parameters parameters = NewParameters;

            parameters.FacetCount = value;
            Assert.That(
                parameters.FacetCount,
                Is.EqualTo(value),
                "Геттер FacetCount вернул неверное значение");
        }

        [TestCase(2, TestName = "Грани: меньше минимума")]
        [TestCase(9, TestName = "Грани: больше максимума")]
        [TestCase(0, TestName = "Грани: ноль")]
        [TestCase(-1, TestName = "Грани: отрицательное число")]
        public void TestFacetCount_SetArgumentException(
            int wrongValue)
        {
            Parameters parameters = NewParameters;

            Assert.Throws<ArgumentException>(
                () => parameters.FacetCount = wrongValue);
        }

        [TestCase(
            TestName = "Грани: сообщение без единицы мм",
            Description = "Текст ошибки граней без слова мм")]
        public void TestFacetCount_ExceptionMessageHasNoUnit()
        {
            Parameters parameters = NewParameters;

            var exception = Assert.Throws<ArgumentException>(
                () => parameters.FacetCount = 2);
            Assert.That(exception.Message, Does.EndWith("от 3 до 8"));
        }

        [TestCase(true, TestName = "Форма: граненая")]
        [TestCase(false, TestName = "Форма: круглая")]
        public void TestIsFaceted_SetAndGetCorrectValue(bool value)
        {
            Parameters parameters = NewParameters;

            parameters.IsFaceted = value;
            Assert.That(
                parameters.IsFaceted,
                Is.EqualTo(value),
                "Геттер IsFaceted вернул неверное значение");
        }
    }
}
