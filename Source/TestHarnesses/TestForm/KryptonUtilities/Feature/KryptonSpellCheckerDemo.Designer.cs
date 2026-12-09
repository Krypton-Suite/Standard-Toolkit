#region BSD License
/*
 *
 *  New BSD 3-Clause License (https://github.com/Krypton-Suite/Standard-Toolkit/blob/master/LICENSE)
 *  Modifications by Peter Wagner (aka Wagnerp), Simon Coghlan (aka Smurf-IV), Giduac & Ahmed Abdelhameed, tobitege et al. 2026 - 2026. All rights reserved.
 *
 */
#endregion

namespace TestForm;

partial class KryptonSpellCheckerDemo
{
    private System.ComponentModel.IContainer components = null!;
    private KryptonLabel lblHelp = null!;
    private KryptonComboBox cmbLanguage = null!;
    private KryptonCheckBox chkContinuous = null!;
    private KryptonCheckBox chkOnDemand = null!;
    private KryptonCheckBox chkValidation = null!;
    private KryptonCheckBox chkSpelling = null!;
    private KryptonCheckBox chkGrammar = null!;
    private KryptonButton btnCheck = null!;
    private KryptonButton btnValidate = null!;
    private KryptonButton btnRecheck = null!;
    private KryptonTextBox txtWord = null!;
    private KryptonButton btnPersonal = null!;
    private KryptonButton btnCustom = null!;
    private KryptonTextBox ktxtBody = null!;
    private KryptonRichTextBox krichBody = null!;
    private KryptonComboBox kcmbBody = null!;
    private TextBox txtPlain = null!;
    private KryptonDataGridView gridWords = null!;
    private KryptonButton btnLoadKdic = null!;
    private KryptonButton btnLoadDic = null!;
    private KryptonTextBox txtStatus = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblHelp = new KryptonLabel();
        cmbLanguage = new KryptonComboBox();
        chkContinuous = new KryptonCheckBox();
        chkOnDemand = new KryptonCheckBox();
        chkValidation = new KryptonCheckBox();
        chkSpelling = new KryptonCheckBox();
        chkGrammar = new KryptonCheckBox();
        btnCheck = new KryptonButton();
        btnValidate = new KryptonButton();
        btnRecheck = new KryptonButton();
        txtWord = new KryptonTextBox();
        btnPersonal = new KryptonButton();
        btnCustom = new KryptonButton();
        ktxtBody = new KryptonTextBox();
        krichBody = new KryptonRichTextBox();
        kcmbBody = new KryptonComboBox();
        txtPlain = new TextBox();
        gridWords = new KryptonDataGridView();
        btnLoadKdic = new KryptonButton();
        btnLoadDic = new KryptonButton();
        txtStatus = new KryptonTextBox();
        SuspendLayout();
        lblHelp.AutoSize = false;
        lblHelp.LabelStyle = LabelStyle.NormalPanel;
        lblHelp.Location = new Point(12, 12);
        lblHelp.Name = "lblHelp";
        lblHelp.Size = new Size(760, 44);
        lblHelp.StateCommon.ShortText.MultiLine = InheritBool.True;
        lblHelp.StateCommon.ShortText.TextV = PaletteRelativeAlign.Near;
        lblHelp.Text = "Spell checking uses the Windows proofing language you pick.\r\nLoad a .kdic or a Hunspell .dic and .aff. Waves mark the closed combo, plain text, and idle cells.";
        lblHelp.Values.Text = lblHelp.Text;
        cmbLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbLanguage.Location = new Point(12, 80);
        cmbLanguage.Name = "cmbLanguage";
        cmbLanguage.Size = new Size(180, 22);
        cmbLanguage.SelectedIndexChanged += OnLanguageChanged;
        chkContinuous.Location = new Point(208, 78);
        chkContinuous.Name = "chkContinuous";
        chkContinuous.Text = "Continuous";
        chkContinuous.CheckedChanged += OnModeChanged;
        chkOnDemand.Location = new Point(320, 78);
        chkOnDemand.Name = "chkOnDemand";
        chkOnDemand.Text = "On demand";
        chkOnDemand.CheckedChanged += OnModeChanged;
        chkValidation.Location = new Point(430, 78);
        chkValidation.Name = "chkValidation";
        chkValidation.Text = "Validation";
        chkValidation.CheckedChanged += OnModeChanged;
        chkSpelling.Location = new Point(540, 78);
        chkSpelling.Name = "chkSpelling";
        chkSpelling.Text = "Spelling";
        chkSpelling.CheckedChanged += OnModeChanged;
        chkGrammar.Location = new Point(640, 78);
        chkGrammar.Name = "chkGrammar";
        chkGrammar.Text = "Grammar";
        chkGrammar.CheckedChanged += OnModeChanged;
        btnCheck.Location = new Point(12, 104);
        btnCheck.Name = "btnCheck";
        btnCheck.Size = new Size(110, 28);
        btnCheck.Text = "Check now";
        btnCheck.Click += OnCheckNow;
        btnValidate.Location = new Point(128, 104);
        btnValidate.Name = "btnValidate";
        btnValidate.Size = new Size(110, 28);
        btnValidate.Text = "Validate";
        btnValidate.Click += OnValidate;
        btnRecheck.Location = new Point(244, 104);
        btnRecheck.Name = "btnRecheck";
        btnRecheck.Size = new Size(110, 28);
        btnRecheck.Text = "Recheck";
        btnRecheck.Click += OnRecheck;
        txtWord.Location = new Point(370, 106);
        txtWord.Name = "txtWord";
        txtWord.Size = new Size(140, 23);
        txtWord.Text = "mispeled";
        btnPersonal.Location = new Point(516, 104);
        btnPersonal.Name = "btnPersonal";
        btnPersonal.Size = new Size(120, 28);
        btnPersonal.Text = "Personal word";
        btnPersonal.Click += OnAddPersonal;
        btnCustom.Location = new Point(642, 104);
        btnCustom.Name = "btnCustom";
        btnCustom.Size = new Size(120, 28);
        btnCustom.Text = "Custom word";
        btnCustom.Click += OnAddCustom;
        ktxtBody.Location = new Point(12, 160);
        ktxtBody.Name = "ktxtBody";
        ktxtBody.Size = new Size(360, 27);
        ktxtBody.Text = "This is a mispeled colour.";
        krichBody.Location = new Point(12, 210);
        krichBody.Name = "krichBody";
        krichBody.Size = new Size(360, 90);
        kcmbBody.Location = new Point(388, 160);
        kcmbBody.Name = "kcmbBody";
        kcmbBody.Size = new Size(360, 22);
        kcmbBody.Text = "mispeled";
        txtPlain.Location = new Point(388, 210);
        txtPlain.Name = "txtPlain";
        txtPlain.Size = new Size(360, 23);
        txtPlain.Text = "A plain TextBox can be mispeled too.";
        gridWords.Location = new Point(12, 310);
        gridWords.Name = "gridWords";
        gridWords.Size = new Size(360, 110);
        var wordColumn = new KryptonDataGridViewTextBoxColumn();
        wordColumn.HeaderText = "Idle cell";
        wordColumn.Name = "Word";
        wordColumn.Width = 200;
        gridWords.Columns.Add(wordColumn);
        btnLoadKdic.Location = new Point(388, 248);
        btnLoadKdic.Name = "btnLoadKdic";
        btnLoadKdic.Size = new Size(160, 28);
        btnLoadKdic.Text = "Load .kdic";
        btnLoadKdic.Click += OnLoadKdic;
        btnLoadDic.Location = new Point(556, 248);
        btnLoadDic.Name = "btnLoadDic";
        btnLoadDic.Size = new Size(160, 28);
        btnLoadDic.Text = "Load .dic";
        btnLoadDic.Click += OnLoadDic;
        txtStatus.Location = new Point(12, 430);
        txtStatus.Multiline = true;
        txtStatus.Name = "txtStatus";
        txtStatus.ReadOnly = true;
        txtStatus.ScrollBars = ScrollBars.Vertical;
        txtStatus.Size = new Size(736, 110);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(784, 560);
        Controls.Add(lblHelp);
        Controls.Add(cmbLanguage);
        Controls.Add(chkContinuous);
        Controls.Add(chkOnDemand);
        Controls.Add(chkValidation);
        Controls.Add(chkSpelling);
        Controls.Add(chkGrammar);
        Controls.Add(btnCheck);
        Controls.Add(btnValidate);
        Controls.Add(btnRecheck);
        Controls.Add(txtWord);
        Controls.Add(btnPersonal);
        Controls.Add(btnCustom);
        Controls.Add(ktxtBody);
        Controls.Add(krichBody);
        Controls.Add(kcmbBody);
        Controls.Add(txtPlain);
        Controls.Add(gridWords);
        Controls.Add(btnLoadKdic);
        Controls.Add(btnLoadDic);
        Controls.Add(txtStatus);
        Name = "KryptonSpellCheckerDemo";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Krypton Spell Checker";
        ResumeLayout(false);
        PerformLayout();
    }
}
