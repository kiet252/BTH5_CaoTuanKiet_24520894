namespace Bai11
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelDrawArea = new System.Windows.Forms.Panel();
            this.panelTools = new System.Windows.Forms.Panel();
            this.groupBoxBrushes = new System.Windows.Forms.GroupBox();
            this.radioButtonLinearGradientBrush = new System.Windows.Forms.RadioButton();
            this.radioButtonTextureBrush = new System.Windows.Forms.RadioButton();
            this.radioButtonHatchBrush = new System.Windows.Forms.RadioButton();
            this.radioButtonSolidBrush = new System.Windows.Forms.RadioButton();
            this.groupBoxPen = new System.Windows.Forms.GroupBox();
            this.buttonColor = new System.Windows.Forms.Button();
            this.textBoxWidth = new System.Windows.Forms.TextBox();
            this.labelWidth = new System.Windows.Forms.Label();
            this.groupBoxShapes = new System.Windows.Forms.GroupBox();
            this.radioButtonEllipse = new System.Windows.Forms.RadioButton();
            this.radioButtonRectangle = new System.Windows.Forms.RadioButton();
            this.radioButtonLine = new System.Windows.Forms.RadioButton();
            this.panelTools.SuspendLayout();
            this.groupBoxBrushes.SuspendLayout();
            this.groupBoxPen.SuspendLayout();
            this.groupBoxShapes.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelDrawArea
            // 
            this.panelDrawArea.BackColor = System.Drawing.Color.White;
            this.panelDrawArea.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelDrawArea.Location = new System.Drawing.Point(304, 0);
            this.panelDrawArea.Name = "panelDrawArea";
            this.panelDrawArea.Size = new System.Drawing.Size(996, 665);
            this.panelDrawArea.TabIndex = 0;
            this.panelDrawArea.Paint += new System.Windows.Forms.PaintEventHandler(this.panelDrawArea_Paint);
            this.panelDrawArea.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelDrawArea_MouseDown);
            this.panelDrawArea.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panelDrawArea_MouseMove);
            this.panelDrawArea.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panelDrawArea_MouseUp);
            // 
            // panelTools
            // 
            this.panelTools.Controls.Add(this.groupBoxBrushes);
            this.panelTools.Controls.Add(this.groupBoxPen);
            this.panelTools.Controls.Add(this.groupBoxShapes);
            this.panelTools.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelTools.Location = new System.Drawing.Point(0, 0);
            this.panelTools.Name = "panelTools";
            this.panelTools.Size = new System.Drawing.Size(298, 665);
            this.panelTools.TabIndex = 1;
            // 
            // groupBoxBrushes
            // 
            this.groupBoxBrushes.Controls.Add(this.radioButtonLinearGradientBrush);
            this.groupBoxBrushes.Controls.Add(this.radioButtonTextureBrush);
            this.groupBoxBrushes.Controls.Add(this.radioButtonHatchBrush);
            this.groupBoxBrushes.Controls.Add(this.radioButtonSolidBrush);
            this.groupBoxBrushes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxBrushes.ForeColor = System.Drawing.Color.DodgerBlue;
            this.groupBoxBrushes.Location = new System.Drawing.Point(12, 362);
            this.groupBoxBrushes.Name = "groupBoxBrushes";
            this.groupBoxBrushes.Size = new System.Drawing.Size(257, 233);
            this.groupBoxBrushes.TabIndex = 2;
            this.groupBoxBrushes.TabStop = false;
            this.groupBoxBrushes.Text = "Brushes";
            // 
            // radioButtonLinearGradientBrush
            // 
            this.radioButtonLinearGradientBrush.AutoSize = true;
            this.radioButtonLinearGradientBrush.ForeColor = System.Drawing.Color.Black;
            this.radioButtonLinearGradientBrush.Location = new System.Drawing.Point(22, 151);
            this.radioButtonLinearGradientBrush.Name = "radioButtonLinearGradientBrush";
            this.radioButtonLinearGradientBrush.Size = new System.Drawing.Size(147, 20);
            this.radioButtonLinearGradientBrush.TabIndex = 6;
            this.radioButtonLinearGradientBrush.TabStop = true;
            this.radioButtonLinearGradientBrush.Text = "LinearGradientBrush";
            this.radioButtonLinearGradientBrush.UseVisualStyleBackColor = true;
            this.radioButtonLinearGradientBrush.CheckedChanged += new System.EventHandler(this.radioButtonLinearGradientBrush_CheckedChanged);
            // 
            // radioButtonTextureBrush
            // 
            this.radioButtonTextureBrush.AutoSize = true;
            this.radioButtonTextureBrush.ForeColor = System.Drawing.Color.Black;
            this.radioButtonTextureBrush.Location = new System.Drawing.Point(22, 114);
            this.radioButtonTextureBrush.Name = "radioButtonTextureBrush";
            this.radioButtonTextureBrush.Size = new System.Drawing.Size(104, 20);
            this.radioButtonTextureBrush.TabIndex = 5;
            this.radioButtonTextureBrush.TabStop = true;
            this.radioButtonTextureBrush.Text = "TextureBrush";
            this.radioButtonTextureBrush.UseVisualStyleBackColor = true;
            this.radioButtonTextureBrush.CheckedChanged += new System.EventHandler(this.radioButtonTextureBrush_CheckedChanged);
            // 
            // radioButtonHatchBrush
            // 
            this.radioButtonHatchBrush.AutoSize = true;
            this.radioButtonHatchBrush.ForeColor = System.Drawing.Color.Black;
            this.radioButtonHatchBrush.Location = new System.Drawing.Point(22, 76);
            this.radioButtonHatchBrush.Name = "radioButtonHatchBrush";
            this.radioButtonHatchBrush.Size = new System.Drawing.Size(94, 20);
            this.radioButtonHatchBrush.TabIndex = 4;
            this.radioButtonHatchBrush.TabStop = true;
            this.radioButtonHatchBrush.Text = "HatchBrush";
            this.radioButtonHatchBrush.UseVisualStyleBackColor = true;
            this.radioButtonHatchBrush.CheckedChanged += new System.EventHandler(this.radioButtonHatchBrush_CheckedChanged);
            // 
            // radioButtonSolidBrush
            // 
            this.radioButtonSolidBrush.AutoSize = true;
            this.radioButtonSolidBrush.ForeColor = System.Drawing.Color.Black;
            this.radioButtonSolidBrush.Location = new System.Drawing.Point(22, 38);
            this.radioButtonSolidBrush.Name = "radioButtonSolidBrush";
            this.radioButtonSolidBrush.Size = new System.Drawing.Size(90, 20);
            this.radioButtonSolidBrush.TabIndex = 3;
            this.radioButtonSolidBrush.TabStop = true;
            this.radioButtonSolidBrush.Text = "SolidBrush";
            this.radioButtonSolidBrush.UseVisualStyleBackColor = true;
            this.radioButtonSolidBrush.CheckedChanged += new System.EventHandler(this.radioButtonSolidBrush_CheckedChanged);
            // 
            // groupBoxPen
            // 
            this.groupBoxPen.Controls.Add(this.buttonColor);
            this.groupBoxPen.Controls.Add(this.textBoxWidth);
            this.groupBoxPen.Controls.Add(this.labelWidth);
            this.groupBoxPen.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxPen.ForeColor = System.Drawing.Color.DodgerBlue;
            this.groupBoxPen.Location = new System.Drawing.Point(12, 194);
            this.groupBoxPen.Name = "groupBoxPen";
            this.groupBoxPen.Size = new System.Drawing.Size(257, 136);
            this.groupBoxPen.TabIndex = 1;
            this.groupBoxPen.TabStop = false;
            this.groupBoxPen.Text = "Pen";
            // 
            // buttonColor
            // 
            this.buttonColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonColor.ForeColor = System.Drawing.Color.Black;
            this.buttonColor.Location = new System.Drawing.Point(45, 73);
            this.buttonColor.Name = "buttonColor";
            this.buttonColor.Size = new System.Drawing.Size(142, 34);
            this.buttonColor.TabIndex = 2;
            this.buttonColor.Text = "Color...";
            this.buttonColor.UseVisualStyleBackColor = true;
            this.buttonColor.Click += new System.EventHandler(this.buttonColor_Click);
            // 
            // textBoxWidth
            // 
            this.textBoxWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxWidth.Location = new System.Drawing.Point(71, 16);
            this.textBoxWidth.Name = "textBoxWidth";
            this.textBoxWidth.Size = new System.Drawing.Size(87, 26);
            this.textBoxWidth.TabIndex = 1;
            this.textBoxWidth.TextChanged += new System.EventHandler(this.textBoxWidth_TextChanged);
            // 
            // labelWidth
            // 
            this.labelWidth.AutoSize = true;
            this.labelWidth.ForeColor = System.Drawing.Color.Black;
            this.labelWidth.Location = new System.Drawing.Point(7, 22);
            this.labelWidth.Name = "labelWidth";
            this.labelWidth.Size = new System.Drawing.Size(41, 16);
            this.labelWidth.TabIndex = 0;
            this.labelWidth.Text = "Width";
            // 
            // groupBoxShapes
            // 
            this.groupBoxShapes.Controls.Add(this.radioButtonEllipse);
            this.groupBoxShapes.Controls.Add(this.radioButtonRectangle);
            this.groupBoxShapes.Controls.Add(this.radioButtonLine);
            this.groupBoxShapes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxShapes.ForeColor = System.Drawing.Color.DodgerBlue;
            this.groupBoxShapes.Location = new System.Drawing.Point(12, 25);
            this.groupBoxShapes.Name = "groupBoxShapes";
            this.groupBoxShapes.Size = new System.Drawing.Size(257, 136);
            this.groupBoxShapes.TabIndex = 0;
            this.groupBoxShapes.TabStop = false;
            this.groupBoxShapes.Text = "Shapes";
            // 
            // radioButtonEllipse
            // 
            this.radioButtonEllipse.AutoSize = true;
            this.radioButtonEllipse.ForeColor = System.Drawing.Color.Black;
            this.radioButtonEllipse.Location = new System.Drawing.Point(6, 85);
            this.radioButtonEllipse.Name = "radioButtonEllipse";
            this.radioButtonEllipse.Size = new System.Drawing.Size(66, 20);
            this.radioButtonEllipse.TabIndex = 2;
            this.radioButtonEllipse.TabStop = true;
            this.radioButtonEllipse.Text = "Ellipse";
            this.radioButtonEllipse.UseVisualStyleBackColor = true;
            this.radioButtonEllipse.CheckedChanged += new System.EventHandler(this.radioButtonEllipse_CheckedChanged);
            // 
            // radioButtonRectangle
            // 
            this.radioButtonRectangle.AutoSize = true;
            this.radioButtonRectangle.ForeColor = System.Drawing.Color.Black;
            this.radioButtonRectangle.Location = new System.Drawing.Point(6, 59);
            this.radioButtonRectangle.Name = "radioButtonRectangle";
            this.radioButtonRectangle.Size = new System.Drawing.Size(87, 20);
            this.radioButtonRectangle.TabIndex = 1;
            this.radioButtonRectangle.TabStop = true;
            this.radioButtonRectangle.Text = "Rectangle";
            this.radioButtonRectangle.UseVisualStyleBackColor = true;
            this.radioButtonRectangle.CheckedChanged += new System.EventHandler(this.radioButtonRectangle_CheckedChanged);
            // 
            // radioButtonLine
            // 
            this.radioButtonLine.AutoSize = true;
            this.radioButtonLine.ForeColor = System.Drawing.Color.Black;
            this.radioButtonLine.Location = new System.Drawing.Point(6, 33);
            this.radioButtonLine.Name = "radioButtonLine";
            this.radioButtonLine.Size = new System.Drawing.Size(50, 20);
            this.radioButtonLine.TabIndex = 0;
            this.radioButtonLine.TabStop = true;
            this.radioButtonLine.Text = "Line";
            this.radioButtonLine.UseVisualStyleBackColor = true;
            this.radioButtonLine.CheckedChanged += new System.EventHandler(this.radioButtonLine_CheckedChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1300, 665);
            this.Controls.Add(this.panelTools);
            this.Controls.Add(this.panelDrawArea);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Bai Thi";
            this.panelTools.ResumeLayout(false);
            this.groupBoxBrushes.ResumeLayout(false);
            this.groupBoxBrushes.PerformLayout();
            this.groupBoxPen.ResumeLayout(false);
            this.groupBoxPen.PerformLayout();
            this.groupBoxShapes.ResumeLayout(false);
            this.groupBoxShapes.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelDrawArea;
        private System.Windows.Forms.Panel panelTools;
        private System.Windows.Forms.GroupBox groupBoxBrushes;
        private System.Windows.Forms.GroupBox groupBoxPen;
        private System.Windows.Forms.GroupBox groupBoxShapes;
        private System.Windows.Forms.RadioButton radioButtonSolidBrush;
        private System.Windows.Forms.Button buttonColor;
        private System.Windows.Forms.TextBox textBoxWidth;
        private System.Windows.Forms.Label labelWidth;
        private System.Windows.Forms.RadioButton radioButtonEllipse;
        private System.Windows.Forms.RadioButton radioButtonRectangle;
        private System.Windows.Forms.RadioButton radioButtonLine;
        private System.Windows.Forms.RadioButton radioButtonLinearGradientBrush;
        private System.Windows.Forms.RadioButton radioButtonTextureBrush;
        private System.Windows.Forms.RadioButton radioButtonHatchBrush;
    }
}

