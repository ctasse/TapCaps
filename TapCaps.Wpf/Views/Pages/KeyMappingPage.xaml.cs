using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TapCaps.Core;
using TapCaps.Desktop.Services;
using TapCaps.Desktop.ViewModels;

namespace TapCaps.Desktop.Views.Pages
{
    public partial class KeyMappingPage : Page
    {
        private MainViewModel ViewModel => DataContext as MainViewModel;
        private LogicHandler _recordingHandler;
        private bool _winDown;
        private bool _recording;

        public KeyMappingPage()
        {
            InitializeComponent();
            Loaded += (_, __) =>
            {
                _recordingHandler = (Window.GetWindow(this) as MainWindow)?.Handler;
            };
            Unloaded += (_, __) =>
            {
                if (_recording) StopRecording();
            };

            // 关键点：必须在 Page 上以 handledEventsToo 订阅，DataGrid/NavigationView 都可能吞掉事件。
            AddHandler(PreviewKeyDownEvent, new KeyEventHandler(OnPreviewKeyDown), true);
            MappingGrid.CurrentCellChanged += (_, __) => _winDown = false;
        }

        private void SuspendMapping(bool suspended)
        {
            if (_recordingHandler != null)
                _recordingHandler.SuspendKeyMapping = suspended;
        }

        private void MappingGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var cell = FindVisualParent<DataGridCell>(e.OriginalSource as DependencyObject);
            var row = FindVisualParent<DataGridRow>(e.OriginalSource as DependencyObject);
            if (row == null) return;

            if (cell != null)
                MappingGrid.CurrentCell = new DataGridCellInfo(row.Item, cell.Column);
            else
                MappingGrid.CurrentCell = new DataGridCellInfo(row.Item, MappingGrid.Columns[0]);

            StartRecording(cell?.Column?.Header?.ToString() ?? "快捷键");
            e.Handled = true;
        }

        private void StartRecording(string columnHeader)
        {
            _recording = true;
            _winDown = false;
            SuspendMapping(true);
            MappingGrid.Focus();
            InstructionText.Text = "正在录制（" + columnHeader + "）：请按下组合键，Esc 取消。";
        }

        private void StopRecording()
        {
            _recording = false;
            SuspendMapping(false);
            InstructionText.Text = "双击单元格后直接按下组合键录制，例如 Ctrl+Alt+K；格式如 Ctrl+Alt+K。";
        }

        private static T FindVisualParent<T>(DependencyObject node) where T : DependencyObject
        {
            while (node != null)
            {
                if (node is T target) return target;
                node = System.Windows.Media.VisualTreeHelper.GetParent(node);
            }
            return null;
        }

        private void AddMapping_Click(object sender, RoutedEventArgs e)
        {
            ViewModel?.AddMapping(string.Empty, string.Empty);
            if (MappingGrid.Items.Count > 0)
            {
                MappingGrid.SelectedIndex = MappingGrid.Items.Count - 1;
                MappingGrid.CurrentCell = new DataGridCellInfo(MappingGrid.Items[MappingGrid.Items.Count - 1], MappingGrid.Columns[0]);
                MappingGrid.Focus();
            }
        }

        private void RemoveMapping_Click(object sender, RoutedEventArgs e)
        {
            var items = MappingGrid.SelectedItems.Cast<KeyMappingRule>().ToList();
            if (items.Count == 0) return;
            var result = System.Windows.MessageBox.Show("确定删除选中的映射？", "删除映射", System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Question);
            if (result == System.Windows.MessageBoxResult.Yes)
                ViewModel?.RemoveMappings(items);
        }

