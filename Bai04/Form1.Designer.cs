namespace Bai04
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
            this.comboBoxFont = new System.Windows.Forms.ComboBox();
            this.comboBoxSize = new System.Windows.Forms.ComboBox();
            this.buttonChooseColor = new System.Windows.Forms.Button();
            this.groupBoxAlignText = new System.Windows.Forms.GroupBox();
            this.radioButtonRightAlign = new System.Windows.Forms.RadioButton();
            this.radioButtonCenterAlign = new System.Windows.Forms.RadioButton();
            this.radioButtonLeftAlign = new System.Windows.Forms.RadioButton();
            this.labelColor = new System.Windows.Forms.Label();
            this.labelSize = new System.Windows.Forms.Label();
            this.labelFont = new System.Windows.Forms.Label();
            this.checkBoxUnderline = new System.Windows.Forms.CheckBox();
            this.checkBoxItalic = new System.Windows.Forms.CheckBox();
            this.checkBoxBold = new System.Windows.Forms.CheckBox();
            this.panelShowFont = new System.Windows.Forms.Panel();
            this.groupBoxAlignText.SuspendLayout();
            this.SuspendLayout();
            // 
            // comboBoxFont
            // 
            this.comboBoxFont.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxFont.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxFont.FormattingEnabled = true;
            this.comboBoxFont.Location = new System.Drawing.Point(89, 33);
            this.comboBoxFont.Name = "comboBoxFont";
            this.comboBoxFont.Size = new System.Drawing.Size(196, 24);
            this.comboBoxFont.TabIndex = 17;
            this.comboBoxFont.SelectedIndexChanged += new System.EventHandler(this.comboBoxFont_SelectedIndexChanged);
            // 
            // comboBoxSize
            // 
            this.comboBoxSize.FormattingEnabled = true;
            this.comboBoxSize.Items.AddRange(new object[] {
            "8",
            "9",
            "10",
            "11",
            "12",
            "14",
            "16",
            "18",
            "20",
            "22",
            "24",
            "26",
            "28",
            "36",
            "48",
            "72"});
            this.comboBoxSize.Location = new System.Drawing.Point(421, 35);
            this.comboBoxSize.Name = "comboBoxSize";
            this.comboBoxSize.Size = new System.Drawing.Size(63, 21);
            this.comboBoxSize.TabIndex = 16;
            this.comboBoxSize.Text = "8";
            this.comboBoxSize.SelectedIndexChanged += new System.EventHandler(this.comboBoxSize_SelectedIndexChanged);
            this.comboBoxSize.TextChanged += new System.EventHandler(this.comboBoxSize_TextChanged);
            // 
            // buttonChooseColor
            // 
            this.buttonChooseColor.Location = new System.Drawing.Point(421, 99);
            this.buttonChooseColor.Name = "buttonChooseColor";
            this.buttonChooseColor.Size = new System.Drawing.Size(43, 28);
            this.buttonChooseColor.TabIndex = 13;
            this.buttonChooseColor.UseVisualStyleBackColor = true;
            this.buttonChooseColor.Click += new System.EventHandler(this.buttonChooseColor_Click);
            // 
            // groupBoxAlignText
            // 
            this.groupBoxAlignText.Controls.Add(this.radioButtonRightAlign);
            this.groupBoxAlignText.Controls.Add(this.radioButtonCenterAlign);
            this.groupBoxAlignText.Controls.Add(this.radioButtonLeftAlign);
            this.groupBoxAlignText.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxAlignText.Location = new System.Drawing.Point(45, 170);
            this.groupBoxAlignText.Name = "groupBoxAlignText";
            this.groupBoxAlignText.Size = new System.Drawing.Size(200, 133);
            this.groupBoxAlignText.TabIndex = 15;
            this.groupBoxAlignText.TabStop = false;
            this.groupBoxAlignText.Text = "Align Text";
            // 
            // radioButtonRightAlign
            // 
            this.radioButtonRightAlign.AutoSize = true;
            this.radioButtonRightAlign.Location = new System.Drawing.Point(26, 92);
            this.radioButtonRightAlign.Name = "radioButtonRightAlign";
            this.radioButtonRightAlign.Size = new System.Drawing.Size(56, 20);
            this.radioButtonRightAlign.TabIndex = 2;
            this.radioButtonRightAlign.TabStop = true;
            this.radioButtonRightAlign.Text = "Right";
            this.radioButtonRightAlign.UseVisualStyleBackColor = true;
            // 
            // radioButtonCenterAlign
            // 
            this.radioButtonCenterAlign.AutoSize = true;
            this.radioButtonCenterAlign.Location = new System.Drawing.Point(26, 66);
            this.radioButtonCenterAlign.Name = "radioButtonCenterAlign";
            this.radioButtonCenterAlign.Size = new System.Drawing.Size(64, 20);
            this.radioButtonCenterAlign.TabIndex = 1;
            this.radioButtonCenterAlign.TabStop = true;
            this.radioButtonCenterAlign.Text = "Center";
            this.radioButtonCenterAlign.UseVisualStyleBackColor = true;
            this.radioButtonCenterAlign.CheckedChanged += new System.EventHandler(this.radioButtonCenterAlign_CheckedChanged);
            // 
            // radioButtonLeftAlign
            // 
            this.radioButtonLeftAlign.AutoSize = true;
            this.radioButtonLeftAlign.Location = new System.Drawing.Point(26, 40);
            this.radioButtonLeftAlign.Name = "radioButtonLeftAlign";
            this.radioButtonLeftAlign.Size = new System.Drawing.Size(46, 20);
            this.radioButtonLeftAlign.TabIndex = 0;
            this.radioButtonLeftAlign.TabStop = true;
            this.radioButtonLeftAlign.Text = "Left";
            this.radioButtonLeftAlign.UseVisualStyleBackColor = true;
            this.radioButtonLeftAlign.CheckedChanged += new System.EventHandler(this.radioButtonLeftAlign_CheckedChanged);
            // 
            // labelColor
            // 
            this.labelColor.AutoSize = true;
            this.labelColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelColor.Location = new System.Drawing.Point(344, 99);
            this.labelColor.Name = "labelColor";
            this.labelColor.Size = new System.Drawing.Size(63, 25);
            this.labelColor.TabIndex = 14;
            this.labelColor.Text = "Color";
            // 
            // labelSize
            // 
            this.labelSize.AutoSize = true;
            this.labelSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSize.Location = new System.Drawing.Point(344, 31);
            this.labelSize.Name = "labelSize";
            this.labelSize.Size = new System.Drawing.Size(54, 25);
            this.labelSize.TabIndex = 12;
            this.labelSize.Text = "Size";
            // 
            // labelFont
            // 
            this.labelFont.AutoSize = true;
            this.labelFont.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelFont.Location = new System.Drawing.Point(28, 31);
            this.labelFont.Name = "labelFont";
            this.labelFont.Size = new System.Drawing.Size(55, 25);
            this.labelFont.TabIndex = 11;
            this.labelFont.Text = "Font";
            // 
            // checkBoxUnderline
            // 
            this.checkBoxUnderline.AutoSize = true;
            this.checkBoxUnderline.Image = global::Bai04.Properties.Resources.UnderlineIcon;
            this.checkBoxUnderline.Location = new System.Drawing.Point(142, 83);
            this.checkBoxUnderline.Name = "checkBoxUnderline";
            this.checkBoxUnderline.Size = new System.Drawing.Size(79, 64);
            this.checkBoxUnderline.TabIndex = 21;
            this.checkBoxUnderline.UseVisualStyleBackColor = true;
            this.checkBoxUnderline.CheckedChanged += new System.EventHandler(this.checkBoxUnderline_CheckedChanged);
            // 
            // checkBoxItalic
            // 
            this.checkBoxItalic.AutoSize = true;
            this.checkBoxItalic.Image = global::Bai04.Properties.Resources.ItalicIcon;
            this.checkBoxItalic.Location = new System.Drawing.Point(89, 99);
            this.checkBoxItalic.Name = "checkBoxItalic";
            this.checkBoxItalic.Size = new System.Drawing.Size(47, 32);
            this.checkBoxItalic.TabIndex = 20;
            this.checkBoxItalic.UseVisualStyleBackColor = true;
            this.checkBoxItalic.CheckedChanged += new System.EventHandler(this.checkBoxItalic_CheckedChanged);
            // 
            // checkBoxBold
            // 
            this.checkBoxBold.AutoSize = true;
            this.checkBoxBold.Image = global::Bai04.Properties.Resources.BoldIcon;
            this.checkBoxBold.Location = new System.Drawing.Point(33, 99);
            this.checkBoxBold.Name = "checkBoxBold";
            this.checkBoxBold.Size = new System.Drawing.Size(47, 32);
            this.checkBoxBold.TabIndex = 19;
            this.checkBoxBold.UseVisualStyleBackColor = true;
            this.checkBoxBold.CheckedChanged += new System.EventHandler(this.checkBoxBold_CheckedChanged);
            // 
            // panelShowFont
            // 
            this.panelShowFont.BackColor = System.Drawing.Color.White;
            this.panelShowFont.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panelShowFont.Location = new System.Drawing.Point(279, 200);
            this.panelShowFont.Name = "panelShowFont";
            this.panelShowFont.Size = new System.Drawing.Size(243, 82);
            this.panelShowFont.TabIndex = 22;
            this.panelShowFont.Paint += new System.Windows.Forms.PaintEventHandler(this.panelShowFont_Paint);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(559, 354);
            this.Controls.Add(this.panelShowFont);
            this.Controls.Add(this.checkBoxUnderline);
            this.Controls.Add(this.checkBoxItalic);
            this.Controls.Add(this.checkBoxBold);
            this.Controls.Add(this.comboBoxFont);
            this.Controls.Add(this.comboBoxSize);
            this.Controls.Add(this.buttonChooseColor);
            this.Controls.Add(this.groupBoxAlignText);
            this.Controls.Add(this.labelColor);
            this.Controls.Add(this.labelSize);
            this.Controls.Add(this.labelFont);
            this.Name = "Form1";
            this.Text = "Font";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBoxAlignText.ResumeLayout(false);
            this.groupBoxAlignText.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox checkBoxUnderline;
        private System.Windows.Forms.CheckBox checkBoxItalic;
        private System.Windows.Forms.CheckBox checkBoxBold;
        private System.Windows.Forms.ComboBox comboBoxFont;
        private System.Windows.Forms.ComboBox comboBoxSize;
        private System.Windows.Forms.Button buttonChooseColor;
        private System.Windows.Forms.GroupBox groupBoxAlignText;
        private System.Windows.Forms.RadioButton radioButtonRightAlign;
        private System.Windows.Forms.RadioButton radioButtonCenterAlign;
        private System.Windows.Forms.RadioButton radioButtonLeftAlign;
        private System.Windows.Forms.Label labelColor;
        private System.Windows.Forms.Label labelSize;
        private System.Windows.Forms.Label labelFont;
        private System.Windows.Forms.Panel panelShowFont;
    }
}

