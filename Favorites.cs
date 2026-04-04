namespace MicroWAV
{
    public partial class Favorites : Form
    {
        #region Constants
        private const int FolderNameIndex = 0;
        private const int FolderPathIndex = 1;
        private const string NoRowSelectedTitle = "No Row Selected";
        private const string NoRowSelectedMessage = "Please select a row first.";
        private const string FolderBrowserTitle = "Select a folder";
        #endregion

        #region Fields
        private readonly Form1 parentForm;
        #endregion

        #region Initialization
        public Favorites(Form1 parent)
        {
            InitializeComponent();
            parentForm = parent ?? throw new ArgumentNullException(nameof(parent));
            ApplyDarkMode();
            LoadFavorites();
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

            // Apply to DataGridView
            FavoritesDGV.BackgroundColor = darkControlBackground;
            FavoritesDGV.ForeColor = lightText;
            FavoritesDGV.GridColor = darkBorder;
            FavoritesDGV.DefaultCellStyle.BackColor = darkControlBackground;
            FavoritesDGV.DefaultCellStyle.ForeColor = lightText;
            FavoritesDGV.DefaultCellStyle.SelectionBackColor = Color.FromArgb(62, 62, 66);
            FavoritesDGV.DefaultCellStyle.SelectionForeColor = lightText;
            FavoritesDGV.ColumnHeadersDefaultCellStyle.BackColor = darkControlBackground;
            FavoritesDGV.ColumnHeadersDefaultCellStyle.ForeColor = lightText;
            FavoritesDGV.EnableHeadersVisualStyles = false;
            FavoritesDGV.RowHeadersDefaultCellStyle.BackColor = darkControlBackground;
            FavoritesDGV.RowHeadersDefaultCellStyle.ForeColor = lightText;

            // Apply to buttons
            ApplyButtonDarkMode(OkBTN, darkControlBackground, lightText, darkBorder);
            ApplyButtonDarkMode(RemoveBTN, darkControlBackground, lightText, darkBorder);
            ApplyButtonDarkMode(BrowseBTN, darkControlBackground, lightText, darkBorder);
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
        #endregion

        #region Data Management
        public void LoadFavorites()
        {
            FavoritesDGV.Rows.Clear();

            foreach (var favorite in parentForm.Favorites)
            {
                int rowIndex = FavoritesDGV.Rows.Add();
                FavoritesDGV.Rows[rowIndex].Cells[FolderNameIndex].Value = favorite.Name;
                FavoritesDGV.Rows[rowIndex].Cells[FolderPathIndex].Value = favorite.Path;
            }
        }

        private void SaveFavorites()
        {
            parentForm.Favorites.Clear();

            foreach (DataGridViewRow row in FavoritesDGV.Rows)
            {
                if (row.IsNewRow)
                    continue;

                var name = row.Cells[FolderNameIndex].Value?.ToString()?.Trim() ?? string.Empty;
                var path = row.Cells[FolderPathIndex].Value?.ToString()?.Trim() ?? string.Empty;

                if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(path))
                {
                    parentForm.Favorites.Add((name, path));
                }
            }

            parentForm.SaveFavorites();
        }
        #endregion

        #region Event Handlers
        private void OkBTN_Click(object sender, EventArgs e)
        {
            SaveFavorites();
            Close();
        }

        private void RemoveBTN_Click(object sender, EventArgs e)
        {
            if (FavoritesDGV.CurrentRow != null && !FavoritesDGV.CurrentRow.IsNewRow)
            {
                FavoritesDGV.Rows.Remove(FavoritesDGV.CurrentRow);
            }
        }

        private void BrowseBTN_Click(object sender, EventArgs e)
        {
            if (FavoritesDGV.CurrentRow == null || FavoritesDGV.CurrentRow.IsNewRow)
            {
                ShowNoRowSelectedMessage();
                return;
            }

            BrowseForFolder();
        }

        private void BrowseForFolder()
        {
            using FolderBrowserDialog fbd = new()
            {
                UseDescriptionForTitle = true,
                Description = FolderBrowserTitle,
                ShowNewFolderButton = true
            };

            if (fbd.ShowDialog(this) == DialogResult.OK)
            {
                FavoritesDGV.CurrentRow!.Cells[FolderPathIndex].Value = fbd.SelectedPath;
            }
        }

        private static void ShowNoRowSelectedMessage()
        {
            MessageBox.Show(
                NoRowSelectedMessage,
                NoRowSelectedTitle,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        #endregion
    }
}