        private void Import_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "JSON 文件 (*.json)|*.json|所有文件 (*.*)|*.*",
                Title = "导入按键映射"
            };
            if (dialog.ShowDialog() != true) return;

            try
            {
                var serializer = new DataContractJsonSerializer(typeof(List<KeyMappingRule>));
                List<KeyMappingRule> rules;
                using (var stream = File.OpenRead(dialog.FileName))
                    rules = (List<KeyMappingRule>)serializer.ReadObject(stream);

                if (rules == null)
                {
                    ShowError("导入失败：文件格式不正确。");
                    return;
                }

                foreach (var rule in rules)
                {
                    if (rule == null || string.IsNullOrWhiteSpace(rule.Source) || string.IsNullOrWhiteSpace(rule.Target) ||
                        !KeyStroke.TryParse(rule.Source, out _) || !KeyStroke.TryParse(rule.Target, out _))
                    {
                        ShowError($"导入失败：{rule?.Source} -> {rule?.Target}");
                        return;
                    }
                }

                ViewModel?.Mappings.Clear();
                foreach (var rule in rules)
                    ViewModel?.Mappings.Add(new KeyMappingRule { Source = rule.Source, Target = rule.Target });
                ViewModel?.UpdateMapping();
                ShowInfo("导入成功。");
            }
            catch (Exception ex)
            {
                ShowError($"导入失败：{ex.Message}");
            }
        }

        private void Export_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "JSON 文件 (*.json)|*.json|所有文件 (*.*)|*.*",
                FileName = "TapCapsKeyMappings.json",
                Title = "导出按键映射"
            };
            if (dialog.ShowDialog() != true) return;

            try
            {
                var serializer = new DataContractJsonSerializer(typeof(List<KeyMappingRule>));
                using (var stream = File.Create(dialog.FileName))
                    serializer.WriteObject(stream, ViewModel?.Mappings.ToList() ?? new List<KeyMappingRule>());
                ShowInfo("导出成功。");
            }
            catch (Exception ex)
            {
                ShowError($"导出失败：{ex.Message}");
            }
        }

        private void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (!_recording || MappingGrid.CurrentCell.Item == null) return;

            // Alt 组合键在 WPF 中会以 Key.System 到达，真实按键在 SystemKey；
            // 中文输入法激活时普通字母会以 Key.ImeProcessed 到达，真实按键在 ImeProcessedKey。
            var pressedKey = e.Key;
            if (pressedKey == Key.System)
                pressedKey = e.SystemKey;
            else if (pressedKey == Key.ImeProcessed)
                pressedKey = e.ImeProcessedKey;

            if (pressedKey == Key.LeftCtrl || pressedKey == Key.RightCtrl ||
                pressedKey == Key.LeftShift || pressedKey == Key.RightShift ||
                pressedKey == Key.LeftAlt || pressedKey == Key.RightAlt ||
                pressedKey == Key.LWin || pressedKey == Key.RWin)
            {
                if (pressedKey == Key.LWin || pressedKey == Key.RWin) _winDown = true;
                e.Handled = true;
                return;
            }

            if (pressedKey == Key.Escape)
            {
                StopRecording();
                e.Handled = true;
                return;
            }

            if (pressedKey == Key.Tab || pressedKey == Key.Enter || pressedKey == Key.Back ||
                pressedKey == Key.Delete || pressedKey == Key.Left || pressedKey == Key.Right ||
                pressedKey == Key.Up || pressedKey == Key.Down || pressedKey == Key.Home || pressedKey == Key.End)
            {
                return;
            }

            var modifiers = Keyboard.Modifiers;
            bool ctrl = (modifiers & ModifierKeys.Control) != 0;
            bool shift = (modifiers & ModifierKeys.Shift) != 0;
            bool alt = (modifiers & ModifierKeys.Alt) != 0;
            bool win = _winDown || Keyboard.IsKeyDown(Key.LWin) || Keyboard.IsKeyDown(Key.RWin);

            var vk = KeyInterop.VirtualKeyFromKey(pressedKey);
            var key = (System.Windows.Forms.Keys)vk;
            var stroke = new KeyStroke(key, ctrl, shift, alt, win);
            var display = stroke.ToDisplayString();

            if (MappingGrid.CurrentCell.Item is KeyMappingRule rule)
            {
                bool isTarget = MappingGrid.CurrentCell.Column.Header.ToString() == "目的快捷键";
                if (isTarget)
                    rule.Target = display;
                else
                    rule.Source = display;
            }

            ViewModel?.UpdateMapping();
            MappingGrid.Items.Refresh();
            StopRecording();
            e.Handled = true;
        }

        private static void ShowError(string text) =>
            System.Windows.MessageBox.Show(text, "错误", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);

        private static void ShowInfo(string text) =>
            System.Windows.MessageBox.Show(text, "提示", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
    }
}
