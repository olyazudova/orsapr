namespace GlassPlugin
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;
    using System.Windows.Forms;
    using Builder;
    using GlassParameters;

    /// <summary>
    /// Главная форма приложения.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly Parameters _parameters;
        private readonly GlassBuilder _builder;

        /// <summary>
        /// Конструктор главной формы.
        /// /// </summary>
        public MainForm()
        {
            InitializeComponent();
            _parameters = new Parameters();

            var connector = new KompasConnector();
            _builder = new GlassBuilder(connector);

            txtD1.Text = _parameters.NeckDiameter.ToString();
            txtD2.Text = _parameters.GlassDiameter.ToString();
            txtD3.Text = _parameters.LegDiameter.ToString();
            txtD4.Text = _parameters.StandDiameter.ToString();
            txtD5.Text = _parameters.RoundingDiameter.ToString();
            txtH1.Text = _parameters.UpperHeight.ToString();
            txtH2.Text = _parameters.LowerHeight.ToString();
            txtH3.Text = _parameters.LegHeight.ToString();

            txtD1.TextChanged += TextBoxChanged;
            txtD2.TextChanged += TextBoxChanged;
            txtD3.TextChanged += TextBoxChanged;
            txtD4.TextChanged += TextBoxChanged;
            txtD5.TextChanged += TextBoxChanged;
            txtH1.TextChanged += TextBoxChanged;
            txtH2.TextChanged += TextBoxChanged;
            txtH3.TextChanged += TextBoxChanged;
        }

        /// <summary>
        /// Обработчик изменения текста в любом из полей ввода.
        /// </summary>
        private void TextBoxChanged(object sender, EventArgs e)
        {
            ResetTextBoxColors();
            _parameters.Errors.Clear();

            // Проверка D1
            int inputD1 = 0;
            bool isD1Number = int.TryParse(txtD1.Text, out inputD1);

            if (!isD1Number || inputD1 < 40 || inputD1 > 60)
            {
                AddError("D1", txtD1, "D1 должен быть от 40 до 60 мм");
            }
            else
            {
                try
                {
                    _parameters.NeckDiameter = inputD1;
                }
                catch (ArgumentException ex)
                {
                    AddError("D1", txtD1, ex.Message);
                }
            }

            int currentD1 = isD1Number ? inputD1 : 50;

            // Проверка D2
            if (!int.TryParse(txtD2.Text, out int d2) || d2 < 1.1 * currentD1 || d2 > 1.4 * currentD1)
            {
                if (!isD1Number || inputD1 < 40 || inputD1 > 60)
                {
                    AddError("D2", txtD2, "D2 должен быть ≥1.1*D1 и ≤1.4*D1 мм");
                }
                else
                {
                    int minD2 = (int)Math.Ceiling(1.1 * currentD1);
                    int maxD2 = (int)Math.Floor(1.4 * currentD1);
                    AddError("D2", txtD2, $"D2 должен быть от {minD2} до {maxD2} мм");
                }
            }
            else
            {
                try
                {
                    _parameters.GlassDiameter = d2;
                }
                catch (ArgumentException ex)
                {
                    AddError("D2", txtD2, ex.Message);
                }
            }

            // Проверка D3
            if (!int.TryParse(txtD3.Text, out int d3) || d3 < 7 || d3 > 10)
            {
                AddError("D3", txtD3, "D3 должен быть от 7 до 10 мм");
            }
            else
            {
                try
                {
                    _parameters.LegDiameter = d3;
                }
                catch (ArgumentException ex)
                {
                    AddError("D3", txtD3, ex.Message);
                }
            }

            // Проверка D4
            if (!int.TryParse(txtD4.Text, out int d4) || d4 < 1.1 * currentD1 || d4 > 1.3 * currentD1)
            {
                if (!isD1Number || inputD1 < 40 || inputD1 > 60)
                {
                    AddError("D4", txtD4, "D4 должен быть ≥1.1*D1 и ≤1.3*D1 мм");
                }
                else
                {
                    int minD4 = (int)Math.Ceiling(1.1 * currentD1);
                    int maxD4 = (int)Math.Floor(1.3 * currentD1);
                    AddError("D4", txtD4, $"D4 должен быть от {minD4} до {maxD4} мм");
                }
            }
            else
            {
                try
                {
                    _parameters.StandDiameter = d4;
                }
                catch (ArgumentException ex)
                {
                    AddError("D4", txtD4, ex.Message);
                }
            }

            // Проверка D5
            if (!int.TryParse(txtD5.Text, out int d5) || d5 < 7 || d5 > 10)
            {
                AddError("D5", txtD5, "D5 должен быть от 7 до 10 мм");
            }
            else
            {
                try
                {
                    _parameters.RoundingDiameter = d5;
                }
                catch (ArgumentException ex)
                {
                    AddError("D5", txtD5, ex.Message);
                }
            }

            // Проверка H1
            if (!int.TryParse(txtH1.Text, out int h1) || h1 < 40 || h1 > 80)
            {
                AddError("H1", txtH1, "H1 должен быть от 40 до 80 мм");
            }
            else
            {
                try
                {
                    _parameters.UpperHeight = h1;
                }
                catch (ArgumentException ex)
                {
                    AddError("H1", txtH1, ex.Message);
                }
            }

            // Проверка H2
            if (!int.TryParse(txtH2.Text, out int h2) || h2 < 40 || h2 > 80)
            {
                AddError("H2", txtH2, "H2 должен быть от 40 до 80 мм");
            }
            else
            {
                try
                {
                    _parameters.LowerHeight = h2;
                }
                catch (ArgumentException ex)
                {
                    AddError("H2", txtH2, ex.Message);
                }
            }

            // Проверка H3
            if (!int.TryParse(txtH3.Text, out int h3) || h3 < 50 || h3 > 90)
            {
                AddError("H3", txtH3, "H3 должен быть от 50 до 90 мм");
            }
            else
            {
                try
                {
                    _parameters.LegHeight = h3;
                }
                catch (ArgumentException ex)
                {
                    AddError("H3", txtH3, ex.Message);
                }
            }

            UpdateStatusStrip();
        }

        /// <summary>
        /// Обновляет строку состояния в зависимости от наличия ошибок.
        /// </summary>
        private void UpdateStatusStrip()
        {
            if (_parameters.Errors.Count == 0)
            {
                statusLabel.Text = "Все параметры в норме";
                statusLabel.ForeColor = Color.Black;
                statusStrip1.BackColor = Color.LightGreen;
            }
            else
            {
                var firstError = _parameters.Errors.Values.First();
                statusLabel.Text = $"Ошибок: {_parameters.Errors.Count}. {firstError}";
                statusLabel.ForeColor = Color.Black;
                statusStrip1.BackColor = Color.LightCoral;
            }
        }

        /// <summary>
        /// Вспомогательный метод для добавления ошибки в словарь и подсветки поля.
        /// </summary>
        private void AddError(string key, TextBox textBox, string message)
        {
            textBox.BackColor = Color.LightCoral;
            _parameters.Errors[key] = message;
        }

        /// <summary>
        /// Сбрасывает цвета всех текстовых полей в стандартный цвет.
        /// </summary>
        private void ResetTextBoxColors()
        {
            txtD1.BackColor = SystemColors.Window;
            txtD2.BackColor = SystemColors.Window;
            txtD3.BackColor = SystemColors.Window;
            txtD4.BackColor = SystemColors.Window;
            txtD5.BackColor = SystemColors.Window;
            txtH1.BackColor = SystemColors.Window;
            txtH2.BackColor = SystemColors.Window;
            txtH3.BackColor = SystemColors.Window;
        }

        /// <summary>
        /// Обработчик нажатия на кнопку "Построить".
        /// </summary>
        private void BuildButton_Click(object sender, EventArgs e)
        {
            if (_parameters.Errors.Count > 0)
            {
                string allErrors = string.Join("\n\n", _parameters.Errors.Values);
                MessageBox.Show(allErrors, "Ошибка ввода параметров", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                _builder.Build(_parameters);
                MessageBox.Show("Модель бокала успешно построена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка при построении", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
