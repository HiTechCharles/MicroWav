namespace MicroWAV
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private readonly Font LargeFont = new Font("Tahoma", 18F, FontStyle.Bold);
        private readonly Font PlaybackButtonFont = new Font("Segoe UI Symbol", 24F, FontStyle.Bold);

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
            listBoxPlaylist = new ListBox();
            btnPlay = new Button();
            btnPause = new Button();
            btnStop = new Button();
            btnNext = new Button();
            btnPrevious = new Button();
            lblCurrentTrack = new Label();
            trackBarVolume = new TrackBar();
            btnMute = new Button();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripMenuItem();
            playADirectoryToolStripMenuItem = new ToolStripMenuItem();
            playFilesToolStripMenuItem = new ToolStripMenuItem();
            clearToolStripMenuItem = new ToolStripMenuItem();
            loadToolStripMenuItem = new ToolStripMenuItem();
            removeToolStripMenuItem = new ToolStripMenuItem();
            saveToolStripMenuItem = new ToolStripMenuItem();
            speakTrackNToolStripMenuItem = new ToolStripMenuItem();
            favoritesToolStripMenuItem = new ToolStripMenuItem();
            editFavsToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            keyboardShortcutsToolStripMenuItem = new ToolStripMenuItem();
            progressBarPosition = new ProgressBar();
            lblTimeElapsed = new Label();
            lblTimeRemaining = new Label();
            PlayDirectoryFB = new FolderBrowserDialog();
            PlayFilesOFD = new OpenFileDialog();
            numericUpDownCrossfade = new NumericUpDown();
            shuffleToolStripMenuItem = new ToolStripMenuItem();
            repeatToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)trackBarVolume).BeginInit();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCrossfade).BeginInit();
            SuspendLayout();
            // 
            // listBoxPlaylist
            // 
            listBoxPlaylist.AllowDrop = true;
            listBoxPlaylist.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listBoxPlaylist.FormattingEnabled = true;
            listBoxPlaylist.Location = new Point(12, 179);
            listBoxPlaylist.Margin = new Padding(3, 4, 3, 4);
            listBoxPlaylist.Name = "listBoxPlaylist";
            listBoxPlaylist.Size = new Size(955, 300);
            listBoxPlaylist.TabIndex = 5;
            listBoxPlaylist.DragDrop += listBoxPlaylist_DragDrop;
            listBoxPlaylist.DragEnter += listBoxPlaylist_DragEnter;
            listBoxPlaylist.DoubleClick += listBoxPlaylist_DoubleClick;
            // 
            // btnPlay
            // 
            btnPlay.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnPlay.ForeColor = Color.Red;
            btnPlay.Location = new Point(12, 536);
            btnPlay.Margin = new Padding(3, 4, 3, 4);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(100, 64);
            btnPlay.TabIndex = 6;
            btnPlay.Text = "▶";
            btnPlay.UseVisualStyleBackColor = true;
            btnPlay.Click += btnPlay_Click;
            // 
            // btnPause
            // 
            btnPause.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnPause.ForeColor = Color.Red;
            btnPause.Location = new Point(118, 536);
            btnPause.Margin = new Padding(3, 4, 3, 4);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(120, 64);
            btnPause.TabIndex = 7;
            btnPause.Text = "⏸";
            btnPause.UseVisualStyleBackColor = true;
            btnPause.Click += btnPause_Click;
            // 
            // btnStop
            // 
            btnStop.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnStop.ForeColor = Color.Red;
            btnStop.Location = new Point(244, 536);
            btnStop.Margin = new Padding(3, 4, 3, 4);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(110, 64);
            btnStop.TabIndex = 8;
            btnStop.Text = "⏹";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // btnNext
            // 
            btnNext.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnNext.ForeColor = Color.Red;
            btnNext.Location = new Point(476, 536);
            btnNext.Margin = new Padding(3, 4, 3, 4);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(110, 64);
            btnNext.TabIndex = 10;
            btnNext.Text = "⏭";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // btnPrevious
            // 
            btnPrevious.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnPrevious.ForeColor = Color.Red;
            btnPrevious.Location = new Point(360, 536);
            btnPrevious.Margin = new Padding(3, 4, 3, 4);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(110, 64);
            btnPrevious.TabIndex = 9;
            btnPrevious.Text = "⏮";
            btnPrevious.UseVisualStyleBackColor = true;
            btnPrevious.Click += btnPrevious_Click;
            // 
            // lblCurrentTrack
            // 
            lblCurrentTrack.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblCurrentTrack.AutoSize = true;
            lblCurrentTrack.Location = new Point(12, 64);
            lblCurrentTrack.Name = "lblCurrentTrack";
            lblCurrentTrack.Size = new Size(424, 37);
            lblCurrentTrack.TabIndex = 1;
            lblCurrentTrack.Text = "Drag and drop files or folders here";
            // 
            // trackBarVolume
            // 
            trackBarVolume.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            trackBarVolume.Location = new Point(733, 507);
            trackBarVolume.Margin = new Padding(3, 4, 3, 4);
            trackBarVolume.Maximum = 100;
            trackBarVolume.Name = "trackBarVolume";
            trackBarVolume.Size = new Size(231, 45);
            trackBarVolume.TabIndex = 11;
            trackBarVolume.TickFrequency = 10;
            trackBarVolume.Value = 50;
            trackBarVolume.Scroll += trackBarVolume_Scroll;
            // 
            // btnMute
            // 
            btnMute.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnMute.ForeColor = Color.Red;
            btnMute.Location = new Point(592, 536);
            btnMute.Margin = new Padding(3, 4, 3, 4);
            btnMute.Name = "btnMute";
            btnMute.Size = new Size(110, 64);
            btnMute.TabIndex = 12;
            btnMute.Text = "🔊";
            btnMute.UseVisualStyleBackColor = true;
            btnMute.Click += btnMute_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, toolStripMenuItem1, favoritesToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(6, 3, 0, 3);
            menuStrip1.Size = new Size(979, 47);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(70, 41);
            fileToolStripMenuItem.Text = "&File";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { playADirectoryToolStripMenuItem, playFilesToolStripMenuItem, clearToolStripMenuItem, loadToolStripMenuItem, removeToolStripMenuItem, repeatToolStripMenuItem, saveToolStripMenuItem, shuffleToolStripMenuItem, speakTrackNToolStripMenuItem });
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(112, 41);
            toolStripMenuItem1.Text = "&Playlist";
            // 
            // playADirectoryToolStripMenuItem
            // 
            playADirectoryToolStripMenuItem.Name = "playADirectoryToolStripMenuItem";
            playADirectoryToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.D;
            playADirectoryToolStripMenuItem.Size = new Size(418, 42);
            playADirectoryToolStripMenuItem.Text = "Add &Directory...";
            playADirectoryToolStripMenuItem.Click += playADirectoryToolStripMenuItem_Click;
            // 
            // playFilesToolStripMenuItem
            // 
            playFilesToolStripMenuItem.Name = "playFilesToolStripMenuItem";
            playFilesToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.F;
            playFilesToolStripMenuItem.Size = new Size(418, 42);
            playFilesToolStripMenuItem.Text = "Add &Files";
            playFilesToolStripMenuItem.Click += playFilesToolStripMenuItem_Click;
            // 
            // clearToolStripMenuItem
            // 
            clearToolStripMenuItem.Name = "clearToolStripMenuItem";
            clearToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.C;
            clearToolStripMenuItem.Size = new Size(418, 42);
            clearToolStripMenuItem.Text = "Clear";
            clearToolStripMenuItem.Click += clearToolStripMenuItem_Click;
            // 
            // loadToolStripMenuItem
            // 
            loadToolStripMenuItem.Name = "loadToolStripMenuItem";
            loadToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.L;
            loadToolStripMenuItem.Size = new Size(418, 42);
            loadToolStripMenuItem.Text = "Load...";
            loadToolStripMenuItem.Click += loadToolStripMenuItem_Click;
            // 
            // removeToolStripMenuItem
            // 
            removeToolStripMenuItem.Name = "removeToolStripMenuItem";
            removeToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.R;
            removeToolStripMenuItem.Size = new Size(418, 42);
            removeToolStripMenuItem.Text = "&Remove";
            removeToolStripMenuItem.Click += removeToolStripMenuItem_Click;
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            saveToolStripMenuItem.Size = new Size(418, 42);
            saveToolStripMenuItem.Text = "&Save...";
            saveToolStripMenuItem.Click += saveToolStripMenuItem_Click;
            // 
            // speakTrackNToolStripMenuItem
            // 
            speakTrackNToolStripMenuItem.Name = "speakTrackNToolStripMenuItem";
            speakTrackNToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            speakTrackNToolStripMenuItem.Size = new Size(418, 42);
            speakTrackNToolStripMenuItem.Text = "&Speak Track Names";
            speakTrackNToolStripMenuItem.Click += speakTrackNToolStripMenuItem_Click;
            // 
            // favoritesToolStripMenuItem
            // 
            favoritesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { editFavsToolStripMenuItem });
            favoritesToolStripMenuItem.Name = "favoritesToolStripMenuItem";
            favoritesToolStripMenuItem.Size = new Size(134, 41);
            favoritesToolStripMenuItem.Text = "Fa&vorites";
            // 
            // editFavsToolStripMenuItem
            // 
            editFavsToolStripMenuItem.Name = "editFavsToolStripMenuItem";
            editFavsToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.E;
            editFavsToolStripMenuItem.Size = new Size(306, 42);
            editFavsToolStripMenuItem.Text = "&Edit Favs...";
            editFavsToolStripMenuItem.Click += editFavsToolStripMenuItem_Click;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { keyboardShortcutsToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(85, 41);
            helpToolStripMenuItem.Text = "&Help";
            // 
            // keyboardShortcutsToolStripMenuItem
            // 
            keyboardShortcutsToolStripMenuItem.Name = "keyboardShortcutsToolStripMenuItem";
            keyboardShortcutsToolStripMenuItem.ShortcutKeys = Keys.F1;
            keyboardShortcutsToolStripMenuItem.Size = new Size(388, 42);
            keyboardShortcutsToolStripMenuItem.Text = "&Keyboard Shortcuts...";
            keyboardShortcutsToolStripMenuItem.Click += keyboardShortcutsToolStripMenuItem_Click;
            // 
            // progressBarPosition
            // 
            progressBarPosition.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            progressBarPosition.Location = new Point(12, 134);
            progressBarPosition.Margin = new Padding(3, 4, 3, 4);
            progressBarPosition.Name = "progressBarPosition";
            progressBarPosition.Size = new Size(952, 29);
            progressBarPosition.TabIndex = 4;
            progressBarPosition.MouseDown += progressBarPosition_MouseDown;
            // 
            // lblTimeElapsed
            // 
            lblTimeElapsed.AutoSize = true;
            lblTimeElapsed.Location = new Point(12, 93);
            lblTimeElapsed.Name = "lblTimeElapsed";
            lblTimeElapsed.Size = new Size(83, 37);
            lblTimeElapsed.TabIndex = 2;
            lblTimeElapsed.Text = "00:00";
            // 
            // lblTimeRemaining
            // 
            lblTimeRemaining.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTimeRemaining.AutoSize = true;
            lblTimeRemaining.Location = new Point(884, 93);
            lblTimeRemaining.Name = "lblTimeRemaining";
            lblTimeRemaining.Size = new Size(83, 37);
            lblTimeRemaining.TabIndex = 3;
            lblTimeRemaining.Text = "00:00";
            // 
            // PlayDirectoryFB
            // 
            PlayDirectoryFB.Description = "Choose a folder containing audio files";
            PlayDirectoryFB.UseDescriptionForTitle = true;
            // 
            // PlayFilesOFD
            // 
            PlayFilesOFD.FileName = "openFileDialog1";
            PlayFilesOFD.Filter = "Audio Files|*.wav;*.mp3;*.wma;*.aiff;*.flac;*.ogg;*.m4a|WAV Files|*.wav|MP3 Files|*.mp3|WMA Files|*.wma|AIFF Files|*.aiff|FLAC Files|*.flac|OGG Files|*.ogg|M4A Files|*.m4a|All Files|*.*";
            PlayFilesOFD.Multiselect = true;
            PlayFilesOFD.Title = "Select audio files to play";
            // 
            // numericUpDownCrossfade
            // 
            numericUpDownCrossfade.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            numericUpDownCrossfade.DecimalPlaces = 1;
            numericUpDownCrossfade.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            numericUpDownCrossfade.Location = new Point(844, 560);
            numericUpDownCrossfade.Margin = new Padding(3, 4, 3, 4);
            numericUpDownCrossfade.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numericUpDownCrossfade.Name = "numericUpDownCrossfade";
            numericUpDownCrossfade.Size = new Size(120, 43);
            numericUpDownCrossfade.TabIndex = 17;
            numericUpDownCrossfade.ValueChanged += numericUpDownCrossfade_ValueChanged;
            // 
            // shuffleToolStripMenuItem
            // 
            shuffleToolStripMenuItem.Name = "shuffleToolStripMenuItem";
            shuffleToolStripMenuItem.Size = new Size(418, 42);
            shuffleToolStripMenuItem.Text = "S&huffle";
            shuffleToolStripMenuItem.Click += shuffleToolStripMenuItem_Click;
            // 
            // repeatToolStripMenuItem
            // 
            repeatToolStripMenuItem.Name = "repeatToolStripMenuItem";
            repeatToolStripMenuItem.Size = new Size(418, 42);
            repeatToolStripMenuItem.Text = "Re&peat";
            repeatToolStripMenuItem.Click += this.repeatToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuText;
            ClientSize = new Size(979, 616);
            Controls.Add(numericUpDownCrossfade);
            Controls.Add(btnMute);
            Controls.Add(lblTimeRemaining);
            Controls.Add(lblTimeElapsed);
            Controls.Add(progressBarPosition);
            Controls.Add(trackBarVolume);
            Controls.Add(lblCurrentTrack);
            Controls.Add(btnPrevious);
            Controls.Add(btnNext);
            Controls.Add(btnStop);
            Controls.Add(btnPause);
            Controls.Add(btnPlay);
            Controls.Add(listBoxPlaylist);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(650, 495);
            Name = "Form1";
            Text = "MicroWAV";
            DragDrop += Form1_DragDrop;
            DragEnter += Form1_DragEnter;
            ((System.ComponentModel.ISupportInitialize)trackBarVolume).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownCrossfade).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxPlaylist;
        private Button btnPlay;
        private Button btnPause;
        private Button btnStop;
        private Button btnNext;
        private Button btnPrevious;
        private Label lblCurrentTrack;
        private TrackBar trackBarVolume;
        private Button btnMute;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem toolStripMenuItem1;
        private ProgressBar progressBarPosition;
        private Label lblTimeElapsed;
        private Label lblTimeRemaining;
        private ToolStripMenuItem playADirectoryToolStripMenuItem;
        private ToolStripMenuItem playFilesToolStripMenuItem;
        private FolderBrowserDialog PlayDirectoryFB;
        private OpenFileDialog PlayFilesOFD;
        private ToolStripMenuItem speakTrackNToolStripMenuItem;
        private ToolStripMenuItem favoritesToolStripMenuItem;
        private ToolStripMenuItem editFavsToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private ToolStripMenuItem keyboardShortcutsToolStripMenuItem;
        private ToolStripMenuItem clearToolStripMenuItem;
        private ToolStripMenuItem loadToolStripMenuItem;
        private ToolStripMenuItem removeToolStripMenuItem;
        private ToolStripMenuItem saveToolStripMenuItem;
        private NumericUpDown numericUpDownCrossfade;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem shuffleToolStripMenuItem;
        private ToolStripMenuItem repeatToolStripMenuItem;
    }
}