#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

using Krypton.Ribbon;

namespace TestForm
{
    partial class KryptonFontComboBoxDemo
    {
        private System.ComponentModel.IContainer components = null;
        private KryptonRibbon kribbon;
        private KryptonFontRibbonComboBox _ribbonFonts;
        private KryptonFontStyleRibbonComboBox _ribbonStyle;
        private KryptonPanel kpnlClient;
        private KryptonWrapLabel kwlInstructions;
        private FlowLayoutPanel flpOptions;
        private KryptonFontComboBox kfontCombo;
        private KryptonCheckBox kchkPreview;
        private KryptonCheckBox kchkFilter;
        private KryptonCheckBox kchkRecent;
        private KryptonCheckBox kchkFavourites;
        private KryptonLabel klblStyle;
        private KryptonFontStyleComboBox kcmbStyle;
        private KryptonLabel klblSize;
        private KryptonNumericUpDown knudSize;
        private KryptonButton kbtnFavourite;
        private KryptonButton kbtnLoadFont;
        private KryptonThemeComboBox kcmbTheme;
        private KryptonRichTextBox krtbSample;
        private KryptonLabel klblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _sampleFont?.Dispose();
                if (components != null)
                {
                    components.Dispose();
                }

                _shared.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.kribbon = new KryptonRibbon();
            this.kpnlClient = new KryptonPanel();
            this.kwlInstructions = new KryptonWrapLabel();
            this.flpOptions = new FlowLayoutPanel();
            this.kfontCombo = new KryptonFontComboBox();
            this.kchkPreview = new KryptonCheckBox();
            this.kchkFilter = new KryptonCheckBox();
            this.kchkRecent = new KryptonCheckBox();
            this.kchkFavourites = new KryptonCheckBox();
            this.klblStyle = new KryptonLabel();
            this.kcmbStyle = new KryptonFontStyleComboBox();
            this.klblSize = new KryptonLabel();
            this.knudSize = new KryptonNumericUpDown();
            this.kbtnFavourite = new KryptonButton();
            this.kbtnLoadFont = new KryptonButton();
            this.kcmbTheme = new KryptonThemeComboBox();
            this.krtbSample = new KryptonRichTextBox();
            this.klblStatus = new KryptonLabel();
            ((System.ComponentModel.ISupportInitialize)(this.kribbon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kpnlClient)).BeginInit();
            this.kpnlClient.SuspendLayout();
            this.flpOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kcmbStyle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kcmbTheme)).BeginInit();
            this.SuspendLayout();
            // 
            // kribbon
            // 
            this.kribbon.Dock = DockStyle.Top;
            this.kribbon.Name = "kribbon";
            this.kribbon.TabIndex = 0;
            this.CreateRibbon();
            // 
            // kwlInstructions
            // 
            this.kwlInstructions.AutoSize = false;
            this.kwlInstructions.Dock = DockStyle.Top;
            this.kwlInstructions.Font = new Font("Segoe UI", 9F);
            this.kwlInstructions.ForeColor = Color.Empty;
            this.kwlInstructions.LabelStyle = LabelStyle.NormalControl;
            this.kwlInstructions.Location = new Point(0, 0);
            this.kwlInstructions.Name = "kwlInstructions";
            this.kwlInstructions.Size = new Size(960, 48);
            this.kwlInstructions.Text = "The ribbon and the combo share one catalog. Type to filter. Recent and favourite names are saved for the next run. Style follows the family. Load font file adds a file without installing it.";
            // 
            // flpOptions
            // 
            this.flpOptions.Controls.Add(this.kfontCombo);
            this.flpOptions.Controls.Add(this.kchkPreview);
            this.flpOptions.Controls.Add(this.kchkFilter);
            this.flpOptions.Controls.Add(this.kchkRecent);
            this.flpOptions.Controls.Add(this.kchkFavourites);
            this.flpOptions.Controls.Add(this.klblStyle);
            this.flpOptions.Controls.Add(this.kcmbStyle);
            this.flpOptions.Controls.Add(this.klblSize);
            this.flpOptions.Controls.Add(this.knudSize);
            this.flpOptions.Controls.Add(this.kbtnFavourite);
            this.flpOptions.Controls.Add(this.kbtnLoadFont);
            this.flpOptions.Controls.Add(this.kcmbTheme);
            this.flpOptions.Dock = DockStyle.Top;
            this.flpOptions.Location = new Point(0, 72);
            this.flpOptions.Name = "flpOptions";
            this.flpOptions.Padding = new Padding(8, 8, 8, 4);
            this.flpOptions.Size = new Size(960, 88);
            this.flpOptions.TabIndex = 1;
            this.flpOptions.WrapContents = true;
            // 
            // kfontCombo
            // 
            this.kfontCombo.Location = new Point(12, 12);
            this.kfontCombo.Margin = new Padding(4, 4, 12, 4);
            this.kfontCombo.Name = "kfontCombo";
            this.kfontCombo.Size = new Size(260, 24);
            this.kfontCombo.TabIndex = 0;
            // 
            // kchkPreview
            // 
            this.kchkPreview.AutoSize = true;
            this.kchkPreview.Location = new Point(288, 14);
            this.kchkPreview.Margin = new Padding(4, 8, 4, 4);
            this.kchkPreview.Name = "kchkPreview";
            this.kchkPreview.Size = new Size(72, 20);
            this.kchkPreview.TabIndex = 1;
            this.kchkPreview.Text = "Preview";
            this.kchkPreview.Values.Text = "Preview";
            // 
            // kchkFilter
            // 
            this.kchkFilter.AutoSize = true;
            this.kchkFilter.Location = new Point(368, 14);
            this.kchkFilter.Margin = new Padding(4, 8, 4, 4);
            this.kchkFilter.Name = "kchkFilter";
            this.kchkFilter.Size = new Size(58, 20);
            this.kchkFilter.TabIndex = 2;
            this.kchkFilter.Text = "Filter";
            this.kchkFilter.Values.Text = "Filter";
            // 
            // kchkRecent
            // 
            this.kchkRecent.AutoSize = true;
            this.kchkRecent.Location = new Point(434, 14);
            this.kchkRecent.Margin = new Padding(4, 8, 4, 4);
            this.kchkRecent.Name = "kchkRecent";
            this.kchkRecent.Size = new Size(68, 20);
            this.kchkRecent.TabIndex = 3;
            this.kchkRecent.Text = "Recent";
            this.kchkRecent.Values.Text = "Recent";
            // 
            // kchkFavourites
            // 
            this.kchkFavourites.AutoSize = true;
            this.kchkFavourites.Location = new Point(510, 14);
            this.kchkFavourites.Margin = new Padding(4, 8, 4, 4);
            this.kchkFavourites.Name = "kchkFavourites";
            this.kchkFavourites.Size = new Size(84, 20);
            this.kchkFavourites.TabIndex = 4;
            this.kchkFavourites.Text = "Favourites";
            this.kchkFavourites.Values.Text = "Favourites";
            // 
            // klblStyle
            // 
            this.klblStyle.AutoSize = true;
            this.klblStyle.Location = new Point(12, 48);
            this.klblStyle.Margin = new Padding(4, 10, 0, 4);
            this.klblStyle.Name = "klblStyle";
            this.klblStyle.Size = new Size(36, 20);
            this.klblStyle.TabIndex = 5;
            this.klblStyle.Values.Text = "Style";
            // 
            // kcmbStyle
            // 
            this.kcmbStyle.DropDownWidth = 140;
            this.kcmbStyle.Location = new Point(52, 46);
            this.kcmbStyle.Margin = new Padding(4, 6, 8, 4);
            this.kcmbStyle.Name = "kcmbStyle";
            this.kcmbStyle.Size = new Size(140, 22);
            this.kcmbStyle.TabIndex = 6;
            // 
            // klblSize
            // 
            this.klblSize.AutoSize = true;
            this.klblSize.Location = new Point(204, 48);
            this.klblSize.Margin = new Padding(4, 10, 0, 4);
            this.klblSize.Name = "klblSize";
            this.klblSize.Size = new Size(32, 20);
            this.klblSize.TabIndex = 7;
            this.klblSize.Values.Text = "Size";
            // 
            // knudSize
            // 
            this.knudSize.Location = new Point(240, 46);
            this.knudSize.Margin = new Padding(4, 6, 8, 4);
            this.knudSize.Maximum = new decimal(new int[] { 72, 0, 0, 0 });
            this.knudSize.Minimum = new decimal(new int[] { 6, 0, 0, 0 });
            this.knudSize.Name = "knudSize";
            this.knudSize.Size = new Size(64, 22);
            this.knudSize.TabIndex = 8;
            this.knudSize.Value = new decimal(new int[] { 18, 0, 0, 0 });
            // 
            // kbtnFavourite
            // 
            this.kbtnFavourite.AutoSize = true;
            this.kbtnFavourite.Location = new Point(316, 44);
            this.kbtnFavourite.Margin = new Padding(4, 4, 8, 4);
            this.kbtnFavourite.Name = "kbtnFavourite";
            this.kbtnFavourite.Size = new Size(110, 25);
            this.kbtnFavourite.TabIndex = 9;
            this.kbtnFavourite.Values.Text = "Add favourite";
            // 
            // kbtnLoadFont
            // 
            this.kbtnLoadFont.AutoSize = true;
            this.kbtnLoadFont.Location = new Point(430, 44);
            this.kbtnLoadFont.Margin = new Padding(4, 4, 8, 4);
            this.kbtnLoadFont.Name = "kbtnLoadFont";
            this.kbtnLoadFont.Size = new Size(110, 25);
            this.kbtnLoadFont.TabIndex = 11;
            this.kbtnLoadFont.Values.Text = "Load font file";
            // 
            // kcmbTheme
            // 
            this.kcmbTheme.DropDownWidth = 220;
            this.kcmbTheme.Location = new Point(438, 44);
            this.kcmbTheme.Margin = new Padding(4, 4, 4, 4);
            this.kcmbTheme.Name = "kcmbTheme";
            this.kcmbTheme.Size = new Size(280, 22);
            this.kcmbTheme.TabIndex = 10;
            // 
            // krtbSample
            // 
            this.krtbSample.Dock = DockStyle.Fill;
            this.krtbSample.Location = new Point(0, 160);
            this.krtbSample.Name = "krtbSample";
            this.krtbSample.Size = new Size(960, 430);
            this.krtbSample.TabIndex = 2;
            this.krtbSample.Text = "The quick brown fox jumps over the lazy dog.\r\nSphinx of black quartz, judge my vow.";
            // 
            // klblStatus
            // 
            this.klblStatus.Dock = DockStyle.Bottom;
            this.klblStatus.Location = new Point(0, 590);
            this.klblStatus.Name = "klblStatus";
            this.klblStatus.Size = new Size(960, 24);
            this.klblStatus.TabIndex = 3;
            this.klblStatus.Values.Text = "No family selected.";
            // 
            // kpnlClient
            // 
            this.kpnlClient.Controls.Add(this.krtbSample);
            this.kpnlClient.Controls.Add(this.klblStatus);
            this.kpnlClient.Controls.Add(this.flpOptions);
            this.kpnlClient.Controls.Add(this.kwlInstructions);
            this.kpnlClient.Dock = DockStyle.Fill;
            this.kpnlClient.Location = new Point(0, 0);
            this.kpnlClient.Name = "kpnlClient";
            this.kpnlClient.Size = new Size(960, 620);
            this.kpnlClient.TabIndex = 1;
            // 
            // KryptonFontComboBoxDemo
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(960, 680);
            this.Controls.Add(this.kpnlClient);
            this.Controls.Add(this.kribbon);
            this.MinimumSize = new Size(720, 520);
            this.Name = "KryptonFontComboBoxDemo";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Font combo boxes (#4727)";
            this.Load += new EventHandler(this.KryptonFontComboBoxDemo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.kribbon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.kpnlClient)).EndInit();
            this.kpnlClient.ResumeLayout(false);
            this.kpnlClient.PerformLayout();
            this.flpOptions.ResumeLayout(false);
            this.flpOptions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kcmbStyle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.kcmbTheme)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
