using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Data;

namespace ScreenTimeTracker.Services;

public class LocalizationService : INotifyPropertyChanged
{
    public const string Spanish = "es";
    public const string English = "en";

    public static LocalizationService Instance { get; } = new();

    private string _currentLanguage = Spanish;

    public event PropertyChangedEventHandler? PropertyChanged;
    public event Action<string>? LanguageChanged;

    public string CurrentLanguage => _currentLanguage;

    public CultureInfo CurrentCulture => _currentLanguage == English
        ? new CultureInfo("en-US")
        : new CultureInfo("es-ES");

    public string this[string key] => Get(key);

    private static readonly Dictionary<string, string> SpanishStrings = new(StringComparer.Ordinal)
    {
        // Header & Date Navigation
        ["Nav_Previous"] = "Anterior",
        ["Nav_PreviousTooltip"] = "Ver el día anterior",
        ["Nav_Next"] = "Siguiente",
        ["Nav_NextTooltip"] = "Avanzar al día siguiente",
        ["Nav_Today"] = "Hoy",
        ["Nav_TodayTooltip"] = "Volver a la fecha de hoy en vivo",
        ["Badge_Today"] = "HOY",
        ["Badge_Yesterday"] = "AYER",
        ["Badge_DaysAgo"] = "HACE {0} DÍAS",
        ["Badge_Live"] = "EN VIVO",
        ["Badge_History"] = "HISTORIAL",
        ["Header_WeeklySummary"] = "Resumen Semanal",
        ["Header_WeeklySummaryTooltip"] = "Ver reporte y gráfico de toda la semana",
        ["Header_Settings"] = "Configuración",

        // Active Window Banner
        ["Banner_Foreground"] = "EN PRIMER PLANO:",
        ["Banner_Category"] = "Categoría: ",
        ["Banner_Waiting"] = "Esperando detección...",
        ["Banner_Idle"] = "Inactivo",

        // Summary Cards
        ["Card_TotalTitle"] = "TIEMPO TOTAL {0}",
        ["Card_TotalTooltip"] = "Haz clic para ver el gráfico semanal de tiempo total (Lun - Dom)",
        ["Card_TotalLink"] = "Ver desglose semanal (Lun - Dom) →",
        ["Card_GamesTitle"] = "JUEGOS",
        ["Card_GamesTooltip"] = "Haz clic para ver el gráfico semanal de Juegos (Lun - Dom)",
        ["Card_DesktopTitle"] = "ESCRITORIO",
        ["Card_DesktopTooltip"] = "Haz clic para ver el gráfico semanal de Escritorio (Lun - Dom)",
        ["Card_WebTitle"] = "NAVEGACIÓN WEB",
        ["Card_WebTooltip"] = "Haz clic para ver el gráfico semanal de Navegación Web (Lun - Dom)",
        ["Card_NoActivity"] = "Sin actividad",
        ["Card_NoGamesToday"] = "Sin juegos hoy",
        ["Card_NoGamesDay"] = "Sin juegos este día",
        ["Card_NoAppsToday"] = "Sin apps hoy",
        ["Card_NoAppsDay"] = "Sin apps este día",
        ["Card_NoWebToday"] = "Sin navegación hoy",
        ["Card_NoWebDay"] = "Sin navegación este día",

        // Categories (display values for canonical keys)
        ["Category_Games"] = "Juegos",
        ["Category_Desktop"] = "Aplicaciones de Escritorio",
        ["Category_Web"] = "Navegación Web",

        // Known app / fallback display names
        ["App_WindowsExplorer"] = "Explorador de Windows",
        ["App_SteamStore"] = "Steam (Tienda / Biblioteca)",
        ["App_WebBrowser"] = "Navegador Web",

        // Filters & Table
        ["Table_BreakdownHeader"] = "Desglose de {0}:",
        ["Filter_All"] = "Todas",
        ["Filter_Games"] = "🎮  Juegos",
        ["Filter_Apps"] = "📁  Apps",
        ["Filter_Web"] = "☁  Web",
        ["Table_UpdatedEvery"] = "Actualizado cada {0}s",
        ["Table_EmptyTitle"] = "Aún no hay actividades registradas en esta fecha",
        ["Table_EmptySubtitle"] = "Las aplicaciones que uses aparecerán aquí automáticamente cada {0} segundos.",
        ["Activity_PercentOfTotal"] = "{0:F1}% del total",

        // Status
        ["Status_TrackingLive"] = "Rastreando en vivo",
        ["Status_TrackingPaused"] = "Rastreo en pausa",

        // Settings Modal
        ["Settings_Title"] = "Configuración",
        ["Settings_Subtitle"] = "Preferencias del sistema y bibliotecas de detección",
        ["Settings_TabGeneral"] = "General",
        ["Settings_TabGames"] = "Bibliotecas de Juegos",
        ["Settings_LanguageTitle"] = "Idioma",
        ["Settings_LanguageDescription"] = "Selecciona el idioma de la interfaz de la aplicación.",
        ["Settings_StartWithWindowsTitle"] = "Iniciar con Windows",
        ["Settings_StartWithWindowsDesc"] = "Ejecuta Screen Time Tracker en segundo plano automáticamente al iniciar sesión en tu PC.",
        ["Settings_StartWithWindowsNote"] = "Configurado en el Registro de Windows (HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Run) de forma segura y sin privilegios de Administrador.",
        ["Settings_SystemInfoTitle"] = "Información del Sistema",
        ["Settings_PollingIntervalLabel"] = "Intervalo de sondeo:",
        ["Settings_PollingIntervalValue"] = "Cada {0} segundos",
        ["Settings_StorageLabel"] = "Almacenamiento:",
        ["Settings_PrivacyLabel"] = "Privacidad:",
        ["Settings_PrivacyValue"] = "100% Local y Offline",
        ["Settings_WebDetectionLabel"] = "Detección Web:",
        ["Settings_WebDetectionValue"] = "Multinavegador (Chrome, Edge, Brave, Firefox, etc.)",
        ["Settings_AuthorLabel"] = "Autor:",
        ["Settings_LicenseLabel"] = "Licencia:",
        ["Settings_GamesDescription"] = "Los procesos activos que se ejecuten dentro de estas carpetas se detectarán automáticamente como 'Juegos' (Steam, Epic, Battle.net, etc.). No requieres registrar ejecutables individualmente.",
        ["Settings_GamesInputTooltip"] = "Ejemplo: D:\\Juegos\\SteamLibrary\\steamapps\\common",
        ["Settings_Browse"] = "Examinar...",
        ["Settings_AddFolder"] = "Agregar Carpeta",
        ["Settings_Remove"] = "Eliminar",
        ["Settings_BrowseDialogTitle"] = "Selecciona la carpeta de tu biblioteca de juegos (Steam, Epic, etc.)",
        ["Settings_FooterAuthor"] = "Desarrollado por Marcos Rieznik",
        ["Settings_FooterLicense"] = "Licencia GNU General Public License v3.0 (GPLv3)",
        ["Common_Close"] = "Cerrar",

        // Weekly Chart Modal
        ["Chart_SubtitleHeader"] = "Histórico semanal y distribución de tiempo de pantalla",
        ["Chart_TitleAll"] = "Distribución Semanal: Todo",
        ["Chart_TitleGames"] = "Distribución Semanal: Juegos",
        ["Chart_TitleDesktop"] = "Distribución Semanal: Escritorio",
        ["Chart_TitleWeb"] = "Distribución Semanal: Navegación Web",
        ["Chart_DateRange"] = "Del {0} al {1}",
        ["Chart_PreviousWeek"] = "Semana Anterior",
        ["Chart_PreviousWeekTooltip"] = "Ver la semana anterior",
        ["Chart_ThisWeek"] = "Esta Semana",
        ["Chart_ThisWeekTooltip"] = "Volver a la semana en curso",
        ["Chart_NextWeek"] = "Siguiente",
        ["Chart_NextWeekTooltip"] = "Avanzar a la siguiente semana",
        ["Chart_CurrentWeekBadge"] = "SEMANA ACTUAL",
        ["Chart_OneWeekAgoBadge"] = "HACE 1 SEMANA",
        ["Chart_WeeksAgoBadge"] = "HACE {0} SEMANAS",
        ["Chart_FutureBadge"] = "FUTURO",
        ["Chart_FilterAll"] = "⏱  Todo",
        ["Chart_FilterGames"] = "🎮  Juegos",
        ["Chart_FilterDesktop"] = "📁  Escritorio",
        ["Chart_FilterWeb"] = "☁  Web",
        ["Chart_WeekTotalTitle"] = "TOTAL DE LA SEMANA",
        ["Chart_WeekAverageTitle"] = "PROMEDIO DIARIO",
        ["Chart_WeekAverageFormat"] = "{0} / día",
        ["Chart_WeekPeakDayTitle"] = "DÍA CON MÁS ACTIVIDAD",
        ["Chart_BarTooltip"] = "Haz clic para ver el desglose detallado de este día",
        ["Chart_TrendTitle"] = "TENDENCIA SEMANAL",
        ["Chart_TrendMore"] = "▲ {0:F1}% más que sem. pasada",
        ["Chart_TrendLess"] = "▼ {0:F1}% menos que sem. pasada",
        ["Chart_TrendNoPrev"] = "Sin datos semana previa",
        ["Chart_TopAppsTitle"] = "TOP 3 APLICACIONES",
        ["Chart_TopAppsEmpty"] = "Sin actividad destacada",
        ["Chart_TopAppsInsufficient"] = "Sin datos suficientes",

        // Days of week (Monday -> Sunday)
        ["Day_Mon"] = "Lunes",
        ["Day_Tue"] = "Martes",
        ["Day_Wed"] = "Miércoles",
        ["Day_Thu"] = "Jueves",
        ["Day_Fri"] = "Viernes",
        ["Day_Sat"] = "Sábado",
        ["Day_Sun"] = "Domingo",
        ["DayShort_Mon"] = "Lun",
        ["DayShort_Tue"] = "Mar",
        ["DayShort_Wed"] = "Mié",
        ["DayShort_Thu"] = "Jue",
        ["DayShort_Fri"] = "Vie",
        ["DayShort_Sat"] = "Sáb",
        ["DayShort_Sun"] = "Dom",

        // System Tray
        ["Tray_Open"] = "Abrir Screen Time Tracker",
        ["Tray_Exit"] = "Salir completamente",
        ["Tray_Tooltip"] = "Screen Time Tracker - Activo en segundo plano",
        ["Tray_MinimizedMessage"] = "La aplicación continúa rastreando en segundo plano. Haz clic en este icono para abrirla de nuevo."
    };

