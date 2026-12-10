using System.Diagnostics;
using System.Reflection;
using System.Windows.Controls;

namespace TapCaps.Desktop.Views.Pages
{
    public partial class AboutPage : Page
    {
        public AboutPage()
        {
            InitializeComponent();
            var version = Assembly.GetEntryAssembly()?.GetName().Version;
            VersionText.Text = version != null ? $"版本 {version}" : string.Empty;
        }
    }
}
