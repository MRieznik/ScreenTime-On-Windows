Español: [README.md](README.md) | **English**

# Screen Time Tracker

A Windows desktop application built with C#, .NET 8, and WPF that automatically monitors and logs screen time, categorizes activity, and stores all data locally.

## Project Overview

Screen Time Tracker monitors the active foreground window at regular intervals with minimal resource usage. Usage time is categorized into three main groups (Games, Desktop Apps, and Web Browsing), allowing you to review daily and weekly statistics in a dark-mode interface.

The interface supports **Spanish** and **English** and lets you switch languages at runtime from **Settings → General → Language**.

## Key Features

- **Real-time activity monitoring**: Detects the active foreground window and process using native Windows API calls (`user32.dll` / `kernel32.dll`).
- **Smart game detection**: Identifies games from configured library directories (Steam, Epic Games, Battle.net, etc.) or custom folders, recognizing titles even in *Borderless Windowed* mode while ignoring launchers.
- **Web tracking**: Extracts active domains and tab titles from supported browsers (Edge, Chrome, Brave, Firefox, Opera, Opera GX, Vivaldi, Arc, Waterfox, LibreWolf) via *UI Automation* with a window-title fallback.
- **Automatic categorization**: Organizes usage into total screen time, games, desktop applications, and web browsing.
- **Multi-language UI (ES / EN)**: Switch instantly between Spanish and English in Settings without restarting; the choice is saved in `registros/config.json` and preserves compatibility with existing history files.
- **History and statistics**:
  - Detailed daily view with per-app and per-site breakdown.
  - Date navigation to browse historical logs.
  - **Weekly Dashboard**: Interactive bar chart, week-over-week trend comparison, peak activity day, and Top 3 apps ranking per category.
- **Modern responsive UI**: Minimalist dark interface that adapts cleanly when resizing the window.
- **Local JSON persistence**: Saves daily logs and settings in the `registros/` folder as JSON, ensuring complete privacy with no external services or telemetry.
- **System tray & startup support**: Minimizes to the system tray (with single-instance protection) and optionally starts automatically with Windows.
- **Custom configuration**: Manage game library folders, language, and startup preferences from the UI or by editing `registros/config.json`.

## System Requirements

- Operating system: Windows 10 or Windows 11.
- For development and building: .NET 8.0 SDK or higher.

## Usage

### Run in development mode
```bash
dotnet run
```

### Run with Hot Reload
```bash
dotnet watch
```

### Build the project
```bash
dotnet build
```

### Publish a portable self-contained executable
To generate a single executable that does not require .NET installed on the target PC:
```powershell
dotnet publish -c Release -o "./publish/portable"
```
The executable will be created at `publish/portable/ScreenTimeTracker.exe`.

**Note on local data:** As a portable app, it always creates and reads its data from a `registros` folder located next to the `.exe`. If you move the app to another PC or folder, copy the `registros` folder alongside it to keep your history.

## Project Structure

- **Models**: Data classes for activity records, daily summaries, chart bars, and configuration.
- **Services**: Native window capture (`NativeMethods`), browser URL extraction (`BrowserAutomationService`), local JSON storage (`StorageService`), background tracking loop (`WindowTrackerService`), system tray (`TrayIconService`), Windows startup (`StartupService`), and runtime localization (`LocalizationService`).
- **ViewModels**: Presentation logic and commands following the MVVM pattern.
- **Assets**: Visual resources and application icons.
- **registros**: Local directory storing configuration (`config.json`) and daily JSON logs (`screen_time_YYYY-MM-DD.json`).

## License

This project is licensed under the GNU General Public License v3.0 (GNU GPLv3). See the [LICENSE](LICENSE) file for details.
