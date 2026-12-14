namespace TestForm
{
    partial class Bug4746DateTimelineCollectionEditorDemo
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
            this.klblInfo = new Krypton.Toolkit.KryptonWrapLabel();
            this.kbtnOpen = new Krypton.Toolkit.KryptonButton();
            this.klblStatus = new Krypton.Toolkit.KryptonWrapLabel();
            this.SuspendLayout();
            // 
            // klblInfo
            // 
            this.klblInfo.AutoSize = false;
            this.klblInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.klblInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.klblInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(57)))), ((int)(((byte)(91)))));
            this.klblInfo.Location = new System.Drawing.Point(0, 0);
            this.klblInfo.Name = "klblInfo";
            this.klblInfo.Size = new System.Drawing.Size(720, 120);
            this.klblInfo.Text = "Issue #4746: Open the date-timeline item editor. The dialog must use Krypton chrome (list, property grid, and buttons), not the stock Windows Forms collection editor. It must not appear on the taskbar. The sample item is \"Design review\".";
            // 
            // kbtnOpen
            // 
            this.kbtnOpen.Location = new System.Drawing.Point(12, 136);
            this.kbtnOpen.Name = "kbtnOpen";
            this.kbtnOpen.Size = new System.Drawing.Size(220, 28);
            this.kbtnOpen.TabIndex = 0;
            this.kbtnOpen.Values.Text = "Open item editor";
            this.kbtnOpen.Click += new System.EventHandler(this.kbtnOpen_Click);
            // 
            // klblStatus
            // 
            this.klblStatus.AutoSize = false;
            this.klblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.klblStatus.Location = new System.Drawing.Point(0, 232);
            this.klblStatus.Name = "klblStatus";
            this.klblStatus.Size = new System.Drawing.Size(720, 48);
            this.klblStatus.Text = "Status: not opened yet.";
            // 
            // Bug4746DateTimelineCollectionEditorDemo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, 280);
            this.Controls.Add(this.kbtnOpen);
            this.Controls.Add(this.klblStatus);
            this.Controls.Add(this.klblInfo);
            this.MinimumSize = new System.Drawing.Size(640, 280);
            this.Name = "Bug4746DateTimelineCollectionEditorDemo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bug #4746 - Date timeline item editor";
            this.ResumeLayout(false);
        }

        #endregion

        private Krypton.Toolkit.KryptonWrapLabel klblInfo;
        private Krypton.Toolkit.KryptonButton kbtnOpen;
        private Krypton.Toolkit.KryptonWrapLabel klblStatus;
    }
}
