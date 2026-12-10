using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using TapCaps.Core;
using TapCaps.Desktop.ViewModels;
using TapCaps.Desktop.Views.Pages;
using Wpf.Ui.Controls;

namespace TapCaps.Desktop.Views
{
    public partial class MainWindow : FluentWindow
    {
        private MainViewModel ViewModel => DataContext as MainViewModel;
        private readonly KeyboardHook _hook = new KeyboardHook();
        private bool _exitRequested;

        public LogicHandler Handler { get; }

        public MainWindow(LogicHandler handler)
        {
            InitializeComponent();
            Handler = handler;

            var icon = new BitmapImage(new Uri("pack://application:,,,/Assets/TapCaps.png"));
            TrayIcon.Icon = icon;
            TrayIcon.LeftDoubleClick += (_, __) => RestoreFromTray();
            TrayIcon.Register();
            AppTitleBar.Title = "Tap Caps";
            RootNavigation.Navigated += OnNavigated;
            Loaded += (_, __) =>
            {
                _hook.Start();
                RootNavigation.Navigate(typeof(HomePage));
                ApplyTitleBarButtonMetrics();
            };
        }

        /// <summary>
        /// WPF-UI 默认标题栏按钮为 44×30、图标 11px；参照常见桌面软件的排版，
        /// 放大按钮点击区域和图标。左侧 Logo/标题按视觉习惯略微上移。
        /// </summary>
        private void ApplyTitleBarButtonMetrics()
        {
            // 去掉标题栏上下内边距，让窗口按钮可以占满整个标题栏高度。
            AppTitleBar.Padding = new Thickness(16, 0, 16, 0);

            foreach (var name in new[] { "PART_MinimizeButton", "PART_MaximizeButton", "PART_CloseButton" })
            {
                if (!(AppTitleBar.Template?.FindName(name, AppTitleBar) is Wpf.Ui.Controls.TitleBarButton button))
                    continue;

                button.Width = 48;
                button.Height = 48;
                button.ApplyTemplate();

                if (button.Template?.FindName("ViewBox", button) is FrameworkElement glyph)
                {
                    glyph.Width = 14;
                    glyph.Height = 14;
                }
            }

            // 视觉上 Logo 和标题相对栏中线略低，上移 2px。
            var offset = new System.Windows.Media.TranslateTransform(0, -2);
            foreach (var child in VisualDescendants(AppTitleBar))
            {
                if (child is Grid grid && grid.Name == "TitleGrid")
                    grid.RenderTransform = offset;
                else if (child is System.Windows.Controls.TextBlock text && text.Text == AppTitleBar.Title)
                    text.RenderTransform = offset;
            }
        }

        private static IEnumerable<System.Windows.DependencyObject> VisualDescendants(System.Windows.DependencyObject root)
        {
            int count = System.Windows.Media.VisualTreeHelper.GetChildrenCount(root);
            for (int i = 0; i < count; i++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(root, i);
                yield return child;
                foreach (var descendant in VisualDescendants(child))
                    yield return descendant;
            }
        }

        private void OnNavigated(object sender, NavigatedEventArgs args)
        {
            if (args.Page is FrameworkElement page)
            {
                page.DataContext = DataContext;
            }
        }

        public void RegisterTray() => TrayIcon.Register();

        public void UnregisterTray() => TrayIcon.Unregister();

        public void HideToTray()
        {
            if (ViewModel != null && !ViewModel.TrayIconEnabled) return;
            Hide();
        }

        public void RestoreFromTray()
        {
            if (!IsVisible) Show();
            WindowState = WindowState.Normal;
            Activate();
        }

        private void TrayOpen_Click(object sender, RoutedEventArgs e) => RestoreFromTray();

        private void TrayExit_Click(object sender, RoutedEventArgs e)
        {
            _exitRequested = true;
            TrayIcon.Unregister();
            _hook.Stop();
            Application.Current.Shutdown();
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            if (!_exitRequested)
            {
                e.Cancel = true;
                if (ViewModel == null || ViewModel.TrayIconEnabled)
                    HideToTray();
                else
                    WindowState = WindowState.Minimized;
                return;
            }

            TrayIcon.Unregister();
            _hook.Stop();
            base.OnClosing(e);
        }
    }
}
