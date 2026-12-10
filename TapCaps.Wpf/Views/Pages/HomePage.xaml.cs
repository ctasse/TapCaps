using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace TapCaps.Desktop.Views.Pages
{
    public partial class HomePage : Page
    {
        private Window _hostWindow;

        public HomePage()
        {
            InitializeComponent();

            // NavigationView 不会把页面高度约束到可见区域，页面会被布局成比窗口还高，
            // 导致 ScrollViewer 认为“内容没超出”，永远滚不动。这里显式把高度限制在
            // 窗口客户区内，让 ScrollViewer 产生真实的滚动范围。
            Loaded += (_, __) =>
            {
                _hostWindow = Window.GetWindow(this);
                if (_hostWindow != null)
                {
                    _hostWindow.SizeChanged += OnHostWindowSizeChanged;
                }
                UpdateScrollViewerHeight();
            };
            Unloaded += (_, __) =>
            {
                if (_hostWindow != null)
                {
                    _hostWindow.SizeChanged -= OnHostWindowSizeChanged;
                    _hostWindow = null;
                }
            };

            // 在 Page 上用 handledEventsToo 订阅，避免 NavigationView/Frame 提前把事件标记为已处理。
            AddHandler(PreviewMouseWheelEvent, new MouseWheelEventHandler(OnWheel), true);
        }

        private void OnHostWindowSizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateScrollViewerHeight();
        }

        private void UpdateScrollViewerHeight()
        {
            var window = _hostWindow;
            if (window == null || !(window.Content is FrameworkElement content))
                return;

            try
            {
                // 页面在窗口客户区内的竖直偏移（标题栏 + 导航头部等）。
                var origin = RootScrollViewer.TranslatePoint(new Point(0, 0), content);
                double available = content.ActualHeight - origin.Y;
                if (available > 100)
                {
                    RootScrollViewer.MaxHeight = available;
                }
            }
            catch
            {
                // 布局尚未完成时忽略。
            }
        }

        private void OnWheel(object sender, MouseWheelEventArgs e)
        {
            // 不接受 e.Handled 提前返回：NavigationView 的内层 ScrollViewer 可能先把事件标记为已处理。
            double before = RootScrollViewer.VerticalOffset;
            RootScrollViewer.ScrollToVerticalOffset(before - e.Delta);
        }
    }
}
