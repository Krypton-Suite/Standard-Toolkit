#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac, Ahmed Abdelhameed, tobitege, KamaniAR, Lesandro Gotardo (aka lesandrog), Jorge A. Avilés (aka mcpbcs) et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace Krypton.Toolkit.Utilities
{
    partial class VisualKryptonThemeCollectionEditorForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VisualKryptonThemeCollectionEditorForm));
            this.kpnlMain = new Krypton.Toolkit.KryptonPanel();
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.tlpPath = new System.Windows.Forms.TableLayoutPanel();
            this.klblCollectionPath = new Krypton.Toolkit.KryptonLabel();
            this.ktxtCollectionPath = new Krypton.Toolkit.KryptonTextBox();
            this.kbtnBrowse = new Krypton.Toolkit.KryptonButton();
            this.tlpName = new System.Windows.Forms.TableLayoutPanel();
            this.klblCollectionName = new Krypton.Toolkit.KryptonLabel();
            this.ktxtCollectionName = new Krypton.Toolkit.KryptonTextBox();
            this.kbtnSaveName = new Krypton.Toolkit.KryptonButton();
            this.tlpThemes = new System.Windows.Forms.TableLayoutPanel();
            this.klblThemes = new Krypton.Toolkit.KryptonLabel();
            this.kcmbView = new Krypton.Toolkit.KryptonComboBox();
            this.klvThemes = new Krypton.Toolkit.KryptonListView();
            this.columnTheme = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnFolder = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.imageListLarge = new System.Windows.Forms.ImageList(this.components);
            this.imageListSmall = new System.Windows.Forms.ImageList(this.components);
            this.tlpButtons = new System.Windows.Forms.TableLayoutPanel();
            this.kbtnExtract = new Krypton.Toolkit.KryptonButton();
            this.kbtnAdd = new Krypton.Toolkit.KryptonButton();
            this.kbtnRemove = new Krypton.Toolkit.KryptonButton();
            this.kbtnEdit = new Krypton.Toolkit.KryptonButton();
            this.kbtnClose = new Krypton.Toolkit.KryptonButton();
            this.klblStatus = new Krypton.Toolkit.KryptonLabel();
            ((System.ComponentModel.ISupportInitialize)(this.kpnlMain)).BeginInit();
            this.kpnlMain.SuspendLayout();
            this.tlpMain.SuspendLayout();
            this.tlpPath.SuspendLayout();
            this.tlpName.SuspendLayout();
            this.tlpThemes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kcmbView)).BeginInit();
            this.tlpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // kpnlMain
            // 
            this.kpnlMain.Controls.Add(this.tlpMain);
            this.kpnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpnlMain.Location = new System.Drawing.Point(0, 0);
            this.kpnlMain.Name = "kpnlMain";
            this.kpnlMain.Padding = new System.Windows.Forms.Padding(8);
            this.kpnlMain.Size = new System.Drawing.Size(720, 480);
            this.kpnlMain.TabIndex = 0;
            // 
            // tlpMain
            // 
            this.tlpMain.ColumnCount = 1;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Controls.Add(this.tlpPath, 0, 0);
            this.tlpMain.Controls.Add(this.tlpName, 0, 1);
            this.tlpMain.Controls.Add(this.tlpThemes, 0, 2);
            this.tlpMain.Controls.Add(this.klvThemes, 0, 3);
            this.tlpMain.Controls.Add(this.tlpButtons, 0, 4);
            this.tlpMain.Controls.Add(this.klblStatus, 0, 5);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(8, 8);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.RowCount = 6;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpMain.Size = new System.Drawing.Size(704, 464);
            this.tlpMain.TabIndex = 0;
            // 
            // tlpPath
            // 
            this.tlpPath.ColumnCount = 3;
            this.tlpPath.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tlpPath.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPath.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tlpPath.Controls.Add(this.klblCollectionPath, 0, 0);
            this.tlpPath.Controls.Add(this.ktxtCollectionPath, 1, 0);
            this.tlpPath.Controls.Add(this.kbtnBrowse, 2, 0);
            this.tlpPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPath.Location = new System.Drawing.Point(3, 3);
            this.tlpPath.Name = "tlpPath";
            this.tlpPath.RowCount = 1;
            this.tlpPath.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPath.Size = new System.Drawing.Size(698, 30);
            this.tlpPath.TabIndex = 0;
            // 
            // klblCollectionPath
            // 
            this.klblCollectionPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.klblCollectionPath.Location = new System.Drawing.Point(3, 3);
            this.klblCollectionPath.Name = "klblCollectionPath";
            this.klblCollectionPath.Size = new System.Drawing.Size(104, 24);
            this.klblCollectionPath.TabIndex = 0;
            this.klblCollectionPath.Values.Text = "Collection file";
            // 
            // ktxtCollectionPath
            // 
            this.ktxtCollectionPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ktxtCollectionPath.Location = new System.Drawing.Point(113, 3);
            this.ktxtCollectionPath.Name = "ktxtCollectionPath";
            this.ktxtCollectionPath.Size = new System.Drawing.Size(486, 23);
            this.ktxtCollectionPath.TabIndex = 1;
            this.ktxtCollectionPath.Leave += new System.EventHandler(this.ktxtCollectionPath_Leave);
            // 
            // kbtnBrowse
            // 
            this.kbtnBrowse.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kbtnBrowse.Location = new System.Drawing.Point(605, 3);
            this.kbtnBrowse.Name = "kbtnBrowse";
            this.kbtnBrowse.Size = new System.Drawing.Size(90, 24);
            this.kbtnBrowse.TabIndex = 2;
            this.kbtnBrowse.Values.Text = "Browse...";
            this.kbtnBrowse.Click += new System.EventHandler(this.kbtnBrowse_Click);
            // 
            // tlpName
            // 
            this.tlpName.ColumnCount = 3;
            this.tlpName.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tlpName.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpName.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tlpName.Controls.Add(this.klblCollectionName, 0, 0);
            this.tlpName.Controls.Add(this.ktxtCollectionName, 1, 0);
            this.tlpName.Controls.Add(this.kbtnSaveName, 2, 0);
            this.tlpName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpName.Location = new System.Drawing.Point(3, 39);
            this.tlpName.Name = "tlpName";
            this.tlpName.RowCount = 1;
            this.tlpName.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpName.Size = new System.Drawing.Size(698, 30);
            this.tlpName.TabIndex = 1;
            // 
            // klblCollectionName
            // 
            this.klblCollectionName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.klblCollectionName.Location = new System.Drawing.Point(3, 3);
            this.klblCollectionName.Name = "klblCollectionName";
            this.klblCollectionName.Size = new System.Drawing.Size(104, 24);
            this.klblCollectionName.TabIndex = 0;
            this.klblCollectionName.Values.Text = "Collection name";
            // 
            // ktxtCollectionName
            // 
            this.ktxtCollectionName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ktxtCollectionName.Location = new System.Drawing.Point(113, 3);
            this.ktxtCollectionName.Name = "ktxtCollectionName";
            this.ktxtCollectionName.Size = new System.Drawing.Size(486, 23);
            this.ktxtCollectionName.TabIndex = 3;
            // 
            // kbtnSaveName
            // 
            this.kbtnSaveName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kbtnSaveName.Enabled = false;
            this.kbtnSaveName.Location = new System.Drawing.Point(605, 3);
            this.kbtnSaveName.Name = "kbtnSaveName";
            this.kbtnSaveName.Size = new System.Drawing.Size(90, 24);
            this.kbtnSaveName.TabIndex = 4;
            this.kbtnSaveName.Values.Text = "Save name";
            this.kbtnSaveName.Click += new System.EventHandler(this.kbtnSaveName_Click);
            // 
            // tlpThemes
            // 
            this.tlpThemes.ColumnCount = 2;
            this.tlpThemes.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpThemes.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tlpThemes.Controls.Add(this.klblThemes, 0, 0);
            this.tlpThemes.Controls.Add(this.kcmbView, 1, 0);
            this.tlpThemes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpThemes.Location = new System.Drawing.Point(3, 75);
            this.tlpThemes.Name = "tlpThemes";
            this.tlpThemes.RowCount = 1;
            this.tlpThemes.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpThemes.Size = new System.Drawing.Size(698, 26);
            this.tlpThemes.TabIndex = 2;
            // 
            // klblThemes
            // 
            this.klblThemes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.klblThemes.Location = new System.Drawing.Point(3, 3);
            this.klblThemes.Name = "klblThemes";
            this.klblThemes.Size = new System.Drawing.Size(532, 20);
            this.klblThemes.TabIndex = 0;
            this.klblThemes.Values.Text = "Themes in collection";
            // 
            // kcmbView
            // 
            this.kcmbView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kcmbView.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.kcmbView.DropDownWidth = 160;
            this.kcmbView.Location = new System.Drawing.Point(541, 3);
            this.kcmbView.Name = "kcmbView";
            this.kcmbView.Size = new System.Drawing.Size(154, 20);
            this.kcmbView.TabIndex = 1;
            // 
            // klvThemes
            // 
            this.klvThemes.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnTheme,
            this.columnFolder});
            this.klvThemes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.klvThemes.FullRowSelect = true;
            this.klvThemes.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.klvThemes.HideSelection = false;
            this.klvThemes.LargeImageList = this.imageListLarge;
            this.klvThemes.Location = new System.Drawing.Point(3, 107);
            this.klvThemes.MultiSelect = false;
            this.klvThemes.Name = "klvThemes";
            this.klvThemes.ShowItemToolTips = true;
            this.klvThemes.Size = new System.Drawing.Size(698, 286);
            this.klvThemes.SmallImageList = this.imageListSmall;
            this.klvThemes.TabIndex = 5;
            this.klvThemes.View = System.Windows.Forms.View.Details;
            this.klvThemes.ItemActivate += new System.EventHandler(this.klvThemes_ItemActivate);
            this.klvThemes.SelectedIndexChanged += new System.EventHandler(this.klvThemes_SelectedIndexChanged);
            // 
            // columnTheme
            // 
            this.columnTheme.Text = "Theme";
            this.columnTheme.Width = 280;
            // 
            // columnFolder
            // 
            this.columnFolder.Text = "Folder";
            this.columnFolder.Width = 360;
            // 
            // imageListLarge
            // 
            this.imageListLarge.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            this.imageListLarge.ImageSize = new System.Drawing.Size(64, 64);
            this.imageListLarge.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // imageListSmall
            // 
            this.imageListSmall.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            this.imageListSmall.ImageSize = new System.Drawing.Size(16, 16);
            this.imageListSmall.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // tlpButtons
            // 
            this.tlpButtons.ColumnCount = 5;
            this.tlpButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this.tlpButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this.tlpButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this.tlpButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this.tlpButtons.Controls.Add(this.kbtnExtract, 0, 0);
            this.tlpButtons.Controls.Add(this.kbtnAdd, 1, 0);
            this.tlpButtons.Controls.Add(this.kbtnRemove, 2, 0);
            this.tlpButtons.Controls.Add(this.kbtnEdit, 3, 0);
            this.tlpButtons.Controls.Add(this.kbtnClose, 4, 0);
            this.tlpButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpButtons.Location = new System.Drawing.Point(3, 399);
            this.tlpButtons.Name = "tlpButtons";
            this.tlpButtons.RowCount = 1;
            this.tlpButtons.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpButtons.Size = new System.Drawing.Size(698, 34);
            this.tlpButtons.TabIndex = 3;
            // 
            // kbtnExtract
            // 
            this.kbtnExtract.Enabled = false;
            this.kbtnExtract.Location = new System.Drawing.Point(3, 3);
            this.kbtnExtract.Name = "kbtnExtract";
            this.kbtnExtract.Size = new System.Drawing.Size(140, 28);
            this.kbtnExtract.TabIndex = 5;
            this.kbtnExtract.Values.Text = "Extract...";
            this.kbtnExtract.Click += new System.EventHandler(this.kbtnExtract_Click);
            // 
            // kbtnAdd
            // 
            this.kbtnAdd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kbtnAdd.Location = new System.Drawing.Point(349, 3);
            this.kbtnAdd.Name = "kbtnAdd";
            this.kbtnAdd.Size = new System.Drawing.Size(82, 28);
            this.kbtnAdd.TabIndex = 6;
            this.kbtnAdd.Values.Text = "Add...";
            this.kbtnAdd.Click += new System.EventHandler(this.kbtnAdd_Click);
            // 
            // kbtnRemove
            // 
            this.kbtnRemove.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kbtnRemove.Enabled = false;
            this.kbtnRemove.Location = new System.Drawing.Point(437, 3);
            this.kbtnRemove.Name = "kbtnRemove";
            this.kbtnRemove.Size = new System.Drawing.Size(82, 28);
            this.kbtnRemove.TabIndex = 7;
            this.kbtnRemove.Values.Text = "Remove";
            this.kbtnRemove.Click += new System.EventHandler(this.kbtnRemove_Click);
            // 
            // kbtnEdit
            // 
            this.kbtnEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kbtnEdit.Enabled = false;
            this.kbtnEdit.Location = new System.Drawing.Point(525, 3);
            this.kbtnEdit.Name = "kbtnEdit";
            this.kbtnEdit.Size = new System.Drawing.Size(82, 28);
            this.kbtnEdit.TabIndex = 8;
            this.kbtnEdit.Values.Text = "Edit";
            this.kbtnEdit.Click += new System.EventHandler(this.kbtnEdit_Click);
            // 
            // kbtnClose
            // 
            this.kbtnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.kbtnClose.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kbtnClose.Location = new System.Drawing.Point(613, 3);
            this.kbtnClose.Name = "kbtnClose";
            this.kbtnClose.Size = new System.Drawing.Size(82, 28);
            this.kbtnClose.TabIndex = 9;
            this.kbtnClose.Values.Text = "Close";
            this.kbtnClose.Click += new System.EventHandler(this.kbtnClose_Click);
            // 
            // klblStatus
            // 
            this.klblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.klblStatus.Location = new System.Drawing.Point(3, 439);
            this.klblStatus.Name = "klblStatus";
            this.klblStatus.Size = new System.Drawing.Size(698, 22);
            this.klblStatus.TabIndex = 4;
            this.klblStatus.Values.Text = "Choose a .ktheme collection, then add .kthemex files.";
            // 
            // VisualKryptonThemeCollectionEditorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.kbtnClose;
            this.ClientSize = new System.Drawing.Size(720, 480);
            this.Controls.Add(this.kpnlMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(640, 420);
            this.Name = "VisualKryptonThemeCollectionEditorForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Manage .ktheme collection";
            this.Activated += new System.EventHandler(this.KryptonThemeCollectionEditor_Activated);
            ((System.ComponentModel.ISupportInitialize)(this.kpnlMain)).EndInit();
            this.kpnlMain.ResumeLayout(false);
            this.tlpMain.ResumeLayout(false);
            this.tlpMain.PerformLayout();
            this.tlpPath.ResumeLayout(false);
            this.tlpPath.PerformLayout();
            this.tlpName.ResumeLayout(false);
            this.tlpName.PerformLayout();
            this.tlpThemes.ResumeLayout(false);
            this.tlpThemes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kcmbView)).EndInit();
            this.tlpButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Krypton.Toolkit.KryptonPanel kpnlMain;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.TableLayoutPanel tlpPath;
        private Krypton.Toolkit.KryptonLabel klblCollectionPath;
        private Krypton.Toolkit.KryptonTextBox ktxtCollectionPath;
        private Krypton.Toolkit.KryptonButton kbtnBrowse;
        private System.Windows.Forms.TableLayoutPanel tlpName;
        private Krypton.Toolkit.KryptonLabel klblCollectionName;
        private Krypton.Toolkit.KryptonTextBox ktxtCollectionName;
        private Krypton.Toolkit.KryptonButton kbtnSaveName;
        private System.Windows.Forms.TableLayoutPanel tlpThemes;
        private Krypton.Toolkit.KryptonLabel klblThemes;
        private Krypton.Toolkit.KryptonComboBox kcmbView;
        private Krypton.Toolkit.KryptonListView klvThemes;
        private System.Windows.Forms.ColumnHeader columnTheme;
        private System.Windows.Forms.ColumnHeader columnFolder;
        private System.Windows.Forms.ImageList imageListLarge;
        private System.Windows.Forms.ImageList imageListSmall;
        private System.Windows.Forms.TableLayoutPanel tlpButtons;
        private Krypton.Toolkit.KryptonButton kbtnExtract;
        private Krypton.Toolkit.KryptonButton kbtnAdd;
        private Krypton.Toolkit.KryptonButton kbtnRemove;
        private Krypton.Toolkit.KryptonButton kbtnEdit;
        private Krypton.Toolkit.KryptonButton kbtnClose;
        private Krypton.Toolkit.KryptonLabel klblStatus;
    }
}
