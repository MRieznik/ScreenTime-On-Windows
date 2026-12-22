using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ScreenTimeTracker.Services;

public class TrayIconService : IDisposable
{
    private NotifyIcon? _notifyIcon;
    private ToolStripMenuItem? _openMenuItem;
    private ToolStripMenuItem? _exitMenuItem;
    private bool _hasShownBalloon = false;

    public event Action? OnOpenRequested;
    public event Action? OnExitRequested;

    public void Initialize()
    {
        if (_notifyIcon != null) return;

        Icon? appIcon = LoadAppIcon();

        var loc = LocalizationService.Instance;
        var contextMenu = new ContextMenuStrip();

        _openMenuItem = new ToolStripMenuItem(loc.Get("Tray_Open"));
        _openMenuItem.Font = new Font(_openMenuItem.Font, FontStyle.Bold);
        _openMenuItem.Click += (s, e) => OnOpenRequested?.Invoke();
        contextMenu.Items.Add(_openMenuItem);

        contextMenu.Items.Add(new ToolStripSeparator());

        _exitMenuItem = new ToolStripMenuItem(loc.Get("Tray_Exit"));
        _exitMenuItem.Click += (s, e) => OnExitRequested?.Invoke();
        contextMenu.Items.Add(_exitMenuItem);

        _notifyIcon = new NotifyIcon
        {
            Icon = appIcon ?? SystemIcons.Application,
            Text = loc.Get("Tray_Tooltip"),
            Visible = true,
            ContextMenuStrip = contextMenu
        };

        _notifyIcon.DoubleClick += (s, e) => OnOpenRequested?.Invoke();
        _notifyIcon.MouseClick += (s, e) =>
        {
            if (e.Button == MouseButtons.Left)
            {
                OnOpenRequested?.Invoke();
            }
        };

        loc.LanguageChanged += HandleLanguageChanged;
    }

    private void HandleLanguageChanged(string _)
    {
        var loc = LocalizationService.Instance;
        if (_openMenuItem != null)
        {
            _openMenuItem.Text = loc.Get("Tray_Open");
        }
        if (_exitMenuItem != null)
        {
            _exitMenuItem.Text = loc.Get("Tray_Exit");
        }
        if (_notifyIcon != null)
        {
            _notifyIcon.Text = loc.Get("Tray_Tooltip");
        }
    }

    public void NotifyMinimized()
    {
        if (_notifyIcon == null || _hasShownBalloon) return;

        try
        {
            _notifyIcon.ShowBalloonTip(
                2500,
                "Screen Time Tracker",
                LocalizationService.Instance.Get("Tray_MinimizedMessage"),
                ToolTipIcon.Info
            );
            _hasShownBalloon = true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[TrayIcon] Error showing balloon tip: {ex.Message}");
        }
    }

    private static Icon? LoadAppIcon()
    {
        try
        {
            // 1. Intentar cargar desde Assets/app_icon.ico en el directorio base
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string icoPath = Path.Combine(baseDir, "Assets", "app_icon.ico");
            if (File.Exists(icoPath))
            {
                return new Icon(icoPath);
            }

            // 2. Intentar buscar en el directorio del proyecto
            string parentIco = Path.Combine(baseDir, "..", "..", "..", "Assets", "app_icon.ico");
            if (File.Exists(parentIco))
            {
                return new Icon(parentIco);
            }

            // 3. Extraer el icono asociado al ejecutable
            string? processPath = Environment.ProcessPath;
            if (!string.IsNullOrWhiteSpace(processPath) && File.Exists(processPath))
            {
                return Icon.ExtractAssociatedIcon(processPath);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[TrayIcon] Error al cargar icono: {ex.Message}");
        }

        return SystemIcons.Application;
    }

    public void Dispose()
    {
        LocalizationService.Instance.LanguageChanged -= HandleLanguageChanged;

        if (_notifyIcon != null)
        {
            _notifyIcon.Visible = false;
            _notifyIcon.ContextMenuStrip?.Dispose();
            _notifyIcon.Dispose();
            _notifyIcon = null;
        }
        _openMenuItem = null;
        _exitMenuItem = null;
        GC.SuppressFinalize(this);
    }
}
