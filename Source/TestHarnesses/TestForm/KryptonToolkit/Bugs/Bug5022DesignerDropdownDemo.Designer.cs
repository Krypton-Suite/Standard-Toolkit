namespace TestForm
{
    partial class Bug5022DesignerDropdownDemo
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
            this.components = new System.ComponentModel.Container();
            this.kryptonSplitContainer1 = new Krypton.Toolkit.KryptonSplitContainer();
            this.kryptonWrapLabel1 = new Krypton.Toolkit.KryptonWrapLabel();
            this.kbtnSelectManager = new Krypton.Toolkit.KryptonButton();
            this.kbtnSelectButton = new Krypton.Toolkit.KryptonButton();
            this.kbtnSelectColour = new Krypton.Toolkit.KryptonButton();
            this.kbtnSelectPalette = new Krypton.Toolkit.KryptonButton();
            this.kbtnEnumerate = new Krypton.Toolkit.KryptonButton();
            this.klblStatus = new Krypton.Toolkit.KryptonWrapLabel();
            this.kryptonButton1 = new Krypton.Toolkit.KryptonButton();
            this.kryptonPanel1 = new Krypton.Toolkit.KryptonPanel();
            this.kryptonColorButton1 = new Krypton.Toolkit.KryptonColorButton();
            this.buttonNative = new System.Windows.Forms.Button();
            this.kryptonPropertyGrid1 = new Krypton.Toolkit.KryptonPropertyGrid();
            this.kryptonManager1 = new Krypton.Toolkit.KryptonManager(this.components);
            this.kryptonPalette1 = new Krypton.Toolkit.KryptonCustomPaletteBase(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonSplitContainer1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonSplitContainer1.Panel1)).BeginInit();
            this.kryptonSplitContainer1.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonSplitContainer1.Panel2)).BeginInit();
            this.kryptonSplitContainer1.Panel2.SuspendLayout();
            this.kryptonSplitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel1)).BeginInit();
            this.SuspendLayout();
            // 
            // kryptonSplitContainer1
            // 
            this.kryptonSplitContainer1.Cursor = System.Windows.Forms.Cursors.Default;
            this.kryptonSplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonSplitContainer1.Location = new System.Drawing.Point(0, 0);
            this.kryptonSplitContainer1.Name = "kryptonSplitContainer1";
            // 
            // kryptonSplitContainer1.Panel1
            // 
            this.kryptonSplitContainer1.Panel1.Controls.Add(this.buttonNative);
            this.kryptonSplitContainer1.Panel1.Controls.Add(this.kryptonColorButton1);
            this.kryptonSplitContainer1.Panel1.Controls.Add(this.kryptonPanel1);
            this.kryptonSplitContainer1.Panel1.Controls.Add(this.kryptonButton1);
            this.kryptonSplitContainer1.Panel1.Controls.Add(this.klblStatus);
            this.kryptonSplitContainer1.Panel1.Controls.Add(this.kbtnEnumerate);
            this.kryptonSplitContainer1.Panel1.Controls.Add(this.kbtnSelectPalette);
            this.kryptonSplitContainer1.Panel1.Controls.Add(this.kbtnSelectColour);
            this.kryptonSplitContainer1.Panel1.Controls.Add(this.kbtnSelectButton);
            this.kryptonSplitContainer1.Panel1.Controls.Add(this.kbtnSelectManager);
            this.kryptonSplitContainer1.Panel1.Controls.Add(this.kryptonWrapLabel1);
            // 
            // kryptonSplitContainer1.Panel2
            // 
            this.kryptonSplitContainer1.Panel2.Controls.Add(this.kryptonPropertyGrid1);
            this.kryptonSplitContainer1.Size = new System.Drawing.Size(1100, 640);
            this.kryptonSplitContainer1.SplitterDistance = 560;
            this.kryptonSplitContainer1.TabIndex = 0;
            // 
            // kryptonWrapLabel1
            // 
            this.kryptonWrapLabel1.AutoSize = false;
            this.kryptonWrapLabel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.kryptonWrapLabel1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.kryptonWrapLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(57)))), ((int)(((byte)(91)))));
            this.kryptonWrapLabel1.Location = new System.Drawing.Point(0, 0);
            this.kryptonWrapLabel1.Name = "kryptonWrapLabel1";
            this.kryptonWrapLabel1.Size = new System.Drawing.Size(560, 88);
            this.kryptonWrapLabel1.TabIndex = 0;
            this.kryptonWrapLabel1.Text = "Issue #5022: Visual Studio froze when opening PaletteMode or colour drop-downs. Select a component, then open GlobalPaletteMode, PaletteMode, BasePaletteMode, SelectedColor, and a StateCommon colour. Extra themes must still appear. Colour drop-downs use the stock editor.";
            // 
            // kbtnSelectManager
            // 
            this.kbtnSelectManager.Location = new System.Drawing.Point(16, 100);
            this.kbtnSelectManager.Name = "kbtnSelectManager";
            this.kbtnSelectManager.Size = new System.Drawing.Size(160, 32);
            this.kbtnSelectManager.TabIndex = 1;
            this.kbtnSelectManager.Values.Text = "Select manager";
            this.kbtnSelectManager.Click += new System.EventHandler(this.kbtnSelectManager_Click);
            // 
            // kbtnSelectButton
            // 
            this.kbtnSelectButton.Location = new System.Drawing.Point(188, 100);
            this.kbtnSelectButton.Name = "kbtnSelectButton";
            this.kbtnSelectButton.Size = new System.Drawing.Size(160, 32);
            this.kbtnSelectButton.TabIndex = 2;
            this.kbtnSelectButton.Values.Text = "Select button";
            this.kbtnSelectButton.Click += new System.EventHandler(this.kbtnSelectButton_Click);
            // 
            // kbtnSelectColour
            // 
            this.kbtnSelectColour.Location = new System.Drawing.Point(360, 100);
            this.kbtnSelectColour.Name = "kbtnSelectColour";
            this.kbtnSelectColour.Size = new System.Drawing.Size(160, 32);
            this.kbtnSelectColour.TabIndex = 3;
            this.kbtnSelectColour.Values.Text = "Select colour button";
            this.kbtnSelectColour.Click += new System.EventHandler(this.kbtnSelectColour_Click);
            // 
            // kbtnSelectPalette
            // 
            this.kbtnSelectPalette.Location = new System.Drawing.Point(16, 140);
            this.kbtnSelectPalette.Name = "kbtnSelectPalette";
            this.kbtnSelectPalette.Size = new System.Drawing.Size(160, 32);
            this.kbtnSelectPalette.TabIndex = 4;
            this.kbtnSelectPalette.Values.Text = "Select palette";
            this.kbtnSelectPalette.Click += new System.EventHandler(this.kbtnSelectPalette_Click);
            // 
            // kbtnEnumerate
            // 
            this.kbtnEnumerate.Location = new System.Drawing.Point(188, 140);
            this.kbtnEnumerate.Name = "kbtnEnumerate";
            this.kbtnEnumerate.Size = new System.Drawing.Size(160, 32);
            this.kbtnEnumerate.TabIndex = 5;
            this.kbtnEnumerate.Values.Text = "Enumerate palettes";
            this.kbtnEnumerate.Click += new System.EventHandler(this.kbtnEnumerate_Click);
            // 
            // klblStatus
            // 
            this.klblStatus.AutoSize = false;
            this.klblStatus.Location = new System.Drawing.Point(16, 184);
            this.klblStatus.Name = "klblStatus";
            this.klblStatus.Size = new System.Drawing.Size(528, 72);
            this.klblStatus.TabIndex = 6;
            this.klblStatus.Text = "Palette enumeration status.";
            // 
            // kryptonButton1
            // 
            this.kryptonButton1.Location = new System.Drawing.Point(16, 268);
            this.kryptonButton1.Name = "kryptonButton1";
            this.kryptonButton1.Size = new System.Drawing.Size(160, 32);
            this.kryptonButton1.TabIndex = 7;
            this.kryptonButton1.Values.Text = "KryptonButton";
            // 
            // kryptonPanel1
            // 
            this.kryptonPanel1.Location = new System.Drawing.Point(188, 268);
            this.kryptonPanel1.Name = "kryptonPanel1";
            this.kryptonPanel1.Size = new System.Drawing.Size(332, 80);
            this.kryptonPanel1.TabIndex = 8;
            // 
            // kryptonColorButton1
            // 
            this.kryptonColorButton1.Location = new System.Drawing.Point(16, 360);
            this.kryptonColorButton1.Name = "kryptonColorButton1";
            this.kryptonColorButton1.SelectedColor = System.Drawing.Color.Red;
            this.kryptonColorButton1.Size = new System.Drawing.Size(160, 32);
            this.kryptonColorButton1.TabIndex = 9;
            this.kryptonColorButton1.Values.Text = "Color";
            // 
            // buttonNative
            // 
            this.buttonNative.Location = new System.Drawing.Point(188, 360);
            this.buttonNative.Name = "buttonNative";
            this.buttonNative.Size = new System.Drawing.Size(160, 32);
            this.buttonNative.TabIndex = 10;
            this.buttonNative.Text = "Native Button";
            this.buttonNative.UseVisualStyleBackColor = true;
            // 
            // kryptonPropertyGrid1
            // 
            this.kryptonPropertyGrid1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonPropertyGrid1.Location = new System.Drawing.Point(0, 0);
            this.kryptonPropertyGrid1.Name = "kryptonPropertyGrid1";
            this.kryptonPropertyGrid1.Padding = new System.Windows.Forms.Padding(1);
            this.kryptonPropertyGrid1.Size = new System.Drawing.Size(536, 640);
            this.kryptonPropertyGrid1.TabIndex = 0;
            this.kryptonPropertyGrid1.Text = "kryptonPropertyGrid1";
            // 
            // kryptonPalette1
            // 
            this.kryptonPalette1.BasePaletteMode = Krypton.Toolkit.PaletteMode.Microsoft365Blue;
            // 
            // Bug5022DesignerDropdownDemo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Controls.Add(this.kryptonSplitContainer1);
            this.Name = "Bug5022DesignerDropdownDemo";
            this.Text = "Bug #5022 - Designer palette and colour drop-downs";
            ((System.ComponentModel.ISupportInitialize)(this.kryptonSplitContainer1.Panel1)).EndInit();
            this.kryptonSplitContainer1.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonSplitContainer1.Panel2)).EndInit();
            this.kryptonSplitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonSplitContainer1)).EndInit();
            this.kryptonSplitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private KryptonSplitContainer kryptonSplitContainer1;
        private KryptonWrapLabel kryptonWrapLabel1;
        private KryptonButton kbtnSelectManager;
        private KryptonButton kbtnSelectButton;
        private KryptonButton kbtnSelectColour;
        private KryptonButton kbtnSelectPalette;
        private KryptonButton kbtnEnumerate;
        private KryptonWrapLabel klblStatus;
        private KryptonButton kryptonButton1;
        private KryptonPanel kryptonPanel1;
        private KryptonColorButton kryptonColorButton1;
        private System.Windows.Forms.Button buttonNative;
        private KryptonPropertyGrid kryptonPropertyGrid1;
        private KryptonManager kryptonManager1;
        private KryptonCustomPaletteBase kryptonPalette1;
    }
}
