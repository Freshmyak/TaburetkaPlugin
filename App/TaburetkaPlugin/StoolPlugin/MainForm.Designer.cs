namespace StoolPlugin
{
    using System.Drawing;
    using System.Windows.Forms;

    /// <summary>
    /// Описание компонентов формы MainForm.
    /// </summary>
    public partial class MainForm
    {
        /// <summary>
        /// Контейнер компонентов формы.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Группа основных параметров модели.
        /// </summary>
        private GroupBox _parametersGroupBox;

        /// <summary>
        /// Подпись параметра высоты табуретки.
        /// </summary>
        private Label _heightNameLabel;

        /// <summary>
        /// Подпись параметра ширины сиденья.
        /// </summary>
        private Label _widthNameLabel;

        /// <summary>
        /// Подпись параметра глубины сиденья.
        /// </summary>
        private Label _depthNameLabel;

        /// <summary>
        /// Подпись параметра размера ножки.
        /// </summary>
        private Label _legNameLabel;

        /// <summary>
        /// Подпись параметра толщины сиденья.
        /// </summary>
        private Label _thicknessNameLabel;

        /// <summary>
        /// Подпись параметра высоты царги.
        /// </summary>
        private Label _stretcherHeightNameLabel;

        /// <summary>
        /// Подпись параметра толщины царги.
        /// </summary>
        private Label _stretcherThicknessNameLabel;

        /// <summary>
        /// Поле ввода высоты табуретки.
        /// </summary>
        private TextBox _heightTextBox;

        /// <summary>
        /// Поле ввода ширины сиденья.
        /// </summary>
        private TextBox _widthTextBox;

        /// <summary>
        /// Поле ввода глубины сиденья.
        /// </summary>
        private TextBox _depthTextBox;

        /// <summary>
        /// Поле ввода размера ножки.
        /// </summary>
        private TextBox _legTextBox;

        /// <summary>
        /// Поле ввода толщины сиденья.
        /// </summary>
        private TextBox _thicknessTextBox;

        /// <summary>
        /// Поле ввода высоты царги.
        /// </summary>
        private TextBox _stretcherHeightTextBox;

        /// <summary>
        /// Поле ввода толщины царги.
        /// </summary>
        private TextBox _stretcherThicknessTextBox;

        /// <summary>
        /// Подпись допустимого диапазона высоты.
        /// </summary>
        private Label _heightLimitLabel;

        /// <summary>
        /// Подпись допустимого диапазона ширины.
        /// </summary>
        private Label _widthLimitLabel;

        /// <summary>
        /// Подпись допустимого диапазона глубины.
        /// </summary>
        private Label _depthLimitLabel;

        /// <summary>
        /// Подпись допустимого диапазона размера ножки.
        /// </summary>
        private Label _legLimitLabel;

        /// <summary>
        /// Подпись допустимого диапазона толщины сиденья.
        /// </summary>
        private Label _thicknessLimitLabel;

        /// <summary>
        /// Подпись допустимого диапазона высоты царги.
        /// </summary>
        private Label _stretcherHeightLimitLabel;

        /// <summary>
        /// Подпись допустимого диапазона толщины царги.
        /// </summary>
        private Label _stretcherThicknessLimitLabel;

        /// <summary>
        /// Группа выбора формы сечения ножек.
        /// </summary>
        private GroupBox _sectionGroupBox;

        /// <summary>
        /// Переключатель круглого сечения ножек.
        /// </summary>
        private RadioButton _roundSectionRadioButton;

        /// <summary>
        /// Переключатель квадратного сечения ножек.
        /// </summary>
        private RadioButton _squareSectionRadioButton;

        /// <summary>
        /// Группа настройки царг.
        /// </summary>
        private GroupBox _stretchersGroupBox;

        /// <summary>
        /// Флажок добавления царг.
        /// </summary>
        private CheckBox _addStretchersCheckBox;

        /// <summary>
        /// Поясняющая подпись о назначении царг.
        /// </summary>
        private Label _stretchersHintLabel;

        /// <summary>
        /// Кнопка запуска построения модели.
        /// </summary>
        private Button _buildButton;

        /// <summary>
        /// Строка состояния формы.
        /// </summary>
        private StatusStrip _statusStrip;

        /// <summary>
        /// Текст статуса валидации и построения.
        /// </summary>
        private ToolStripStatusLabel _statusLabel;

        /// <summary>
        /// Освобождает используемые ресурсы формы.
        /// </summary>
        /// <param name="disposing">
        /// True для освобождения управляемых ресурсов.
        /// </param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        /// <summary>
        /// Инициализирует и размещает элементы управления формы.
        /// </summary>
        private void InitializeComponent()
        {
            this._parametersGroupBox = new GroupBox();
            this._heightNameLabel = new Label();
            this._widthNameLabel = new Label();
            this._depthNameLabel = new Label();
            this._legNameLabel = new Label();
            this._thicknessNameLabel = new Label();
            this._stretcherHeightNameLabel = new Label();
            this._stretcherThicknessNameLabel = new Label();
            this._heightTextBox = new TextBox();
            this._widthTextBox = new TextBox();
            this._depthTextBox = new TextBox();
            this._legTextBox = new TextBox();
            this._thicknessTextBox = new TextBox();
            this._stretcherHeightTextBox = new TextBox();
            this._stretcherThicknessTextBox = new TextBox();
            this._heightLimitLabel = new Label();
            this._widthLimitLabel = new Label();
            this._depthLimitLabel = new Label();
            this._legLimitLabel = new Label();
            this._thicknessLimitLabel = new Label();
            this._stretcherHeightLimitLabel = new Label();
            this._stretcherThicknessLimitLabel = new Label();
            this._sectionGroupBox = new GroupBox();
            this._roundSectionRadioButton =
                new RadioButton();
            this._squareSectionRadioButton =
                new RadioButton();
            this._stretchersGroupBox = new GroupBox();
            this._addStretchersCheckBox = new CheckBox();
            this._stretchersHintLabel = new Label();
            this._buildButton = new Button();
            this._statusStrip = new StatusStrip();
            this._statusLabel = new ToolStripStatusLabel();
            this._parametersGroupBox.SuspendLayout();
            this._sectionGroupBox.SuspendLayout();
            this._stretchersGroupBox.SuspendLayout();
            this._statusStrip.SuspendLayout();
            this.SuspendLayout();
            this.InitializeParametersGroupBox();
            this.InitializeSectionGroupBox();
            this.InitializeStretchersGroupBox();
            this.InitializeBuildButton();
            this.InitializeStatusStrip();
            this.ClientSize = new Size(748, 286);
            this.Controls.Add(this._parametersGroupBox);
            this.Controls.Add(this._sectionGroupBox);
            this.Controls.Add(this._stretchersGroupBox);
            this.Controls.Add(this._buildButton);
            this.Controls.Add(this._statusStrip);
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Табуретка";
            this._parametersGroupBox.ResumeLayout(false);
            this._parametersGroupBox.PerformLayout();
            this._sectionGroupBox.ResumeLayout(false);
            this._sectionGroupBox.PerformLayout();
            this._stretchersGroupBox.ResumeLayout(false);
            this._stretchersGroupBox.PerformLayout();
            this._statusStrip.ResumeLayout(false);
            this._statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        /// <summary>
        /// Создаёт и настраивает группу параметров модели.
        /// </summary>
        private void InitializeParametersGroupBox()
        {
            this._parametersGroupBox.Controls.Add(
                this._heightNameLabel);
            this._parametersGroupBox.Controls.Add(
                this._widthNameLabel);
            this._parametersGroupBox.Controls.Add(
                this._depthNameLabel);
            this._parametersGroupBox.Controls.Add(
                this._legNameLabel);
            this._parametersGroupBox.Controls.Add(
                this._thicknessNameLabel);
            this._parametersGroupBox.Controls.Add(
                this._stretcherHeightNameLabel);
            this._parametersGroupBox.Controls.Add(
                this._stretcherThicknessNameLabel);
            this._parametersGroupBox.Controls.Add(
                this._heightTextBox);
            this._parametersGroupBox.Controls.Add(
                this._widthTextBox);
            this._parametersGroupBox.Controls.Add(
                this._depthTextBox);
            this._parametersGroupBox.Controls.Add(this._legTextBox);
            this._parametersGroupBox.Controls.Add(
                this._thicknessTextBox);
            this._parametersGroupBox.Controls.Add(
                this._stretcherHeightTextBox);
            this._parametersGroupBox.Controls.Add(
                this._stretcherThicknessTextBox);
            this._parametersGroupBox.Controls.Add(
                this._heightLimitLabel);
            this._parametersGroupBox.Controls.Add(
                this._widthLimitLabel);
            this._parametersGroupBox.Controls.Add(
                this._depthLimitLabel);
            this._parametersGroupBox.Controls.Add(
                this._legLimitLabel);
            this._parametersGroupBox.Controls.Add(
                this._thicknessLimitLabel);
            this._parametersGroupBox.Controls.Add(
                this._stretcherHeightLimitLabel);
            this._parametersGroupBox.Controls.Add(
                this._stretcherThicknessLimitLabel);
            this._parametersGroupBox.Location = new Point(12, 12);
            this._parametersGroupBox.Name = "_parametersGroupBox";
            this._parametersGroupBox.Size = new Size(460, 242);
            this._parametersGroupBox.TabIndex = 0;
            this._parametersGroupBox.TabStop = false;
            this._parametersGroupBox.Text = "Параметры модели";

            this.ConfigureParameterRow(
                this._heightNameLabel,
                this._heightTextBox,
                this._heightLimitLabel,
                "height",
                "Высота табуретки H:",
                0);
            this.ConfigureParameterRow(
                this._widthNameLabel,
                this._widthTextBox,
                this._widthLimitLabel,
                "width",
                "Ширина сиденья W:",
                1);
            this.ConfigureParameterRow(
                this._depthNameLabel,
                this._depthTextBox,
                this._depthLimitLabel,
                "depth",
                "Глубина сиденья D:",
                2);
            this.ConfigureParameterRow(
                this._legNameLabel,
                this._legTextBox,
                this._legLimitLabel,
                "leg",
                "Диаметр ножки d:",
                3);
            this.ConfigureParameterRow(
                this._thicknessNameLabel,
                this._thicknessTextBox,
                this._thicknessLimitLabel,
                "thickness",
                "Толщина сиденья t:",
                4);
            this.ConfigureParameterRow(
                this._stretcherHeightNameLabel,
                this._stretcherHeightTextBox,
                this._stretcherHeightLimitLabel,
                "stretcherHeight",
                "Высота царги Hc:",
                5);
            this.ConfigureParameterRow(
                this._stretcherThicknessNameLabel,
                this._stretcherThicknessTextBox,
                this._stretcherThicknessLimitLabel,
                "stretcherThickness",
                "Толщина царги tc:",
                6);
        }

        /// <summary>
        /// Настраивает одну строку таблицы параметров.
        /// </summary>
        /// <param name="nameLabel">Подпись параметра.</param>
        /// <param name="textBox">Поле ввода значения.</param>
        /// <param name="limitLabel">Подпись диапазона.</param>
        /// <param name="baseName">Базовое имя элементов.</param>
        /// <param name="nameText">Текст подписи параметра.</param>
        /// <param name="rowIndex">Номер строки сверху вниз.</param>
        private void ConfigureParameterRow(
            Label nameLabel,
            TextBox textBox,
            Label limitLabel,
            string baseName,
            string nameText,
            int rowIndex)
        {
            const int firstRowY = 28;
            const int rowStep = 29;
            const int rowHeight = 24;
            int rowY = firstRowY + (rowIndex * rowStep);

            nameLabel.Location = new Point(10, rowY);
            nameLabel.Name = "_" + baseName + "NameLabel";
            nameLabel.Size = new Size(200, rowHeight);
            nameLabel.TabIndex = rowIndex * 3;
            nameLabel.Text = nameText;
            nameLabel.TextAlign = ContentAlignment.MiddleRight;

            textBox.Location = new Point(220, rowY + 2);
            textBox.Name = "_" + baseName + "TextBox";
            textBox.Size = new Size(76, 20);
            textBox.TabIndex = (rowIndex * 3) + 1;
            textBox.TextAlign = HorizontalAlignment.Right;

            limitLabel.Location = new Point(306, rowY);
            limitLabel.Name = "_" + baseName + "LimitLabel";
            limitLabel.Size = new Size(142, rowHeight);
            limitLabel.TabIndex = (rowIndex * 3) + 2;
            limitLabel.TextAlign = ContentAlignment.MiddleLeft;
        }

        /// <summary>
        /// Создаёт и настраивает группу выбора сечения ножек.
        /// </summary>
        private void InitializeSectionGroupBox()
        {
            this._sectionGroupBox.Controls.Add(
                this._roundSectionRadioButton);
            this._sectionGroupBox.Controls.Add(
                this._squareSectionRadioButton);
            this._sectionGroupBox.Location = new Point(484, 12);
            this._sectionGroupBox.Name = "_sectionGroupBox";
            this._sectionGroupBox.Size = new Size(252, 76);
            this._sectionGroupBox.TabIndex = 1;
            this._sectionGroupBox.TabStop = false;
            this._sectionGroupBox.Text = "Форма сечения ножек";

            this._roundSectionRadioButton.AutoSize = true;
            this._roundSectionRadioButton.Checked = true;
            this._roundSectionRadioButton.Location =
                new Point(16, 28);
            this._roundSectionRadioButton.Name =
                "_roundSectionRadioButton";
            this._roundSectionRadioButton.TabIndex = 0;
            this._roundSectionRadioButton.TabStop = true;
            this._roundSectionRadioButton.Text = "Круглые";
            this._roundSectionRadioButton.UseVisualStyleBackColor =
                true;

            this._squareSectionRadioButton.AutoSize = true;
            this._squareSectionRadioButton.Location =
                new Point(122, 28);
            this._squareSectionRadioButton.Name =
                "_squareSectionRadioButton";
            this._squareSectionRadioButton.TabIndex = 1;
            this._squareSectionRadioButton.Text = "Квадратные";
            this._squareSectionRadioButton.UseVisualStyleBackColor =
                true;
        }

        /// <summary>
        /// Создаёт и настраивает группу параметров царг.
        /// </summary>
        private void InitializeStretchersGroupBox()
        {
            this._stretchersGroupBox.Controls.Add(
                this._addStretchersCheckBox);
            this._stretchersGroupBox.Controls.Add(
                this._stretchersHintLabel);
            this._stretchersGroupBox.Location = new Point(484, 98);
            this._stretchersGroupBox.Name = "_stretchersGroupBox";
            this._stretchersGroupBox.Size = new Size(252, 112);
            this._stretchersGroupBox.TabIndex = 2;
            this._stretchersGroupBox.TabStop = false;
            this._stretchersGroupBox.Text = "Царги";

            this._addStretchersCheckBox.AutoSize = true;
            this._addStretchersCheckBox.Location =
                new Point(16, 28);
            this._addStretchersCheckBox.Name =
                "_addStretchersCheckBox";
            this._addStretchersCheckBox.TabIndex = 0;
            this._addStretchersCheckBox.Text = "Добавить царги";
            this._addStretchersCheckBox.UseVisualStyleBackColor =
                true;

            this._stretchersHintLabel.ForeColor =
                SystemColors.GrayText;
            this._stretchersHintLabel.Location =
                new Point(16, 56);
            this._stretchersHintLabel.Name = "_stretchersHintLabel";
            this._stretchersHintLabel.Size = new Size(220, 40);
            this._stretchersHintLabel.TabIndex = 1;
            this._stretchersHintLabel.Text =
                "Четыре горизонтальные перемычки под сиденьем "
                + "между соседними ножками.";
        }

        /// <summary>
        /// Создаёт и настраивает кнопку построения.
        /// </summary>
        private void InitializeBuildButton()
        {
            this._buildButton.Location = new Point(604, 218);
            this._buildButton.Name = "_buildButton";
            this._buildButton.Size = new Size(132, 36);
            this._buildButton.TabIndex = 3;
            this._buildButton.Text = "Построить";
            this._buildButton.UseVisualStyleBackColor = true;
            this._buildButton.Click += new System.EventHandler(
                this.BuildButton_Click);
        }

        /// <summary>
        /// Создаёт и настраивает строку состояния.
        /// </summary>
        private void InitializeStatusStrip()
        {
            this._statusStrip.Items.AddRange(
                new ToolStripItem[] { this._statusLabel });
            this._statusStrip.Location = new Point(0, 264);
            this._statusStrip.Name = "_statusStrip";
            this._statusStrip.Size = new Size(748, 22);
            this._statusStrip.SizingGrip = false;
            this._statusStrip.TabIndex = 4;
            this._statusStrip.Text = "Строка состояния";

            this._statusLabel.Name = "_statusLabel";
            this._statusLabel.Size = new Size(126, 17);
            this._statusLabel.Spring = true;
            this._statusLabel.Text = "Готово к построению";
            this._statusLabel.TextAlign =
                ContentAlignment.MiddleLeft;
        }
    }
}
