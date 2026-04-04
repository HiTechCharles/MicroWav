using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Speech.Synthesis;
using System.Xml.Linq;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using NAudio.Vorbis;


namespace MicroWAV;

// Wrapper class to make OGG files work with existing AudioFileReader-based code
internal class OggVolumeWrapper : AudioFileReader
{
    private readonly VorbisWaveReader vorbisReader;
    private readonly VolumeSampleProvider volumeProvider;

    public OggVolumeWrapper(VorbisWaveReader vorbisReader, VolumeSampleProvider volumeProvider)
        : base(CreateTempWavFile())
    {
        this.vorbisReader = vorbisReader;
        this.volumeProvider = volumeProvider;
    }

    private static string CreateTempWavFile()
    {
        // Create a minimal temporary WAV file just for the base class
        string tempPath = Path.Combine(Path.GetTempPath(), $"temp_{Guid.NewGuid()}.wav");
        using (var writer = new WaveFileWriter(tempPath, new WaveFormat(44100, 16, 2)))
        {
            // Write minimal data
            writer.WriteSample(0);
        }
        return tempPath;
    }

    public new float Volume
    {
        get => volumeProvider.Volume;
        set => volumeProvider.Volume = value;
    }

    public new TimeSpan TotalTime => vorbisReader.TotalTime;

    public new TimeSpan CurrentTime
    {
        get => vorbisReader.CurrentTime;
        set => vorbisReader.CurrentTime = value;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            vorbisReader?.Dispose();
        }
        base.Dispose(disposing);
    }
}

