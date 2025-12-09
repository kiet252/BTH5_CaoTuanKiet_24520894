namespace Bai09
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
            this.comboBoxShapes = new System.Windows.Forms.ComboBox();
            this.panelDrawPanel = new System.Windows.Forms.Panel();
            this.panelDrawPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // comboBoxShapes
            // 
            this.comboBoxShapes.BackColor = System.Drawing.SystemColors.Window;
            this.comboBoxShapes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxShapes.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxShapes.FormattingEnabled = true;
            this.comboBoxShapes.Items.AddRange(new object[] {
            "Circle",
            "Square",
            "Ellipse",
            "Pie",
            "Filled Circle",
            "Filled Square",
            "Filled Ellipse",
            "Filled Pie"});
            this.comboBoxShapes.Location = new System.Drawing.Point(34, 30);
            this.comboBoxShapes.Name = "comboBoxShapes";
            this.comboBoxShapes.Size = new System.Drawing.Size(259, 33);
            this.comboBoxShapes.TabIndex = 0;
            this.comboBoxShapes.SelectedIndexChanged += new System.EventHandler(this.comboBoxShapes_SelectedIndexChanged);
            // 
            // panelDrawPanel
            // 
            this.panelDrawPanel.Controls.Add(this.comboBoxShapes);
            this.panelDrawPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDrawPanel.Location = new System.Drawing.Point(0, 0);
            this.panelDrawPanel.Name = "panelDrawPanel";
            this.panelDrawPanel.Size = new System.Drawing.Size(768, 504);
            this.panelDrawPanel.TabIndex = 1;
            this.panelDrawPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.panelDrawPanel_Paint);
            this.panelDrawPanel.Resize += new System.EventHandler(this.panelDrawPanel_Resize);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(768, 504);
            this.Controls.Add(this.panelDrawPanel);
            this.Name = "Form1";
            this.Text = "ComboBoxText";
            this.panelDrawPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxShapes;
        private System.Windows.Forms.Panel panelDrawPanel;
    }
}

