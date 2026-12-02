namespace CS_330_224990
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
            this.lblRed = new System.Windows.Forms.Label();
            this.trkGreen = new System.Windows.Forms.TrackBar();
            this.trkRed = new System.Windows.Forms.TrackBar();
            this.trkBlue = new System.Windows.Forms.TrackBar();
            this.lblBlue = new System.Windows.Forms.Label();
            this.lblGreen = new System.Windows.Forms.Label();
            this.lblHexCode = new System.Windows.Forms.Label();
            this.lblRGB = new System.Windows.Forms.Label();
            this.lblBrightness = new System.Windows.Forms.Label();
            this.grpPreview = new System.Windows.Forms.GroupBox();
            this.lblPanelColor = new System.Windows.Forms.Label();
            this.pnlColorPreview = new System.Windows.Forms.Panel();
            this.lblHexDisplay = new System.Windows.Forms.Label();
            this.btnMixColor = new System.Windows.Forms.Button();
            this.btnAddPalette = new System.Windows.Forms.Button();
            this.grpPalette = new System.Windows.Forms.GroupBox();
            this.firstPalette = new System.Windows.Forms.ListBox();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.lblRGBText = new System.Windows.Forms.Label();
            this.lblBrightnessDisplay = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.trkGreen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkRed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkBlue)).BeginInit();
            this.grpPreview.SuspendLayout();
            this.grpPalette.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblRed
            // 
            this.lblRed.AutoSize = true;
            this.lblRed.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRed.Location = new System.Drawing.Point(12, 9);
            this.lblRed.Name = "lblRed";
            this.lblRed.Size = new System.Drawing.Size(36, 16);
            this.lblRed.TabIndex = 0;
            this.lblRed.Text = "Red:";
            // 
            // trkGreen
            // 
            this.trkGreen.Location = new System.Drawing.Point(54, 60);
            this.trkGreen.Maximum = 255;
            this.trkGreen.Name = "trkGreen";
            this.trkGreen.Size = new System.Drawing.Size(200, 45);
            this.trkGreen.TabIndex = 2;
            this.trkGreen.TickFrequency = 25;
            this.trkGreen.Scroll += new System.EventHandler(this.UpdateColorDisplay);
            this.trkGreen.ValueChanged += new System.EventHandler(this.UpdateColorDisplay);
            // 
            // trkRed
            // 
            this.trkRed.Location = new System.Drawing.Point(54, 9);
            this.trkRed.Maximum = 255;
            this.trkRed.Name = "trkRed";
            this.trkRed.Size = new System.Drawing.Size(200, 45);
            this.trkRed.TabIndex = 4;
            this.trkRed.TickFrequency = 25;
            this.trkRed.Scroll += new System.EventHandler(this.UpdateColorDisplay);
            this.trkRed.ValueChanged += new System.EventHandler(this.UpdateColorDisplay);
            // 
            // trkBlue
            // 
            this.trkBlue.Location = new System.Drawing.Point(54, 111);
            this.trkBlue.Maximum = 255;
            this.trkBlue.Name = "trkBlue";
            this.trkBlue.Size = new System.Drawing.Size(200, 45);
            this.trkBlue.TabIndex = 5;
            this.trkBlue.TickFrequency = 25;
            this.trkBlue.Scroll += new System.EventHandler(this.UpdateColorDisplay);
            this.trkBlue.ValueChanged += new System.EventHandler(this.UpdateColorDisplay);
            // 
            // lblBlue
            // 
            this.lblBlue.AutoSize = true;
            this.lblBlue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBlue.Location = new System.Drawing.Point(12, 111);
            this.lblBlue.Name = "lblBlue";
            this.lblBlue.Size = new System.Drawing.Size(37, 16);
            this.lblBlue.TabIndex = 6;
            this.lblBlue.Text = "Blue:";
            // 
            // lblGreen
            // 
            this.lblGreen.AutoSize = true;
            this.lblGreen.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGreen.Location = new System.Drawing.Point(12, 60);
            this.lblGreen.Name = "lblGreen";
            this.lblGreen.Size = new System.Drawing.Size(47, 16);
            this.lblGreen.TabIndex = 7;
            this.lblGreen.Text = "Green:";
            this.lblGreen.Click += new System.EventHandler(this.lblGreen_Click);
            // 
            // lblHexCode
            // 
            this.lblHexCode.AutoSize = true;
            this.lblHexCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHexCode.Location = new System.Drawing.Point(9, 185);
            this.lblHexCode.Name = "lblHexCode";
            this.lblHexCode.Size = new System.Drawing.Size(70, 16);
            this.lblHexCode.TabIndex = 8;
            this.lblHexCode.Text = "Hex Code:";
            // 
            // lblRGB
            // 
            this.lblRGB.AutoSize = true;
            this.lblRGB.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRGB.Location = new System.Drawing.Point(12, 213);
            this.lblRGB.Name = "lblRGB";
            this.lblRGB.Size = new System.Drawing.Size(39, 16);
            this.lblRGB.TabIndex = 9;
            this.lblRGB.Text = "RGB:";
            // 
            // lblBrightness
            // 
            this.lblBrightness.AutoSize = true;
            this.lblBrightness.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBrightness.Location = new System.Drawing.Point(9, 240);
            this.lblBrightness.Name = "lblBrightness";
            this.lblBrightness.Size = new System.Drawing.Size(73, 16);
            this.lblBrightness.TabIndex = 10;
            this.lblBrightness.Text = "Brightness:";
            // 
            // grpPreview
            // 
            this.grpPreview.Controls.Add(this.lblPanelColor);
            this.grpPreview.Controls.Add(this.pnlColorPreview);
            this.grpPreview.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPreview.Location = new System.Drawing.Point(260, 6);
            this.grpPreview.Name = "grpPreview";
            this.grpPreview.Size = new System.Drawing.Size(115, 150);
            this.grpPreview.TabIndex = 11;
            this.grpPreview.TabStop = false;
            this.grpPreview.Text = "Current Color:";
            this.grpPreview.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // lblPanelColor
            // 
            this.lblPanelColor.AutoSize = true;
            this.lblPanelColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPanelColor.Location = new System.Drawing.Point(-2, 18);
            this.lblPanelColor.Name = "lblPanelColor";
            this.lblPanelColor.Size = new System.Drawing.Size(117, 16);
            this.lblPanelColor.TabIndex = 12;
            this.lblPanelColor.Text = "(hex code display)";
            this.lblPanelColor.Click += new System.EventHandler(this.lblPanelColor_Click);
            // 
            // pnlColorPreview
            // 
            this.pnlColorPreview.BackColor = System.Drawing.Color.White;
            this.pnlColorPreview.Location = new System.Drawing.Point(9, 44);
            this.pnlColorPreview.Name = "pnlColorPreview";
            this.pnlColorPreview.Size = new System.Drawing.Size(100, 100);
            this.pnlColorPreview.TabIndex = 13;
            // 
            // lblHexDisplay
            // 
            this.lblHexDisplay.AutoSize = true;
            this.lblHexDisplay.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHexDisplay.Location = new System.Drawing.Point(85, 185);
            this.lblHexDisplay.Name = "lblHexDisplay";
            this.lblHexDisplay.Size = new System.Drawing.Size(0, 16);
            this.lblHexDisplay.TabIndex = 14;
            // 
            // btnMixColor
            // 
            this.btnMixColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMixColor.Location = new System.Drawing.Point(12, 276);
            this.btnMixColor.Name = "btnMixColor";
            this.btnMixColor.Size = new System.Drawing.Size(185, 30);
            this.btnMixColor.TabIndex = 15;
            this.btnMixColor.Text = "Mix with Last Color";
            this.btnMixColor.UseVisualStyleBackColor = true;
            // 
            // btnAddPalette
            // 
            this.btnAddPalette.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddPalette.Location = new System.Drawing.Point(203, 276);
            this.btnAddPalette.Name = "btnAddPalette";
            this.btnAddPalette.Size = new System.Drawing.Size(185, 30);
            this.btnAddPalette.TabIndex = 16;
            this.btnAddPalette.Text = "Add to Palette";
            this.btnAddPalette.UseVisualStyleBackColor = true;
            // 
            // grpPalette
            // 
            this.grpPalette.Controls.Add(this.firstPalette);
            this.grpPalette.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPalette.Location = new System.Drawing.Point(15, 322);
            this.grpPalette.Name = "grpPalette";
            this.grpPalette.Size = new System.Drawing.Size(375, 100);
            this.grpPalette.TabIndex = 17;
            this.grpPalette.TabStop = false;
            this.grpPalette.Text = "Saved Palette:";
            // 
            // firstPalette
            // 
            this.firstPalette.FormattingEnabled = true;
            this.firstPalette.ItemHeight = 16;
            this.firstPalette.Location = new System.Drawing.Point(6, 25);
            this.firstPalette.Name = "firstPalette";
            this.firstPalette.Size = new System.Drawing.Size(365, 68);
            this.firstPalette.TabIndex = 18;
            // 
            // btnExport
            // 
            this.btnExport.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExport.Location = new System.Drawing.Point(12, 462);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(120, 30);
            this.btnExport.TabIndex = 18;
            this.btnExport.Text = "Export Palette";
            this.btnExport.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(138, 462);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(120, 30);
            this.btnClear.TabIndex = 19;
            this.btnClear.Text = "Clear Palette";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // btnRemove
            // 
            this.btnRemove.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemove.Location = new System.Drawing.Point(270, 462);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(120, 30);
            this.btnRemove.TabIndex = 20;
            this.btnRemove.Text = "Remove Selected";
            this.btnRemove.UseVisualStyleBackColor = true;
            // 
            // lblRGBText
            // 
            this.lblRGBText.AutoSize = true;
            this.lblRGBText.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRGBText.Location = new System.Drawing.Point(57, 213);
            this.lblRGBText.Name = "lblRGBText";
            this.lblRGBText.Size = new System.Drawing.Size(0, 16);
            this.lblRGBText.TabIndex = 21;
            // 
            // lblBrightnessDisplay
            // 
            this.lblBrightnessDisplay.AutoSize = true;
            this.lblBrightnessDisplay.Location = new System.Drawing.Point(85, 243);
            this.lblBrightnessDisplay.Name = "lblBrightnessDisplay";
            this.lblBrightnessDisplay.Size = new System.Drawing.Size(0, 13);
            this.lblBrightnessDisplay.TabIndex = 23;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(781, 551);
            this.Controls.Add(this.lblBrightnessDisplay);
            this.Controls.Add(this.lblRGBText);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.grpPalette);
            this.Controls.Add(this.btnAddPalette);
            this.Controls.Add(this.btnMixColor);
            this.Controls.Add(this.lblHexDisplay);
            this.Controls.Add(this.grpPreview);
            this.Controls.Add(this.lblBrightness);
            this.Controls.Add(this.lblRGB);
            this.Controls.Add(this.lblHexCode);
            this.Controls.Add(this.lblGreen);
            this.Controls.Add(this.lblBlue);
            this.Controls.Add(this.trkBlue);
            this.Controls.Add(this.trkRed);
            this.Controls.Add(this.trkGreen);
            this.Controls.Add(this.lblRed);
            this.Name = "Form1";
            this.Text = " ";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.trkGreen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkRed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkBlue)).EndInit();
            this.grpPreview.ResumeLayout(false);
            this.grpPreview.PerformLayout();
            this.grpPalette.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRed;
        private System.Windows.Forms.TrackBar trkGreen;
        private System.Windows.Forms.TrackBar trkRed;
        private System.Windows.Forms.TrackBar trkBlue;
        private System.Windows.Forms.Label lblBlue;
        private System.Windows.Forms.Label lblGreen;
        private System.Windows.Forms.Label lblHexCode;
        private System.Windows.Forms.Label lblRGB;
        private System.Windows.Forms.Label lblBrightness;
        private System.Windows.Forms.GroupBox grpPreview;
        private System.Windows.Forms.Label lblPanelColor;
        private System.Windows.Forms.Panel pnlColorPreview;
        private System.Windows.Forms.Label lblHexDisplay;
        private System.Windows.Forms.Button btnMixColor;
        private System.Windows.Forms.Button btnAddPalette;
        private System.Windows.Forms.GroupBox grpPalette;
        private System.Windows.Forms.ListBox firstPalette;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Label lblRGBText;
        private System.Windows.Forms.Label lblBrightnessDisplay;
    }
}

