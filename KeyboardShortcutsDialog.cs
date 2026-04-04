    using System.Text;

namespace MicroWAV
{
    public partial class KeyboardShortcutsDialog : Form
    {
        public KeyboardShortcutsDialog()
        {
            InitializeComponent();
            ApplyDarkMode();
            PopulateShortcuts();
        }

        private void InitializeComponent()
        {
            this.Text = "Keyboard Shortcuts - MicroWAV";
            this.Size = new Size(700, 600);
            this.MinimumSize = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowIcon = false;
            this.KeyPreview = true;

            // Create RichTextBox for shortcuts display
            var rtbShortcuts = new RichTextBox
            {
                Name = "rtbShortcuts",
                Dock = DockStyle.Fill,
                ReadOnly = true,
                Font = new Font("Consolas", 11F),
                BorderStyle = BorderStyle.None,
                Padding = new Padding(15),
                AccessibleName = "Keyboard Shortcuts List",
                AccessibleDescription = "List of available keyboard shortcuts for MicroWAV audio player",
                TabStop = true
            };

            // Close button
            var btnClose = new Button
            {
                Name = "btnClose",
                Text = "Close",
                Size = new Size(100, 40),
                DialogResult = DialogResult.OK,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                Location = new Point(this.ClientSize.Width - 115, this.ClientSize.Height - 55),
                AccessibleName = "Close",
                AccessibleDescription = "Close the keyboard shortcuts dialog. Press Escape to close."
            };

            this.Controls.Add(rtbShortcuts);
            this.Controls.Add(btnClose);
            this.AcceptButton = btnClose;

            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                {
                    this.Close();
                }
            };
        }

        private void PopulateShortcuts()
        {
            var rtb = this.Controls["rtbShortcuts"] as RichTextBox;
            if (rtb == null) return;

            var shortcuts = new Dictionary<string, List<(string Action, string Keys)>>
            {
                ["Playback Controls"] = new()
                {
                    ("Play/Pause", "Space or Media Play/Pause"),
                    ("Stop Playback", "Ctrl+S or Media Stop"),
                    ("Previous Track", "P or Media Previous"),
                    ("Next Track", "N or Media Next")
                },
                ["Volume Controls"] = new()
                {
                    ("Increase Volume", "Up Arrow or Volume Up"),
                    ("Decrease Volume", "Down Arrow or Volume Down"),
                    ("Mute/Unmute", "Ctrl+M")
                },
                ["File Operations"] = new()
                {
                    ("Add Directory", "Ctrl+D"),
                    ("Add Files", "Ctrl+F"),
                    ("Edit Favorites", "Ctrl+E")
                },
                ["Other"] = new()
                {
                    ("Toggle Speak Track Names", "Ctrl+S (in File menu)"),
                    ("Exit Application", "Alt+F4")
                }
            };

            StringBuilder sb = new();
            sb.AppendLine("═══════════════════════════════════════════════════════");
            sb.AppendLine("           MICROWAV KEYBOARD SHORTCUTS");
            sb.AppendLine("═══════════════════════════════════════════════════════");
            sb.AppendLine();

            foreach (var category in shortcuts)
            {
                sb.AppendLine($"▶ {category.Key}");
                sb.AppendLine(new string('─', 50));

                foreach (var (action, keys) in category.Value)
                {
                    sb.AppendLine($"  {action,-30} {keys}");
                }

                sb.AppendLine();
            }

            sb.AppendLine("═══════════════════════════════════════════════════════");
            sb.AppendLine("TIP: Double-click a track in the playlist to play it.");
            sb.AppendLine("TIP: Drag and drop files or folders to add to playlist.");
            sb.AppendLine("═══════════════════════════════════════════════════════");

            rtb.Text = sb.ToString();
        }

        private void ApplyDarkMode()
        {
            this.BackColor = Color.FromArgb(32, 32, 32);
            this.ForeColor = Color.FromArgb(255, 255, 255);

            if (this.Controls["rtbShortcuts"] is RichTextBox rtb)
            {
                rtb.BackColor = Color.FromArgb(45, 45, 48);
                rtb.ForeColor = Color.FromArgb(255, 255, 255);
            }

            if (this.Controls["btnClose"] is Button btn)
            {
                btn.BackColor = Color.FromArgb(45, 45, 48);
                btn.ForeColor = Color.FromArgb(255, 255, 255);
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderColor = Color.FromArgb(63, 63, 70);
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(62, 62, 66);
            }
        }
    }
}