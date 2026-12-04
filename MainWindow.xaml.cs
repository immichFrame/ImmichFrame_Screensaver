using Microsoft.Web.WebView2.Core;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;

namespace ImmichFrame_Screensaver
{
    public partial class MainWindow : Window
    {
        private readonly Rectangle bounds;
        private readonly System.Drawing.Point initialCursor = System.Windows.Forms.Cursor.Position;
        private readonly long mouseGraceEnds = Environment.TickCount64 + 3000;

        public MainWindow(Rectangle bounds)
        {
            this.bounds = bounds;
            InitializeComponent();
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            // Screen.Bounds and SetWindowPos both use virtual-desktop pixels in a per-monitor-aware process.
            var handle = new WindowInteropHelper(this).Handle;
            const uint keepZOrder = 0x0004;
            if (!SetWindowPos(handle, IntPtr.Zero, bounds.X, bounds.Y, bounds.Width, bounds.Height, keepZOrder))
                throw new Win32Exception(Marshal.GetLastWin32Error());
        }

        internal async Task StartSlideshowAsync(CoreWebView2Environment environment, Uri uri, MonitorPlaylists playlists, int monitor)
        {
            if (!IsVisible) return;
            await WebView.EnsureCoreWebView2Async(environment);
            if (!IsVisible) return;
            // Disable the hosted child HWND after creation so input goes to the saver window.
            WebView.IsEnabled = false;
            if (playlists != null)
                await playlists.AttachAsync(WebView.CoreWebView2, monitor);
            if (IsVisible)
                WebView.Source = uri;
        }

        protected override void OnPreviewMouseMove(MouseEventArgs e)
        {
            base.OnPreviewMouseMove(e);
            if (Environment.TickCount64 >= mouseGraceEnds && System.Windows.Forms.Cursor.Position != initialCursor)
                Close();
        }

        protected override void OnPreviewMouseDown(MouseButtonEventArgs e) => Close();
        protected override void OnPreviewTouchDown(TouchEventArgs e) => Close();
        protected override void OnPreviewKeyDown(KeyEventArgs e) => Close();

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            WebView.Dispose();
            Application.Current.Shutdown();
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowPos(IntPtr hwnd, IntPtr insertAfter, int x, int y, int width, int height, uint flags);
    }
}
