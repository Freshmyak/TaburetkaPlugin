namespace StoolPlugin
{
    using System.Drawing;
    using System.Windows.Forms;

    /// <summary>
    /// Описание компонентов формы MainForm.
    /// </summary>
    public partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private GroupBox _namesGroupBox;
        private GroupBox _inputsGroupBox;
        private GroupBox _limitsGroupBox;
        private PictureBox _drawingPictureBox;
        private Label _heightNameLabel;
        private Label _widthNameLabel;
        private Label _depthNameLabel;
        private Label _diameterNameLabel;
        private Label _thicknessNameLabel;
        private Label _heightLimitLabel;
        private Label _widthLimitLabel;
        private Label _depthLimitLabel;
        private Label _diameterLimitLabel;
        private Label _thicknessLimitLabel;
        private TextBox _heightTextBox;
        private TextBox _widthTextBox;
        private TextBox _depthTextBox;
        private TextBox _diameterTextBox;
        private TextBox _thicknessTextBox;
        private Button _buildButton;
        private StatusStrip _statusStrip;
        private ToolStripStatusLabel _statusLabel;

        /// <summary>
        /// Освобождает используемые ресурсы формы.
        /// </summary>
        /// <param name="disposing">True для освобождения управляемых ресурсов.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this._namesGroupBox = new System.Windows.Forms.GroupBox();
            this._heightNameLabel = new System.Windows.Forms.Label();
            this._widthNameLabel = new System.Windows.Forms.Label();
            this._depthNameLabel = new System.Windows.Forms.Label();
            this._diameterNameLabel = new System.Windows.Forms.Label();
            this._thicknessNameLabel = new System.Windows.Forms.Label();
            this._inputsGroupBox = new System.Windows.Forms.GroupBox();
            this._heightTextBox = new System.Windows.Forms.TextBox();
            this._widthTextBox = new System.Windows.Forms.TextBox();
            this._depthTextBox = new System.Windows.Forms.TextBox();
            this._diameterTextBox = new System.Windows.Forms.TextBox();
            this._thicknessTextBox = new System.Windows.Forms.TextBox();
            this._limitsGroupBox = new System.Windows.Forms.GroupBox();
            this._heightLimitLabel = new System.Windows.Forms.Label();
            this._widthLimitLabel = new System.Windows.Forms.Label();
            this._depthLimitLabel = new System.Windows.Forms.Label();
            this._diameterLimitLabel = new System.Windows.Forms.Label();
            this._thicknessLimitLabel = new System.Windows.Forms.Label();
            this._buildButton = new System.Windows.Forms.Button();
            this._statusStrip = new System.Windows.Forms.StatusStrip();
            this._statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this._drawingPictureBox = new System.Windows.Forms.PictureBox();
            this._namesGroupBox.SuspendLayout();
            this._inputsGroupBox.SuspendLayout();
            this._limitsGroupBox.SuspendLayout();
            this._statusStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._drawingPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // _namesGroupBox
            // 
            this._namesGroupBox.Controls.Add(this._heightNameLabel);
            this._namesGroupBox.Controls.Add(this._widthNameLabel);
            this._namesGroupBox.Controls.Add(this._depthNameLabel);
            this._namesGroupBox.Controls.Add(this._diameterNameLabel);
            this._namesGroupBox.Controls.Add(this._thicknessNameLabel);
            this._namesGroupBox.Location = new System.Drawing.Point(12, 12);
            this._namesGroupBox.Name = "_namesGroupBox";
            this._namesGroupBox.Size = new System.Drawing.Size(210, 225);
            this._namesGroupBox.TabIndex = 0;
            this._namesGroupBox.TabStop = false;
            this._namesGroupBox.Text = "Название параметров:";
            // 
            // _heightNameLabel
            // 
            this._heightNameLabel.Location = new System.Drawing.Point(8, 46);
            this._heightNameLabel.Name = "_heightNameLabel";
            this._heightNameLabel.Size = new System.Drawing.Size(192, 23);
            this._heightNameLabel.TabIndex = 0;
            this._heightNameLabel.Text = "Высота табуретки H:";
            this._heightNameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // _widthNameLabel
            // 
            this._widthNameLabel.Location = new System.Drawing.Point(8, 80);
            this._widthNameLabel.Name = "_widthNameLabel";
            this._widthNameLabel.Size = new System.Drawing.Size(192, 23);
            this._widthNameLabel.TabIndex = 1;
            this._widthNameLabel.Text = "Ширина сиденья W:";
            this._widthNameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // _depthNameLabel
            // 
            this._depthNameLabel.Location = new System.Drawing.Point(8, 114);
            this._depthNameLabel.Name = "_depthNameLabel";
            this._depthNameLabel.Size = new System.Drawing.Size(192, 23);
            this._depthNameLabel.TabIndex = 2;
            this._depthNameLabel.Text = "Глубина сиденья D:";
            this._depthNameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // _diameterNameLabel
            // 
            this._diameterNameLabel.Location = new System.Drawing.Point(8, 148);
            this._diameterNameLabel.Name = "_diameterNameLabel";
            this._diameterNameLabel.Size = new System.Drawing.Size(192, 23);
            this._diameterNameLabel.TabIndex = 3;
            this._diameterNameLabel.Text = "Диаметр ножки d:";
            this._diameterNameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // _thicknessNameLabel
            // 
            this._thicknessNameLabel.Location = new System.Drawing.Point(8, 182);
            this._thicknessNameLabel.Name = "_thicknessNameLabel";
            this._thicknessNameLabel.Size = new System.Drawing.Size(192, 23);
            this._thicknessNameLabel.TabIndex = 4;
            this._thicknessNameLabel.Text = "Толщина сиденья t:";
            this._thicknessNameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // _inputsGroupBox
            // 
            this._inputsGroupBox.Controls.Add(this._heightTextBox);
            this._inputsGroupBox.Controls.Add(this._widthTextBox);
            this._inputsGroupBox.Controls.Add(this._depthTextBox);
            this._inputsGroupBox.Controls.Add(this._diameterTextBox);
            this._inputsGroupBox.Controls.Add(this._thicknessTextBox);
            this._inputsGroupBox.Location = new System.Drawing.Point(228, 12);
            this._inputsGroupBox.Name = "_inputsGroupBox";
            this._inputsGroupBox.Size = new System.Drawing.Size(155, 225);
            this._inputsGroupBox.TabIndex = 1;
            this._inputsGroupBox.TabStop = false;
            this._inputsGroupBox.Text = "Поля для ввода значений:";
            // 
            // _heightTextBox
            // 
            this._heightTextBox.Location = new System.Drawing.Point(18, 46);
            this._heightTextBox.Name = "_heightTextBox";
            this._heightTextBox.Size = new System.Drawing.Size(118, 20);
            this._heightTextBox.TabIndex = 0;
            // 
            // _widthTextBox
            // 
            this._widthTextBox.Location = new System.Drawing.Point(18, 80);
            this._widthTextBox.Name = "_widthTextBox";
            this._widthTextBox.Size = new System.Drawing.Size(118, 20);
            this._widthTextBox.TabIndex = 1;
            // 
            // _depthTextBox
            // 
            this._depthTextBox.Location = new System.Drawing.Point(18, 114);
            this._depthTextBox.Name = "_depthTextBox";
            this._depthTextBox.Size = new System.Drawing.Size(118, 20);
            this._depthTextBox.TabIndex = 2;
            // 
            // _diameterTextBox
            // 
            this._diameterTextBox.Location = new System.Drawing.Point(18, 148);
            this._diameterTextBox.Name = "_diameterTextBox";
            this._diameterTextBox.Size = new System.Drawing.Size(118, 20);
            this._diameterTextBox.TabIndex = 3;
            // 
            // _thicknessTextBox
            // 
            this._thicknessTextBox.Location = new System.Drawing.Point(18, 182);
            this._thicknessTextBox.Name = "_thicknessTextBox";
            this._thicknessTextBox.Size = new System.Drawing.Size(118, 20);
            this._thicknessTextBox.TabIndex = 4;
            // 
            // _limitsGroupBox
            // 
            this._limitsGroupBox.Controls.Add(this._heightLimitLabel);
            this._limitsGroupBox.Controls.Add(this._widthLimitLabel);
            this._limitsGroupBox.Controls.Add(this._depthLimitLabel);
            this._limitsGroupBox.Controls.Add(this._diameterLimitLabel);
            this._limitsGroupBox.Controls.Add(this._thicknessLimitLabel);
            this._limitsGroupBox.Location = new System.Drawing.Point(389, 12);
            this._limitsGroupBox.Name = "_limitsGroupBox";
            this._limitsGroupBox.Size = new System.Drawing.Size(195, 225);
            this._limitsGroupBox.TabIndex = 2;
            this._limitsGroupBox.TabStop = false;
            this._limitsGroupBox.Text = "Ограничения параметров:";
            // 
            // _heightLimitLabel
            // 
            this._heightLimitLabel.Location = new System.Drawing.Point(10, 46);
            this._heightLimitLabel.Name = "_heightLimitLabel";
            this._heightLimitLabel.Size = new System.Drawing.Size(175, 23);
            this._heightLimitLabel.TabIndex = 0;
            this._heightLimitLabel.Text = "400–500 мм";
            this._heightLimitLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _widthLimitLabel
            // 
            this._widthLimitLabel.Location = new System.Drawing.Point(10, 80);
            this._widthLimitLabel.Name = "_widthLimitLabel";
            this._widthLimitLabel.Size = new System.Drawing.Size(175, 23);
            this._widthLimitLabel.TabIndex = 1;
            this._widthLimitLabel.Text = "350–450 мм";
            this._widthLimitLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _depthLimitLabel
            // 
            this._depthLimitLabel.Location = new System.Drawing.Point(10, 114);
            this._depthLimitLabel.Name = "_depthLimitLabel";
            this._depthLimitLabel.Size = new System.Drawing.Size(175, 23);
            this._depthLimitLabel.TabIndex = 2;
            this._depthLimitLabel.Text = "350–450 мм";
            this._depthLimitLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _diameterLimitLabel
            // 
            this._diameterLimitLabel.Location = new System.Drawing.Point(10, 148);
            this._diameterLimitLabel.Name = "_diameterLimitLabel";
            this._diameterLimitLabel.Size = new System.Drawing.Size(175, 23);
            this._diameterLimitLabel.TabIndex = 3;
            this._diameterLimitLabel.Text = "33,4–50 мм (>= H / 12)";
            this._diameterLimitLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _thicknessLimitLabel
            // 
            this._thicknessLimitLabel.Location = new System.Drawing.Point(10, 182);
            this._thicknessLimitLabel.Name = "_thicknessLimitLabel";
            this._thicknessLimitLabel.Size = new System.Drawing.Size(175, 23);
            this._thicknessLimitLabel.TabIndex = 4;
            this._thicknessLimitLabel.Text = "20–40 мм";
            this._thicknessLimitLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _buildButton
            // 
            this._buildButton.Location = new System.Drawing.Point(382, 250);
            this._buildButton.Name = "_buildButton";
            this._buildButton.Size = new System.Drawing.Size(130, 32);
            this._buildButton.TabIndex = 4;
            this._buildButton.Text = "Построить";
            this._buildButton.Click += new System.EventHandler(this.BuildButton_Click);
            // 
            // _statusStrip
            // 
            this._statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._statusLabel});
            this._statusStrip.Location = new System.Drawing.Point(0, 293);
            this._statusStrip.Name = "_statusStrip";
            this._statusStrip.Size = new System.Drawing.Size(896, 22);
            this._statusStrip.TabIndex = 5;
            // 
            // _statusLabel
            // 
            this._statusLabel.Name = "_statusLabel";
            this._statusLabel.Size = new System.Drawing.Size(126, 17);
            this._statusLabel.Text = "Готово к построению";
            // 
            // _drawingPictureBox
            // 
            this._drawingPictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._drawingPictureBox.Image = global::StoolPlugin.Properties.Resources.photo_2026_12_08_20_31_13;
            this._drawingPictureBox.Location = new System.Drawing.Point(592, 20);
            this._drawingPictureBox.Name = "_drawingPictureBox";
            this._drawingPictureBox.Size = new System.Drawing.Size(290, 217);
            this._drawingPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this._drawingPictureBox.TabIndex = 3;
            this._drawingPictureBox.TabStop = false;
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(896, 315);
            this.Controls.Add(this._namesGroupBox);
            this.Controls.Add(this._inputsGroupBox);
            this.Controls.Add(this._limitsGroupBox);
            this.Controls.Add(this._drawingPictureBox);
            this.Controls.Add(this._buildButton);
            this.Controls.Add(this._statusStrip);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Табуретка";
            this._namesGroupBox.ResumeLayout(false);
            this._inputsGroupBox.ResumeLayout(false);
            this._inputsGroupBox.PerformLayout();
            this._limitsGroupBox.ResumeLayout(false);
            this._statusStrip.ResumeLayout(false);
            this._statusStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._drawingPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
