using Microsoft.Web.WebView2.Core;
using System.IO;
using System.Windows;
using System.Windows.Forms;
using Application = System.Windows.Application;
using MessageBox = System.Windows.MessageBox;

namespace ImmichFrame_Screensaver
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var arg = e.Args.FirstOrDefault()?.Trim();
            if (arg?.StartsWith("/s", StringComparison.OrdinalIgnoreCase) == true)
            {
                StartScreensaver();
            }
            else
            {
                if (arg?.StartsWith("/c", StringComparison.OrdinalIgnoreCase) == true)
                    new SettingsWindow().ShowDialog();

                Shutdown();
            }
        }

        private async void StartScreensaver()
        {
            const string defaultUrl = "https://github.com/immichFrame/ImmichFrame/raw/main/design/16x9%20frame.svg";
            try
            {
                var url = Settings.CurrentSettings.SavedUrl;
                if (!Uri.TryCreate(string.IsNullOrWhiteSpace(url) ? defaultUrl : url, UriKind.Absolute, out var uri))
                {
                    MessageBox.Show("Invalid URL in settings. Using placeholder.");
                    uri = new Uri(defaultUrl);
                }

                var screens = Screen.AllScreens;
                var distributor = screens.Length > 1 && (uri.Scheme == "http" || uri.Scheme == "https")
                    ? new MonitorPlaylists(screens.Length, uri)
                    : null;
                var windows = screens.Select(screen => new MainWindow(screen.Bounds)).ToArray();
                foreach (var window in windows)
                    window.Show();

                var options = new CoreWebView2EnvironmentOptions("--allow-insecure-localhost --allow-running-insecure-content");
                var folder = Path.Combine(Settings.appDataFolder, "WebView2");
                Directory.CreateDirectory(folder);
                var environment = await CoreWebView2Environment.CreateAsync(null, folder, options);
                await Task.WhenAll(windows.Select((window, index) =>
                    window.StartSlideshowAsync(environment, uri, distributor, index)));
            }
            catch (Exception ex)
            {
                if (Dispatcher.HasShutdownStarted) return;
                MessageBox.Show("Failed to start screensaver: " + ex.Message);
                Shutdown();
            }
        }
    }
}
