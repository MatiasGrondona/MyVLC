using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Pylon;

public partial class DialogWindow
{
    /// <summary>
    /// "Open your media with Pylon": the formats Pylon registered, shown with their icons; the button opens Pylon's page in
    /// Windows' default apps (only the user may change defaults). Below, Explorer previews through Icaros.
    /// </summary>
    public static void FileTypes(Window owner)
    {
        var tiles = new StackPanel { Margin = new Thickness(0, 4, 0, 8) };
        var search = Input("Search file types", "");
        void RefreshTypes()
        {
            tiles.Children.Clear();
            foreach (var ext in MainWindow.VideoExt.Order().Concat(MainWindow.AudioExt.Order()).Where(e => e.Contains(search.Text.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                var row = new DockPanel { Margin = new Thickness(0, 0, 0, 8) };
                if (FileIcon(ext) is { } icon) row.Children.Add(new Image { Source = icon, Width = 24, Height = 24, Margin = new Thickness(0, 0, 10, 0) });
                row.Children.Add(new TextBlock { Text = ext.ToUpperInvariant(), Width = 80, FontSize = 13, Foreground = R("FgA1"), VerticalAlignment = VerticalAlignment.Center });
                var ours = ShellRegistration.OpensInPylon(ext);
                row.Children.Add(new TextBlock { Text = ours ? "My VLC" : ShellRegistration.ApplicationForExtension(ext) ?? L.T("No default app"), FontSize = 13,
                    Foreground = R(ours ? "Accent" : "FgA2"), VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis });
                tiles.Children.Add(row);
            }
        }
        search.TextChanged += (_, _) => RefreshTypes();
        RefreshTypes();
        var icaros = new Button { Content = L.T("Install Icaros"), Style = (Style)Application.Current.FindResource("SecondaryButton"), HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 4, 0, 0) };
        var body = Stack(
            Section(L.T("Open your media with My VLC"),
                L.T("See which app opens each format. Open Windows settings to choose My VLC; existing defaults stay unchanged until you confirm them there.")),
            search, Spacer(10),
            new ScrollViewer { Content = tiles, MaxHeight = 250, VerticalScrollBarVisibility = ScrollBarVisibility.Auto },
            Spacer(8),
            Section(L.T("Previews in Explorer"),
                L.T("Windows already shows frames for most videos and album covers for music. For FLV, RMVB, VOB, MKV with rare codecs and other formats it can't read, the free Icaros extension adds them (its installer asks for administrator rights).")),
            icaros, Spacer(10));
        var dlg = new DialogWindow(owner, "File types", body) { Width = 680 };
        icaros.Click += async (_, _) => { icaros.IsEnabled = false; await ShellRegistration.InstallIcarosAsync(dlg); icaros.IsEnabled = true; };
        dlg.CancelBtn.Content = L.T("Not now");
        dlg.SaveBtn.Content = L.T("Make My VLC the default…");
        dlg.Activated += (_, _) => RefreshTypes();
        dlg._work = () =>
        {
            var (ours, total, opened) = ShellRegistration.MakeDefault();
            RefreshTypes();
            if (!opened && ours < total) MessageBox.Show(dlg, L.T("Couldn't open Windows default apps. Open Settings → Apps → Default apps and select My VLC."), "My VLC");
            return Task.CompletedTask;
        };
        dlg.Run(() => Updater.IsInstalled && Environment.GetEnvironmentVariable("PYLON_DATA") == null);
    }

    /// <summary>
    /// The card at the top of Settings: how many formats open in Pylon now, and one button that takes every format nobody
    /// chose an app for and opens Windows' page for the rest. The count is read again when the window comes back (after
    /// the user was in Windows' settings).
    /// </summary>
    public static FrameworkElement DefaultsCard()
    {
        var status = new TextBlock { FontSize = 13, Foreground = R("FgA2"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 4, 0, 0) };
        var note = new TextBlock { FontSize = 12, Foreground = R("FgA3"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 0), Visibility = Visibility.Collapsed };
        var make = new Button { Content = L.T("Make My VLC the default"), Style = (Style)Application.Current.FindResource("PrimaryButton"), Height = 36, Padding = new Thickness(18, 0, 18, 0),
            ToolTip = L.T("Opens My VLC's page in Windows default apps. Confirm the formats you want to change there.") };
        var types = new Button { Content = L.T("File types…"), Style = (Style)Application.Current.FindResource("SecondaryButton"), Height = 36, Margin = new Thickness(8, 0, 0, 0), Background = R("BgRaised") };
        var installed = Updater.IsInstalled && Environment.GetEnvironmentVariable("PYLON_DATA") == null;
        void Refresh()
        {
            var (ours, total) = ShellRegistration.DefaultStatus();
            status.Text = !installed ? L.T("Available in the installed My VLC (not the portable or a developer build).")
                : ours >= total ? L.F("My VLC opens all {0} formats.", total)
                : ours == 0 ? L.F("My VLC isn't the default for any of its {0} formats yet.", total)
                : L.F("My VLC opens {0} of {1} formats.", ours, total);
            make.IsEnabled = installed && ours < total;
        }
        make.Click += (_, _) =>
        {
            var (ours, total, opened) = ShellRegistration.MakeDefault();
            Refresh();
            note.Visibility = Visibility.Visible;
            note.Text = opened ? L.T("Choose My VLC for the formats you want in Windows settings. The count updates when you return.")
                : ours == total ? L.F("Done: all {0} formats open in My VLC.", total)
                : L.T("Couldn't open Windows default apps. Open Settings → Apps → Default apps and select My VLC.");
        };
        types.Click += (_, _) => FileTypes(Window.GetWindow(types));
        var text = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Children =
        {
            new TextBlock { Text = L.T("Default player"), FontSize = 16, FontWeight = FontWeights.SemiBold, Foreground = R("FgA0") },
            status, note,
        } };
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(16, 0, 0, 0), Children = { make, types } };
        var grid = new Grid { ColumnDefinitions = { new ColumnDefinition(), new ColumnDefinition { Width = GridLength.Auto } } };
        Grid.SetColumn(buttons, 1);
        grid.Children.Add(text);
        grid.Children.Add(buttons);
        var card = new Border { Background = R("BgB2"), CornerRadius = new CornerRadius(10), Padding = new Thickness(18, 16, 18, 16), Child = grid };
        EventHandler back = (_, _) => Refresh();
        Window? host = null;
        card.Loaded += (_, _) => { Refresh(); if (host != null) host.Activated -= back; host = Window.GetWindow(card); if (host != null) host.Activated += back; };
        card.Unloaded += (_, _) => { if (host != null) host.Activated -= back; host = null; };
        return card;
    }

    /// <summary>The largest frame of Pylon's icon for that format (the ones Explorer shows).</summary>
    static ImageSource? FileIcon(string ext)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "FileIcons", ext.TrimStart('.') + ".ico");
        if (!File.Exists(path)) return null;
        try
        {
            var decoder = BitmapDecoder.Create(new Uri(path), BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
            return decoder.Frames.OrderByDescending(f => f.PixelWidth).First();
        }
        catch (Exception e) when (e is IOException or NotSupportedException or FileFormatException) { return null; }
    }
}

