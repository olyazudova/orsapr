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
    /// <remarks>
    /// Форма только передает введенные значения в модель
    /// <see cref="Parameters"/> и отображает ошибки валидации.
    /// </remarks>
    public partial class MainForm : Form
    {
        /// <summary>
        /// Индекс пункта списка "Граненая".
        /// </summary>
        private const int FacetedShapeIndex = 1;

        /// <summary>
        /// Параметры бокала.
        /// </summary>
        private readonly Parameters _parameters;

        /// <summary>
        /// Построитель модели бокала.
        /// </summary>
        private readonly GlassBuilder _builder;

        /// <summary>
        /// Ошибки ввода, где ключ - поле, значение - сообщение.
        /// </summary>
        private readonly Dictionary<TextBox, string> _errors =
            new Dictionary<TextBox, string>();

        /// <summary>
        /// Инициализирует новый экземпляр класса
        /// <see cref="MainForm"/>.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();
            _parameters = new Parameters();
            _builder = new GlassBuilder(new KompasConnector());

            txtD1.Text = _parameters.NeckDiameter.ToString();
            txtD2.Text = _parameters.GlassDiameter.ToString();
            txtD3.Text = _parameters.LegDiameter.ToString();
            txtD4.Text = _parameters.StandDiameter.ToString();
            txtD5.Text = _parameters.RoundingDiameter.ToString();
            txtH1.Text = _parameters.UpperHeight.ToString();
            txtH2.Text = _parameters.LowerHeight.ToString();
            txtH3.Text = _parameters.LegHeight.ToString();
            txtFacets.Text = _parameters.FacetCount.ToString();

            txtD1.TextChanged += ValidateInput;
            txtD2.TextChanged += ValidateInput;
            txtD3.TextChanged += ValidateInput;
            txtD4.TextChanged += ValidateInput;
            txtD5.TextChanged += ValidateInput;
            txtH1.TextChanged += ValidateInput;
            txtH2.TextChanged += ValidateInput;
            txtH3.TextChanged += ValidateInput;
            txtFacets.TextChanged += ValidateInput;

            cmbLegShape.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLegShape.Items.AddRange(
                new object[] { "Круглая", "Гранёная" });
            cmbLegShape.SelectedIndex = 0;
            cmbLegShape.SelectedIndexChanged += LegShapeChanged;

            LegShapeChanged(this, EventArgs.Empty);
        }

        /// <summary>
        /// Обработчик выбора формы ножки.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void LegShapeChanged(object sender, EventArgs e)
        {
            bool isFaceted =
                cmbLegShape.SelectedIndex == FacetedShapeIndex;

            _parameters.IsFaceted = isFaceted;

            lblFacets.Visible = isFaceted;
            txtFacets.Visible = isFaceted;

            ValidateInput(sender, e);
        }

        /// <summary>
        /// Передает введенные значения в модель и показывает
        /// ошибки, обнаруженные при ее проверке.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void ValidateInput(object sender, EventArgs e)
        {
            ResetTextBoxColors();
            _errors.Clear();

            Apply(txtD1, "D1", v => _parameters.NeckDiameter = v);
            Apply(txtD2, "D2", v => _parameters.GlassDiameter = v);
            Apply(txtD3, "D3", v => _parameters.LegDiameter = v);
            Apply(txtD4, "D4", v => _parameters.StandDiameter = v);
            Apply(txtD5, "D5", v => _parameters.RoundingDiameter = v);
            Apply(txtH1, "H1", v => _parameters.UpperHeight = v);
            Apply(txtH2, "H2", v => _parameters.LowerHeight = v);
            Apply(txtH3, "H3", v => _parameters.LegHeight = v);

            if (_parameters.IsFaceted)
            {
                Apply(
                    txtFacets,
                    "Количество граней",
                    v => _parameters.FacetCount = v);
            }

            UpdateStatusStrip();
        }

        /// <summary>
        /// Записывает значение поля в модель.
        /// </summary>
        /// <param name="field">Поле ввода.</param>
        private void Apply(TextBox box, string name, Action<int> setter)
        {
            if (!int.TryParse(box.Text, out int value))
            {
                AddError(box, $"{name}: введите целое число");
                return;
            }

            try
            {
                setter(value);
            }
            catch (ArgumentException ex)
            {
                AddError(box, ex.Message);
            }
        }

        /// <summary>
        /// Обновляет строку состояния по наличию ошибок.
        /// </summary>
        private void UpdateStatusStrip()
        {
            statusLabel.ForeColor = Color.Black;

            if (_errors.Count == 0)
            {
                statusLabel.Text = "Все параметры в норме";
                statusStrip1.BackColor = Color.LightGreen;
                return;
            }

            string firstError = _errors.Values.First();
            statusLabel.Text =
                $"Ошибок: {_errors.Count}. {firstError}";
            statusStrip1.BackColor = Color.LightCoral;
        }

        /// <summary>
        /// Добавляет ошибку и подсвечивает поле.
        /// </summary>
        /// <param name="textBox">Поле с ошибкой.</param>
        /// <param name="message">Текст ошибки.</param>
        private void AddError(TextBox textBox, string message)
        {
            textBox.BackColor = Color.LightCoral;
            _errors[textBox] = message;
        }

        /// <summary>
        /// Сбрасывает цвет всех полей ввода на стандартный.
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
            txtFacets.BackColor = SystemColors.Window;
        }

        /// <summary>
        /// Обработчик нажатия на кнопку "Построить".
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void BuildButton_Click(object sender, EventArgs e)
        {
            if (_errors.Count > 0)
            {
                string allErrors = string.Join(
                    "\n\n", _errors.Values);
                MessageBox.Show(
                    allErrors,
                    "Ошибка ввода параметров",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            try
            {
                _builder.Build(_parameters);
                MessageBox.Show(
                    "Модель бокала успешно построена!",
                    "Успех",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ошибка при построении",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
