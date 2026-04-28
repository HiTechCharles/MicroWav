# MicroWAV 🎵

A lightweight, feature-rich audio player for Windows with advanced playback controls, visualization, and intelligent volume normalization.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![C#](https://img.shields.io/badge/C%23-14.0-239120?logo=c-sharp)
![Platform](https://img.shields.io/badge/platform-Windows-0078D4?logo=windows)
![License](https://img.shields.io/badge/license-GPLV3)

## ✨ Features

### 🎵 Audio Playback
- **Multi-format support**: WAV, MP3, FLAC, M4A, AAC, OGG, WMA
- **Advanced controls**: Play, pause, stop, next, previous
- **Variable speed playback**: 0.5x to 2.0x speed with quick reset
- **Seamless crossfade**: Configurable 0-10 second crossfade between tracks
- **Precise seeking**: Click anywhere on the progress bar to jump to that position

### 📋 Playlist Management
- **Multiple input methods**: 
  - Drag and drop files or folders
  - File/folder picker dialogs
  - Load saved playlists (M3U format)
- **Playlist reordering**: Drag tracks to reorder within playlist
- **Auto-save**: Playlist automatically saved and restored on next launch
- **Remove tracks**: Delete individual tracks from playlist
- **Clear all**: Quick clear entire playlist

### 🔀 Playback Modes
- **Shuffle**: Randomize playback order with Fisher-Yates algorithm
- **Repeat modes**:
  - None: Stop at end of playlist
  - Repeat All: Loop entire playlist
  - Repeat One: Continuously repeat current track
- **Smart shuffle**: Current track stays first when enabling shuffle mid-playback

### 🔊 Volume & Normalization
- **Volume control**: 0-100% with trackbar
- **Mute/unmute**: Quick mute toggle button
- **Intelligent volume normalization**: 
  - Automatic peak level detection
  - Per-track volume adjustment for consistent loudness
  - Background analysis for entire playlist
  - Persistent cache (no re-analysis between sessions)
  - Configurable target peak level (default: 95%)

### 📊 Visualization
- **Real-time spectrum analyzer**: 64-band amplitude visualization
- **Album artwork display**: Embedded artwork extraction from audio files
- **Track metadata**: Artist and title display from audio tags
- **Customizable colors**: 
  - Custom gradient color picker
  - Built-in presets (Green→Red, Blue→Purple, Cyan→Yellow)
  - Colors persist between sessions
- **Toggle visualization**: Show/hide visualization panel

### ⭐ Favorites System
- **Save favorites**: Store frequently accessed folders
- **Quick access**: One-click access to favorite locations
- **Edit manager**: Dedicated dialog to manage favorites
- **Auto-validation**: Prompts to remove non-existent favorites

### 🗣️ Accessibility
- **Track announcements**: Text-to-speech announces track names on playback
- **Configurable speech**: Adjustable speech rate and volume
- **Visual feedback**: Clear current track display and time remaining/elapsed

### ⌨️ Keyboard Shortcuts
| Shortcut | Action |
|----------|--------|
| `Space` | Play/Pause |
| `Ctrl+Right` | Next Track |
| `Ctrl+Left` | Previous Track |
| `Ctrl+O` | Open Files |
| `Ctrl+D` | Add Directory |
| `Ctrl+S` | Save Playlist |
| `Ctrl+L` | Load Playlist |
| `Ctrl+C` | Clear Playlist |
| `Delete` | Remove Selected Track |
| `S` | Toggle Shuffle |
| `R` | Cycle Repeat Mode |
| `F1` | Keyboard Shortcuts Help |

### 🎨 User Interface
- **Modern dark mode**: Easy on the eyes with dark theme
- **Responsive layout**: Adapts to window resizing
- **Time display**: Shows elapsed and remaining time
- **Progress indicator**: Visual progress bar with seek support
- **Intuitive controls**: Large, clearly labeled buttons with emoji indicators

### 💾 Data Persistence
All settings and data automatically saved to:
```
%USERPROFILE%\Documents\MicroWAV\
├── options.txt           - User preferences
├── peakcache.xml         - Volume normalization data
├── favorites.txt         - Favorite locations
└── Playlists\
    └── autosave.m3u      - Auto-saved playlist
```

## 🚀 Getting Started

### Prerequisites
- Windows 10 or later
- .NET 10.0 Runtime

### Installation
1. Download the latest release from the [Releases](https://github.com/HiTechCharles/MicroWAV/releases) page
2. Extract the ZIP file to your preferred location
3. Run `MicroWAV.exe`

### Building from Source
```bash
git clone https://github.com/HiTechCharles/MicroWAV.git
cd MicroWAV
dotnet build
dotnet run --project MicroWAV
```

## 📖 Usage

### Basic Playback
1. **Add music**: Drag and drop files/folders onto the window or use `Playlist > Add Files/Directory`
2. **Select track**: Double-click a track or click once and press `Space`
3. **Control playback**: Use playback buttons or keyboard shortcuts

### Volume Normalization
1. Enable: `View > Volume Normalization`
2. Tracks analyze automatically in the background
3. Results cached for instant future use
4. Toggle on/off without losing analysis data

### Customizing Visualization
1. Go to `View > Customize Visualization Colors...`
2. Choose preset or select custom colors
3. Changes apply immediately
4. Colors saved automatically

### Managing Favorites
1. Open `Favorites > Edit Favs...`
2. Add folders or playlist files
3. Access from `Favorites` menu
4. Click to load instantly

## 🛠️ Technical Details

### Audio Engine
- **Framework**: NAudio library for audio playback
- **Formats**: Support via AudioFileReader
- **Crossfading**: Dual WaveOut devices for smooth transitions
- **Metadata**: TagLib# for ID3 tags and artwork extraction

### Performance
- **Background processing**: Non-blocking normalization analysis
- **Efficient caching**: XML-based persistent storage
- **Smart analysis**: Only processes uncached tracks
- **Optimized visualization**: 50ms refresh rate, smoothed transitions

### Architecture
- **WinForms**: Native Windows Forms UI
- **Async I/O**: Asynchronous file operations for responsiveness
- **Event-driven**: Timer-based progress updates and visualization
- **Modular design**: Region-organized code for maintainability

## 🎯 Roadmap

### Planned Features
- [ ] Playlist folders/organization
- [ ] Custom equalizer
- [ ] Lyrics display support
- [ ] Last.fm scrobbling
- [ ] Media key support
- [ ] Playlist search/filter
- [ ] Export playlist statistics
- [ ] Themes beyond dark mode
- [ ] Plugin system

### Potential Enhancements
- [ ] FFT-based spectrum analysis
- [ ] Gapless playback
- [ ] ReplayGain support
- [ ] WASAPI exclusive mode
- [ ] Visualization recording
- [ ] Batch metadata editing

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request. For major changes, please open an issue first to discuss what you would like to change.

### Development Guidelines
- Follow existing code style and conventions
- Use regions to organize code logically
- Comment complex algorithms
- Test with various audio formats
- Maintain backwards compatibility with saved data

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- **NAudio** - Audio playback library by Mark Heath
- **TagLib#** - Audio metadata library
- **Speech Synthesis** - Windows Speech API

## 📧 Contact

- **GitHub**: [@HiTechCharles](https://github.com/HiTechCharles)
- **Repository**: [MicroWAV](https://github.com/HiTechCharles/MicroWAV)

## 📊 Project Stats

- **Language**: C# 14.0
- **Framework**: .NET 10.0
- **UI Framework**: Windows Forms
- **Primary Dependencies**: NAudio, TagLib#, System.Speech

---

**Made with ❤️ for music lovers who appreciate control and quality**
