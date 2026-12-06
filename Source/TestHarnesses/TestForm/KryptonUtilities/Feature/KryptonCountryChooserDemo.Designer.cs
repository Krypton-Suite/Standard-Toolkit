#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace TestForm
{
    partial class KryptonCountryChooserDemo
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.klblInstructions = new Krypton.Toolkit.KryptonLabel();
            this.kcmbTheme = new Krypton.Toolkit.KryptonThemeComboBox();
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.klblBasic = new Krypton.Toolkit.KryptonLabel();
            this.chooserBasic = new Krypton.Toolkit.Utilities.KryptonCountryChooser();
            this.klblFlags = new Krypton.Toolkit.KryptonLabel();
            this.chooserFlags = new Krypton.Toolkit.Utilities.KryptonCountryChooser();
            this.klblFilter = new Krypton.Toolkit.KryptonLabel();
            this.chooserFilter = new Krypton.Toolkit.Utilities.KryptonCountryChooser();
            this.klblState = new Krypton.Toolkit.KryptonLabel();
            this.chooserEmpty = new Krypton.Toolkit.Utilities.KryptonCountryChooser();
            this.chooserDisabled = new Krypton.Toolkit.Utilities.KryptonCountryChooser();
            this.klblMap = new Krypton.Toolkit.KryptonLabel();
            this.kchkColorMap = new Krypton.Toolkit.KryptonCheckBox();
            this.kchkAllowZoom = new Krypton.Toolkit.KryptonCheckBox();
            this.kchkSatellite = new Krypton.Toolkit.KryptonCheckBox();
            this.chooserMap = new Krypton.Toolkit.Utilities.KryptonCountryChooser();
            this.worldMap = new Krypton.Toolkit.Utilities.KryptonWorldMap();
            this.klblStatus = new Krypton.Toolkit.KryptonLabel();
            ((System.ComponentModel.ISupportInitialize)(this.kcmbTheme)).BeginInit();
            this.tlpMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // klblInstructions
            // 
            this.klblInstructions.AutoSize = false;
            this.klblInstructions.Dock = System.Windows.Forms.DockStyle.Top;
            this.klblInstructions.Location = new System.Drawing.Point(0, 0);
            this.klblInstructions.Name = "klblInstructions";
            this.klblInstructions.Size = new System.Drawing.Size(1080, 72);
            this.klblInstructions.TabIndex = 0;
            this.klblInstructions.Values.Text = "Issue #4726. Open a chooser and type a name, ISO code, or calling code. Flags and the details line are optional. The filter lists DE, FR, IT, ES, NL and then excludes GB. The disabled row keeps Japan. The map and the map chooser select the same country. Colour countries switches the map to political colours. Allow zoom turns on the wheel, the + / − buttons, the + / − keys while the pointer is over the map, and dragging. Double-click a country to frame it, then use the arrow keys to pan. Satellite map draws natural land, ocean, and ice, and hides the flat country colours. Use the theme list for Microsoft 365 Blue and Microsoft 365 Black (Dark Mode).";
            // 
            // kcmbTheme
            // 
            this.kcmbTheme.Dock = System.Windows.Forms.DockStyle.Top;
            this.kcmbTheme.DropDownWidth = 420;
            this.kcmbTheme.Location = new System.Drawing.Point(0, 72);
            this.kcmbTheme.Name = "kcmbTheme";
            this.kcmbTheme.Size = new System.Drawing.Size(1080, 26);
            this.kcmbTheme.TabIndex = 1;
            // 
            // tlpMain
            // 
            this.tlpMain.ColumnCount = 2;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpMain.Controls.Add(this.klblBasic, 0, 0);
            this.tlpMain.Controls.Add(this.klblFlags, 1, 0);
            this.tlpMain.Controls.Add(this.chooserBasic, 0, 1);
            this.tlpMain.Controls.Add(this.chooserFlags, 1, 1);
            this.tlpMain.Controls.Add(this.klblFilter, 0, 2);
            this.tlpMain.Controls.Add(this.klblState, 1, 2);
            this.tlpMain.Controls.Add(this.chooserFilter, 0, 3);
            this.tlpMain.Controls.Add(this.chooserEmpty, 1, 3);
            this.tlpMain.Controls.Add(this.chooserDisabled, 1, 4);
            this.tlpMain.Controls.Add(this.klblMap, 0, 5);
            this.tlpMain.Controls.Add(this.kchkColorMap, 1, 5);
            this.tlpMain.Controls.Add(this.kchkSatellite, 0, 6);
            this.tlpMain.Controls.Add(this.kchkAllowZoom, 1, 6);
            this.tlpMain.Controls.Add(this.chooserMap, 0, 7);
            this.tlpMain.Controls.Add(this.worldMap, 1, 7);
            this.tlpMain.Controls.Add(this.klblStatus, 0, 8);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(0, 98);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.Padding = new System.Windows.Forms.Padding(12);
            this.tlpMain.RowCount = 9;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpMain.Size = new System.Drawing.Size(1080, 640);
            this.tlpMain.TabIndex = 2;
            // 
            // klblBasic
            // 
            this.klblBasic.Dock = System.Windows.Forms.DockStyle.Fill;
            this.klblBasic.Name = "klblBasic";
            this.klblBasic.Values.Text = "Basic select and search";
            // 
            // chooserBasic
            // 
            this.chooserBasic.Dock = System.Windows.Forms.DockStyle.Top;
            this.chooserBasic.Location = new System.Drawing.Point(15, 43);
            this.chooserBasic.Name = "chooserBasic";
            this.chooserBasic.Size = new System.Drawing.Size(510, 24);
            this.chooserBasic.TabIndex = 0;
            // 
            // klblFlags
            // 
            this.klblFlags.Dock = System.Windows.Forms.DockStyle.Fill;
            this.klblFlags.Name = "klblFlags";
            this.klblFlags.Values.Text = "Flags, ISO code, and details";
            // 
            // chooserFlags
            // 
            this.chooserFlags.Dock = System.Windows.Forms.DockStyle.Top;
            this.chooserFlags.Location = new System.Drawing.Point(531, 43);
            this.chooserFlags.Name = "chooserFlags";
            this.chooserFlags.Size = new System.Drawing.Size(510, 24);
            this.chooserFlags.TabIndex = 1;
            // 
            // klblFilter
            // 
            this.klblFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.klblFilter.Name = "klblFilter";
            this.klblFilter.Values.Text = "Include DE FR IT ES NL, exclude GB";
            // 
            // chooserFilter
            // 
            this.chooserFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.chooserFilter.Name = "chooserFilter";
            this.chooserFilter.Size = new System.Drawing.Size(510, 24);
            this.chooserFilter.TabIndex = 2;
            // 
            // klblState
            // 
            this.klblState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.klblState.Name = "klblState";
            this.klblState.Values.Text = "Empty, then disabled (Japan)";
            // 
            // chooserEmpty
            // 
            this.chooserEmpty.Dock = System.Windows.Forms.DockStyle.Top;
            this.chooserEmpty.Name = "chooserEmpty";
            this.chooserEmpty.Size = new System.Drawing.Size(510, 24);
            this.chooserEmpty.TabIndex = 3;
            // 
            // chooserDisabled
            // 
            this.chooserDisabled.Dock = System.Windows.Forms.DockStyle.Top;
            this.chooserDisabled.Name = "chooserDisabled";
            this.chooserDisabled.Size = new System.Drawing.Size(510, 24);
            this.chooserDisabled.TabIndex = 4;
            // 
            // klblMap
            // 
            this.klblMap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.klblMap.Name = "klblMap";
            this.klblMap.Values.Text = "Map in the drop-down, and a standalone map. Click either one.";
            // 
            // kchkColorMap
            // 
            this.kchkColorMap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kchkColorMap.Name = "kchkColorMap";
            this.kchkColorMap.Values.Text = "Colour countries";
            this.kchkColorMap.CheckedChanged += new System.EventHandler(this.OnColorCountriesChanged);
            // 
            // kchkAllowZoom
            // 
            this.kchkAllowZoom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kchkAllowZoom.Name = "kchkAllowZoom";
            this.kchkAllowZoom.Values.Text = "Allow zoom";
            this.kchkAllowZoom.CheckedChanged += new System.EventHandler(this.OnAllowZoomChanged);
            // 
            // kchkSatellite
            // 
            this.kchkSatellite.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kchkSatellite.Name = "kchkSatellite";
            this.kchkSatellite.Values.Text = "Satellite map";
            this.kchkSatellite.CheckedChanged += new System.EventHandler(this.OnSatelliteChanged);
            // 
            // chooserMap
            // 
            this.chooserMap.Dock = System.Windows.Forms.DockStyle.Top;
            this.chooserMap.Name = "chooserMap";
            this.chooserMap.Size = new System.Drawing.Size(510, 24);
            this.chooserMap.TabIndex = 5;
            // 
            // worldMap
            // 
            this.worldMap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.worldMap.Name = "worldMap";
            this.worldMap.TabIndex = 6;
            // 
            // klblStatus
            // 
            this.klblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.SetColumnSpan(this.klblStatus, 2);
            this.klblStatus.Name = "klblStatus";
            this.klblStatus.Values.Text = "Ready";
            // 
            // KryptonCountryChooserDemo
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1080, 740);
            this.Controls.Add(this.tlpMain);
            this.Controls.Add(this.kcmbTheme);
            this.Controls.Add(this.klblInstructions);
            this.Name = "KryptonCountryChooserDemo";
            this.Text = "Krypton Country Chooser";
            this.Load += new System.EventHandler(this.KryptonCountryChooserDemo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.kcmbTheme)).EndInit();
            this.tlpMain.ResumeLayout(false);
            this.tlpMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Krypton.Toolkit.KryptonLabel klblInstructions;
        private Krypton.Toolkit.KryptonThemeComboBox kcmbTheme;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private Krypton.Toolkit.KryptonLabel klblBasic;
        private Krypton.Toolkit.Utilities.KryptonCountryChooser chooserBasic;
        private Krypton.Toolkit.KryptonLabel klblFlags;
        private Krypton.Toolkit.Utilities.KryptonCountryChooser chooserFlags;
        private Krypton.Toolkit.KryptonLabel klblFilter;
        private Krypton.Toolkit.Utilities.KryptonCountryChooser chooserFilter;
        private Krypton.Toolkit.KryptonLabel klblState;
        private Krypton.Toolkit.Utilities.KryptonCountryChooser chooserEmpty;
        private Krypton.Toolkit.Utilities.KryptonCountryChooser chooserDisabled;
        private Krypton.Toolkit.KryptonLabel klblMap;
        private Krypton.Toolkit.KryptonCheckBox kchkColorMap;
        private Krypton.Toolkit.KryptonCheckBox kchkAllowZoom;
        private Krypton.Toolkit.KryptonCheckBox kchkSatellite;
        private Krypton.Toolkit.Utilities.KryptonCountryChooser chooserMap;
        private Krypton.Toolkit.Utilities.KryptonWorldMap worldMap;
        private Krypton.Toolkit.KryptonLabel klblStatus;
    }
}
