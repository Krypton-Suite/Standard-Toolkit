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
    partial class ThemeCollectionEditorDemo
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.kpnlMain = new Krypton.Toolkit.KryptonPanel();
            this.kwlblInfo = new Krypton.Toolkit.KryptonWrapLabel();
            this.kbtnOpen = new Krypton.Toolkit.KryptonButton();
            this.kwlblStatus = new Krypton.Toolkit.KryptonWrapLabel();
            ((System.ComponentModel.ISupportInitialize)(this.kpnlMain)).BeginInit();
            this.kpnlMain.SuspendLayout();
            this.SuspendLayout();
            //
            // kpnlMain
            //
            this.kpnlMain.Controls.Add(this.kwlblStatus);
            this.kpnlMain.Controls.Add(this.kbtnOpen);
            this.kpnlMain.Controls.Add(this.kwlblInfo);
            this.kpnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpnlMain.Location = new System.Drawing.Point(0, 0);
            this.kpnlMain.Name = "kpnlMain";
            this.kpnlMain.Padding = new System.Windows.Forms.Padding(12);
            this.kpnlMain.Size = new System.Drawing.Size(720, 240);
            this.kpnlMain.TabIndex = 0;
            //
            // kwlblInfo
            //
            this.kwlblInfo.Location = new System.Drawing.Point(16, 16);
            this.kwlblInfo.Name = "kwlblInfo";
            this.kwlblInfo.Size = new System.Drawing.Size(688, 72);
            this.kwlblInfo.Text = "KryptonThemeCollectionEditor (Krypton.Toolkit.Utilities) manages a .ktheme collection. Open sample archive creates a version 2 archive of Lime.xml and Orange.xml. Double-click the Office folder to open it, then double-click .. to go back. Add, remove, rename, extract, change the view, drop files in, drag rows to reorder, or drag a row out. Hold Shift while dragging out to also remove it. Add and drop inside a folder store the file there.";
            //
            // kbtnOpen
            //
            this.kbtnOpen.Location = new System.Drawing.Point(16, 100);
            this.kbtnOpen.Name = "kbtnOpen";
            this.kbtnOpen.Size = new System.Drawing.Size(220, 32);
            this.kbtnOpen.TabIndex = 0;
            this.kbtnOpen.Values.Text = "Open sample archive...";
            //
            // kwlblStatus
            //
            this.kwlblStatus.Location = new System.Drawing.Point(16, 144);
            this.kwlblStatus.Name = "kwlblStatus";
            this.kwlblStatus.Size = new System.Drawing.Size(688, 72);
            this.kwlblStatus.Text = "Open the sample archive to try the editor.";
            //
            // ThemeCollectionEditorDemo
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, 240);
            this.Controls.Add(this.kpnlMain);
            this.MinimumSize = new System.Drawing.Size(560, 220);
            this.Name = "ThemeCollectionEditorDemo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Theme collection editor";
            ((System.ComponentModel.ISupportInitialize)(this.kpnlMain)).EndInit();
            this.kpnlMain.ResumeLayout(false);
            this.kpnlMain.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private Krypton.Toolkit.KryptonPanel kpnlMain;
        private Krypton.Toolkit.KryptonWrapLabel kwlblInfo;
        private Krypton.Toolkit.KryptonButton kbtnOpen;
        private Krypton.Toolkit.KryptonWrapLabel kwlblStatus;
    }
}