    private static readonly Dictionary<string, string> EnglishStrings = new(StringComparer.Ordinal)
    {
        // Header & Date Navigation
        ["Nav_Previous"] = "Previous",
        ["Nav_PreviousTooltip"] = "View the previous day",
        ["Nav_Next"] = "Next",
        ["Nav_NextTooltip"] = "Advance to the next day",
        ["Nav_Today"] = "Today",
        ["Nav_TodayTooltip"] = "Return to today's live view",
        ["Badge_Today"] = "TODAY",
        ["Badge_Yesterday"] = "YESTERDAY",
        ["Badge_DaysAgo"] = "{0} DAYS AGO",
        ["Badge_Live"] = "LIVE",
        ["Badge_History"] = "HISTORY",
        ["Header_WeeklySummary"] = "Weekly Summary",
        ["Header_WeeklySummaryTooltip"] = "View report and chart for the whole week",
        ["Header_Settings"] = "Settings",

        // Active Window Banner
        ["Banner_Foreground"] = "FOREGROUND:",
        ["Banner_Category"] = "Category: ",
        ["Banner_Waiting"] = "Waiting for detection...",
        ["Banner_Idle"] = "Idle",

        // Summary Cards
        ["Card_TotalTitle"] = "TOTAL TIME {0}",
        ["Card_TotalTooltip"] = "Click to view the weekly total screen time chart (Mon - Sun)",
        ["Card_TotalLink"] = "View weekly breakdown (Mon - Sun) →",
        ["Card_GamesTitle"] = "GAMES",
        ["Card_GamesTooltip"] = "Click to view the weekly Games chart (Mon - Sun)",
        ["Card_DesktopTitle"] = "DESKTOP",
        ["Card_DesktopTooltip"] = "Click to view the weekly Desktop chart (Mon - Sun)",
        ["Card_WebTitle"] = "WEB BROWSING",
        ["Card_WebTooltip"] = "Click to view the weekly Web Browsing chart (Mon - Sun)",
        ["Card_NoActivity"] = "No activity",
        ["Card_NoGamesToday"] = "No games today",
        ["Card_NoGamesDay"] = "No games this day",
        ["Card_NoAppsToday"] = "No apps today",
        ["Card_NoAppsDay"] = "No apps this day",
        ["Card_NoWebToday"] = "No browsing today",
        ["Card_NoWebDay"] = "No browsing this day",

        // Categories (display values for canonical keys)
        ["Category_Games"] = "Games",
        ["Category_Desktop"] = "Desktop Apps",
        ["Category_Web"] = "Web Browsing",

        // Known app / fallback display names
        ["App_WindowsExplorer"] = "Windows Explorer",
        ["App_SteamStore"] = "Steam (Store / Library)",
        ["App_WebBrowser"] = "Web Browser",

        // Filters & Table
        ["Table_BreakdownHeader"] = "Breakdown for {0}:",
        ["Filter_All"] = "All",
        ["Filter_Games"] = "🎮  Games",
        ["Filter_Apps"] = "📁  Apps",
        ["Filter_Web"] = "☁  Web",
        ["Table_UpdatedEvery"] = "Updated every {0}s",
        ["Table_EmptyTitle"] = "No activities recorded for this date yet",
        ["Table_EmptySubtitle"] = "Apps you use will appear here automatically every {0} seconds.",
        ["Activity_PercentOfTotal"] = "{0:F1}% of total",

        // Status
        ["Status_TrackingLive"] = "Tracking live",
        ["Status_TrackingPaused"] = "Tracking paused",

        // Settings Modal
        ["Settings_Title"] = "Settings",
        ["Settings_Subtitle"] = "System preferences and detection libraries",
        ["Settings_TabGeneral"] = "General",
        ["Settings_TabGames"] = "Game Libraries",
        ["Settings_LanguageTitle"] = "Language",
        ["Settings_LanguageDescription"] = "Select the display language for the application interface.",
        ["Settings_StartWithWindowsTitle"] = "Start with Windows",
        ["Settings_StartWithWindowsDesc"] = "Automatically run Screen Time Tracker in the background when you sign in to your PC.",
        ["Settings_StartWithWindowsNote"] = "Safely configured in the Windows Registry (HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Run) without Administrator privileges.",
        ["Settings_SystemInfoTitle"] = "System Information",
        ["Settings_PollingIntervalLabel"] = "Polling interval:",
        ["Settings_PollingIntervalValue"] = "Every {0} seconds",
        ["Settings_StorageLabel"] = "Storage:",
        ["Settings_PrivacyLabel"] = "Privacy:",
        ["Settings_PrivacyValue"] = "100% Local & Offline",
        ["Settings_WebDetectionLabel"] = "Web Detection:",
        ["Settings_WebDetectionValue"] = "Multi-browser (Chrome, Edge, Brave, Firefox, etc.)",
        ["Settings_AuthorLabel"] = "Author:",
        ["Settings_LicenseLabel"] = "License:",
        ["Settings_GamesDescription"] = "Active processes running inside these folders are automatically detected as 'Games' (Steam, Epic, Battle.net, etc.). You don't need to register executables individually.",
        ["Settings_GamesInputTooltip"] = "Example: D:\\Games\\SteamLibrary\\steamapps\\common",
        ["Settings_Browse"] = "Browse...",
        ["Settings_AddFolder"] = "Add Folder",
        ["Settings_Remove"] = "Remove",
        ["Settings_BrowseDialogTitle"] = "Select your game library folder (Steam, Epic, etc.)",
        ["Settings_FooterAuthor"] = "Developed by Marcos Rieznik",
        ["Settings_FooterLicense"] = "GNU General Public License v3.0 (GPLv3)",
        ["Common_Close"] = "Close",

        // Weekly Chart Modal
        ["Chart_SubtitleHeader"] = "Weekly history and screen time distribution",
        ["Chart_TitleAll"] = "Weekly Breakdown: All",
        ["Chart_TitleGames"] = "Weekly Breakdown: Games",
        ["Chart_TitleDesktop"] = "Weekly Breakdown: Desktop",
        ["Chart_TitleWeb"] = "Weekly Breakdown: Web Browsing",
        ["Chart_DateRange"] = "{0} – {1}",
        ["Chart_PreviousWeek"] = "Previous Week",
        ["Chart_PreviousWeekTooltip"] = "View the previous week",
        ["Chart_ThisWeek"] = "This Week",
        ["Chart_ThisWeekTooltip"] = "Return to the current week",
        ["Chart_NextWeek"] = "Next",
        ["Chart_NextWeekTooltip"] = "Advance to the next week",
        ["Chart_CurrentWeekBadge"] = "CURRENT WEEK",
        ["Chart_OneWeekAgoBadge"] = "1 WEEK AGO",
        ["Chart_WeeksAgoBadge"] = "{0} WEEKS AGO",
        ["Chart_FutureBadge"] = "FUTURE",
        ["Chart_FilterAll"] = "⏱  All",
        ["Chart_FilterGames"] = "🎮  Games",
        ["Chart_FilterDesktop"] = "📁  Desktop",
        ["Chart_FilterWeb"] = "☁  Web",
        ["Chart_WeekTotalTitle"] = "WEEK TOTAL",
        ["Chart_WeekAverageTitle"] = "DAILY AVERAGE",
        ["Chart_WeekAverageFormat"] = "{0} / day",
        ["Chart_WeekPeakDayTitle"] = "MOST ACTIVE DAY",
        ["Chart_BarTooltip"] = "Click to view the detailed breakdown for this day",
        ["Chart_TrendTitle"] = "WEEKLY TREND",
        ["Chart_TrendMore"] = "▲ {0:F1}% more than last week",
        ["Chart_TrendLess"] = "▼ {0:F1}% less than last week",
        ["Chart_TrendNoPrev"] = "No previous week data",
        ["Chart_TopAppsTitle"] = "TOP 3 APPS",
        ["Chart_TopAppsEmpty"] = "No notable activity",
        ["Chart_TopAppsInsufficient"] = "Not enough data",

        // Days of week (Monday -> Sunday)
        ["Day_Mon"] = "Monday",
        ["Day_Tue"] = "Tuesday",
        ["Day_Wed"] = "Wednesday",
        ["Day_Thu"] = "Thursday",
        ["Day_Fri"] = "Friday",
        ["Day_Sat"] = "Saturday",
        ["Day_Sun"] = "Sunday",
        ["DayShort_Mon"] = "Mon",
        ["DayShort_Tue"] = "Tue",
        ["DayShort_Wed"] = "Wed",
        ["DayShort_Thu"] = "Thu",
        ["DayShort_Fri"] = "Fri",
        ["DayShort_Sat"] = "Sat",
        ["DayShort_Sun"] = "Sun",

        // System Tray
        ["Tray_Open"] = "Open Screen Time Tracker",
        ["Tray_Exit"] = "Exit completely",
        ["Tray_Tooltip"] = "Screen Time Tracker - Active in background",
        ["Tray_MinimizedMessage"] = "The app continues tracking in the background. Click this icon to open it again."
    };

