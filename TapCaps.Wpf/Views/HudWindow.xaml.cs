using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using TapCaps.Core;

namespace TapCaps.Desktop.Views
{
    public partial class HudWindow : Window
    {
        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_NOACTIVATE = 0x08000000;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int WS_EX_TRANSPARENT = 0x00000020;
        private const int HWND_TOPMOST = -1;
        private const uint SWP_NOACTIVATE = 0x0010;
        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOSIZE = 0x0001;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll", SetLastError = true)]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        public HudWindow()
        {
            InitializeComponent();
            InitializeTimers();
        }

        public void SetSize(HudSize size)
        {
            double scale = size == HudSize.Small ? 0.85 : size == HudSize.Large ? 1.35 : 1.0;
            Width = 46 * scale;
            Height = 38 * scale;
            GlyphText.FontSize = 15 * scale;
            HudBorder.Margin = new Thickness(4 * scale);
            HudBorder.Padding = new Thickness(8 * scale, 4 * scale, 8 * scale, 4 * scale);
            HudBorder.CornerRadius = new CornerRadius(8 * scale);
        }

        private void Window_SourceInitialized(object sender, System.EventArgs e)
        {
            var handle = new WindowInteropHelper(this).Handle;
            SetWindowLong(handle, GWL_EXSTYLE,
                GetWindowLong(handle, GWL_EXSTYLE) | WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW | WS_EX_TRANSPARENT);
        }

        public void ShowGlyph(string glyph, string text)
        {
            GlyphText.Text = glyph;
            CancelAnimations();
            if (!IsVisible) Show();
            UpdateLayout();
            PositionAtCaret();
            Opacity = AppConfig.HudOpacity;
            SetWindowPos(new WindowInteropHelper(this).Handle, new IntPtr(HWND_TOPMOST),
                0, 0, 0, 0, SWP_NOACTIVATE | SWP_NOMOVE | SWP_NOSIZE);
            _hideTimer.Start();
        }

        public void HideGlyph()
        {
            CancelAnimations();
            _hideTimer.Stop();
            _delayTimer.Stop();
            Opacity = AppConfig.HudOpacity;
            if (IsVisible) Hide();
        }

        private void CancelAnimations()
        {
            BeginAnimation(OpacityProperty, null);
            _fadeTimer.Stop();
        }

        private void PositionAtCaret()
        {
            var caret = Helpers.CaretHelper.GetCaretPosition();
            var source = PresentationSource.FromVisual(this);
            double dpiRatio = source?.CompositionTarget?.TransformToDevice.M11 ?? 1.0;
            double scale = 1.0 / dpiRatio; // physical px -> DIP

            double x = caret.X * scale - ActualWidth / 2;
            double y = (caret.Y + AppConfig.HudCaretOffsetY) * scale;

            var area = System.Windows.Forms.Screen.FromPoint(caret).WorkingArea;
            double left = area.Left * scale;
            double top = area.Top * scale;
            double right = area.Right * scale;
            double bottom = area.Bottom * scale;

            if (x < left + 10) x = left + 10;
            if (x + ActualWidth > right - 10) x = right - ActualWidth - 10;
            if (y + ActualHeight > bottom - 10) y = caret.Y * scale - ActualHeight - AppConfig.HudCaretOffsetY;
            if (y < top + 10) y = top + 10;

            Left = x;
            Top = y;
        }
    }
}
