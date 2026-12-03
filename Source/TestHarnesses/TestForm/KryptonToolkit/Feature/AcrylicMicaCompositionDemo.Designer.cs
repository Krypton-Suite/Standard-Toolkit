#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace TestForm;

partial class AcrylicMicaCompositionDemo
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

    private void InitializeComponent()
    {
        this.lblInstructions = new Krypton.Toolkit.KryptonWrapLabel();
        this.lblBackdrop = new Krypton.Toolkit.KryptonLabel();
        this.cmbBackdrop = new Krypton.Toolkit.KryptonComboBox();
        this.lblSupport = new Krypton.Toolkit.KryptonLabel();
        this.lblTint = new Krypton.Toolkit.KryptonLabel();
        this.numTint = new System.Windows.Forms.NumericUpDown();
        this.btnTint = new Krypton.Toolkit.KryptonButton();
        this.chkExtendCaption = new Krypton.Toolkit.KryptonCheckBox();
        this.lblTitleBar = new Krypton.Toolkit.KryptonLabel();
        this.cmbTitleBar = new Krypton.Toolkit.KryptonComboBox();
        this.lblPalette = new Krypton.Toolkit.KryptonLabel();
        this.cmbPalette = new Krypton.Toolkit.KryptonComboBox();
        this.split = new Krypton.Toolkit.KryptonSplitContainer();
        this.acrylicPane = new Krypton.Toolkit.KryptonAcrylicPanel();
        this.lblPane = new Krypton.Toolkit.KryptonWrapLabel();
        this.hoverPanel = new Krypton.Toolkit.KryptonAcrylicPanel();
        this.lblHover = new Krypton.Toolkit.KryptonWrapLabel();
        this.standardPanel = new System.Windows.Forms.Panel();
        this.lblStandard = new System.Windows.Forms.Label();
        this.btnTransient = new Krypton.Toolkit.KryptonButton();
        this.transientPanel = new Krypton.Toolkit.KryptonAcrylicPanel();
        this.lblTransient = new Krypton.Toolkit.KryptonWrapLabel();
        this.btnDesktopWindow = new Krypton.Toolkit.KryptonButton();
        this.btnPlainForm = new Krypton.Toolkit.KryptonButton();
        this.txtDiagnostics = new Krypton.Toolkit.KryptonTextBox();
        ((System.ComponentModel.ISupportInitialize)(this.cmbBackdrop)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numTint)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.cmbTitleBar)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.cmbPalette)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.split)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.split.Panel1)).BeginInit();
        this.split.Panel1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.split.Panel2)).BeginInit();
        this.split.Panel2.SuspendLayout();
        this.split.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.acrylicPane)).BeginInit();
        this.acrylicPane.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.hoverPanel)).BeginInit();
        this.hoverPanel.SuspendLayout();
        this.standardPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.transientPanel)).BeginInit();
        this.transientPanel.SuspendLayout();
        this.SuspendLayout();
        // 
        // lblInstructions
        // 
        this.lblInstructions.AutoSize = false;
        this.lblInstructions.Location = new System.Drawing.Point(16, 8);
        this.lblInstructions.Name = "lblInstructions";
        this.lblInstructions.Size = new System.Drawing.Size(960, 52);
        this.lblInstructions.TabIndex = 0;
        this.lblInstructions.Text = "The backdrop is the material behind this window. The panels are simulated Acrylic, not desktop Acrylic or Mica. Unsupported materials stay listed so the diagnostics can explain the fallback.";
        // 
        // lblBackdrop
        // 
        this.lblBackdrop.Location = new System.Drawing.Point(16, 68);
        this.lblBackdrop.Name = "lblBackdrop";
        this.lblBackdrop.Size = new System.Drawing.Size(70, 20);
        this.lblBackdrop.TabIndex = 1;
        this.lblBackdrop.Values.Text = "Backdrop";
        // 
        // cmbBackdrop
        // 
        this.cmbBackdrop.DropDownWidth = 180;
        this.cmbBackdrop.Location = new System.Drawing.Point(96, 64);
        this.cmbBackdrop.Name = "cmbBackdrop";
        this.cmbBackdrop.Size = new System.Drawing.Size(180, 22);
        this.cmbBackdrop.TabIndex = 2;
        this.cmbBackdrop.SelectedIndexChanged += new System.EventHandler(this.OnBackdropChanged);
        // 
        // lblSupport
        // 
        this.lblSupport.Location = new System.Drawing.Point(288, 66);
        this.lblSupport.Name = "lblSupport";
        this.lblSupport.Size = new System.Drawing.Size(680, 22);
        this.lblSupport.TabIndex = 3;
        this.lblSupport.Values.Text = "Support";
        // 
        // lblTint
        // 
        this.lblTint.Location = new System.Drawing.Point(16, 100);
        this.lblTint.Name = "lblTint";
        this.lblTint.Size = new System.Drawing.Size(70, 20);
        this.lblTint.TabIndex = 4;
        this.lblTint.Values.Text = "Tint %";
        // 
        // numTint
        // 
        this.numTint.Location = new System.Drawing.Point(96, 98);
        this.numTint.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
        this.numTint.Name = "numTint";
        this.numTint.Size = new System.Drawing.Size(64, 23);
        this.numTint.TabIndex = 5;
        this.numTint.Value = new decimal(new int[] { 60, 0, 0, 0 });
        this.numTint.ValueChanged += new System.EventHandler(this.OnTintChanged);
        // 
        // btnTint
        // 
        this.btnTint.Location = new System.Drawing.Point(172, 94);
        this.btnTint.Name = "btnTint";
        this.btnTint.Size = new System.Drawing.Size(104, 28);
        this.btnTint.TabIndex = 6;
        this.btnTint.Values.Text = "Tint colour";
        this.btnTint.Click += new System.EventHandler(this.OnTintColourClick);
        // 
        // chkExtendCaption
        // 
        this.chkExtendCaption.Location = new System.Drawing.Point(288, 96);
        this.chkExtendCaption.Name = "chkExtendCaption";
        this.chkExtendCaption.Size = new System.Drawing.Size(220, 24);
        this.chkExtendCaption.TabIndex = 7;
        this.chkExtendCaption.Values.Text = "Extend backdrop into caption";
        this.chkExtendCaption.CheckedChanged += new System.EventHandler(this.OnExtendCaptionChanged);
        // 
        // lblTitleBar
        // 
        this.lblTitleBar.Location = new System.Drawing.Point(520, 100);
        this.lblTitleBar.Name = "lblTitleBar";
        this.lblTitleBar.Size = new System.Drawing.Size(64, 20);
        this.lblTitleBar.TabIndex = 8;
        this.lblTitleBar.Values.Text = "Title bar";
        // 
        // cmbTitleBar
        // 
        this.cmbTitleBar.DropDownWidth = 140;
        this.cmbTitleBar.Location = new System.Drawing.Point(590, 96);
        this.cmbTitleBar.Name = "cmbTitleBar";
        this.cmbTitleBar.Size = new System.Drawing.Size(140, 22);
        this.cmbTitleBar.TabIndex = 9;
        this.cmbTitleBar.SelectedIndexChanged += new System.EventHandler(this.OnTitleBarChanged);
        // 
        // lblPalette
        // 
        this.lblPalette.Location = new System.Drawing.Point(744, 100);
        this.lblPalette.Name = "lblPalette";
        this.lblPalette.Size = new System.Drawing.Size(52, 20);
        this.lblPalette.TabIndex = 10;
        this.lblPalette.Values.Text = "Palette";
        // 
        // cmbPalette
        // 
        this.cmbPalette.DropDownWidth = 200;
        this.cmbPalette.Location = new System.Drawing.Point(800, 96);
        this.cmbPalette.Name = "cmbPalette";
        this.cmbPalette.Size = new System.Drawing.Size(180, 22);
        this.cmbPalette.TabIndex = 11;
        this.cmbPalette.SelectedIndexChanged += new System.EventHandler(this.OnPaletteChanged);
        // 
        // split
        // 
        this.split.Location = new System.Drawing.Point(16, 148);
        this.split.Name = "split";
        this.split.Size = new System.Drawing.Size(964, 340);
        this.split.SplitterDistance = 300;
        this.split.TabIndex = 12;
        // 
        // acrylicPane
        // 
        this.acrylicPane.Dock = System.Windows.Forms.DockStyle.Fill;
        this.acrylicPane.Name = "acrylicPane";
        this.acrylicPane.TabIndex = 0;
        this.acrylicPane.Controls.Add(this.lblPane);
        // 
        // lblPane
        // 
        this.lblPane.AutoSize = false;
        this.lblPane.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblPane.Name = "lblPane";
        this.lblPane.Padding = new System.Windows.Forms.Padding(12, 12, 12, 0);
        this.lblPane.Size = new System.Drawing.Size(280, 72);
        this.lblPane.TabIndex = 0;
        this.lblPane.Text = "Simulated Acrylic pane. Tint and grain only. This is not the window backdrop.";
        // 
        // hoverPanel
        // 
        this.hoverPanel.EnableHoverEffect = true;
        this.hoverPanel.Location = new System.Drawing.Point(12, 12);
        this.hoverPanel.Name = "hoverPanel";
        this.hoverPanel.Size = new System.Drawing.Size(620, 72);
        this.hoverPanel.TabIndex = 0;
        this.hoverPanel.Controls.Add(this.lblHover);
        // 
        // lblHover
        // 
        this.lblHover.AutoSize = false;
        this.lblHover.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblHover.Name = "lblHover";
        this.lblHover.Padding = new System.Windows.Forms.Padding(12, 12, 12, 0);
        this.lblHover.Size = new System.Drawing.Size(620, 72);
        this.lblHover.TabIndex = 0;
        this.lblHover.Text = "Hover or focus this simulated surface. Disabled controls do not animate.";
        // 
        // standardPanel
        // 
        this.standardPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.standardPanel.Location = new System.Drawing.Point(12, 96);
        this.standardPanel.Name = "standardPanel";
        this.standardPanel.Size = new System.Drawing.Size(620, 52);
        this.standardPanel.TabIndex = 1;
        this.standardPanel.Controls.Add(this.lblStandard);
        // 
        // lblStandard
        // 
        this.lblStandard.AutoSize = true;
        this.lblStandard.Location = new System.Drawing.Point(8, 8);
        this.lblStandard.MaximumSize = new System.Drawing.Size(590, 0);
        this.lblStandard.Name = "lblStandard";
        this.lblStandard.Size = new System.Drawing.Size(420, 30);
        this.lblStandard.TabIndex = 0;
        this.lblStandard.Text = "Ordinary Panel. Opaque comparison, not a composition material.";
        // 
        // btnTransient
        // 
        this.btnTransient.Location = new System.Drawing.Point(12, 160);
        this.btnTransient.Name = "btnTransient";
        this.btnTransient.Size = new System.Drawing.Size(180, 28);
        this.btnTransient.TabIndex = 2;
        this.btnTransient.Values.Text = "Show transient panel";
        this.btnTransient.Click += new System.EventHandler(this.OnTransientClick);
        // 
        // transientPanel
        // 
        this.transientPanel.Location = new System.Drawing.Point(204, 156);
        this.transientPanel.Name = "transientPanel";
        this.transientPanel.Size = new System.Drawing.Size(428, 64);
        this.transientPanel.TabIndex = 3;
        this.transientPanel.Visible = false;
        this.transientPanel.Controls.Add(this.lblTransient);
        // 
        // lblTransient
        // 
        this.lblTransient.AutoSize = false;
        this.lblTransient.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblTransient.Name = "lblTransient";
        this.lblTransient.Padding = new System.Windows.Forms.Padding(12, 8, 12, 0);
        this.lblTransient.Size = new System.Drawing.Size(428, 64);
        this.lblTransient.TabIndex = 0;
        this.lblTransient.Text = "Transient simulated surface. It does not sample the desktop.";
        // 
        // btnDesktopWindow
        // 
        this.btnDesktopWindow.Location = new System.Drawing.Point(12, 236);
        this.btnDesktopWindow.Name = "btnDesktopWindow";
        this.btnDesktopWindow.Size = new System.Drawing.Size(220, 28);
        this.btnDesktopWindow.TabIndex = 4;
        this.btnDesktopWindow.Values.Text = "Open Desktop Acrylic window";
        this.btnDesktopWindow.Click += new System.EventHandler(this.OnDesktopWindowClick);
        // 
        // btnPlainForm
        // 
        this.btnPlainForm.Location = new System.Drawing.Point(244, 236);
        this.btnPlainForm.Name = "btnPlainForm";
        this.btnPlainForm.Size = new System.Drawing.Size(220, 28);
        this.btnPlainForm.TabIndex = 5;
        this.btnPlainForm.Values.Text = "Open ordinary Form";
        this.btnPlainForm.Click += new System.EventHandler(this.OnPlainFormClick);
        // 
        // txtDiagnostics
        // 
        this.txtDiagnostics.Location = new System.Drawing.Point(16, 500);
        this.txtDiagnostics.Multiline = true;
        this.txtDiagnostics.Name = "txtDiagnostics";
        this.txtDiagnostics.ReadOnly = true;
        this.txtDiagnostics.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtDiagnostics.Size = new System.Drawing.Size(964, 220);
        this.txtDiagnostics.TabIndex = 13;
        // 
        // AcrylicMicaCompositionDemo
        // 
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(996, 736);
        this.Controls.Add(this.txtDiagnostics);
        this.Controls.Add(this.split);
        this.Controls.Add(this.cmbPalette);
        this.Controls.Add(this.lblPalette);
        this.Controls.Add(this.cmbTitleBar);
        this.Controls.Add(this.lblTitleBar);
        this.Controls.Add(this.chkExtendCaption);
        this.Controls.Add(this.btnTint);
        this.Controls.Add(this.numTint);
        this.Controls.Add(this.lblTint);
        this.Controls.Add(this.lblSupport);
        this.Controls.Add(this.cmbBackdrop);
        this.Controls.Add(this.lblBackdrop);
        this.Controls.Add(this.lblInstructions);
        this.Name = "AcrylicMicaCompositionDemo";
        this.Text = "Acrylic and Mica";
        this.split.Panel1.Controls.Add(this.acrylicPane);
        this.split.Panel2.Controls.Add(this.hoverPanel);
        this.split.Panel2.Controls.Add(this.standardPanel);
        this.split.Panel2.Controls.Add(this.btnTransient);
        this.split.Panel2.Controls.Add(this.transientPanel);
        this.split.Panel2.Controls.Add(this.btnDesktopWindow);
        this.split.Panel2.Controls.Add(this.btnPlainForm);
        ((System.ComponentModel.ISupportInitialize)(this.cmbBackdrop)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numTint)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.cmbTitleBar)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.cmbPalette)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.split.Panel1)).EndInit();
        this.split.Panel1.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.split.Panel2)).EndInit();
        this.split.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.split)).EndInit();
        this.split.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.acrylicPane)).EndInit();
        this.acrylicPane.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.hoverPanel)).EndInit();
        this.hoverPanel.ResumeLayout(false);
        this.standardPanel.ResumeLayout(false);
        this.standardPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.transientPanel)).EndInit();
        this.transientPanel.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private Krypton.Toolkit.KryptonWrapLabel lblInstructions;
    private Krypton.Toolkit.KryptonLabel lblBackdrop;
    private Krypton.Toolkit.KryptonComboBox cmbBackdrop;
    private Krypton.Toolkit.KryptonLabel lblSupport;
    private Krypton.Toolkit.KryptonLabel lblTint;
    private System.Windows.Forms.NumericUpDown numTint;
    private Krypton.Toolkit.KryptonButton btnTint;
    private Krypton.Toolkit.KryptonCheckBox chkExtendCaption;
    private Krypton.Toolkit.KryptonLabel lblTitleBar;
    private Krypton.Toolkit.KryptonComboBox cmbTitleBar;
    private Krypton.Toolkit.KryptonLabel lblPalette;
    private Krypton.Toolkit.KryptonComboBox cmbPalette;
    private Krypton.Toolkit.KryptonSplitContainer split;
    private Krypton.Toolkit.KryptonAcrylicPanel acrylicPane;
    private Krypton.Toolkit.KryptonWrapLabel lblPane;
    private Krypton.Toolkit.KryptonAcrylicPanel hoverPanel;
    private Krypton.Toolkit.KryptonWrapLabel lblHover;
    private System.Windows.Forms.Panel standardPanel;
    private System.Windows.Forms.Label lblStandard;
    private Krypton.Toolkit.KryptonButton btnTransient;
    private Krypton.Toolkit.KryptonAcrylicPanel transientPanel;
    private Krypton.Toolkit.KryptonWrapLabel lblTransient;
    private Krypton.Toolkit.KryptonButton btnDesktopWindow;
    private Krypton.Toolkit.KryptonButton btnPlainForm;
    private Krypton.Toolkit.KryptonTextBox txtDiagnostics;
}
