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
        /// Группа названий параметров модели.
        /// </summary>
        private GroupBox _namesGroupBox;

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
        /// Группа полей ввода значений параметров.
        /// </summary>
        private WrappedHeaderGroupBox _inputsGroupBox;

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
        /// Группа допустимых ограничений параметров.
        /// </summary>
        private GroupBox _limitsGroupBox;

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
            this._namesGroupBox = new GroupBox();
            this._heightNameLabel = new Label();
            this._widthNameLabel = new Label();
            this._depthNameLabel = new Label();
            this._legNameLabel = new Label();
            this._thicknessNameLabel = new Label();
            this._stretcherHeightNameLabel = new Label();
            this._stretcherThicknessNameLabel = new Label();
            this._inputsGroupBox = new WrappedHeaderGroupBox();
            this._heightTextBox = new TextBox();
            this._widthTextBox = new TextBox();
            this._depthTextBox = new TextBox();
            this._legTextBox = new TextBox();
            this._thicknessTextBox = new TextBox();
            this._stretcherHeightTextBox = new TextBox();
            this._stretcherThicknessTextBox = new TextBox();
            this._limitsGroupBox = new GroupBox();
            this._heightLimitLabel = new Label();
            this._widthLimitLabel = new Label();
            this._depthLimitLabel = new Label();
            this._legLimitLabel = new Label();
            this._thicknessLimitLabel = new Label();
            this._stretcherHeightLimitLabel = new Label();
            this._stretcherThicknessLimitLabel = new Label();
            this._sectionGroupBox = new GroupBox();
            this._roundSectionRadioButton = new RadioButton();
            this._squareSectionRadioButton = new RadioButton();
            this._stretchersGroupBox = new GroupBox();
            this._addStretchersCheckBox = new CheckBox();
            this._stretchersHintLabel = new Label();
            this._buildButton = new Button();
            this._statusStrip = new StatusStrip();
            this._statusLabel = new ToolStripStatusLabel();

            this._namesGroupBox.SuspendLayout();
            this._inputsGroupBox.SuspendLayout();
            this._limitsGroupBox.SuspendLayout();
            this._sectionGroupBox.SuspendLayout();
            this._stretchersGroupBox.SuspendLayout();
            this._statusStrip.SuspendLayout();
            this.SuspendLayout();

            this._heightNameLabel.Location = new Point(8, 45);
            this._heightNameLabel.Name = "_heightNameLabel";
            this._heightNameLabel.Size = new Size(116, 18);
            this._heightNameLabel.TabIndex = 0;
            this._heightNameLabel.Text = "Высота табуретки H:";
            this._heightNameLabel.TextAlign =
                ContentAlignment.MiddleRight;

            this._heightTextBox.Location = new Point(12, 43);
            this._heightTextBox.Name = "_heightTextBox";
            this._heightTextBox.Size = new Size(128, 22);
            this._heightTextBox.TabIndex = 0;

            this._heightLimitLabel.AutoSize = true;
            this._heightLimitLabel.Location = new Point(10, 47);
            this._heightLimitLabel.Name = "_heightLimitLabel";
            this._heightLimitLabel.TabIndex = 0;
            this._heightLimitLabel.Text = "";

            this._widthNameLabel.Location = new Point(8, 76);
            this._widthNameLabel.Name = "_widthNameLabel";
            this._widthNameLabel.Size = new Size(116, 18);
            this._widthNameLabel.TabIndex = 1;
            this._widthNameLabel.Text = "Ширина сиденья W:";
            this._widthNameLabel.TextAlign =
                ContentAlignment.MiddleRight;

            this._widthTextBox.Location = new Point(12, 74);
            this._widthTextBox.Name = "_widthTextBox";
            this._widthTextBox.Size = new Size(128, 22);
            this._widthTextBox.TabIndex = 1;

            this._widthLimitLabel.AutoSize = true;
            this._widthLimitLabel.Location = new Point(10, 78);
            this._widthLimitLabel.Name = "_widthLimitLabel";
            this._widthLimitLabel.TabIndex = 1;
            this._widthLimitLabel.Text = "";

            this._depthNameLabel.Location = new Point(8, 107);
            this._depthNameLabel.Name = "_depthNameLabel";
            this._depthNameLabel.Size = new Size(116, 18);
            this._depthNameLabel.TabIndex = 2;
            this._depthNameLabel.Text = "Глубина сиденья D:";
            this._depthNameLabel.TextAlign =
                ContentAlignment.MiddleRight;

            this._depthTextBox.Location = new Point(12, 105);
            this._depthTextBox.Name = "_depthTextBox";
            this._depthTextBox.Size = new Size(128, 22);
            this._depthTextBox.TabIndex = 2;

            this._depthLimitLabel.AutoSize = true;
            this._depthLimitLabel.Location = new Point(10, 109);
            this._depthLimitLabel.Name = "_depthLimitLabel";
            this._depthLimitLabel.TabIndex = 2;
            this._depthLimitLabel.Text = "";

            this._legNameLabel.Location = new Point(8, 138);
            this._legNameLabel.Name = "_legNameLabel";
            this._legNameLabel.Size = new Size(116, 18);
            this._legNameLabel.TabIndex = 3;
            this._legNameLabel.Text = "Диаметр ножки d:";
            this._legNameLabel.TextAlign =
                ContentAlignment.MiddleRight;

            this._legTextBox.Location = new Point(12, 136);
            this._legTextBox.Name = "_legTextBox";
            this._legTextBox.Size = new Size(128, 22);
            this._legTextBox.TabIndex = 3;

            this._legLimitLabel.AutoSize = true;
            this._legLimitLabel.Location = new Point(10, 140);
            this._legLimitLabel.Name = "_legLimitLabel";
            this._legLimitLabel.TabIndex = 3;
            this._legLimitLabel.Text = "";

            this._thicknessNameLabel.Location = new Point(8, 169);
            this._thicknessNameLabel.Name = "_thicknessNameLabel";
            this._thicknessNameLabel.Size = new Size(116, 18);
            this._thicknessNameLabel.TabIndex = 4;
            this._thicknessNameLabel.Text = "Толщина сиденья t:";
            this._thicknessNameLabel.TextAlign =
                ContentAlignment.MiddleRight;

            this._thicknessTextBox.Location = new Point(12, 167);
            this._thicknessTextBox.Name = "_thicknessTextBox";
            this._thicknessTextBox.Size = new Size(128, 22);
            this._thicknessTextBox.TabIndex = 4;

            this._thicknessLimitLabel.AutoSize = true;
            this._thicknessLimitLabel.Location = new Point(10, 171);
            this._thicknessLimitLabel.Name =
                "_thicknessLimitLabel";
            this._thicknessLimitLabel.TabIndex = 4;
            this._thicknessLimitLabel.Text = "";

            this._stretcherHeightNameLabel.Location =
                new Point(8, 200);
            this._stretcherHeightNameLabel.Name =
                "_stretcherHeightNameLabel";
            this._stretcherHeightNameLabel.Size =
                new Size(116, 18);
            this._stretcherHeightNameLabel.TabIndex = 5;
            this._stretcherHeightNameLabel.Text =
                "Высота царги Hc:";
            this._stretcherHeightNameLabel.TextAlign =
                ContentAlignment.MiddleRight;

            this._stretcherHeightTextBox.Location =
                new Point(12, 198);
            this._stretcherHeightTextBox.Name =
                "_stretcherHeightTextBox";
            this._stretcherHeightTextBox.Size =
                new Size(128, 22);
            this._stretcherHeightTextBox.TabIndex = 5;

            this._stretcherHeightLimitLabel.AutoSize = true;
            this._stretcherHeightLimitLabel.Location =
                new Point(10, 202);
            this._stretcherHeightLimitLabel.Name =
                "_stretcherHeightLimitLabel";
            this._stretcherHeightLimitLabel.TabIndex = 5;
            this._stretcherHeightLimitLabel.Text = "";

            this._stretcherThicknessNameLabel.Location =
                new Point(8, 231);
            this._stretcherThicknessNameLabel.Name =
                "_stretcherThicknessNameLabel";
            this._stretcherThicknessNameLabel.Size =
                new Size(116, 18);
            this._stretcherThicknessNameLabel.TabIndex = 6;
            this._stretcherThicknessNameLabel.Text =
                "Толщина царги tc:";
            this._stretcherThicknessNameLabel.TextAlign =
                ContentAlignment.MiddleRight;

            this._stretcherThicknessTextBox.Location =
                new Point(12, 229);
            this._stretcherThicknessTextBox.Name =
                "_stretcherThicknessTextBox";
            this._stretcherThicknessTextBox.Size =
                new Size(128, 22);
            this._stretcherThicknessTextBox.TabIndex = 6;

            this._stretcherThicknessLimitLabel.AutoSize = true;
            this._stretcherThicknessLimitLabel.Location =
                new Point(10, 233);
            this._stretcherThicknessLimitLabel.Name =
                "_stretcherThicknessLimitLabel";
            this._stretcherThicknessLimitLabel.TabIndex = 6;
            this._stretcherThicknessLimitLabel.Text = "";

            this._roundSectionRadioButton.AutoSize = true;
            this._roundSectionRadioButton.Checked = true;
            this._roundSectionRadioButton.Location =
                new Point(16, 36);
            this._roundSectionRadioButton.Name =
                "_roundSectionRadioButton";
            this._roundSectionRadioButton.TabIndex = 0;
            this._roundSectionRadioButton.TabStop = true;
            this._roundSectionRadioButton.Text = "Круглые";
            this._roundSectionRadioButton.UseVisualStyleBackColor =
                true;

            this._squareSectionRadioButton.AutoSize = true;
            this._squareSectionRadioButton.Location =
                new Point(116, 36);
            this._squareSectionRadioButton.Name =
                "_squareSectionRadioButton";
            this._squareSectionRadioButton.TabIndex = 1;
            this._squareSectionRadioButton.Text = "Квадратные";
            this._squareSectionRadioButton.UseVisualStyleBackColor =
                true;

            this._addStretchersCheckBox.AutoSize = true;
            this._addStretchersCheckBox.Location =
                new Point(16, 44);
            this._addStretchersCheckBox.Name =
                "_addStretchersCheckBox";
            this._addStretchersCheckBox.TabIndex = 0;
            this._addStretchersCheckBox.Text = "Добавить царги";
            this._addStretchersCheckBox.UseVisualStyleBackColor =
                true;

            this._stretchersHintLabel.ForeColor =
                SystemColors.GrayText;
            this._stretchersHintLabel.Location =
                new Point(16, 74);
            this._stretchersHintLabel.Name = "_stretchersHintLabel";
            this._stretchersHintLabel.Size = new Size(192, 56);
            this._stretchersHintLabel.TabIndex = 1;
            this._stretchersHintLabel.Text =
                "Четыре горизонтальные перемычки под "
                + "сиденьем между соседними ножками.";

            this._namesGroupBox.Controls.Add(this._heightNameLabel);
            this._namesGroupBox.Controls.Add(this._widthNameLabel);
            this._namesGroupBox.Controls.Add(this._depthNameLabel);
            this._namesGroupBox.Controls.Add(this._legNameLabel);
            this._namesGroupBox.Controls.Add(
                this._thicknessNameLabel);
            this._namesGroupBox.Controls.Add(
                this._stretcherHeightNameLabel);
            this._namesGroupBox.Controls.Add(
                this._stretcherThicknessNameLabel);
            this._inputsGroupBox.Controls.Add(this._heightTextBox);
            this._inputsGroupBox.Controls.Add(this._widthTextBox);
            this._inputsGroupBox.Controls.Add(this._depthTextBox);
            this._inputsGroupBox.Controls.Add(this._legTextBox);
            this._inputsGroupBox.Controls.Add(this._thicknessTextBox);
            this._inputsGroupBox.Controls.Add(
                this._stretcherHeightTextBox);
            this._inputsGroupBox.Controls.Add(
                this._stretcherThicknessTextBox);
            this._limitsGroupBox.Controls.Add(this._heightLimitLabel);
            this._limitsGroupBox.Controls.Add(this._widthLimitLabel);
            this._limitsGroupBox.Controls.Add(this._depthLimitLabel);
            this._limitsGroupBox.Controls.Add(this._legLimitLabel);
            this._limitsGroupBox.Controls.Add(
                this._thicknessLimitLabel);
            this._limitsGroupBox.Controls.Add(
                this._stretcherHeightLimitLabel);
            this._limitsGroupBox.Controls.Add(
                this._stretcherThicknessLimitLabel);
            this._sectionGroupBox.Controls.Add(
                this._roundSectionRadioButton);
            this._sectionGroupBox.Controls.Add(
                this._squareSectionRadioButton);
            this._stretchersGroupBox.Controls.Add(
                this._addStretchersCheckBox);
            this._stretchersGroupBox.Controls.Add(
                this._stretchersHintLabel);

            this._namesGroupBox.Location = new Point(14, 12);
            this._namesGroupBox.Name = "_namesGroupBox";
            this._namesGroupBox.Size = new Size(132, 266);
            this._namesGroupBox.TabIndex = 0;
            this._namesGroupBox.TabStop = false;
            this._namesGroupBox.Text = "Название параметров";

            this._inputsGroupBox.Location = new Point(156, 12);
            this._inputsGroupBox.Name = "_inputsGroupBox";
            this._inputsGroupBox.Size = new Size(152, 266);
            this._inputsGroupBox.TabIndex = 1;
            this._inputsGroupBox.TabStop = false;
            this._inputsGroupBox.Text =
                "Поля для ввода значений параметров";

            this._limitsGroupBox.Location = new Point(318, 12);
            this._limitsGroupBox.Name = "_limitsGroupBox";
            this._limitsGroupBox.Size = new Size(184, 266);
            this._limitsGroupBox.TabIndex = 2;
            this._limitsGroupBox.TabStop = false;
            this._limitsGroupBox.Text = "Ограничения параметров";

            this._sectionGroupBox.Location = new Point(512, 12);
            this._sectionGroupBox.Name = "_sectionGroupBox";
            this._sectionGroupBox.Size = new Size(224, 80);
            this._sectionGroupBox.TabIndex = 3;
            this._sectionGroupBox.TabStop = false;
            this._sectionGroupBox.Text = "Форма сечения ножек";

            this._stretchersGroupBox.Location = new Point(512, 102);
            this._stretchersGroupBox.Name = "_stretchersGroupBox";
            this._stretchersGroupBox.Size = new Size(224, 176);
            this._stretchersGroupBox.TabIndex = 4;
            this._stretchersGroupBox.TabStop = false;
            this._stretchersGroupBox.Text = "Царги";

            this._buildButton.Location = new Point(303, 290);
            this._buildButton.Name = "_buildButton";
            this._buildButton.Size = new Size(144, 36);
            this._buildButton.TabIndex = 5;
            this._buildButton.Text = "Построить";
            this._buildButton.UseVisualStyleBackColor = true;
            this._buildButton.Click +=
                new System.EventHandler(this.BuildButton_Click);

            this._statusStrip.Items.AddRange(
                new ToolStripItem[] {
                    this._statusLabel });
            this._statusStrip.Location = new Point(0, 338);
            this._statusStrip.Name = "_statusStrip";
            this._statusStrip.Size = new Size(750, 22);
            this._statusStrip.SizingGrip = false;
            this._statusStrip.TabIndex = 6;
            this._statusStrip.Text = "Строка состояния";

            this._statusLabel.Name = "_statusLabel";
            this._statusLabel.Size = new Size(126, 17);
            this._statusLabel.Spring = true;
            this._statusLabel.Text = "Готово к построению";
            this._statusLabel.TextAlign = ContentAlignment.MiddleLeft;

            this.ClientSize = new Size(750, 360);
            this.Controls.Add(this._namesGroupBox);
            this.Controls.Add(this._inputsGroupBox);
            this.Controls.Add(this._limitsGroupBox);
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

            this._namesGroupBox.ResumeLayout(false);
            this._namesGroupBox.PerformLayout();
            this._inputsGroupBox.ResumeLayout(false);
            this._inputsGroupBox.PerformLayout();
            this._limitsGroupBox.ResumeLayout(false);
            this._limitsGroupBox.PerformLayout();
            this._sectionGroupBox.ResumeLayout(false);
            this._sectionGroupBox.PerformLayout();
            this._stretchersGroupBox.ResumeLayout(false);
            this._stretchersGroupBox.PerformLayout();
            this._statusStrip.ResumeLayout(false);
            this._statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
