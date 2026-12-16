#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2027 - 2027. All rights reserved.
 *
 */
#endregion

namespace TestForm;

partial class KryptonSpreadsheetDemo
{
    private System.ComponentModel.IContainer components = null;
    private KryptonPanel panelCommands;
    private FlowLayoutPanel flowCommands;
    private KryptonLabel labelHelp;
    private KryptonButton buttonUndo;
    private KryptonButton buttonRedo;
    private KryptonButton buttonBold;
    private KryptonButton buttonSort;
    private KryptonButton buttonFilter;
    private KryptonButton buttonClearFilter;
    private KryptonButton buttonSheet;
    private KryptonButton buttonLight;
    private KryptonButton buttonDark;
    private KryptonButton buttonPreview;
    private KryptonSpreadsheet spreadsheet;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.panelCommands = new KryptonPanel();
        this.flowCommands = new FlowLayoutPanel();
        this.labelHelp = new KryptonLabel();
        this.buttonUndo = new KryptonButton();
        this.buttonRedo = new KryptonButton();
        this.buttonBold = new KryptonButton();
        this.buttonSort = new KryptonButton();
        this.buttonFilter = new KryptonButton();
        this.buttonClearFilter = new KryptonButton();
        this.buttonSheet = new KryptonButton();
        this.buttonLight = new KryptonButton();
        this.buttonDark = new KryptonButton();
        this.buttonPreview = new KryptonButton();
        this.spreadsheet = new KryptonSpreadsheet();
        ((System.ComponentModel.ISupportInitialize)this.panelCommands).BeginInit();
        this.panelCommands.SuspendLayout();
        this.flowCommands.SuspendLayout();
        this.SuspendLayout();
        // 
        // panelCommands
        // 
        this.panelCommands.Controls.Add(this.flowCommands);
        this.panelCommands.Controls.Add(this.labelHelp);
        this.panelCommands.Dock = DockStyle.Top;
        this.panelCommands.Location = new Point(0, 0);
        this.panelCommands.Name = "panelCommands";
        this.panelCommands.Size = new Size(1100, 120);
        this.panelCommands.TabIndex = 0;
        // 
        // flowCommands
        // 
        this.flowCommands.Controls.Add(this.buttonUndo);
        this.flowCommands.Controls.Add(this.buttonRedo);
        this.flowCommands.Controls.Add(this.buttonBold);
        this.flowCommands.Controls.Add(this.buttonSort);
        this.flowCommands.Controls.Add(this.buttonFilter);
        this.flowCommands.Controls.Add(this.buttonClearFilter);
        this.flowCommands.Controls.Add(this.buttonSheet);
        this.flowCommands.Controls.Add(this.buttonLight);
        this.flowCommands.Controls.Add(this.buttonDark);
        this.flowCommands.Controls.Add(this.buttonPreview);
        this.flowCommands.Dock = DockStyle.Fill;
        this.flowCommands.Location = new Point(0, 0);
        this.flowCommands.Name = "flowCommands";
        this.flowCommands.Padding = new Padding(8, 4, 8, 4);
        this.flowCommands.Size = new Size(1100, 72);
        this.flowCommands.TabIndex = 0;
        // 
        // labelHelp
        // 
        this.labelHelp.AutoSize = false;
        this.labelHelp.Dock = DockStyle.Top;
        this.labelHelp.Name = "labelHelp";
        this.labelHelp.Size = new Size(1100, 36);
        this.labelHelp.Values.Text = "Type values or formulas. Enter commits the formula bar. Ctrl+C, Ctrl+V, Ctrl+Z, and the sheet tabs exercise copy, paste, undo, and worksheets.";
        // 
        // buttonUndo
        // 
        this.buttonUndo.AutoSize = false;
        this.buttonUndo.Name = "buttonUndo";
        this.buttonUndo.Size = new Size(72, 28);
        this.buttonUndo.Text = "Undo";
        this.buttonUndo.Click += new EventHandler(this.buttonUndo_Click);
        // 
        // buttonRedo
        // 
        this.buttonRedo.AutoSize = false;
        this.buttonRedo.Name = "buttonRedo";
        this.buttonRedo.Size = new Size(72, 28);
        this.buttonRedo.Text = "Redo";
        this.buttonRedo.Click += new EventHandler(this.buttonRedo_Click);
        // 
        // buttonBold
        // 
        this.buttonBold.AutoSize = false;
        this.buttonBold.Name = "buttonBold";
        this.buttonBold.Size = new Size(64, 28);
        this.buttonBold.Text = "Bold";
        this.buttonBold.Click += new EventHandler(this.buttonBold_Click);
        // 
        // buttonSort
        // 
        this.buttonSort.AutoSize = false;
        this.buttonSort.Name = "buttonSort";
        this.buttonSort.Size = new Size(64, 28);
        this.buttonSort.Text = "Sort";
        this.buttonSort.Click += new EventHandler(this.buttonSort_Click);
        // 
        // buttonFilter
        // 
        this.buttonFilter.AutoSize = false;
        this.buttonFilter.Name = "buttonFilter";
        this.buttonFilter.Size = new Size(72, 28);
        this.buttonFilter.Text = "Filter";
        this.buttonFilter.Click += new EventHandler(this.buttonFilter_Click);
        // 
        // buttonClearFilter
        // 
        this.buttonClearFilter.AutoSize = false;
        this.buttonClearFilter.Name = "buttonClearFilter";
        this.buttonClearFilter.Size = new Size(104, 28);
        this.buttonClearFilter.Text = "Clear filter";
        this.buttonClearFilter.Click += new EventHandler(this.buttonClearFilter_Click);
        // 
        // buttonSheet
        // 
        this.buttonSheet.AutoSize = false;
        this.buttonSheet.Name = "buttonSheet";
        this.buttonSheet.Size = new Size(96, 28);
        this.buttonSheet.Text = "Add sheet";
        this.buttonSheet.Click += new EventHandler(this.buttonSheet_Click);
        // 
        // buttonLight
        // 
        this.buttonLight.AutoSize = false;
        this.buttonLight.Name = "buttonLight";
        this.buttonLight.Size = new Size(64, 28);
        this.buttonLight.Text = "Light";
        this.buttonLight.Click += new EventHandler(this.buttonLight_Click);
        // 
        // buttonDark
        // 
        this.buttonDark.AutoSize = false;
        this.buttonDark.Name = "buttonDark";
        this.buttonDark.Size = new Size(64, 28);
        this.buttonDark.Text = "Dark";
        this.buttonDark.Click += new EventHandler(this.buttonDark_Click);
        // 
        // buttonPreview
        // 
        this.buttonPreview.AutoSize = false;
        this.buttonPreview.Name = "buttonPreview";
        this.buttonPreview.Size = new Size(120, 28);
        this.buttonPreview.Text = "Print preview";
        this.buttonPreview.Click += new EventHandler(this.buttonPreview_Click);
        // 
        // spreadsheet
        // 
        this.spreadsheet.Dock = DockStyle.Fill;
        this.spreadsheet.Location = new Point(0, 120);
        this.spreadsheet.Name = "spreadsheet";
        this.spreadsheet.Size = new Size(1100, 580);
        this.spreadsheet.TabIndex = 1;
        // 
        // KryptonSpreadsheetDemo
        // 
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(1100, 700);
        this.Controls.Add(this.spreadsheet);
        this.Controls.Add(this.panelCommands);
        this.Name = "KryptonSpreadsheetDemo";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Text = "KryptonSpreadsheet";
        this.Load += new EventHandler(this.KryptonSpreadsheetDemo_Load);
        ((System.ComponentModel.ISupportInitialize)this.panelCommands).EndInit();
        this.panelCommands.ResumeLayout(false);
        this.flowCommands.ResumeLayout(false);
        this.flowCommands.PerformLayout();
        this.ResumeLayout(false);
    }
}
