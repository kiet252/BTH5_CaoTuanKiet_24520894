namespace Bai10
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
            this.comboBoxEndCap = new System.Windows.Forms.ComboBox();
            this.comboBoxStartCap = new System.Windows.Forms.ComboBox();
            this.comboBoxDashCap = new System.Windows.Forms.ComboBox();
            this.comboBoxLineJoin = new System.Windows.Forms.ComboBox();
            this.comboBoxWidth = new System.Windows.Forms.ComboBox();
            this.comboBoxDashStyle = new System.Windows.Forms.ComboBox();
            this.labelEndCap = new System.Windows.Forms.Label();
            this.labelStartCap = new System.Windows.Forms.Label();
            this.labelDashCap = new System.Windows.Forms.Label();
            this.labelLineJoin = new System.Windows.Forms.Label();
            this.labelWidth = new System.Windows.Forms.Label();
            this.labelDashStyle = new System.Windows.Forms.Label();
            this.panelTools.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelDrawArea
            // 
            this.panelDrawArea.BackColor = System.Drawing.Color.White;
            this.panelDrawArea.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelDrawArea.Location = new System.Drawing.Point(394, 0);
            this.panelDrawArea.Name = "panelDrawArea";
            this.panelDrawArea.Size = new System.Drawing.Size(474, 432);
            this.panelDrawArea.TabIndex = 0;
            this.panelDrawArea.Paint += new System.Windows.Forms.PaintEventHandler(this.panelDrawArea_Paint);
            this.panelDrawArea.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelDrawArea_MouseDown);
            this.panelDrawArea.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panelDrawArea_MouseMove);
            this.panelDrawArea.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panelDrawArea_MouseUp);
            // 
            // panelTools
            // 
            this.panelTools.Controls.Add(this.comboBoxEndCap);
            this.panelTools.Controls.Add(this.comboBoxStartCap);
            this.panelTools.Controls.Add(this.comboBoxDashCap);
            this.panelTools.Controls.Add(this.comboBoxLineJoin);
            this.panelTools.Controls.Add(this.comboBoxWidth);
            this.panelTools.Controls.Add(this.comboBoxDashStyle);
            this.panelTools.Controls.Add(this.labelEndCap);
            this.panelTools.Controls.Add(this.labelStartCap);
            this.panelTools.Controls.Add(this.labelDashCap);
            this.panelTools.Controls.Add(this.labelLineJoin);
            this.panelTools.Controls.Add(this.labelWidth);
            this.panelTools.Controls.Add(this.labelDashStyle);
            this.panelTools.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelTools.Location = new System.Drawing.Point(0, 0);
            this.panelTools.Name = "panelTools";
            this.panelTools.Size = new System.Drawing.Size(388, 432);
            this.panelTools.TabIndex = 1;
            // 
            // comboBoxEndCap
            // 
            this.comboBoxEndCap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxEndCap.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxEndCap.FormattingEnabled = true;
            this.comboBoxEndCap.Items.AddRange(new object[] {
            "Flat",
            "Round",
            "Square",
            "Triangle",
            "ArrowAnchor",
            "DiamondAnchor"});
            this.comboBoxEndCap.Location = new System.Drawing.Point(133, 349);
            this.comboBoxEndCap.Name = "comboBoxEndCap";
            this.comboBoxEndCap.Size = new System.Drawing.Size(228, 28);
            this.comboBoxEndCap.TabIndex = 11;
            this.comboBoxEndCap.SelectedIndexChanged += new System.EventHandler(this.comboBoxEndCap_SelectedIndexChanged);
            // 
            // comboBoxStartCap
            // 
            this.comboBoxStartCap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxStartCap.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxStartCap.FormattingEnabled = true;
            this.comboBoxStartCap.Items.AddRange(new object[] {
            "Flat",
            "Round",
            "Square",
            "Triangle",
            "ArrowAnchor",
            "DiamondAnchor"});
            this.comboBoxStartCap.Location = new System.Drawing.Point(133, 283);
            this.comboBoxStartCap.Name = "comboBoxStartCap";
            this.comboBoxStartCap.Size = new System.Drawing.Size(228, 28);
            this.comboBoxStartCap.TabIndex = 10;
            this.comboBoxStartCap.SelectedIndexChanged += new System.EventHandler(this.comboBoxStartCap_SelectedIndexChanged);
            // 
            // comboBoxDashCap
            // 
            this.comboBoxDashCap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxDashCap.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxDashCap.FormattingEnabled = true;
            this.comboBoxDashCap.Items.AddRange(new object[] {
            "Flat",
            "Round",
            "Triangle"});
            this.comboBoxDashCap.Location = new System.Drawing.Point(133, 213);
            this.comboBoxDashCap.Name = "comboBoxDashCap";
            this.comboBoxDashCap.Size = new System.Drawing.Size(228, 28);
            this.comboBoxDashCap.TabIndex = 9;
            this.comboBoxDashCap.SelectedIndexChanged += new System.EventHandler(this.comboBoxDashCap_SelectedIndexChanged);
            // 
            // comboBoxLineJoin
            // 
            this.comboBoxLineJoin.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxLineJoin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxLineJoin.FormattingEnabled = true;
            this.comboBoxLineJoin.Items.AddRange(new object[] {
            "Flat",
            "Round",
            "Sharp"});
            this.comboBoxLineJoin.Location = new System.Drawing.Point(133, 150);
            this.comboBoxLineJoin.Name = "comboBoxLineJoin";
            this.comboBoxLineJoin.Size = new System.Drawing.Size(228, 28);
            this.comboBoxLineJoin.TabIndex = 8;
            this.comboBoxLineJoin.SelectedIndexChanged += new System.EventHandler(this.comboBoxLineJoin_SelectedIndexChanged);
            // 
            // comboBoxWidth
            // 
            this.comboBoxWidth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxWidth.FormattingEnabled = true;
            this.comboBoxWidth.Items.AddRange(new object[] {
            "8",
            "9",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20"});
            this.comboBoxWidth.Location = new System.Drawing.Point(133, 87);
            this.comboBoxWidth.Name = "comboBoxWidth";
            this.comboBoxWidth.Size = new System.Drawing.Size(228, 28);
            this.comboBoxWidth.TabIndex = 7;
            this.comboBoxWidth.SelectedIndexChanged += new System.EventHandler(this.comboBoxWidth_SelectedIndexChanged);
            // 
            // comboBoxDashStyle
            // 
            this.comboBoxDashStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxDashStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxDashStyle.FormattingEnabled = true;
            this.comboBoxDashStyle.Items.AddRange(new object[] {
            "Solid",
            "Dash",
            "Dot",
            "DashDot",
            "DashDotDot",
            "Custom"});
            this.comboBoxDashStyle.Location = new System.Drawing.Point(133, 22);
            this.comboBoxDashStyle.Name = "comboBoxDashStyle";
            this.comboBoxDashStyle.Size = new System.Drawing.Size(228, 28);
            this.comboBoxDashStyle.TabIndex = 6;
            this.comboBoxDashStyle.SelectedIndexChanged += new System.EventHandler(this.comboBoxDashStyle_SelectedIndexChanged);
            // 
            // labelEndCap
            // 
            this.labelEndCap.AutoSize = true;
            this.labelEndCap.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEndCap.Location = new System.Drawing.Point(24, 349);
            this.labelEndCap.Name = "labelEndCap";
            this.labelEndCap.Size = new System.Drawing.Size(89, 24);
            this.labelEndCap.TabIndex = 5;
            this.labelEndCap.Text = "End Cap:";
            // 
            // labelStartCap
            // 
            this.labelStartCap.AutoSize = true;
            this.labelStartCap.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelStartCap.Location = new System.Drawing.Point(24, 283);
            this.labelStartCap.Name = "labelStartCap";
            this.labelStartCap.Size = new System.Drawing.Size(90, 24);
            this.labelStartCap.TabIndex = 4;
            this.labelStartCap.Text = "Start Cap:";
            // 
            // labelDashCap
            // 
            this.labelDashCap.AutoSize = true;
            this.labelDashCap.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDashCap.Location = new System.Drawing.Point(24, 213);
            this.labelDashCap.Name = "labelDashCap";
            this.labelDashCap.Size = new System.Drawing.Size(97, 24);
            this.labelDashCap.TabIndex = 3;
            this.labelDashCap.Text = "Dash Cap:";
            // 
            // labelLineJoin
            // 
            this.labelLineJoin.AutoSize = true;
            this.labelLineJoin.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLineJoin.Location = new System.Drawing.Point(24, 150);
            this.labelLineJoin.Name = "labelLineJoin";
            this.labelLineJoin.Size = new System.Drawing.Size(91, 24);
            this.labelLineJoin.TabIndex = 2;
            this.labelLineJoin.Text = "Line Join:";
            // 
            // labelWidth
            // 
            this.labelWidth.AutoSize = true;
            this.labelWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelWidth.Location = new System.Drawing.Point(24, 87);
            this.labelWidth.Name = "labelWidth";
            this.labelWidth.Size = new System.Drawing.Size(63, 24);
            this.labelWidth.TabIndex = 1;
            this.labelWidth.Text = "Width:";
            // 
            // labelDashStyle
            // 
            this.labelDashStyle.AutoSize = true;
            this.labelDashStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDashStyle.Location = new System.Drawing.Point(24, 22);
            this.labelDashStyle.Name = "labelDashStyle";
            this.labelDashStyle.Size = new System.Drawing.Size(103, 24);
            this.labelDashStyle.TabIndex = 0;
            this.labelDashStyle.Text = "Dash Style:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(868, 432);
            this.Controls.Add(this.panelTools);
            this.Controls.Add(this.panelDrawArea);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Pen Demo";
            this.panelTools.ResumeLayout(false);
            this.panelTools.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelDrawArea;
        private System.Windows.Forms.Panel panelTools;
        private System.Windows.Forms.Label labelEndCap;
        private System.Windows.Forms.Label labelStartCap;
        private System.Windows.Forms.Label labelDashCap;
        private System.Windows.Forms.Label labelLineJoin;
        private System.Windows.Forms.Label labelWidth;
        private System.Windows.Forms.Label labelDashStyle;
        private System.Windows.Forms.ComboBox comboBoxLineJoin;
        private System.Windows.Forms.ComboBox comboBoxWidth;
        private System.Windows.Forms.ComboBox comboBoxDashStyle;
        private System.Windows.Forms.ComboBox comboBoxEndCap;
        private System.Windows.Forms.ComboBox comboBoxStartCap;
        private System.Windows.Forms.ComboBox comboBoxDashCap;
    }
}

