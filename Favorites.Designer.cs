namespace MicroWAV
{
    partial class Favorites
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            FavoritesDGV = new DataGridView();
            FolderName = new DataGridViewTextBoxColumn();
            FolderPath = new DataGridViewLinkColumn();
            RemoveBTN = new Button();
            BrowseBTN = new Button();
            OkBTN = new Button();
            ((System.ComponentModel.ISupportInitialize)FavoritesDGV).BeginInit();
            SuspendLayout();
            // 
            // FavoritesDGV
            // 
            FavoritesDGV.AccessibleDescription = "stores name and path for frequently accessed folders";
            FavoritesDGV.AllowUserToResizeColumns = false;
            FavoritesDGV.AllowUserToResizeRows = false;
            FavoritesDGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            FavoritesDGV.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            FavoritesDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            FavoritesDGV.Columns.AddRange(new DataGridViewColumn[] { FolderName, FolderPath });
            FavoritesDGV.Location = new Point(12, 56);
            FavoritesDGV.MultiSelect = false;
            FavoritesDGV.Name = "FavoritesDGV";
            FavoritesDGV.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            FavoritesDGV.Size = new Size(600, 264);
            FavoritesDGV.TabIndex = 0;
            // 
            // FolderName
            // 
            FolderName.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            FolderName.DefaultCellStyle = dataGridViewCellStyle1;
            FolderName.HeaderText = "FOLDER NAME";
            FolderName.MinimumWidth = 200;
            FolderName.Name = "FolderName";
            FolderName.Width = 200;
            // 
            // FolderPath
            // 
            FolderPath.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            FolderPath.HeaderText = "FOLDER PATH";
            FolderPath.Name = "FolderPath";
            FolderPath.Width = 168;
            // 
            // RemoveBTN
            // 
            RemoveBTN.AccessibleDescription = "Removes a row from the table";
            RemoveBTN.Location = new Point(12, 343);
            RemoveBTN.Name = "RemoveBTN";
            RemoveBTN.Size = new Size(131, 54);
            RemoveBTN.TabIndex = 2;
            RemoveBTN.Text = "&Remove";
            RemoveBTN.UseVisualStyleBackColor = true;
            RemoveBTN.Click += RemoveBTN_Click;
            // 
            // BrowseBTN
            // 
            BrowseBTN.AccessibleDescription = "Choose a folder for the selected  row";
            BrowseBTN.Location = new Point(255, 343);
            BrowseBTN.Name = "BrowseBTN";
            BrowseBTN.Size = new Size(131, 54);
            BrowseBTN.TabIndex = 3;
            BrowseBTN.Text = "&Browse";
            BrowseBTN.UseVisualStyleBackColor = true;
            BrowseBTN.Click += BrowseBTN_Click;
            // 
            // OkBTN
            // 
            OkBTN.AccessibleDescription = "Close the dialog";
            OkBTN.Location = new Point(486, 343);
            OkBTN.Name = "OkBTN";
            OkBTN.Size = new Size(131, 54);
            OkBTN.TabIndex = 4;
            OkBTN.Text = "&OK";
            OkBTN.UseVisualStyleBackColor = true;
            OkBTN.Click += OkBTN_Click;
            // 
            // Favorites
            // 
            AutoScaleDimensions = new SizeF(15F, 29F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkBlue;
            ClientSize = new Size(629, 419);
            Controls.Add(OkBTN);
            Controls.Add(BrowseBTN);
            Controls.Add(RemoveBTN);
            Controls.Add(FavoritesDGV);
            Font = new Font("Tahoma", 18F, FontStyle.Bold);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Favorites";
            Text = "Edit Favorite Folders";
            ((System.ComponentModel.ISupportInitialize)FavoritesDGV).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView FavoritesDGV;
        private Button RemoveBTN;
        private Button BrowseBTN;
        private Button OkBTN;
        private DataGridViewTextBoxColumn FolderName;
        private DataGridViewLinkColumn FolderPath;
    }
}