public partial class Form1 : Form
{
    #region Fields and Constants
    private readonly List<string> playlist = new();
    private int currentTrackIndex = -1;
    private const string DragDropPrompt = "Drag and drop files or folders here";
    private const string StoppedText = "Stopped";
    private static readonly string AppDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "MicroWAV");
    private static readonly string OptionsFile = Path.Combine(AppDirectory, "options.txt");
    private static readonly string FavoritesFilePath = Path.Combine(AppDirectory, "favorites.xml");
    private static readonly string PlaylistDirectory = Path.Combine(AppDirectory, "Playlists");
    private static readonly string AutoSavePlaylistFile = Path.Combine(PlaylistDirectory, "autosave.m3u");
    private static readonly string PeakLevelCacheFile = Path.Combine(AppDirectory, "peakcache.xml");
     private static readonly string[] AudioExtensions = { ".wav", ".mp3", ".flac", ".m4a", ".aac", ".ogg", ".wma" };

    // Audio playback fields
    private IWavePlayer? waveOutDevice;
    private AudioFileReader? audioFileReader;
    private ISampleProvider? sampleProvider;
    private MeteringSampleProvider? meteringSampleProvider;
    private readonly System.Windows.Forms.Timer progressTimer;
    private bool isPlaying = false;
    private bool isPaused = false;
    private bool isMuted = false;
    private float volumeBeforeMute = 1.0f;

    // Crossfade fields
    private IWavePlayer? crossfadeDevice;
    private AudioFileReader? crossfadeReader;
    private ISampleProvider? crossfadeSampleProvider;
    private bool isCrossfading = false;
    private int crossfadeDurationSeconds = 3;

    // Speed control fields
    private VariSpeedSampleProvider? speedProvider;
    private VariSpeedSampleProvider? crossfadeSpeedProvider;

    // Speech synthesis
    private readonly SpeechSynthesizer speechSynthesizer;

    private int dragSourceIndex = -1;
    private bool isReordering = false;

    // Shuffle and Repeat fields
    private bool isShuffleEnabled = false;
    private RepeatMode currentRepeatMode = RepeatMode.None;
    private List<int> shuffleOrder = new();
    private int shuffleIndex = -1;

    // Visualization fields
    private readonly System.Windows.Forms.Timer visualizationTimer;
    private float[] spectrumData = new float[256];
    private Image? albumArtwork;
    private string currentTrackName = "";
    private bool isVisualizationEnabled = true;

    // Normalization fields
    private bool isNormalizationEnabled = false;
    private float targetPeakLevel = 0.95f;
    private Dictionary<string, float> trackPeakLevels = new();
    private BackgroundWorker normalizationAnalyzer;
    private int analyzedTracksCount = 0;

    // Visualization color customization
    private Color visualizationColorStart = Color.FromArgb(0, 255, 0);  // Green
    private Color visualizationColorEnd = Color.FromArgb(255, 0, 0);    // Red

    private enum RepeatMode
    {
        None,       // No repeat
        RepeatAll,  // Repeat entire playlist
        RepeatOne   // Repeat current track
    }
    #endregion

    #region Constructor
    public Form1()
    {
        InitializeComponent();

        // Initialize audio components
        waveOutDevice = new WaveOutEvent();

        progressTimer = new System.Windows.Forms.Timer
        {
            Interval = 100 // Update every 100ms
        };
        progressTimer.Tick += ProgressTimer_Tick;

        visualizationTimer = new System.Windows.Forms.Timer
        {
            Interval = 50 // Update visualization every 50ms
        };
        visualizationTimer.Tick += VisualizationTimer_Tick;

        speechSynthesizer = new SpeechSynthesizer
        {
            Volume = 100,
            Rate = 3
        };

        // Initialize background normalization analyzer
        normalizationAnalyzer = new BackgroundWorker
        {
            WorkerReportsProgress = true,
            WorkerSupportsCancellation = true
        };
        normalizationAnalyzer.DoWork += NormalizationAnalyzer_DoWork;
        normalizationAnalyzer.ProgressChanged += NormalizationAnalyzer_ProgressChanged;
        normalizationAnalyzer.RunWorkerCompleted += NormalizationAnalyzer_Completed;

        ApplyDarkMode();
        InitializeDirectories();
        LoadPeakLevelCache();
        LoadOptions();
        LoadFavorites();
        PopulateFavoritesMenu();

        // Enable drag-drop reordering for playlist
        listBoxPlaylist.MouseDown += listBoxPlaylist_MouseDown;
        listBoxPlaylist.DragOver += listBoxPlaylist_DragOver;

        // Auto-load playlist
        _ = AutoLoadPlaylistAsync();
    }

    private void SaveOptions()
    {
        try
        {
            string? directory = Path.GetDirectoryName(OptionsFile);
            if (directory != null && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using var writer = new StreamWriter(OptionsFile);
            writer.WriteLine(speakTrackNToolStripMenuItem.Checked);
            writer.WriteLine(crossfadeDurationSeconds);
            writer.WriteLine(isShuffleEnabled);
            writer.WriteLine((int)currentRepeatMode);
            writer.WriteLine(isVisualizationEnabled);
            writer.WriteLine(isNormalizationEnabled);
            writer.WriteLine(visualizationColorStart.ToArgb());
            writer.WriteLine(visualizationColorEnd.ToArgb());
        }
        catch (Exception ex)
        {
            ShowError($"Error saving options: {ex.Message}", "Save Error");
        }
    }

    private void LoadOptions()
    {
        if (File.Exists(OptionsFile))
        {
            try
            {
                var lines = File.ReadAllLines(OptionsFile);
                if (lines.Length > 0 && bool.TryParse(lines[0], out bool speakTrackName))
                {
                    speakTrackNToolStripMenuItem.Checked = speakTrackName;
                }
                if (lines.Length > 1 && int.TryParse(lines[1], out int crossfade))
                {
                    crossfadeDurationSeconds = Math.Max(0, Math.Min(10, crossfade));
                    if (this.Controls.Find("numericUpDownCrossfade", true).FirstOrDefault() is NumericUpDown numCrossfade)
                    {
                        numCrossfade.Value = crossfadeDurationSeconds;
                    }
                }
                if (lines.Length > 2 && bool.TryParse(lines[2], out bool shuffle))
                {
                    isShuffleEnabled = shuffle;
                    UpdateShuffleMenuState();
                }
                if (lines.Length > 3 && int.TryParse(lines[3], out int repeatMode))
                {
                    currentRepeatMode = (RepeatMode)Math.Max(0, Math.Min(2, repeatMode));
                    UpdateRepeatMenuState();
                }
                if (lines.Length > 4 && bool.TryParse(lines[4], out bool visualization))
                {
                    isVisualizationEnabled = visualization;
                    UpdateVisualizationMenuState();
                }
                if (lines.Length > 5 && bool.TryParse(lines[5], out bool normalization))
                {
                    isNormalizationEnabled = normalization;
                    UpdateNormalizationMenuState();
                }
                if (lines.Length > 6 && int.TryParse(lines[6], out int colorStartArgb))
                {
                    visualizationColorStart = Color.FromArgb(colorStartArgb);
                }
                if (lines.Length > 7 && int.TryParse(lines[7], out int colorEndArgb))
                {
                    visualizationColorEnd = Color.FromArgb(colorEndArgb);
                }
            }
            catch (Exception ex)
            {
                ShowError($"Error loading options: {ex.Message}", "Load Error");
            }
        }
    }

    private void UpdateVisualizationMenuState()
    {
        if (this.Controls.OfType<MenuStrip>().FirstOrDefault() is MenuStrip menuStrip)
        {
            var vizMenuItem = FindMenuItem(menuStrip.Items, "toggleVisualizationToolStripMenuItem");
            if (vizMenuItem != null)
            {
                vizMenuItem.Checked = isVisualizationEnabled;
                vizMenuItem.Text = isVisualizationEnabled ? "✓ Visualization" : "Visualization";
            }
        }

        if (this.Controls.Find("panelVisualization", true).FirstOrDefault() is Panel vizPanel)
        {
            vizPanel.Visible = isVisualizationEnabled;
        }
    }

    private void UpdateNormalizationMenuState()
    {
        if (this.Controls.OfType<MenuStrip>().FirstOrDefault() is MenuStrip menuStrip)
        {
            var normMenuItem = FindMenuItem(menuStrip.Items, "toggleNormalizationToolStripMenuItem");
            if (normMenuItem != null)
            {
                normMenuItem.Checked = isNormalizationEnabled;
                normMenuItem.Text = isNormalizationEnabled ? "✓ Volume Normalization" : "Volume Normalization";
            }
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        SaveOptions();
        SaveFavorites();
        SavePeakLevelCache();
        if (normalizationAnalyzer.IsBusy)
        {
            normalizationAnalyzer.CancelAsync();
        }
        CleanupAudio();
        CleanupCrossfadeAudio();
        progressTimer?.Dispose();
        visualizationTimer?.Dispose();
        speechSynthesizer?.Dispose();
        albumArtwork?.Dispose();
        normalizationAnalyzer?.Dispose();
    }
    #endregion

    #region Audio Playback
    private void PlayTrack(string filePath)
    {
        try
        {
            CleanupAudio();

            waveOutDevice = new WaveOutEvent();

            string extension = Path.GetExtension(filePath).ToLowerInvariant();
            ISampleProvider baseSampleProvider;

            if (extension == ".ogg")
            {
                // Use VorbisWaveReader for OGG files
                var vorbisReader = new VorbisWaveReader(filePath);
                baseSampleProvider = vorbisReader.ToSampleProvider();

                // Create a volume sample provider for OGG files
                var volumeSampleProvider = new VolumeSampleProvider(baseSampleProvider);

                // Apply normalization if enabled
                if (isNormalizationEnabled)
                {
                    float peakLevel = GetOrCalculatePeakLevel(filePath);
                    if (peakLevel > 0)
                    {
                        float normalizationGain = targetPeakLevel / peakLevel;
                        volumeSampleProvider.Volume = Math.Min(normalizationGain, 2.0f);
                    }
                }

                // Apply current volume
                if (this.Controls.Find("trackBarVolume", true).FirstOrDefault() is TrackBar trackBar)
                {
                    if (!isNormalizationEnabled)
                    {
                        volumeSampleProvider.Volume = trackBar.Value / 100f;
                    }
                    else
                    {
                        volumeSampleProvider.Volume *= (trackBar.Value / 100f);
                    }
                }

                // Store the volume provider so we can control volume later
                audioFileReader = new OggVolumeWrapper(vorbisReader, volumeSampleProvider);
                baseSampleProvider = volumeSampleProvider;
            }
            else
            {
                // Use AudioFileReader for other formats
                audioFileReader = new AudioFileReader(filePath);

                // Apply normalization if enabled
                if (isNormalizationEnabled)
                {
                    float peakLevel = GetOrCalculatePeakLevel(filePath);
                    if (peakLevel > 0)
                    {
                        float normalizationGain = targetPeakLevel / peakLevel;
                        audioFileReader.Volume = Math.Min(normalizationGain, 2.0f);
                    }
                }

                // Apply current volume
                if (this.Controls.Find("trackBarVolume", true).FirstOrDefault() is TrackBar trackBar)
                {
                    if (!isNormalizationEnabled)
                    {
                        audioFileReader.Volume = trackBar.Value / 100f;
                    }
                    else
                    {
                        audioFileReader.Volume *= (trackBar.Value / 100f);
                    }
                 }

                baseSampleProvider = audioFileReader;
            }

            // Apply speed control
            speedProvider = new VariSpeedSampleProvider(baseSampleProvider);
            if (this.Controls.Find("trackBarSpeed", true).FirstOrDefault() is TrackBar trackBarSpeed)
            {
                speedProvider.PlaybackRate = trackBarSpeed.Value / 100f;
            }
            else
            {
                speedProvider.PlaybackRate = 1.0f;
            }

            // Create metering provider for visualization
            meteringSampleProvider = new MeteringSampleProvider(speedProvider);
            meteringSampleProvider.StreamVolume += OnStreamVolume;
            sampleProvider = meteringSampleProvider;

            waveOutDevice.PlaybackStopped += OnPlaybackStopped;

            waveOutDevice.Init(sampleProvider);

            waveOutDevice.Play();
            isPlaying = true;
            isPaused = false;

            // Extract album artwork and track name
            ExtractTrackMetadata(filePath);

            // Update UI
            lblCurrentTrack.Text = currentTrackName;

            if (this.Controls.Find("progressBarPosition", true).FirstOrDefault() is ProgressBar progressBar)
            {
                progressBar.Maximum = (int)audioFileReader.TotalTime.TotalSeconds;
                progressBar.Value = 0;
            }

            progressTimer.Start();
            if (isVisualizationEnabled)
            {
                visualizationTimer.Start();
            }

            // Announce track if enabled
            if (speakTrackNToolStripMenuItem.Checked)
            {
                AnnounceTrack(filePath);
            }
        }
        catch (Exception ex)
        {
            ShowError($"Error playing file: {ex.Message}", "Playback Error");
            CleanupAudio();
        }
    }

    private void OnPlaybackStopped(object? sender, StoppedEventArgs e)
    {
        if (isCrossfading)
        {
            // The main track finished during crossfade, cleanup
            isCrossfading = false;
            if (InvokeRequired)
            {
                Invoke(new Action(() =>
                {
                    CleanupAudio();
                    PromoteCrossfadeToMain();
                }));
            }
            else
            {
                CleanupAudio();
                PromoteCrossfadeToMain();
            }
            return;
        }

        progressTimer.Stop();

        if (isPlaying && !isPaused)
        {
            // Track finished naturally, play next
            if (InvokeRequired)
            {
                Invoke(new Action(() => PlayNextTrack()));
            }
            else
            {
                PlayNextTrack();
            }
        }
        else
        {
            // Track finished while paused - clean up the stale audio resources
            if (InvokeRequired)
            {
                Invoke(new Action(() => CleanupAudio()));
            }
            else
            {
                CleanupAudio();
            }
        }

        isPlaying = false;
    }

    private void PlayNextTrack()
    {
        // Handle Repeat One mode
        if (currentRepeatMode == RepeatMode.RepeatOne && currentTrackIndex >= 0 && currentTrackIndex < playlist.Count)
        {
            PlayTrack(playlist[currentTrackIndex]);
            return;
        }

        // Determine next track
        int nextIndex = GetNextTrackIndex();

        if (nextIndex >= 0)
        {
            currentTrackIndex = nextIndex;
            listBoxPlaylist.SelectedIndex = currentTrackIndex;
            PlayTrack(playlist[currentTrackIndex]);
        }
        else
        {
            // End of playlist (no repeat)
            isPlaying = false;
            lblCurrentTrack.Text = StoppedText;

            if (this.Controls.Find("progressBarPosition", true).FirstOrDefault() is ProgressBar progressBar)
            {
                progressBar.Value = 0;
            }
        }
    }

    private int GetNextTrackIndex()
    {
        if (playlist.Count == 0)
            return -1;

        if (isShuffleEnabled)
        {
            // Shuffle mode
            if (shuffleOrder.Count == 0)
            {
                GenerateShuffleOrder();
            }

            shuffleIndex++;

            if (shuffleIndex >= shuffleOrder.Count)
            {
                // End of shuffle order
                if (currentRepeatMode == RepeatMode.RepeatAll)
                {
                    // Regenerate shuffle and start over
                    GenerateShuffleOrder();
                    shuffleIndex = 0;
                    return shuffleOrder[shuffleIndex];
                }
                else
                {
                    // No more tracks
                    return -1;
                }
            }

            return shuffleOrder[shuffleIndex];
        }
        else
        {
            // Normal sequential mode
            if (currentTrackIndex < playlist.Count - 1)
            {
                return currentTrackIndex + 1;
            }
            else if (currentRepeatMode == RepeatMode.RepeatAll)
            {
                // Loop back to start
                return 0;
            }
            else
            {
                // End of playlist
                return -1;
            }
        }
    }

    private void CleanupAudio()
    {
        progressTimer?.Stop();

        if (meteringSampleProvider != null)
        {
            meteringSampleProvider.StreamVolume -= OnStreamVolume;
            meteringSampleProvider = null;
        }

        if (waveOutDevice != null)
        {
            waveOutDevice.PlaybackStopped -= OnPlaybackStopped;
            waveOutDevice.Stop();
            waveOutDevice.Dispose();
            waveOutDevice = null;
        }

        if (audioFileReader != null)
        {
            audioFileReader.Dispose();
            audioFileReader = null;
        }

        speedProvider = null;
        sampleProvider = null;
        isPlaying = false;
        isPaused = false;
    }

    private void CleanupCrossfadeAudio()
    {
        if (crossfadeDevice != null)
        {
            crossfadeDevice.Stop();
            crossfadeDevice.Dispose();
            crossfadeDevice = null;
        }

        if (crossfadeReader != null)
        {
            crossfadeReader.Dispose();
            crossfadeReader = null;
        }

        crossfadeSpeedProvider = null;
        crossfadeSampleProvider = null;
    }

    private void PromoteCrossfadeToMain()
    {
        // Move crossfade track to main playback
        waveOutDevice = crossfadeDevice;
        audioFileReader = crossfadeReader;
        sampleProvider = crossfadeSampleProvider;

        crossfadeDevice = null;
        crossfadeReader = null;
        crossfadeSampleProvider = null;

        if (waveOutDevice != null)
        {
            waveOutDevice.PlaybackStopped += OnPlaybackStopped;
            isPlaying = true;
            progressTimer.Start();

            // Update track index and UI
            currentTrackIndex++;
            if (currentTrackIndex < playlist.Count)
            {
                // Extract metadata for the new track
                ExtractTrackMetadata(playlist[currentTrackIndex]);
                lblCurrentTrack.Text = currentTrackName;
                listBoxPlaylist.SelectedIndex = currentTrackIndex;

                // Announce track if enabled
                if (speakTrackNToolStripMenuItem.Checked)
                {
                    AnnounceTrack(playlist[currentTrackIndex]);
                }
            }
        }
    }

    private void StopPlayback()
    {
        CleanupAudio();
        CleanupCrossfadeAudio();
        isCrossfading = false;

        if (this.Controls.Find("progressBarPosition", true).FirstOrDefault() is ProgressBar progressBar)
        {
            progressBar.Value = 0;
        }
    }

    private void ProgressTimer_Tick(object? sender, EventArgs e)
    {
        if (audioFileReader != null && waveOutDevice != null && isPlaying)
        {
            if (this.Controls.Find("progressBarPosition", true).FirstOrDefault() is ProgressBar progressBar)
            {
                int currentSeconds = (int)audioFileReader.CurrentTime.TotalSeconds;
                if (currentSeconds <= progressBar.Maximum)
                {
                    progressBar.Value = currentSeconds;
                }

                // Update track time display in labels only
                TimeSpan current = audioFileReader.CurrentTime;
                TimeSpan total = audioFileReader.TotalTime;

                lblTimeElapsed.Text = current.ToString(@"mm\:ss");
                lblTimeRemaining.Text = (total - current).ToString(@"mm\:ss");

                // Check if we should start crossfade
                if (crossfadeDurationSeconds > 0 && !isCrossfading)
                {
                    // Allow crossfade if there's a next track OR repeat mode is enabled
                    bool hasNextTrack = currentTrackIndex < playlist.Count - 1 || 
                                       currentRepeatMode == RepeatMode.RepeatAll ||
                                       currentRepeatMode == RepeatMode.RepeatOne;

                    if (hasNextTrack)
                    {
                        double timeRemaining = (total - current).TotalSeconds;
                        if (timeRemaining <= crossfadeDurationSeconds && timeRemaining > 0)
                        {
                            StartCrossfade();
                        }
                    }
                }
            }
        }

        // Handle crossfade volume changes
        if (isCrossfading && audioFileReader != null && crossfadeReader != null)
        {
            double timeRemaining = (audioFileReader.TotalTime - audioFileReader.CurrentTime).TotalSeconds;
            if (timeRemaining > 0 && timeRemaining <= crossfadeDurationSeconds)
            {
                // Calculate fade amounts
                float fadeOutAmount = (float)(timeRemaining / crossfadeDurationSeconds);
                float fadeInAmount = 1.0f - fadeOutAmount;

                // Get base volume from trackbar
                float baseVolume = 1.0f;
                if (this.Controls.Find("trackBarVolume", true).FirstOrDefault() is TrackBar trackBar)
                {
                    baseVolume = trackBar.Value / 100f;
                }

                // Apply fades
                audioFileReader.Volume = baseVolume * fadeOutAmount;
                crossfadeReader.Volume = baseVolume * fadeInAmount;
            }
        }
    }

    private void StartCrossfade()
    {
        if (isCrossfading)
            return;

        // Determine the next track index based on current mode
        int nextIndex = GetNextTrackIndex();
        if (nextIndex < 0)
            return;

        try
        {
            isCrossfading = true;
            string nextTrack = playlist[nextIndex];
            string extension = Path.GetExtension(nextTrack).ToLowerInvariant();

            ISampleProvider baseSampleProvider;

            if (extension == ".ogg")
            {
                // Use VorbisWaveReader for OGG files
                var vorbisReader = new VorbisWaveReader(nextTrack);
                baseSampleProvider = vorbisReader.ToSampleProvider();

                // Create a volume sample provider for OGG files
                var volumeSampleProvider = new VolumeSampleProvider(baseSampleProvider);
                volumeSampleProvider.Volume = 0; // Start at 0 volume

                crossfadeReader = new OggVolumeWrapper(vorbisReader, volumeSampleProvider);
                crossfadeSampleProvider = volumeSampleProvider;
            }
            else
            {
                // Setup next track for crossfade
                crossfadeReader = new AudioFileReader(nextTrack);
                crossfadeReader.Volume = 0; // Start at 0 volume
                crossfadeSampleProvider = crossfadeReader;
            }

            // Apply speed control to crossfade track
            crossfadeSpeedProvider = new VariSpeedSampleProvider(crossfadeSampleProvider);
            if (this.Controls.Find("trackBarSpeed", true).FirstOrDefault() is TrackBar trackBarSpeed)
            {
                crossfadeSpeedProvider.PlaybackRate = trackBarSpeed.Value / 100f;
            }
            else
            {
                crossfadeSpeedProvider.PlaybackRate = 1.0f;
            }

            crossfadeDevice = new WaveOutEvent();
            crossfadeDevice.Init(crossfadeSpeedProvider);
            crossfadeDevice.Play();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Crossfade error: {ex.Message}");
            isCrossfading = false;
            CleanupCrossfadeAudio();
        }
    }
    #endregion

    #region Track Announcement
    private void AnnounceTrack(string filePath)
    {
        try
        {
            if (speechSynthesizer.State == SynthesizerState.Speaking)
            {
                speechSynthesizer.SpeakAsyncCancelAll();
            }

            // Use currentTrackName which already contains artist and title from metadata
            string trackName = !string.IsNullOrEmpty(currentTrackName) 
                ? currentTrackName 
                : Path.GetFileNameWithoutExtension(filePath).Replace('_', ' ').Replace('-', ' ');

            speechSynthesizer.SpeakAsync($"Now playing {trackName}");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Speech error: {ex.Message}");
        }
    }
    #endregion

    #region Dark Mode
    private void ApplyDarkMode()
    {
        var darkBackground = Color.FromArgb(32, 32, 32);
        var darkControlBackground = Color.FromArgb(45, 45, 48);
        var darkBorder = Color.FromArgb(63, 63, 70);
        var lightText = Color.FromArgb(255, 255, 255);

        // Apply to form
        this.BackColor = darkBackground;
        this.ForeColor = lightText;

        // Apply to ListBox
        if (listBoxPlaylist != null)
        {
            listBoxPlaylist.BackColor = darkControlBackground;
            listBoxPlaylist.ForeColor = lightText;
            listBoxPlaylist.BorderStyle = BorderStyle.FixedSingle;
        }

        // Apply to Labels
        if (lblCurrentTrack != null)
        {
            lblCurrentTrack.BackColor = darkControlBackground;
            lblCurrentTrack.ForeColor = lightText;
        }

        // Apply to MenuStrip
        if (this.Controls.OfType<MenuStrip>().FirstOrDefault() is MenuStrip menuStrip)
        {
            menuStrip.BackColor = darkControlBackground;
            menuStrip.ForeColor = lightText;
            foreach (ToolStripMenuItem item in menuStrip.Items.OfType<ToolStripMenuItem>())
            {
                ApplyMenuItemDarkMode(item, darkControlBackground, lightText);
            }
        }

        // Apply to TrackBars
        if (this.Controls.Find("trackBarVolume", true).FirstOrDefault() is TrackBar trackBarVol)
        {
            trackBarVol.BackColor = darkBackground;
        }

        if (this.Controls.Find("trackBarSpeed", true).FirstOrDefault() is TrackBar trackBarSpd)
        {
            trackBarSpd.BackColor = darkBackground;
        }

        // Apply to ProgressBar
        if (this.Controls.Find("progressBarPosition", true).FirstOrDefault() is ProgressBar progressBar)
        {
            progressBar.BackColor = darkControlBackground;
        }

        // Apply to NumericUpDown
        if (this.Controls.Find("numericUpDownCrossfade", true).FirstOrDefault() is NumericUpDown numCrossfade)
        {
            numCrossfade.BackColor = darkControlBackground;
            numCrossfade.ForeColor = lightText;
        }

        // Apply to visualization panel
        if (this.Controls.Find("panelVisualization", true).FirstOrDefault() is Panel vizPanel)
        {
            vizPanel.BackColor = darkControlBackground;
        }

        // Apply to all buttons
        foreach (Control control in GetAllControls(this))
        {
            if (control is Button button)
            {
                ApplyButtonDarkMode(button, darkControlBackground, lightText, darkBorder);
            }
            else if (control is Label label && label != lblCurrentTrack)
            {
                label.BackColor = darkBackground;
                label.ForeColor = lightText;
            }
        }
    }

    private static void ApplyButtonDarkMode(Button button, Color backColor, Color foreColor, Color borderColor)
    {
        button.BackColor = backColor;
        button.ForeColor = foreColor;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderColor = borderColor;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(62, 62, 66);
        button.FlatAppearance.MouseDownBackColor = Color.FromArgb(128, 0, 0);
    }

    private static void ApplyMenuItemDarkMode(ToolStripMenuItem menuItem, Color backColor, Color foreColor)
    {
        menuItem.BackColor = backColor;
        menuItem.ForeColor = foreColor;

        if (menuItem.DropDown != null)
        {
            menuItem.DropDown.BackColor = backColor;
            menuItem.DropDown.ForeColor = foreColor;
        }

        foreach (ToolStripMenuItem subItem in menuItem.DropDownItems.OfType<ToolStripMenuItem>())
        {
            ApplyMenuItemDarkMode(subItem, backColor, foreColor);
        }
    }

    private static IEnumerable<Control> GetAllControls(Control container)
    {
        foreach (Control control in container.Controls)
        {
            yield return control;

            if (control.HasChildren)
            {
                foreach (Control child in GetAllControls(control))
                {
                    yield return child;
                }
            }
        }
    }
    #endregion

    #region Playlist File Management
    private const string PlaylistFilter = "Playlist Files (*.m3u)|*.m3u|Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
    private const string DefaultPlaylistExtension = ".m3u";

    private async void loadToolStripMenuItem_Click(object sender, EventArgs e)
    {
        using OpenFileDialog openDialog = new()
        {
            Filter = PlaylistFilter,
            DefaultExt = DefaultPlaylistExtension,
            Title = "Load Playlist",
            CheckFileExists = true,
            InitialDirectory = PlaylistDirectory
        };

        if (openDialog.ShowDialog() == DialogResult.OK)
        {
            await LoadPlaylistFromFileAsync(openDialog.FileName);
        }
    }

    private async void saveToolStripMenuItem_Click(object sender, EventArgs e)
    {
        if (playlist.Count == 0)
        {
            MessageBox.Show(
                "Playlist is empty. Add some files before saving.",
                "Empty Playlist",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        using SaveFileDialog saveDialog = new()
        {
            Filter = PlaylistFilter,
            DefaultExt = DefaultPlaylistExtension,
            Title = "Save Playlist",
            FileName = "playlist.m3u",
            InitialDirectory = PlaylistDirectory
        };

        if (saveDialog.ShowDialog() == DialogResult.OK)
        {
            await SavePlaylistToFileAsync(saveDialog.FileName);
        }
    }

    private async Task LoadPlaylistFromFileAsync(string filePath)
    {
        try
        {
            var lines = await File.ReadAllLinesAsync(filePath);
            int loadedCount = 0;
            int skippedCount = 0;

            foreach (var line in lines)
            {
                // Skip empty lines and M3U comments/metadata
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                    continue;

                string fullPath = line.Trim();

                // Handle relative paths
                if (!Path.IsPathRooted(fullPath))
                {
                    string playlistDir = Path.GetDirectoryName(filePath) ?? AppDirectory;
                    fullPath = Path.GetFullPath(Path.Combine(playlistDir, fullPath));
                }

                // Add file if it exists
                if (File.Exists(fullPath) && IsAudioFile(fullPath))
                {
                    AddToPlaylist(fullPath);
                    loadedCount++;
                }
                else
                {
                    skippedCount++;
                }
            }

            // Show summary
            string message = $"Loaded {loadedCount} track(s)";
            if (skippedCount > 0)
            {
                message += $"\n{skippedCount} track(s) skipped (file not found or invalid format)";
            }

            MessageBox.Show(message, "Playlist Loaded", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Regenerate shuffle order if shuffle is enabled
            if (isShuffleEnabled)
            {
                GenerateShuffleOrder();
            }

            // Start background analysis if normalization is enabled
            StartBackgroundAnalysisIfEnabled();
        }
        catch (Exception ex)
        {
            ShowError($"Error loading playlist: {ex.Message}", "Load Error");
        }
    }

    private async Task SavePlaylistToFileAsync(string filePath)
    {
        try
        {
            var lines = new List<string>
            {
                "#EXTM3U",
                $"# MicroWAV Playlist - Created {DateTime.Now:yyyy-MM-dd HH:mm:ss}"
            };

            string playlistDir = Path.GetDirectoryName(filePath) ?? AppDirectory;

            foreach (var track in playlist)
            {
                // Add track name as extended info
                string trackName = Path.GetFileNameWithoutExtension(track).Replace('_', ' ');
                lines.Add($"#EXTINF:-1,{trackName}");

                // Try to use relative paths if the file is in a subdirectory of the playlist
                string pathToWrite = track;
                try
                {
                    string relativePath = Path.GetRelativePath(playlistDir, track);
                    // Only use relative path if it doesn't go up too many directories
                    if (!relativePath.StartsWith("..\\..\\.."))
                    {
                        pathToWrite = relativePath;
                    }
                }
                catch
                {
                    // If relative path fails, use absolute path
                }

                lines.Add(pathToWrite);
            }

            await File.WriteAllLinesAsync(filePath, lines);

            MessageBox.Show(
                $"Playlist saved successfully with {playlist.Count} track(s).",
                "Playlist Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            ShowError($"Error saving playlist: {ex.Message}", "Save Error");
        }
    }
    #endregion

    #region Auto Save/Load Playlist
    private async Task AutoLoadPlaylistAsync()
    {
        if (File.Exists(AutoSavePlaylistFile))
        {
            try
            {
                var lines = await File.ReadAllLinesAsync(AutoSavePlaylistFile);
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                        continue;

                    string fullPath = line.Trim();
                    if (!Path.IsPathRooted(fullPath))
                    {
                        fullPath = Path.GetFullPath(Path.Combine(AppDirectory, fullPath));
                    }

                    if (File.Exists(fullPath) && IsAudioFile(fullPath))
                    {
                        AddToPlaylist(fullPath);
                    }
                }

                // Regenerate shuffle order if shuffle is enabled
                if (isShuffleEnabled)
                {
                    GenerateShuffleOrder();
                }

                // Start background analysis if normalization is enabled
                StartBackgroundAnalysisIfEnabled();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error auto-loading playlist: {ex.Message}");
            }
        }
    }

    private async Task AutoSavePlaylistAsync()
    {
        if (playlist.Count == 0)
        {
            // Delete auto-save file if playlist is empty
            try
            {
                if (File.Exists(AutoSavePlaylistFile))
                {
                    File.Delete(AutoSavePlaylistFile);
                }
            }
            catch { }
            return;
        }

        try
        {
            string? directory = Path.GetDirectoryName(AutoSavePlaylistFile);
            if (directory != null && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var lines = new List<string>
            {
                "#EXTM3U",
                $"# MicroWAV Auto-Save - {DateTime.Now:yyyy-MM-dd HH:mm:ss}"
            };

            foreach (var track in playlist)
            {
                lines.Add(track);
            }

            await File.WriteAllLinesAsync(AutoSavePlaylistFile, lines);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error auto-saving playlist: {ex.Message}");
        }
    }
    #endregion

    #region Helper Methods
    private bool IsAudioFile(string filePath)
    {
        string extension = Path.GetExtension(filePath).ToLowerInvariant();
        return AudioExtensions.Contains(extension);
    }

    private void AddToPlaylist(string filePath)
    {
        if (!playlist.Contains(filePath))
        {
            playlist.Add(filePath);
            listBoxPlaylist.Items.Add(Path.GetFileName(filePath));
        }
    }

    private void ShowError(string message, string title)
    {
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
    #endregion

    private void clearToolStripMenuItem_Click(object sender, EventArgs e)
    {
        if (playlist.Count == 0)
            return;

        var result = MessageBox.Show(
            $"Are you sure you want to clear the playlist ({playlist.Count} track(s))?",
            "Clear Playlist",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result == DialogResult.Yes)
        {
            StopPlayback();
            playlist.Clear();
            listBoxPlaylist.Items.Clear();
            currentTrackIndex = -1;
            shuffleOrder.Clear();  // ADD THIS
            shuffleIndex = -1;      // ADD THIS
            lblCurrentTrack.Text = DragDropPrompt;
        }
    }

    private void removeToolStripMenuItem_Click(object sender, EventArgs e)
    {
        int selectedIndex = listBoxPlaylist.SelectedIndex;
        if (selectedIndex >= 0 && selectedIndex < playlist.Count)
        {
            // If currently playing this track, stop playback
            if (selectedIndex == currentTrackIndex)
            {
                StopPlayback();
                currentTrackIndex = -1;
                lblCurrentTrack.Text = StoppedText;
            }
            // Adjust current track index if needed
            else if (selectedIndex < currentTrackIndex)
            {
                currentTrackIndex--;
            }

            playlist.RemoveAt(selectedIndex);
            listBoxPlaylist.Items.RemoveAt(selectedIndex);

            // Regenerate shuffle order if shuffle is enabled
            if (isShuffleEnabled)
            {
                GenerateShuffleOrder();
            }

            // Reselect next item if available
            if (listBoxPlaylist.Items.Count > 0)
            {
                int newIndex = Math.Min(selectedIndex, listBoxPlaylist.Items.Count - 1);
                listBoxPlaylist.SelectedIndex = newIndex;
            }
        }
    }

    #region Playback Controls
    private void btnPlay_Click(object sender, EventArgs e)
    {
        if (isPaused && audioFileReader != null && waveOutDevice != null)
        {
            // Resume from pause - validate device is still valid
            try
            {
                waveOutDevice.Play();
                isPaused = false;
                isPlaying = true;
                progressTimer.Start();
            }
            catch
            {
                // Device is invalid, clean up and restart the track
                CleanupAudio();
                if (currentTrackIndex >= 0 && currentTrackIndex < playlist.Count)
                {
                    PlayTrack(playlist[currentTrackIndex]);
                }
            }
        }
        else if (listBoxPlaylist.SelectedIndex >= 0)
        {
            // Play selected track
            currentTrackIndex = listBoxPlaylist.SelectedIndex;
            SyncShuffleIndex(); // Sync shuffle index when manually selecting
            PlayTrack(playlist[currentTrackIndex]);
        }
        else if (playlist.Count > 0)
        {
            // Play first track if nothing selected
            currentTrackIndex = 0;
            listBoxPlaylist.SelectedIndex = 0;
            SyncShuffleIndex(); // Sync shuffle index when auto-selecting first track
            PlayTrack(playlist[currentTrackIndex]);
        }
    }

    private void btnPause_Click(object sender, EventArgs e)
    {
        if (isPlaying && !isPaused)
        {
            waveOutDevice?.Pause();
            isPaused = true;
            progressTimer.Stop();
        }
        else if (isPaused)
        {
            waveOutDevice?.Play();
            isPaused = false;
            progressTimer.Start();
        }
    }

    private void btnStop_Click(object sender, EventArgs e)
    {
        StopPlayback();
        lblCurrentTrack.Text = StoppedText;
        this.Text = "MicroWAV";
    }

    private void btnNext_Click(object sender, EventArgs e)
    {
        if (playlist.Count == 0)
            return;

        StopPlayback(); // Stop crossfade if active

        // Use shuffle order if enabled
        int nextIndex = GetNextTrackIndex();

        if (nextIndex >= 0)
        {
            currentTrackIndex = nextIndex;
            listBoxPlaylist.SelectedIndex = currentTrackIndex;
            PlayTrack(playlist[currentTrackIndex]);
        }
        else if (currentRepeatMode == RepeatMode.RepeatAll && !isShuffleEnabled)
        {
            // If at the end and repeat is enabled (non-shuffle), go back to start
            currentTrackIndex = 0;
            listBoxPlaylist.SelectedIndex = currentTrackIndex;
            PlayTrack(playlist[currentTrackIndex]);
        }
    }

    private void btnPrevious_Click(object sender, EventArgs e)
    {
        if (playlist.Count == 0)
            return;

        // If more than 3 seconds into the track, restart it
        if (audioFileReader != null && audioFileReader.CurrentTime.TotalSeconds > 3)
        {
            audioFileReader.CurrentTime = TimeSpan.Zero;
        }
        else
        {
            StopPlayback(); // Stop crossfade if active

            int prevIndex = -1;

            if (isShuffleEnabled)
            {
                // In shuffle mode, go to previous in shuffle order
                if (shuffleOrder.Count == 0)
                {
                    GenerateShuffleOrder();
                }

                if (shuffleIndex > 0)
                {
                    shuffleIndex--;
                    prevIndex = shuffleOrder[shuffleIndex];
                }
                else if (currentRepeatMode == RepeatMode.RepeatAll)
                {
                    // Wrap to end of shuffle order
                    shuffleIndex = shuffleOrder.Count - 1;
                    prevIndex = shuffleOrder[shuffleIndex];
                }
            }
            else
            {
                // Normal sequential mode
                if (currentTrackIndex > 0)
                {
                    prevIndex = currentTrackIndex - 1;
                }
                else if (currentRepeatMode == RepeatMode.RepeatAll)
                {
                    // Wrap to last track
                    prevIndex = playlist.Count - 1;
                }
            }

            if (prevIndex >= 0)
            {
                currentTrackIndex = prevIndex;
                listBoxPlaylist.SelectedIndex = currentTrackIndex;
                PlayTrack(playlist[currentTrackIndex]);
            }
        }
    }
    #endregion

    #region Volume Controls
    private void trackBarVolume_Scroll(object sender, EventArgs e)
    {
        if (sender is TrackBar trackBar)
        {
            float volume = trackBar.Value / 100f;

            if (audioFileReader != null && !isCrossfading)
            {
                audioFileReader.Volume = volume;
            }

            // Unmute if volume is changed while muted
            if (isMuted && volume > 0)
            {
                isMuted = false;
                if (this.Controls.Find("btnMute", true).FirstOrDefault() is Button btnMute)
                {
                    btnMute.Text = "🔊";
                }
            }

            volumeBeforeMute = volume;
        }
    }

    private void btnMute_Click(object sender, EventArgs e)
    {
        if (this.Controls.Find("trackBarVolume", true).FirstOrDefault() is TrackBar trackBar)
        {
            if (isMuted)
            {
                // Unmute
                trackBar.Value = (int)(volumeBeforeMute * 100);
                if (audioFileReader != null)
                {
                    audioFileReader.Volume = volumeBeforeMute;
                }
                isMuted = false;

                if (sender is Button btn)
                {
                    btn.Text = "🔊";
                }
            }
            else
            {
                // Mute
                volumeBeforeMute = trackBar.Value / 100f;
                trackBar.Value = 0;
                if (audioFileReader != null)
                {
                    audioFileReader.Volume = 0;
                }
                if (crossfadeReader != null)
                {
                    crossfadeReader.Volume = 0;
                }
                isMuted = true;

                if (sender is Button btn)
                {
                    btn.Text = "🔇";
                }
            }
        }
    }
    #endregion

    #region Speed Control
    private void trackBarSpeed_Scroll(object sender, EventArgs e)
    {
        if (sender is TrackBar trackBar)
        {
            float speed = trackBar.Value / 100f;

            // Update label immediately
            if (this.Controls.Find("lblSpeed", true).FirstOrDefault() is Label lblSpeed)
            {
                lblSpeed.Text = $"{speed:F2}x";
            }

            // Update speed for currently playing track (no restart needed)
            if (speedProvider != null)
            {
                speedProvider.PlaybackRate = speed;
            }

            // Update speed for crossfade track if active
            if (crossfadeSpeedProvider != null)
            {
                crossfadeSpeedProvider.PlaybackRate = speed;
            }
        }
    }

    private void btnResetSpeed_Click(object sender, EventArgs e)
    {
        if (this.Controls.Find("trackBarSpeed", true).FirstOrDefault() is TrackBar trackBarSpeed)
        {
            trackBarSpeed.Value = 100;
            trackBarSpeed_Scroll(trackBarSpeed, EventArgs.Empty);
        }
    }
    #endregion

    #region Crossfade Control
    private void numericUpDownCrossfade_ValueChanged(object sender, EventArgs e)
    {
        if (sender is NumericUpDown numericUpDown)
        {
            crossfadeDurationSeconds = (int)numericUpDown.Value;
        }
    }
    #endregion

    #region Drag and Drop
    private void Form1_DragEnter(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            e.Effect = DragDropEffects.Copy;
        }
    }

    private void Form1_DragDrop(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            foreach (string file in files)
            {
                if (File.Exists(file) && IsAudioFile(file))
                {
                    AddToPlaylist(file);
                }
                else if (Directory.Exists(file))
                {
                    ProcessDirectory(file);
                }
            }

            // Regenerate shuffle if enabled
            if (isShuffleEnabled)
            {
                GenerateShuffleOrder();
            }

            // Start background analysis if normalization is enabled
            StartBackgroundAnalysisIfEnabled();
        }
    }

    private void listBoxPlaylist_DragEnter(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            e.Effect = DragDropEffects.Copy;
        }
    }

    private void listBoxPlaylist_DragDrop(object sender, DragEventArgs e)
    {
        // Handle internal reordering
        if (isReordering && e.Data.GetDataPresent(typeof(string)))
        {
            Point clientPoint = listBoxPlaylist.PointToClient(new Point(e.X, e.Y));
            int targetIndex = listBoxPlaylist.IndexFromPoint(clientPoint);

            if (targetIndex != ListBox.NoMatches && dragSourceIndex != targetIndex)
            {
                // Store the item being moved
                string displayName = listBoxPlaylist.Items[dragSourceIndex]?.ToString() ?? string.Empty;
                string filePath = playlist[dragSourceIndex];

                // Remove from old position
                playlist.RemoveAt(dragSourceIndex);
                listBoxPlaylist.Items.RemoveAt(dragSourceIndex);

                // Insert at new position
                playlist.Insert(targetIndex, filePath);
                listBoxPlaylist.Items.Insert(targetIndex, displayName);

                // Update current track index if needed
                if (currentTrackIndex == dragSourceIndex)
                {
                    currentTrackIndex = targetIndex;
                }
                else if (dragSourceIndex < currentTrackIndex && targetIndex >= currentTrackIndex)
                {
                    currentTrackIndex--;
                }
                else if (dragSourceIndex > currentTrackIndex && targetIndex <= currentTrackIndex)
                {
                    currentTrackIndex++;
                }

                // Select the moved item
                listBoxPlaylist.SelectedIndex = targetIndex;

                // Regenerate shuffle order if shuffle is enabled
                if (isShuffleEnabled)
                {
                    GenerateShuffleOrder();
                }

                // Auto-save the reordered playlist
                _ = AutoSavePlaylistAsync();
            }

            isReordering = false;
            dragSourceIndex = -1;
        }
        // Handle external file drops
        else if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            isReordering = false;
            Form1_DragDrop(sender, e);
            _ = AutoSavePlaylistAsync();
        }
    }

    private void listBoxPlaylist_DoubleClick(object sender, EventArgs e)
    {
        if (listBoxPlaylist.SelectedIndex >= 0)
        {
            currentTrackIndex = listBoxPlaylist.SelectedIndex;
            SyncShuffleIndex(); // Sync shuffle index when double-clicking
            PlayTrack(playlist[currentTrackIndex]);
        }
    }

    private void ProcessDirectory(string directory)
    {
        try
        {
            var audioFiles = Directory.GetFiles(directory, "*.*", SearchOption.AllDirectories)
                .Where(file => IsAudioFile(file));

            foreach (var file in audioFiles)
            {
                AddToPlaylist(file);
            }
        }
        catch (Exception ex)
        {
            ShowError($"Error processing directory: {ex.Message}", "Directory Error");
        }
    }
    #endregion

    #region Menu Items
    private void playFilesToolStripMenuItem_Click(object sender, EventArgs e)
    {
        using OpenFileDialog openDialog = new()
        {
            Filter = "Audio Files|*.wav;*.mp3;*.flac;*.m4a;*.aac;*.ogg;*.wma|All Files|*.*",
            Multiselect = true,
            Title = "Select Audio Files",
            InitialDirectory = AppDirectory
        };

        if (openDialog.ShowDialog() == DialogResult.OK)
        {
            foreach (string file in openDialog.FileNames)
            {
                AddToPlaylist(file);
            }

            // Regenerate shuffle order if shuffle is enabled
            if (isShuffleEnabled)
            {
                GenerateShuffleOrder();
            }

            // Start background analysis if normalization is enabled
            StartBackgroundAnalysisIfEnabled();
        }
    }

    private void playADirectoryToolStripMenuItem_Click(object sender, EventArgs e)
    {
        using FolderBrowserDialog folderDialog = new()
        {
            Description = "Select a folder containing audio files",
            InitialDirectory = AppDirectory,
            UseDescriptionForTitle = true
        };

        if (folderDialog.ShowDialog() == DialogResult.OK)
        {
            ProcessDirectory(folderDialog.SelectedPath);

            // Regenerate shuffle order if shuffle is enabled
            if (isShuffleEnabled)
            {
                GenerateShuffleOrder();
            }

            // Start background analysis if normalization is enabled
            StartBackgroundAnalysisIfEnabled();
        }
    }

    private void editFavsToolStripMenuItem_Click(object sender, EventArgs e)
    {
        Favorites favsForm = new(this);

        if (favsForm.ShowDialog() == DialogResult.OK)
        {
            SaveFavorites();
            PopulateFavoritesMenu();
        }
    }

    private void speakTrackNToolStripMenuItem_Click(object sender, EventArgs e)
    {
        //toggle track name speech on/off
        speakTrackNToolStripMenuItem.Checked = !speakTrackNToolStripMenuItem.Checked;
    }

    private void keyboardShortcutsToolStripMenuItem_Click(object sender, EventArgs e)
    {
        MessageBox.Show(
            "Keyboard Shortcuts:\n\n" +
            "Space - Play/Pause\n" +
            "Ctrl+Right - Next Track\n" +
            "Ctrl+Left - Previous Track\n" +
            "Ctrl+O - Open Files\n" +
            "Ctrl+S - Save Playlist\n" +
            "Delete - Remove Selected Track\n" +
            "S - Toggle Shuffle\n" +
            "R - Cycle Repeat Mode",
            "Keyboard Shortcuts",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void exitToolStripMenuItem_Click(object sender, EventArgs e)
    {
        Application.Exit();
    }
    #endregion

    #region Progress Bar
    private void progressBarPosition_MouseDown(object sender, MouseEventArgs e)
    {
        if (audioFileReader != null && sender is ProgressBar progressBar)
        {
            // Calculate the clicked position as a percentage
            double percentage = (double)e.X / progressBar.Width;
            double newPositionSeconds = progressBar.Maximum * percentage;

            // Seek to the new position
            audioFileReader.CurrentTime = TimeSpan.FromSeconds(newPositionSeconds);
        }
    }
    #endregion

    #region Playlist Reordering
    private void listBoxPlaylist_MouseDown(object? sender, MouseEventArgs e)
    {
        if (listBoxPlaylist.Items.Count == 0)
            return;

        int index = listBoxPlaylist.IndexFromPoint(e.Location);
        if (index != ListBox.NoMatches && listBoxPlaylist.Items[index] != null)
        {
            dragSourceIndex = index;
            isReordering = true;
            listBoxPlaylist.DoDragDrop(listBoxPlaylist.Items[index]!, DragDropEffects.Move);
        }
    }

    private void listBoxPlaylist_DragOver(object? sender, DragEventArgs e)
    {
        // Check if this is a reorder operation (internal drag)
        if (isReordering && e.Data.GetDataPresent(typeof(string)))
        {
            e.Effect = DragDropEffects.Move;

            // Highlight drop position
            Point clientPoint = listBoxPlaylist.PointToClient(new Point(e.X, e.Y));
            int targetIndex = listBoxPlaylist.IndexFromPoint(clientPoint);

            if (targetIndex != ListBox.NoMatches)
            {
                listBoxPlaylist.SelectedIndex = targetIndex;
            }
        }
        else if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            // External file drop
            e.Effect = DragDropEffects.Copy;
        }
    }
    #endregion

    #region Favorites Support
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public List<(string Name, string Path)> Favorites { get; set; } = new();

    private void LoadFavorites()
    {
        try
        {
            if (!File.Exists(FavoritesFilePath))
                return;

            var doc = XDocument.Load(FavoritesFilePath);
            Favorites.Clear();

            foreach (var element in doc.Root?.Elements("Favorite") ?? Enumerable.Empty<XElement>())
            {
                string? name = element.Attribute("Name")?.Value;
                string? path = element.Attribute("Path")?.Value;

                if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(path))
                {
                    Favorites.Add((name, path));
                }
            }
        }
        catch (Exception ex)
        {
            // Silently fail on startup - don't show error for missing/corrupt favorites file
            System.Diagnostics.Debug.WriteLine($"Error loading favorites: {ex.Message}");
        }
    }

    public void SaveFavorites()
    {
        try
        {
            string? directory = Path.GetDirectoryName(FavoritesFilePath);
            if (directory != null && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var doc = new XDocument(
                new XElement("Favorites",
                    Favorites.Select(f =>
                        new XElement("Favorite",
                            new XAttribute("Name", f.Name),
                            new XAttribute("Path", f.Path)))));

            doc.Save(FavoritesFilePath);
        }
        catch (Exception ex)
        {
            ShowError($"Error saving favorites: {ex.Message}", "Save Error");
        }
    }

    private void PopulateFavoritesMenu()
    {
        // Remove all items except "Edit Favs..."
        var itemsToRemove = favoritesToolStripMenuItem.DropDownItems
            .Cast<ToolStripItem>()
            .Where(item => item != editFavsToolStripMenuItem)
            .ToList();

        foreach (var item in itemsToRemove)
        {
            favoritesToolStripMenuItem.DropDownItems.Remove(item);
            item.Dispose();
        }

        // Add separator if we have favorites
        if (Favorites.Count > 0)
        {
            ToolStripSeparator separator = new ToolStripSeparator();
            favoritesToolStripMenuItem.DropDownItems.Insert(0, separator);
        }

        // Add favorite items
        for (int i = Favorites.Count - 1; i >= 0; i--)
        {
            var favorite = Favorites[i];
            var menuItem = new ToolStripMenuItem(favorite.Name)
            {
                Tag = favorite.Path,
                ToolTipText = favorite.Path
            };

            menuItem.Click += FavoriteMenuItem_Click;

            // Apply dark mode styling
            var darkControlBackground = Color.FromArgb(45, 45, 48);
            var lightText = Color.FromArgb(255, 255, 255);
            ApplyMenuItemDarkMode(menuItem, darkControlBackground, lightText);

            favoritesToolStripMenuItem.DropDownItems.Insert(0, menuItem);
        }
    }

    private void FavoriteMenuItem_Click(object? sender, EventArgs e)
    {
        if (sender is ToolStripMenuItem menuItem && menuItem.Tag is string path)
        {
            if (Directory.Exists(path))
            {
                PlayDirectoryFB.InitialDirectory = path;
                if (PlayDirectoryFB.ShowDialog() == DialogResult.OK)
                {
                    ProcessDirectory(PlayDirectoryFB.SelectedPath);

                    // Regenerate shuffle order if shuffle is enabled
                    if (isShuffleEnabled)
                    {
                        GenerateShuffleOrder();
                    }
                }
            }
            else if (File.Exists(path))
            {
                if (IsAudioFile(path))
                {
                    AddToPlaylist(path);

                    // Regenerate shuffle order if shuffle is enabled
                    if (isShuffleEnabled)
                    {
                        GenerateShuffleOrder();
                    }

                    // Start background analysis if normalization is enabled
                    StartBackgroundAnalysisIfEnabled();
                }
                else
                {
                    // Assume it's a playlist file
                    _ = LoadPlaylistFromFileAsync(path);
                }
            }
            else
            {
                var result = MessageBox.Show(
                    $"The path '{path}' no longer exists.\n\nWould you like to remove this favorite?",
                    "Favorite Not Found",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    Favorites.RemoveAll(f => f.Path == path);
                    SaveFavorites();
                    PopulateFavoritesMenu();
                }
            }
        }
    }
    #endregion

    private void InitializeDirectories()
    {
        Directory.CreateDirectory(AppDirectory);
        Directory.CreateDirectory(PlaylistDirectory);
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        // Space - Play/Pause
        if (keyData == Keys.Space)
        {
            if (isPlaying && !isPaused)
            {
                btnPause_Click(this, EventArgs.Empty);
            }
            else
            {
                btnPlay_Click(this, EventArgs.Empty);
            }
            return true;
        }

        // Ctrl+Right - Next Track
        if (keyData == (Keys.Control | Keys.Right))
        {
            btnNext_Click(this, EventArgs.Empty);
            return true;
        }

        // Ctrl+Left - Previous Track
        if (keyData == (Keys.Control | Keys.Left))
        {
            btnPrevious_Click(this, EventArgs.Empty);
            return true;
        }

        // Ctrl+O - Open Files
        if (keyData == (Keys.Control | Keys.O))
        {
            playFilesToolStripMenuItem_Click(this, EventArgs.Empty);
            return true;
        }

        // Ctrl+S - Save Playlist
        if (keyData == (Keys.Control | Keys.S))
        {
            saveToolStripMenuItem_Click(this, EventArgs.Empty);
            return true;
        }

        // Delete - Remove Selected Track
        if (keyData == Keys.Delete)
        {
            removeToolStripMenuItem_Click(this, EventArgs.Empty);
            return true;
        }

        // S - Toggle Shuffle
        if (keyData == Keys.S)
        {
            shuffleToolStripMenuItem_Click(this, EventArgs.Empty);
            return true;
        }

        // R - Cycle Repeat Mode
        if (keyData == Keys.R)
        {
            repeatToolStripMenuItem_Click(this, EventArgs.Empty);
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    #region Shuffle Support
    private void GenerateShuffleOrder()
    {
        shuffleOrder.Clear();

        if (playlist.Count == 0)
            return;

        // Create list of all indices
        shuffleOrder = Enumerable.Range(0, playlist.Count).ToList();

        // Fisher-Yates shuffle
        Random rng = new Random();
        int n = shuffleOrder.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            (shuffleOrder[k], shuffleOrder[n]) = (shuffleOrder[n], shuffleOrder[k]);
        }

        // If currently playing, ensure current track is first in shuffle
        if (currentTrackIndex >= 0)
        {
            int currentPos = shuffleOrder.IndexOf(currentTrackIndex);
            if (currentPos > 0)
            {
                (shuffleOrder[0], shuffleOrder[currentPos]) = (shuffleOrder[currentPos], shuffleOrder[0]);
            }
            shuffleIndex = 0;
        }
        else
        {
            shuffleIndex = -1;
        }
    }

    private void ToggleShuffle()
    {
        isShuffleEnabled = !isShuffleEnabled;

        if (isShuffleEnabled)
        {
            GenerateShuffleOrder();
        }
        else
        {
            shuffleOrder.Clear();
            shuffleIndex = -1;
        }

        UpdateShuffleMenuState();
    }

    private void UpdateShuffleMenuState()
    {
        if (this.Controls.OfType<MenuStrip>().FirstOrDefault() is MenuStrip menuStrip)
        {
            var shuffleMenuItem = FindMenuItem(menuStrip.Items, "shuffleToolStripMenuItem");
            if (shuffleMenuItem != null)
            {
                shuffleMenuItem.Checked = isShuffleEnabled;
                shuffleMenuItem.Text = isShuffleEnabled ? "🔀 Shuffle: ON" : "🔀 Shuffle: OFF";
            }
        }
    }
    #endregion

    #region Visualization
    private void VisualizationTimer_Tick(object? sender, EventArgs e)
    {
        if (audioFileReader != null && isPlaying && !isPaused)
        {
            GenerateSpectrumData();

            // Get the visualization panel
            if (this.Controls.Find("panelVisualization", true).FirstOrDefault() is Panel vizPanel)
            {
                vizPanel.Invalidate();
            }
        }
    }

    private void ExtractTrackMetadata(string filePath)
    {
        try
        {
            currentTrackName = Path.GetFileNameWithoutExtension(filePath);

            // Try to extract album artwork using TagLib
            try
            {
                using (var file = TagLib.File.Create(filePath))
                {
                    if (file.Tag.Pictures != null && file.Tag.Pictures.Length > 0)
                    {
                        var picture = file.Tag.Pictures[0];
                        using (var ms = new MemoryStream(picture.Data.Data))
                        {
                            albumArtwork?.Dispose();
                            albumArtwork = Image.FromStream(ms);
                        }
                    }
                    else
                    {
                        albumArtwork?.Dispose();
                        albumArtwork = null;
                    }

                    // Update track name with metadata if available
                    if (!string.IsNullOrEmpty(file.Tag.Title))
                    {
                        currentTrackName = file.Tag.Title;
                        if (!string.IsNullOrEmpty(file.Tag.FirstPerformer))
                        {
                            currentTrackName = $"{file.Tag.FirstPerformer} - {currentTrackName}";
                        }
                    }
                }
            }
            catch
            {
                albumArtwork?.Dispose();
                albumArtwork = null;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error extracting metadata: {ex.Message}");
        }
    }

    private void PanelVisualization_Paint(object sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Color.FromArgb(32, 32, 32));

        if (!isVisualizationEnabled)
            return;

        var panel = sender as Panel;
        if (panel == null)
            return;

        int width = panel.Width;
        int height = panel.Height;

        // Draw album artwork if available
        if (albumArtwork != null)
        {
            int artSize = Math.Min(height - 20, 200);
            int artX = 10;
            int artY = (height - artSize) / 2;
            g.DrawImage(albumArtwork, artX, artY, artSize, artSize);
        }

        // Draw spectrum analyzer
        if (audioFileReader != null && isPlaying && !isPaused)
        {
            try
            {
                // Simple amplitude-based visualization
                int barCount = 64;
                int barWidth = Math.Max(1, (width - 20) / barCount);
                int startX = 10;
                int spectrumHeight = height - 30;
                int baseY = height - 10;

                // Create gradient brush for bars with customizable colors
                using (var brush = new LinearGradientBrush(
                    new Point(0, baseY - spectrumHeight),
                    new Point(0, baseY),
                    visualizationColorStart,
                    visualizationColorEnd))
                {
                    for (int i = 0; i < barCount && i < spectrumData.Length; i++)
                    {
                        float value = spectrumData[i];
                        int barHeight = (int)(value * spectrumHeight);

                        if (barHeight > 0)
                        {
                            int x = startX + (i * barWidth);
                            g.FillRectangle(brush, x, baseY - barHeight, barWidth - 2, barHeight);
                        }
                    }
                }
            }
            catch { }
        }
    }

    private void OnStreamVolume(object? sender, StreamVolumeEventArgs e)
    {
        // This event is raised during playback with the audio samples
        // Calculate amplitude for visualization
        int bandsCount = Math.Min(spectrumData.Length, 64);

        // Use the max sample value from left and right channels for simple visualization
        float maxSample = Math.Max(Math.Abs(e.MaxSampleValues[0]), 
                                   e.MaxSampleValues.Length > 1 ? Math.Abs(e.MaxSampleValues[1]) : 0);

        // Distribute the amplitude across bands with some variation
        for (int i = 0; i < bandsCount; i++)
        {
            // Create a simple frequency-like distribution
            float bandValue = maxSample * (float)Math.Pow(0.9, i / 8.0);
            // Smooth the transition
            spectrumData[i] = spectrumData[i] * 0.7f + bandValue * 0.3f;
        }
    }

    private void GenerateSpectrumData()
    {
        // Spectrum data is now updated via OnStreamVolume event handler
        // This method is kept for compatibility but does nothing
    }

    private void toggleVisualizationToolStripMenuItem_Click(object sender, EventArgs e)
    {
        isVisualizationEnabled = !isVisualizationEnabled;

        if (sender is ToolStripMenuItem menuItem)
        {
            menuItem.Checked = isVisualizationEnabled;
            menuItem.Text = isVisualizationEnabled ? "✓ Visualization" : "Visualization";
        }

        if (this.Controls.Find("panelVisualization", true).FirstOrDefault() is Panel vizPanel)
        {
            vizPanel.Visible = isVisualizationEnabled;
        }

        if (isVisualizationEnabled && isPlaying)
        {
            visualizationTimer.Start();
        }
        else
        {
            visualizationTimer.Stop();
        }
    }
    #endregion

    #region Normalization
    private float GetOrCalculatePeakLevel(string filePath)
    {
        // Check if we already have the peak level cached
        if (trackPeakLevels.ContainsKey(filePath))
        {
            return trackPeakLevels[filePath];
        }

        // Calculate peak level
        float peakLevel = CalculatePeakLevel(filePath);
        trackPeakLevels[filePath] = peakLevel;
        return peakLevel;
    }

    private float CalculatePeakLevel(string filePath)
    {
        try
        {
            string extension = Path.GetExtension(filePath).ToLowerInvariant();
            ISampleProvider sampleProvider;
            IDisposable readerToDispose;

            if (extension == ".ogg")
            {
                var vorbisReader = new VorbisWaveReader(filePath);
                sampleProvider = vorbisReader.ToSampleProvider();
                readerToDispose = vorbisReader;
            }
            else
            {
                var reader = new AudioFileReader(filePath);
                sampleProvider = reader;
                readerToDispose = reader;
            }

            using (readerToDispose)
            {
                float[] buffer = new float[sampleProvider.WaveFormat.SampleRate * 10]; // 10 seconds at a time
                float maxPeak = 0;
                int samplesRead;

                while ((samplesRead = sampleProvider.Read(buffer, 0, buffer.Length)) > 0)
                {
                    for (int i = 0; i < samplesRead; i++)
                    {
                        float abs = Math.Abs(buffer[i]);
                        if (abs > maxPeak)
                        {
                            maxPeak = abs;
                        }
                    }

                    // If we found a peak close to 1.0, we can stop early
                    if (maxPeak >= 0.99f)
                        break;
                }

                return maxPeak;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error calculating peak level: {ex.Message}");
            return 1.0f; // Return 1.0 to avoid amplification on error
        }
    }

    private void toggleNormalizationToolStripMenuItem_Click(object sender, EventArgs e)
    {
        isNormalizationEnabled = !isNormalizationEnabled;

        if (sender is ToolStripMenuItem menuItem)
        {
            menuItem.Checked = isNormalizationEnabled;
            menuItem.Text = isNormalizationEnabled ? "✓ Volume Normalization" : "Volume Normalization";
        }

        // If currently playing, restart the track to apply normalization
        if (isPlaying && currentTrackIndex >= 0 && currentTrackIndex < playlist.Count)
        {
            bool wasPaused = isPaused;
            TimeSpan currentPosition = audioFileReader?.CurrentTime ?? TimeSpan.Zero;
            string currentFile = playlist[currentTrackIndex];

            PlayTrack(currentFile);

            if (audioFileReader != null)
            {
                try
                {
                    audioFileReader.CurrentTime = currentPosition;
                    if (wasPaused && waveOutDevice != null)
                    {
                        waveOutDevice.Pause();
                        isPaused = true;
                        progressTimer.Stop();
                    }
                }
                catch { }
            }
        }
    }
    #endregion

    #region Repeat Support
    private void CycleRepeatMode()
    {
        currentRepeatMode = currentRepeatMode switch
        {
            RepeatMode.None => RepeatMode.RepeatAll,
            RepeatMode.RepeatAll => RepeatMode.RepeatOne,
            RepeatMode.RepeatOne => RepeatMode.None,
            _ => RepeatMode.None
        };

        UpdateRepeatMenuState();
    }

    private void UpdateRepeatMenuState()
    {
        if (this.Controls.OfType<MenuStrip>().FirstOrDefault() is MenuStrip menuStrip)
        {
            var repeatMenuItem = FindMenuItem(menuStrip.Items, "repeatToolStripMenuItem");
            if (repeatMenuItem != null)
            {
                repeatMenuItem.Checked = currentRepeatMode != RepeatMode.None;
                repeatMenuItem.Text = currentRepeatMode switch
                {
                    RepeatMode.None => "🔁 Repeat: OFF",
                    RepeatMode.RepeatAll => "🔁 Repeat: ALL",
                    RepeatMode.RepeatOne => "🔂 Repeat: ONE",
                    _ => "🔁 Repeat: OFF"
                };
            }
        }
    }

    private ToolStripMenuItem? FindMenuItem(ToolStripItemCollection items, string name)
    {
        foreach (ToolStripItem item in items)
        {
            if (item.Name == name && item is ToolStripMenuItem menuItem)
                return menuItem;

            if (item is ToolStripMenuItem parent)
            {
                var found = FindMenuItem(parent.DropDownItems, name);
                if (found != null)
                    return found;
            }
        }
        return null;
    }

    private void SyncShuffleIndex()
    {
        if (isShuffleEnabled && shuffleOrder.Count > 0 && currentTrackIndex >= 0)
        {
            // Find the current track's position in the shuffle order
            shuffleIndex = shuffleOrder.IndexOf(currentTrackIndex);

            // If not found (shouldn't happen), regenerate shuffle with current track first
            if (shuffleIndex < 0)
            {
                GenerateShuffleOrder();
            }
        }
    }

    private void shuffleToolStripMenuItem_Click(object sender, EventArgs e)
    {
        ToggleShuffle();
    }

    private void repeatToolStripMenuItem_Click(object sender, EventArgs e)
    {
        CycleRepeatMode();
    }
    #endregion

    #region Peak Level Cache Management
    private void LoadPeakLevelCache()
    {
        try
        {
            if (!File.Exists(PeakLevelCacheFile))
                return;

            var doc = XDocument.Load(PeakLevelCacheFile);
            trackPeakLevels.Clear();

            foreach (var element in doc.Root?.Elements("Track") ?? Enumerable.Empty<XElement>())
            {
                string? path = element.Attribute("Path")?.Value;
                string? peakStr = element.Attribute("Peak")?.Value;

                if (!string.IsNullOrEmpty(path) && float.TryParse(peakStr, out float peak))
                {
                    trackPeakLevels[path] = peak;
                }
            }

            System.Diagnostics.Debug.WriteLine($"Loaded {trackPeakLevels.Count} peak level(s) from cache");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading peak level cache: {ex.Message}");
        }
    }

    private void SavePeakLevelCache()
    {
        try
        {
            string? directory = Path.GetDirectoryName(PeakLevelCacheFile);
            if (directory != null && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var doc = new XDocument(
                new XElement("PeakLevels",
                    trackPeakLevels.Select(kvp =>
                        new XElement("Track",
                            new XAttribute("Path", kvp.Key),
                            new XAttribute("Peak", kvp.Value)))));

            doc.Save(PeakLevelCacheFile);
            System.Diagnostics.Debug.WriteLine($"Saved {trackPeakLevels.Count} peak level(s) to cache");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error saving peak level cache: {ex.Message}");
        }
    }
    #endregion

    #region Background Normalization Analysis
    private void AnalyzePlaylistInBackground()
    {
        if (normalizationAnalyzer.IsBusy)
        {
            normalizationAnalyzer.CancelAsync();
            return;
        }

        analyzedTracksCount = 0;
        normalizationAnalyzer.RunWorkerAsync();
    }

    private void NormalizationAnalyzer_DoWork(object? sender, DoWorkEventArgs e)
    {
        var worker = sender as BackgroundWorker;
        if (worker == null)
            return;

        int tracksToAnalyze = 0;

        // Count tracks that need analysis
        foreach (var track in playlist)
        {
            if (!trackPeakLevels.ContainsKey(track))
            {
                tracksToAnalyze++;
            }
        }

        if (tracksToAnalyze == 0)
        {
            System.Diagnostics.Debug.WriteLine("All tracks already analyzed");
            return;
        }

        System.Diagnostics.Debug.WriteLine($"Starting background analysis of {tracksToAnalyze} track(s)");

        int currentTrack = 0;
        foreach (var track in playlist.ToList()) // ToList to avoid collection modified exception
        {
            if (worker.CancellationPending)
            {
                e.Cancel = true;
                return;
            }

            if (!trackPeakLevels.ContainsKey(track))
            {
                try
                {
                    float peakLevel = CalculatePeakLevel(track);
                    trackPeakLevels[track] = peakLevel;
                    currentTrack++;

                    int progress = (int)((currentTrack / (float)tracksToAnalyze) * 100);
                    worker.ReportProgress(progress, track);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error analyzing {track}: {ex.Message}");
                }
            }
        }
    }

    private void NormalizationAnalyzer_ProgressChanged(object? sender, ProgressChangedEventArgs e)
    {
        analyzedTracksCount++;
        string? trackName = e.UserState as string;
        if (!string.IsNullOrEmpty(trackName))
        {
            System.Diagnostics.Debug.WriteLine($"Analyzed ({e.ProgressPercentage}%): {Path.GetFileName(trackName)}");
        }
    }

    private void NormalizationAnalyzer_Completed(object? sender, RunWorkerCompletedEventArgs e)
    {
        if (e.Cancelled)
        {
            System.Diagnostics.Debug.WriteLine("Background analysis cancelled");
        }
        else if (e.Error != null)
        {
            System.Diagnostics.Debug.WriteLine($"Background analysis error: {e.Error.Message}");
        }
        else
        {
            System.Diagnostics.Debug.WriteLine($"Background analysis completed: {analyzedTracksCount} track(s) analyzed");
            SavePeakLevelCache();
        }
    }

    private void StartBackgroundAnalysisIfEnabled()
    {
        if (isNormalizationEnabled && playlist.Count > 0)
        {
            AnalyzePlaylistInBackground();
        }
    }
    #endregion

    #region Visualization Color Customization
    private void customizeVisualizationColorsToolStripMenuItem_Click(object sender, EventArgs e)
    {
        using var colorForm = new Form
        {
            Text = "Customize Visualization Colors",
            Size = new Size(400, 250),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            MaximizeBox = false,
            MinimizeBox = false
        };

        var lblStart = new Label
        {
            Text = "Start Color (Top):",
            Location = new Point(20, 20),
            AutoSize = true
        };

        var btnStartColor = new Button
        {
            Text = "Select Color",
            Location = new Point(150, 15),
            Size = new Size(100, 30),
            BackColor = visualizationColorStart
        };

        var lblEnd = new Label
        {
            Text = "End Color (Bottom):",
            Location = new Point(20, 70),
            AutoSize = true
        };

        var btnEndColor = new Button
        {
            Text = "Select Color",
            Location = new Point(150, 65),
            Size = new Size(100, 30),
            BackColor = visualizationColorEnd
        };

        var btnPreset1 = new Button
        {
            Text = "Green to Red",
            Location = new Point(20, 120),
            Size = new Size(100, 30)
        };

        var btnPreset2 = new Button
        {
            Text = "Blue to Purple",
            Location = new Point(130, 120),
            Size = new Size(100, 30)
        };

        var btnPreset3 = new Button
        {
            Text = "Cyan to Yellow",
            Location = new Point(240, 120),
            Size = new Size(100, 30)
        };

        var btnOk = new Button
        {
            Text = "OK",
            DialogResult = DialogResult.OK,
            Location = new Point(180, 170),
            Size = new Size(80, 30)
        };

        var btnCancel = new Button
        {
            Text = "Cancel",
            DialogResult = DialogResult.Cancel,
            Location = new Point(270, 170),
            Size = new Size(80, 30)
        };

        btnStartColor.Click += (s, ev) =>
        {
            using var colorDialog = new ColorDialog { Color = visualizationColorStart };
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                visualizationColorStart = colorDialog.Color;
                btnStartColor.BackColor = visualizationColorStart;
            }
        };

        btnEndColor.Click += (s, ev) =>
        {
            using var colorDialog = new ColorDialog { Color = visualizationColorEnd };
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                visualizationColorEnd = colorDialog.Color;
                btnEndColor.BackColor = visualizationColorEnd;
            }
        };

        btnPreset1.Click += (s, ev) =>
        {
            visualizationColorStart = Color.FromArgb(0, 255, 0);
            visualizationColorEnd = Color.FromArgb(255, 0, 0);
            btnStartColor.BackColor = visualizationColorStart;
            btnEndColor.BackColor = visualizationColorEnd;
        };

        btnPreset2.Click += (s, ev) =>
        {
            visualizationColorStart = Color.FromArgb(0, 120, 255);
            visualizationColorEnd = Color.FromArgb(180, 0, 255);
            btnStartColor.BackColor = visualizationColorStart;
            btnEndColor.BackColor = visualizationColorEnd;
        };

        btnPreset3.Click += (s, ev) =>
        {
            visualizationColorStart = Color.FromArgb(0, 255, 255);
            visualizationColorEnd = Color.FromArgb(255, 255, 0);
            btnStartColor.BackColor = visualizationColorStart;
            btnEndColor.BackColor = visualizationColorEnd;
        };

        colorForm.Controls.AddRange(new Control[] { lblStart, btnStartColor, lblEnd, btnEndColor, btnPreset1, btnPreset2, btnPreset3, btnOk, btnCancel });
        colorForm.AcceptButton = btnOk;
        colorForm.CancelButton = btnCancel;

        if (colorForm.ShowDialog() == DialogResult.OK)
        {
            SaveOptions();
            if (this.Controls.Find("panelVisualization", true).FirstOrDefault() is Panel vizPanel)
            {
                vizPanel.Invalidate();
            }
        }
    }
    #endregion
}