public static partial class ShellRegistration
{
    /// <summary>Pylon's page in Settings → Apps → Default apps (Windows 11 / recent Windows 10).</summary>
    public static bool OpenDefaultApps()
    {
        try { Process.Start(new ProcessStartInfo("ms-settings:defaultapps?registeredAppUser=My%20VLC") { UseShellExecute = true }); return true; }
        catch (Exception e) when (e is System.ComponentModel.Win32Exception or InvalidOperationException)
        { ErrorLog.Note("default apps", e.GetType().Name); return false; }
    }

    /// <summary>
    /// Icaros (github.com/Xanashi/Icaros): after the user agrees, its latest installer is downloaded and started as it is;
    /// the user goes through it (and the administrator prompt) themselves.
    /// </summary>
    public static async Task InstallIcarosAsync(Window owner)
    {
        if (!DialogWindow.OfferTool(owner, "Icaros", "Previews for every format",
                "Icaros is a free shell extension (by Xanashi) that lets Explorer show frames from FLV, RMVB, VOB and many other formats. My VLC can download its installer now (about 13 MB from github.com/Xanashi/Icaros) and start it.")) return;
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(3), DefaultRequestHeaders = { { "User-Agent", "Pylon" } } };
            using var doc = JsonDocument.Parse(await http.GetStringAsync("https://api.github.com/repos/Xanashi/Icaros/releases/latest"));
            var asset = doc.RootElement.GetProperty("assets").EnumerateArray()
                .Select(a => (
                    Url: a.GetProperty("browser_download_url").GetString() ?? "",
                    Digest: a.TryGetProperty("digest", out var d) && d.ValueKind == JsonValueKind.String ? d.GetString() : null))
                .First(a => a.Url.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && a.Url.StartsWith("https://github.com/Xanashi/Icaros/"));
            var expectedSha = Security.ParseGitHubDigest(asset.Digest) ?? throw new InvalidOperationException("Missing Icaros release checksum.");
            var setup = Path.Combine(Path.GetTempPath(), $"pylon-icaros-{Guid.NewGuid():N}.exe");
            await File.WriteAllBytesAsync(setup, await http.GetByteArrayAsync(asset.Url));
            if (!await Security.VerifySha256Async(setup, expectedSha))
            {
                try { File.Delete(setup); } catch (IOException) { }
                throw new InvalidOperationException("Icaros checksum verification failed.");
            }
            Process.Start(new ProcessStartInfo(setup) { UseShellExecute = true });
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException or IOException or JsonException or InvalidOperationException or KeyNotFoundException or System.ComponentModel.Win32Exception)
        {
            MessageBox.Show(owner, L.T("Couldn't download Icaros. Try again later or get it from github.com/Xanashi/Icaros."), "Icaros");
        }
    }
}
