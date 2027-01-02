namespace TestForm
{
    partial class WindowsXPScrollBarDemo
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
            this.kryptonManager1 = new Krypton.Toolkit.KryptonManager(this.components);
            this.kryptonPanel1 = new Krypton.Toolkit.KryptonPanel();
            this.klblInstructions = new Krypton.Toolkit.KryptonLabel();
            this.klblTheme = new Krypton.Toolkit.KryptonLabel();
            this.cmbTheme = new Krypton.Toolkit.KryptonComboBox();
            this.kchkDisableBars = new Krypton.Toolkit.KryptonCheckBox();
            this.kchkForceNativeHosted = new Krypton.Toolkit.KryptonCheckBox();
            this.krdoSampleOn = new Krypton.Toolkit.KryptonRadioButton();
            this.krdoSampleOff = new Krypton.Toolkit.KryptonRadioButton();
            this.klblStatus = new Krypton.Toolkit.KryptonLabel();
            this.khsbStandalone = new Krypton.Toolkit.KryptonHScrollBar();
            this.kvsbStandalone = new Krypton.Toolkit.KryptonVScrollBar();
            this.khsbMinThumb = new Krypton.Toolkit.KryptonHScrollBar();
            this.khsbMaxThumb = new Krypton.Toolkit.KryptonHScrollBar();
            this.ktxtHosted = new Krypton.Toolkit.KryptonTextBox();
            this.klstHosted = new Krypton.Toolkit.KryptonListBox();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel1)).BeginInit();
            this.kryptonPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbTheme)).BeginInit();
            this.SuspendLayout();
            //
            // kryptonPanel1
            //
            this.kryptonPanel1.Controls.Add(this.klstHosted);
            this.kryptonPanel1.Controls.Add(this.ktxtHosted);
            this.kryptonPanel1.Controls.Add(this.kvsbStandalone);
            this.kryptonPanel1.Controls.Add(this.khsbMaxThumb);
            this.kryptonPanel1.Controls.Add(this.khsbMinThumb);
            this.kryptonPanel1.Controls.Add(this.khsbStandalone);
            this.kryptonPanel1.Controls.Add(this.klblStatus);
            this.kryptonPanel1.Controls.Add(this.krdoSampleOff);
            this.kryptonPanel1.Controls.Add(this.krdoSampleOn);
            this.kryptonPanel1.Controls.Add(this.kchkForceNativeHosted);
            this.kryptonPanel1.Controls.Add(this.kchkDisableBars);
            this.kryptonPanel1.Controls.Add(this.cmbTheme);
            this.kryptonPanel1.Controls.Add(this.klblTheme);
            this.kryptonPanel1.Controls.Add(this.klblInstructions);
            this.kryptonPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonPanel1.Location = new System.Drawing.Point(0, 0);
            this.kryptonPanel1.Name = "kryptonPanel1";
            this.kryptonPanel1.Padding = new System.Windows.Forms.Padding(16);
            this.kryptonPanel1.Size = new System.Drawing.Size(820, 461);
            this.kryptonPanel1.TabIndex = 0;
            //
            // klblInstructions
            //
            this.klblInstructions.AutoSize = false;
            this.klblInstructions.Location = new System.Drawing.Point(19, 16);
            this.klblInstructions.Name = "klblInstructions";
            this.klblInstructions.Size = new System.Drawing.Size(782, 48);
            this.klblInstructions.StateCommon.ShortText.MultiLine = Krypton.Toolkit.InheritBool.True;
            this.klblInstructions.TabIndex = 0;
            this.klblInstructions.Values.Text = "Issue #4982: XP themes paint authentic scrollbars, caption buttons, checkboxes, radio buttons, and the help button. Hosted bars follow the theme unless native bars are forced.";
            //
            // klblTheme
            //
            this.klblTheme.Location = new System.Drawing.Point(19, 76);
            this.klblTheme.Name = "klblTheme";
            this.klblTheme.Size = new System.Drawing.Size(48, 20);
            this.klblTheme.TabIndex = 1;
            this.klblTheme.Values.Text = "Theme:";
            //
            // cmbTheme
            //
            this.cmbTheme.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTheme.DropDownWidth = 260;
            this.cmbTheme.Location = new System.Drawing.Point(73, 74);
            this.cmbTheme.Name = "cmbTheme";
            this.cmbTheme.Size = new System.Drawing.Size(260, 21);
            this.cmbTheme.TabIndex = 2;
            this.cmbTheme.SelectedIndexChanged += new System.EventHandler(this.cmbTheme_SelectedIndexChanged);
            //
            // kchkDisableBars
            //
            this.kchkDisableBars.Location = new System.Drawing.Point(350, 74);
            this.kchkDisableBars.Name = "kchkDisableBars";
            this.kchkDisableBars.Size = new System.Drawing.Size(160, 20);
            this.kchkDisableBars.TabIndex = 3;
            this.kchkDisableBars.Values.Text = "Disable standalone bars";
            this.kchkDisableBars.CheckedChanged += new System.EventHandler(this.kchkDisableBars_CheckedChanged);
            //
            // kchkForceNativeHosted
            //
            this.kchkForceNativeHosted.Location = new System.Drawing.Point(520, 74);
            this.kchkForceNativeHosted.Name = "kchkForceNativeHosted";
            this.kchkForceNativeHosted.Size = new System.Drawing.Size(230, 20);
            this.kchkForceNativeHosted.TabIndex = 4;
            this.kchkForceNativeHosted.Values.Text = "Force native hosted bars";
            this.kchkForceNativeHosted.CheckedChanged += new System.EventHandler(this.kchkForceNativeHosted_CheckedChanged);
            //
            // krdoSampleOn
            //
            this.krdoSampleOn.Checked = true;
            this.krdoSampleOn.Location = new System.Drawing.Point(19, 108);
            this.krdoSampleOn.Name = "krdoSampleOn";
            this.krdoSampleOn.Size = new System.Drawing.Size(130, 20);
            this.krdoSampleOn.TabIndex = 5;
            this.krdoSampleOn.Values.Text = "Sample radio on";
            //
            // krdoSampleOff
            //
            this.krdoSampleOff.Location = new System.Drawing.Point(160, 108);
            this.krdoSampleOff.Name = "krdoSampleOff";
            this.krdoSampleOff.Size = new System.Drawing.Size(140, 20);
            this.krdoSampleOff.TabIndex = 6;
            this.krdoSampleOff.Values.Text = "Sample radio off";
            //
            // klblStatus
            //
            this.klblStatus.Location = new System.Drawing.Point(310, 108);
            this.klblStatus.Name = "klblStatus";
            this.klblStatus.Size = new System.Drawing.Size(80, 20);
            this.klblStatus.TabIndex = 7;
            this.klblStatus.Values.Text = "Status";
            //
            // khsbStandalone
            //
            this.khsbStandalone.Location = new System.Drawing.Point(19, 148);
            this.khsbStandalone.Maximum = 100;
            this.khsbStandalone.Name = "khsbStandalone";
            this.khsbStandalone.Size = new System.Drawing.Size(360, 17);
            this.khsbStandalone.TabIndex = 8;
            this.khsbStandalone.Value = 35;
            //
            // khsbMinThumb
            //
            this.khsbMinThumb.LargeChange = 1;
            this.khsbMinThumb.Location = new System.Drawing.Point(19, 180);
            this.khsbMinThumb.Maximum = 400;
            this.khsbMinThumb.Name = "khsbMinThumb";
            this.khsbMinThumb.Size = new System.Drawing.Size(360, 17);
            this.khsbMinThumb.TabIndex = 9;
            //
            // khsbMaxThumb
            //
            this.khsbMaxThumb.LargeChange = 90;
            this.khsbMaxThumb.Location = new System.Drawing.Point(19, 212);
            this.khsbMaxThumb.Maximum = 100;
            this.khsbMaxThumb.Name = "khsbMaxThumb";
            this.khsbMaxThumb.Size = new System.Drawing.Size(360, 17);
            this.khsbMaxThumb.TabIndex = 10;
            this.khsbMaxThumb.Value = 5;
            //
            // kvsbStandalone
            //
            this.kvsbStandalone.Location = new System.Drawing.Point(400, 148);
            this.kvsbStandalone.Maximum = 100;
            this.kvsbStandalone.Name = "kvsbStandalone";
            this.kvsbStandalone.Size = new System.Drawing.Size(17, 180);
            this.kvsbStandalone.TabIndex = 11;
            this.kvsbStandalone.Value = 40;
            //
            // ktxtHosted
            //
            this.ktxtHosted.Location = new System.Drawing.Point(440, 148);
            this.ktxtHosted.Multiline = true;
            this.ktxtHosted.Name = "ktxtHosted";
            this.ktxtHosted.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.ktxtHosted.Size = new System.Drawing.Size(150, 180);
            this.ktxtHosted.TabIndex = 12;
            //
            // klstHosted
            //
            this.klstHosted.Location = new System.Drawing.Point(606, 148);
            this.klstHosted.Name = "klstHosted";
            this.klstHosted.Size = new System.Drawing.Size(150, 180);
            this.klstHosted.TabIndex = 13;
            //
            // WindowsXPScrollBarDemo
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 461);
            this.Controls.Add(this.kryptonPanel1);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.HelpButton = true;
            this.Name = "WindowsXPScrollBarDemo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Windows XP ScrollBars (#4982)";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.WindowsXPScrollBarDemo_FormClosed);
            this.Load += new System.EventHandler(this.WindowsXPScrollBarDemo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel1)).EndInit();
            this.kryptonPanel1.ResumeLayout(false);
            this.kryptonPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbTheme)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private Krypton.Toolkit.KryptonManager kryptonManager1;
        private Krypton.Toolkit.KryptonPanel kryptonPanel1;
        private Krypton.Toolkit.KryptonLabel klblInstructions;
        private Krypton.Toolkit.KryptonLabel klblTheme;
        private Krypton.Toolkit.KryptonComboBox cmbTheme;
        private Krypton.Toolkit.KryptonCheckBox kchkDisableBars;
        private Krypton.Toolkit.KryptonCheckBox kchkForceNativeHosted;
        private Krypton.Toolkit.KryptonRadioButton krdoSampleOn;
        private Krypton.Toolkit.KryptonRadioButton krdoSampleOff;
        private Krypton.Toolkit.KryptonLabel klblStatus;
        private Krypton.Toolkit.KryptonHScrollBar khsbStandalone;
        private Krypton.Toolkit.KryptonVScrollBar kvsbStandalone;
        private Krypton.Toolkit.KryptonHScrollBar khsbMinThumb;
        private Krypton.Toolkit.KryptonHScrollBar khsbMaxThumb;
        private Krypton.Toolkit.KryptonTextBox ktxtHosted;
        private Krypton.Toolkit.KryptonListBox klstHosted;
    }
}