    public static string NormalizeLanguage(string? language)
    {
        if (string.IsNullOrWhiteSpace(language)) return Spanish;
        return language.Trim().StartsWith("en", StringComparison.OrdinalIgnoreCase) ? English : Spanish;
    }

    public void SetLanguage(string? language)
    {
        string normalized = NormalizeLanguage(language);
        if (string.Equals(_currentLanguage, normalized, StringComparison.Ordinal))
        {
            return;
        }

        _currentLanguage = normalized;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentLanguage)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentCulture)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(System.Windows.Data.Binding.IndexerName));
        LanguageChanged?.Invoke(_currentLanguage);
    }

    public string Get(string key)
    {
        var activeDict = _currentLanguage == English ? EnglishStrings : SpanishStrings;
        if (activeDict.TryGetValue(key, out var value))
        {
            return value;
        }

        if (SpanishStrings.TryGetValue(key, out var fallback))
        {
            return fallback;
        }

        return key;
    }

    public string Format(string key, params object[] args)
    {
        return string.Format(CurrentCulture, Get(key), args);
    }

    public string TranslateCategory(string? canonicalCategory)
    {
        return canonicalCategory switch
        {
            "Juegos" => Get("Category_Games"),
            "Aplicaciones de Escritorio" => Get("Category_Desktop"),
            "Navegación Web" or "Navegación Web (Edge)" => Get("Category_Web"),
            "Inactivo" => Get("Banner_Idle"),
            _ => canonicalCategory ?? string.Empty
        };
    }

    public string TranslateDetail(string? detail)
    {
        return detail switch
        {
            "Explorador de Windows" => Get("App_WindowsExplorer"),
            "Steam (Tienda / Biblioteca)" => Get("App_SteamStore"),
            "Navegador Web" => Get("App_WebBrowser"),
            _ => detail ?? string.Empty
        };
    }

    public string[] GetWeekDayNames() => new[]
    {
        Get("Day_Mon"),
        Get("Day_Tue"),
        Get("Day_Wed"),
        Get("Day_Thu"),
        Get("Day_Fri"),
        Get("Day_Sat"),
        Get("Day_Sun")
    };

    public string[] GetWeekDayShortNames() => new[]
    {
        Get("DayShort_Mon"),
        Get("DayShort_Tue"),
        Get("DayShort_Wed"),
        Get("DayShort_Thu"),
        Get("DayShort_Fri"),
        Get("DayShort_Sat"),
        Get("DayShort_Sun")
    };

    public string FormatFullDate(DateTime date)
    {
        string pattern = _currentLanguage == English
            ? "dddd, MMMM d, yyyy"
            : "dddd, d 'de' MMMM 'de' yyyy";

        string formatted = date.ToString(pattern, CurrentCulture);
        return string.IsNullOrEmpty(formatted)
            ? formatted
            : char.ToUpper(formatted[0], CurrentCulture) + formatted[1..];
    }

    public string FormatChartDateRange(DateTime monday, DateTime sunday)
    {
        if (_currentLanguage == English)
        {
            return Format("Chart_DateRange",
                monday.ToString("MMMM d", CurrentCulture),
                sunday.ToString("MMMM d, yyyy", CurrentCulture));
        }

        return Format("Chart_DateRange",
            monday.ToString("d 'de' MMMM", CurrentCulture),
            sunday.ToString("d 'de' MMMM 'de' yyyy", CurrentCulture));
    }
}
