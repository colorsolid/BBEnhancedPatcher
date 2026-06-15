namespace BBEnhancedPatcherGUI
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            appPathTextBox = new TextBox();
            appPathLabel = new Label();
            appPathBrowseButton = new Button();
            patchPathLabel = new Label();
            patchPathTextBox = new TextBox();
            patchPathBrowseButton = new Button();
            appPathInfoLink = new LinkLabel();
            patchPathInfoLink = new LinkLabel();
            toolTip1 = new ToolTip(components);
            linkLabel1 = new LinkLabel();
            progressLabel = new Label();
            progressBar1 = new ProgressBar();
            externalModsPathLabel = new Label();
            externalModsPathTextBox = new TextBox();
            externalModsPathBrowseButton = new Button();
            skipChaliceDungeonsCheckbox = new CheckBox();
            progressBar2 = new ProgressBar();
            debugLabel = new Label();
            clearAppPathTextboxButton = new Button();
            clearPatchPathTextboxButton = new Button();
            clearExternalModsPathTextboxButton = new Button();
            skipSfxCheckbox = new CheckBox();
            includeGemsCheckbox = new CheckBox();
            gemsInfoLink = new LinkLabel();
            proceedButton = new Button();
            settingsToolButton = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            groupBox1 = new GroupBox();
            tableLayoutPanel2 = new TableLayoutPanel();
            installerButton = new Button();
            installAppPathButton = new Button();
            installModsPathButton = new Button();
            outputFolderButton = new Button();
            tableLayoutPanel1.SuspendLayout();
            groupBox1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // appPathTextBox
            // 
            appPathTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            appPathTextBox.Location = new Point(12, 27);
            appPathTextBox.Name = "appPathTextBox";
            appPathTextBox.PlaceholderText = "[Example] C:\\Bloodborne\\extracted\\CUSA03173-app\\dvdroot_ps4";
            appPathTextBox.Size = new Size(519, 23);
            appPathTextBox.TabIndex = 2;
            appPathTextBox.TextChanged += ValidatePaths;
            // 
            // appPathLabel
            // 
            appPathLabel.AutoSize = true;
            appPathLabel.Location = new Point(12, 9);
            appPathLabel.Name = "appPathLabel";
            appPathLabel.Size = new Size(90, 15);
            appPathLabel.TabIndex = 3;
            appPathLabel.Text = "Game App Path";
            // 
            // appPathBrowseButton
            // 
            appPathBrowseButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            appPathBrowseButton.Location = new Point(593, 27);
            appPathBrowseButton.Name = "appPathBrowseButton";
            appPathBrowseButton.Size = new Size(75, 23);
            appPathBrowseButton.TabIndex = 4;
            appPathBrowseButton.Text = "Browse";
            appPathBrowseButton.UseVisualStyleBackColor = true;
            appPathBrowseButton.Click += AppPathBrowseButton_Click;
            // 
            // patchPathLabel
            // 
            patchPathLabel.AutoSize = true;
            patchPathLabel.Location = new Point(12, 53);
            patchPathLabel.Name = "patchPathLabel";
            patchPathLabel.Size = new Size(98, 15);
            patchPathLabel.TabIndex = 5;
            patchPathLabel.Text = "Game Patch Path";
            // 
            // patchPathTextBox
            // 
            patchPathTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            patchPathTextBox.Location = new Point(12, 71);
            patchPathTextBox.Name = "patchPathTextBox";
            patchPathTextBox.PlaceholderText = "[Example] C:\\Bloodborne\\extracted\\CUSA03173-patch\\dvdroot_ps4";
            patchPathTextBox.Size = new Size(519, 23);
            patchPathTextBox.TabIndex = 6;
            patchPathTextBox.TextChanged += ValidatePaths;
            // 
            // patchPathBrowseButton
            // 
            patchPathBrowseButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            patchPathBrowseButton.Location = new Point(593, 71);
            patchPathBrowseButton.Name = "patchPathBrowseButton";
            patchPathBrowseButton.Size = new Size(75, 23);
            patchPathBrowseButton.TabIndex = 7;
            patchPathBrowseButton.Text = "Browse";
            patchPathBrowseButton.UseVisualStyleBackColor = true;
            patchPathBrowseButton.Click += PatchPathBrowseButton_Click;
            // 
            // appPathInfoLink
            // 
            appPathInfoLink.AutoSize = true;
            appPathInfoLink.Location = new Point(127, 9);
            appPathInfoLink.Name = "appPathInfoLink";
            appPathInfoLink.Size = new Size(28, 15);
            appPathInfoLink.TabIndex = 10;
            appPathInfoLink.TabStop = true;
            appPathInfoLink.Text = "info";
            toolTip1.SetToolTip(appPathInfoLink, resources.GetString("appPathInfoLink.ToolTip"));
            // 
            // patchPathInfoLink
            // 
            patchPathInfoLink.AutoSize = true;
            patchPathInfoLink.Location = new Point(127, 53);
            patchPathInfoLink.Name = "patchPathInfoLink";
            patchPathInfoLink.Size = new Size(28, 15);
            patchPathInfoLink.TabIndex = 11;
            patchPathInfoLink.TabStop = true;
            patchPathInfoLink.Text = "info";
            toolTip1.SetToolTip(patchPathInfoLink, resources.GetString("patchPathInfoLink.ToolTip"));
            // 
            // toolTip1
            // 
            toolTip1.AutomaticDelay = 10;
            toolTip1.AutoPopDelay = 32767;
            toolTip1.InitialDelay = 10;
            toolTip1.ReshowDelay = 2;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Location = new Point(127, 97);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(28, 15);
            linkLabel1.TabIndex = 15;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "info";
            toolTip1.SetToolTip(linkLabel1, resources.GetString("linkLabel1.ToolTip"));
            // 
            // progressLabel
            // 
            progressLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            progressLabel.BackColor = SystemColors.Control;
            progressLabel.BorderStyle = BorderStyle.FixedSingle;
            progressLabel.Location = new Point(10, 284);
            progressLabel.MinimumSize = new Size(2, 46);
            progressLabel.Name = "progressLabel";
            progressLabel.Size = new Size(660, 71);
            progressLabel.TabIndex = 19;
            progressLabel.Text = "App path cannot be blank";
            progressLabel.TextAlign = ContentAlignment.BottomLeft;
            progressLabel.Click += progressLabel_Click_1;
            progressLabel.DoubleClick += ProgressLabel_Click;
            // 
            // progressBar1
            // 
            progressBar1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            progressBar1.Location = new Point(10, 359);
            progressBar1.MinimumSize = new Size(0, 12);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(659, 12);
            progressBar1.TabIndex = 12;
            // 
            // externalModsPathLabel
            // 
            externalModsPathLabel.AutoSize = true;
            externalModsPathLabel.Location = new Point(12, 97);
            externalModsPathLabel.Name = "externalModsPathLabel";
            externalModsPathLabel.Size = new Size(108, 15);
            externalModsPathLabel.TabIndex = 14;
            externalModsPathLabel.Text = "External Mods Path";
            // 
            // externalModsPathTextBox
            // 
            externalModsPathTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            externalModsPathTextBox.Location = new Point(12, 115);
            externalModsPathTextBox.Name = "externalModsPathTextBox";
            externalModsPathTextBox.PlaceholderText = "[Example] C:\\Bloodborne\\extracted\\CUSA03173-mods\\dvdroot_ps4";
            externalModsPathTextBox.Size = new Size(519, 23);
            externalModsPathTextBox.TabIndex = 16;
            externalModsPathTextBox.TextChanged += ValidatePaths;
            // 
            // externalModsPathBrowseButton
            // 
            externalModsPathBrowseButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            externalModsPathBrowseButton.Location = new Point(593, 115);
            externalModsPathBrowseButton.Name = "externalModsPathBrowseButton";
            externalModsPathBrowseButton.Size = new Size(75, 23);
            externalModsPathBrowseButton.TabIndex = 17;
            externalModsPathBrowseButton.Text = "Browse";
            externalModsPathBrowseButton.UseVisualStyleBackColor = true;
            externalModsPathBrowseButton.Click += ExternalModsPathBrowseButton_Click;
            // 
            // skipChaliceDungeonsCheckbox
            // 
            skipChaliceDungeonsCheckbox.AutoSize = true;
            skipChaliceDungeonsCheckbox.Location = new Point(12, 148);
            skipChaliceDungeonsCheckbox.Name = "skipChaliceDungeonsCheckbox";
            skipChaliceDungeonsCheckbox.Size = new Size(174, 19);
            skipChaliceDungeonsCheckbox.TabIndex = 18;
            skipChaliceDungeonsCheckbox.Text = "Skip Chalice Dungeon Maps";
            skipChaliceDungeonsCheckbox.UseVisualStyleBackColor = true;
            skipChaliceDungeonsCheckbox.CheckedChanged += SkipChaliceDungeonsCheckbox_CheckedChanged;
            // 
            // progressBar2
            // 
            progressBar2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            progressBar2.Location = new Point(10, 377);
            progressBar2.MinimumSize = new Size(0, 12);
            progressBar2.Name = "progressBar2";
            progressBar2.Size = new Size(659, 12);
            progressBar2.TabIndex = 20;
            // 
            // debugLabel
            // 
            debugLabel.AutoSize = true;
            debugLabel.Location = new Point(212, 9);
            debugLabel.Name = "debugLabel";
            debugLabel.Size = new Size(0, 15);
            debugLabel.TabIndex = 21;
            // 
            // clearAppPathTextboxButton
            // 
            clearAppPathTextboxButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            clearAppPathTextboxButton.Location = new Point(537, 27);
            clearAppPathTextboxButton.Name = "clearAppPathTextboxButton";
            clearAppPathTextboxButton.Size = new Size(50, 23);
            clearAppPathTextboxButton.TabIndex = 22;
            clearAppPathTextboxButton.Text = "Clear";
            clearAppPathTextboxButton.UseVisualStyleBackColor = true;
            clearAppPathTextboxButton.Click += ClearGameAppPathTextboxButton_Click;
            // 
            // clearPatchPathTextboxButton
            // 
            clearPatchPathTextboxButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            clearPatchPathTextboxButton.Location = new Point(537, 71);
            clearPatchPathTextboxButton.Name = "clearPatchPathTextboxButton";
            clearPatchPathTextboxButton.Size = new Size(50, 23);
            clearPatchPathTextboxButton.TabIndex = 23;
            clearPatchPathTextboxButton.Text = "Clear";
            clearPatchPathTextboxButton.UseVisualStyleBackColor = true;
            clearPatchPathTextboxButton.Click += ClearGamePatchPathTextboxButton_Click;
            // 
            // clearExternalModsPathTextboxButton
            // 
            clearExternalModsPathTextboxButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            clearExternalModsPathTextboxButton.Location = new Point(537, 115);
            clearExternalModsPathTextboxButton.Name = "clearExternalModsPathTextboxButton";
            clearExternalModsPathTextboxButton.Size = new Size(50, 23);
            clearExternalModsPathTextboxButton.TabIndex = 24;
            clearExternalModsPathTextboxButton.Text = "Clear";
            clearExternalModsPathTextboxButton.UseVisualStyleBackColor = true;
            clearExternalModsPathTextboxButton.Click += ClearExternalModsPathTextboxButton_Click;
            // 
            // skipSfxCheckbox
            // 
            skipSfxCheckbox.AutoSize = true;
            skipSfxCheckbox.Location = new Point(12, 172);
            skipSfxCheckbox.Name = "skipSfxCheckbox";
            skipSfxCheckbox.Size = new Size(70, 19);
            skipSfxCheckbox.TabIndex = 26;
            skipSfxCheckbox.Text = "Skip SFX";
            skipSfxCheckbox.UseVisualStyleBackColor = true;
            skipSfxCheckbox.CheckedChanged += SkipSfxCheckbox_CheckedChanged_1;
            // 
            // includeGemsCheckbox
            // 
            includeGemsCheckbox.AutoSize = true;
            includeGemsCheckbox.Location = new Point(12, 196);
            includeGemsCheckbox.Name = "includeGemsCheckbox";
            includeGemsCheckbox.Size = new Size(162, 19);
            includeGemsCheckbox.TabIndex = 27;
            includeGemsCheckbox.Text = "Include wiskey009's Gems";
            includeGemsCheckbox.UseVisualStyleBackColor = true;
            includeGemsCheckbox.Visible = false;
            includeGemsCheckbox.CheckedChanged += IncludeGemsCheckbox_CheckedChanged;
            // 
            // gemsInfoLink
            // 
            gemsInfoLink.AutoSize = true;
            gemsInfoLink.Location = new Point(192, 197);
            gemsInfoLink.Name = "gemsInfoLink";
            gemsInfoLink.Size = new Size(26, 15);
            gemsInfoLink.TabIndex = 28;
            gemsInfoLink.TabStop = true;
            gemsInfoLink.Text = "link";
            gemsInfoLink.Visible = false;
            gemsInfoLink.LinkClicked += GemsInfoLink_LinkClicked;
            // 
            // proceedButton
            // 
            proceedButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            proceedButton.BackColor = Color.Indigo;
            proceedButton.FlatAppearance.BorderColor = Color.Red;
            proceedButton.FlatAppearance.BorderSize = 5;
            proceedButton.ForeColor = SystemColors.ButtonHighlight;
            proceedButton.Location = new Point(3, 3);
            proceedButton.Name = "proceedButton";
            proceedButton.Size = new Size(434, 26);
            proceedButton.TabIndex = 13;
            proceedButton.Text = "Generate Files";
            proceedButton.UseVisualStyleBackColor = false;
            proceedButton.Click += ProceedButton_Click;
            // 
            // settingsToolButton
            // 
            settingsToolButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            settingsToolButton.BackColor = Color.LightGreen;
            settingsToolButton.FlatStyle = FlatStyle.System;
            settingsToolButton.Location = new Point(3, 34);
            settingsToolButton.Margin = new Padding(3, 2, 3, 2);
            settingsToolButton.Name = "settingsToolButton";
            settingsToolButton.Size = new Size(434, 28);
            settingsToolButton.TabIndex = 29;
            settingsToolButton.Text = "Launch Settings Tool";
            settingsToolButton.UseVisualStyleBackColor = false;
            settingsToolButton.Click += SettingsToolButton_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(proceedButton, 0, 0);
            tableLayoutPanel1.Controls.Add(settingsToolButton, 0, 1);
            tableLayoutPanel1.Controls.Add(groupBox1, 0, 2);
            tableLayoutPanel1.Location = new Point(232, 146);
            tableLayoutPanel1.Margin = new Padding(3, 2, 3, 2);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(440, 130);
            tableLayoutPanel1.TabIndex = 30;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(tableLayoutPanel2);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(3, 66);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(434, 62);
            groupBox1.TabIndex = 30;
            groupBox1.TabStop = false;
            groupBox1.Text = "Install";
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 3;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel2.Controls.Add(installerButton, 2, 0);
            tableLayoutPanel2.Controls.Add(installAppPathButton, 0, 0);
            tableLayoutPanel2.Controls.Add(installModsPathButton, 1, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 18);
            tableLayoutPanel2.Margin = new Padding(3, 2, 3, 2);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle());
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tableLayoutPanel2.Size = new Size(428, 42);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // installerButton
            // 
            installerButton.BackColor = Color.LightGreen;
            installerButton.Dock = DockStyle.Fill;
            installerButton.FlatStyle = FlatStyle.System;
            installerButton.Location = new Point(287, 2);
            installerButton.Margin = new Padding(3, 2, 3, 2);
            installerButton.Name = "installerButton";
            installerButton.Size = new Size(138, 40);
            installerButton.TabIndex = 30;
            installerButton.Text = "Other Location";
            installerButton.UseVisualStyleBackColor = false;
            installerButton.Click += installerButton_Click;
            // 
            // installAppPathButton
            // 
            installAppPathButton.Dock = DockStyle.Fill;
            installAppPathButton.Location = new Point(4, 3);
            installAppPathButton.Margin = new Padding(4, 3, 4, 3);
            installAppPathButton.Name = "installAppPathButton";
            installAppPathButton.Size = new Size(134, 38);
            installAppPathButton.TabIndex = 31;
            installAppPathButton.Text = "Game App Path";
            installAppPathButton.UseVisualStyleBackColor = true;
            installAppPathButton.Click += installAppPathButton_Click;
            // 
            // installModsPathButton
            // 
            installModsPathButton.Dock = DockStyle.Fill;
            installModsPathButton.Location = new Point(145, 2);
            installModsPathButton.Margin = new Padding(3, 2, 3, 2);
            installModsPathButton.Name = "installModsPathButton";
            installModsPathButton.Size = new Size(136, 40);
            installModsPathButton.TabIndex = 32;
            installModsPathButton.Text = "External Mods Path";
            installModsPathButton.UseVisualStyleBackColor = true;
            installModsPathButton.Click += installModsPathButton_Click;
            // 
            // outputFolderButton
            // 
            outputFolderButton.Location = new Point(10, 233);
            outputFolderButton.Margin = new Padding(4, 3, 4, 3);
            outputFolderButton.Name = "outputFolderButton";
            outputFolderButton.Size = new Size(216, 38);
            outputFolderButton.TabIndex = 34;
            outputFolderButton.Text = "Show Output Folder";
            outputFolderButton.UseVisualStyleBackColor = true;
            outputFolderButton.Click += outputFolderButton_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = SystemColors.Control;
            ClientSize = new Size(682, 410);
            Controls.Add(outputFolderButton);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(gemsInfoLink);
            Controls.Add(includeGemsCheckbox);
            Controls.Add(skipSfxCheckbox);
            Controls.Add(clearExternalModsPathTextboxButton);
            Controls.Add(clearPatchPathTextboxButton);
            Controls.Add(clearAppPathTextboxButton);
            Controls.Add(debugLabel);
            Controls.Add(progressBar2);
            Controls.Add(progressLabel);
            Controls.Add(skipChaliceDungeonsCheckbox);
            Controls.Add(externalModsPathBrowseButton);
            Controls.Add(externalModsPathTextBox);
            Controls.Add(linkLabel1);
            Controls.Add(externalModsPathLabel);
            Controls.Add(progressBar1);
            Controls.Add(patchPathInfoLink);
            Controls.Add(appPathInfoLink);
            Controls.Add(patchPathBrowseButton);
            Controls.Add(patchPathTextBox);
            Controls.Add(patchPathLabel);
            Controls.Add(appPathBrowseButton);
            Controls.Add(appPathLabel);
            Controls.Add(appPathTextBox);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(698, 449);
            Name = "MainForm";
            Text = "Bloodborne Enhanced Compatibility Patcher";
            Shown += LoadSettings;
            tableLayoutPanel1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox appPathTextBox;
        private Label appPathLabel;
        private Button appPathBrowseButton;
        private Label patchPathLabel;
        private TextBox patchPathTextBox;
        private Button patchPathBrowseButton;
        private LinkLabel appPathInfoLink;
        private LinkLabel patchPathInfoLink;
        private ToolTip toolTip1;
        private ProgressBar progressBar1;
        private Label externalModsPathLabel;
        private LinkLabel linkLabel1;
        private TextBox externalModsPathTextBox;
        private Button externalModsPathBrowseButton;
        private CheckBox skipChaliceDungeonsCheckbox;
        private Label progressLabel;
        private ProgressBar progressBar2;
        private Label debugLabel;
        private Button clearAppPathTextboxButton;
        private Button clearPatchPathTextboxButton;
        private Button clearExternalModsPathTextboxButton;
        private CheckBox skipSfxCheckbox;
        private CheckBox includeGemsCheckbox;
        private LinkLabel gemsInfoLink;
        private Button proceedButton;
        private Button settingsToolButton;
        private TableLayoutPanel tableLayoutPanel1;
        private Button installerButton;
        private Button installAppPathButton;
        private Button installModsPathButton;
        private Button outputFolderButton;
        private GroupBox groupBox1;
        private TableLayoutPanel tableLayoutPanel2;
    }
}
