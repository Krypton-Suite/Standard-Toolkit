namespace TestForm
{
    partial class KryptonDesignerEditorSelectionDemo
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
            this.components = new System.ComponentModel.Container();
            this.kryptonManager = new Krypton.Toolkit.KryptonManager(this.components);
            this.kryptonPanelRoot = new Krypton.Toolkit.KryptonPanel();
            this.kpgSample = new Krypton.Toolkit.KryptonPropertyGrid();
            this.kpnlHeader = new Krypton.Toolkit.KryptonPanel();
            this.kbtnDarkTheme = new Krypton.Toolkit.KryptonButton();
            this.kbtnLightTheme = new Krypton.Toolkit.KryptonButton();
            this.kchkUseKryptonEditors = new Krypton.Toolkit.KryptonCheckBox();
            this.klblMode = new Krypton.Toolkit.KryptonWrapLabel();
            this.klblInstructions = new Krypton.Toolkit.KryptonWrapLabel();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanelRoot)).BeginInit();
            this.kryptonPanelRoot.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kpnlHeader)).BeginInit();
            this.kpnlHeader.SuspendLayout();
            this.SuspendLayout();
            //
            // kryptonManager
            //
            this.kryptonManager.GlobalPaletteMode = Krypton.Toolkit.PaletteMode.Microsoft365Blue;
            //
            // kryptonPanelRoot
            //
            this.kryptonPanelRoot.Controls.Add(this.kpgSample);
            this.kryptonPanelRoot.Controls.Add(this.kpnlHeader);
            this.kryptonPanelRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonPanelRoot.Location = new System.Drawing.Point(0, 0);
            this.kryptonPanelRoot.Name = "kryptonPanelRoot";
            this.kryptonPanelRoot.Size = new System.Drawing.Size(784, 561);
            this.kryptonPanelRoot.TabIndex = 0;
            //
            // kpgSample
            //
            this.kpgSample.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpgSample.Location = new System.Drawing.Point(0, 132);
            this.kpgSample.Name = "kpgSample";
            this.kpgSample.Size = new System.Drawing.Size(784, 429);
            this.kpgSample.TabIndex = 1;
            //
            // kpnlHeader
            //
            this.kpnlHeader.Controls.Add(this.kbtnDarkTheme);
            this.kpnlHeader.Controls.Add(this.kbtnLightTheme);
            this.kpnlHeader.Controls.Add(this.kchkUseKryptonEditors);
            this.kpnlHeader.Controls.Add(this.klblMode);
            this.kpnlHeader.Controls.Add(this.klblInstructions);
            this.kpnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.kpnlHeader.Location = new System.Drawing.Point(0, 0);
            this.kpnlHeader.Name = "kpnlHeader";
            this.kpnlHeader.Size = new System.Drawing.Size(784, 132);
            this.kpnlHeader.TabIndex = 0;
            //
            // kbtnDarkTheme
            //
            this.kbtnDarkTheme.Location = new System.Drawing.Point(128, 96);
            this.kbtnDarkTheme.Name = "kbtnDarkTheme";
            this.kbtnDarkTheme.Size = new System.Drawing.Size(110, 25);
            this.kbtnDarkTheme.TabIndex = 4;
            this.kbtnDarkTheme.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.kbtnDarkTheme.Values.Text = "Dark theme";
            this.kbtnDarkTheme.Click += new System.EventHandler(this.kbtnDarkTheme_Click);
            //
            // kbtnLightTheme
            //
            this.kbtnLightTheme.Location = new System.Drawing.Point(12, 96);
            this.kbtnLightTheme.Name = "kbtnLightTheme";
            this.kbtnLightTheme.Size = new System.Drawing.Size(110, 25);
            this.kbtnLightTheme.TabIndex = 3;
            this.kbtnLightTheme.Values.DropDownArrowColor = System.Drawing.Color.Empty;
            this.kbtnLightTheme.Values.Text = "Light theme";
            this.kbtnLightTheme.Click += new System.EventHandler(this.kbtnLightTheme_Click);
            //
            // kchkUseKryptonEditors
            //
            this.kchkUseKryptonEditors.Location = new System.Drawing.Point(12, 70);
            this.kchkUseKryptonEditors.Name = "kchkUseKryptonEditors";
            this.kchkUseKryptonEditors.Size = new System.Drawing.Size(168, 20);
            this.kchkUseKryptonEditors.TabIndex = 2;
            this.kchkUseKryptonEditors.Values.Text = "Use Krypton editors";
            this.kchkUseKryptonEditors.CheckedChanged += new System.EventHandler(this.kchkUseKryptonEditors_CheckedChanged);
            //
            // klblMode
            //
            this.klblMode.AutoSize = false;
            this.klblMode.Dock = System.Windows.Forms.DockStyle.Top;
            this.klblMode.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.klblMode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(57)))), ((int)(((byte)(91)))));
            this.klblMode.Location = new System.Drawing.Point(0, 44);
            this.klblMode.Name = "klblMode";
            this.klblMode.Size = new System.Drawing.Size(784, 22);
            this.klblMode.Text = "Editor mode: Krypton (default).";
            this.klblMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // klblInstructions
            //
            this.klblInstructions.AutoSize = false;
            this.klblInstructions.Dock = System.Windows.Forms.DockStyle.Top;
            this.klblInstructions.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.klblInstructions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(57)))), ((int)(((byte)(91)))));
            this.klblInstructions.Location = new System.Drawing.Point(0, 0);
            this.klblInstructions.Name = "klblInstructions";
            this.klblInstructions.Size = new System.Drawing.Size(784, 44);
            this.klblInstructions.TabIndex = 0;
            this.klblInstructions.Text = "Issue #4876: toggle Use Krypton editors, then click the ellipsis on Image, MultilineText, Lines, FolderPath, Items, or ButtonSpecs. Runtime property-grid editing shows the switch. Visual Studio designer invocation is a separate check.";
            //
            // KryptonDesignerEditorSelectionDemo
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.kryptonPanelRoot);
            this.Name = "KryptonDesignerEditorSelectionDemo";
            this.Text = "4876 Krypton / Native Editors";
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanelRoot)).EndInit();
            this.kryptonPanelRoot.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kpnlHeader)).EndInit();
            this.kpnlHeader.ResumeLayout(false);
            this.kpnlHeader.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private Krypton.Toolkit.KryptonManager kryptonManager;
        private Krypton.Toolkit.KryptonPanel kryptonPanelRoot;
        private Krypton.Toolkit.KryptonPanel kpnlHeader;
        private Krypton.Toolkit.KryptonWrapLabel klblInstructions;
        private Krypton.Toolkit.KryptonWrapLabel klblMode;
        private Krypton.Toolkit.KryptonCheckBox kchkUseKryptonEditors;
        private Krypton.Toolkit.KryptonButton kbtnLightTheme;
        private Krypton.Toolkit.KryptonButton kbtnDarkTheme;
        private Krypton.Toolkit.KryptonPropertyGrid kpgSample;
    }
}
