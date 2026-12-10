using System.Windows.Threading;
using TapCaps.Core;

namespace TapCaps.Desktop.Views
{
    public class WpfHudPresenter : IHudPresenter
    {
        private readonly HudWindow _window;
        private readonly Dispatcher _dispatcher;

        public WpfHudPresenter(HudWindow window, Dispatcher dispatcher)
        {
            _window = window;
            _dispatcher = dispatcher;
        }

        public void Show(string glyph, string text)
        {
            _window.RequestShow(glyph, text);
        }

        public void Hide()
        {
            _window.RequestHide();
        }
    }
}
