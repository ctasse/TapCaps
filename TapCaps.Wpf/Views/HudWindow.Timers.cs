using System.Windows.Media.Animation;
using System.Windows.Threading;
using TapCaps.Core;

namespace TapCaps.Desktop.Views
{
    public partial class HudWindow
    {
        private readonly DispatcherTimer _hideTimer = new DispatcherTimer();
        private readonly DispatcherTimer _fadeTimer = new DispatcherTimer();
        private readonly DispatcherTimer _delayTimer = new DispatcherTimer();
        private string _pendingGlyph;
        private string _pendingText;

        private void InitializeTimers()
        {
            _hideTimer.Interval = System.TimeSpan.FromMilliseconds(AppConfig.HudDisplayDurationMs);
            _hideTimer.Tick += (_, __) =>
            {
                _hideTimer.Stop();
                StartFadeOut();
            };

            _fadeTimer.Interval = System.TimeSpan.FromMilliseconds(AppConfig.HudFadeIntervalMs);
            _fadeTimer.Tick += (_, __) =>
            {
                if (Opacity > AppConfig.HudFadeStep)
                {
                    Opacity -= AppConfig.HudFadeStep;
                }
                else
                {
                    _fadeTimer.Stop();
                    HideGlyph();
                }
            };

            _delayTimer.Interval = System.TimeSpan.FromMilliseconds(50);
            _delayTimer.Tick += (_, __) =>
            {
                _delayTimer.Stop();
                ShowGlyph(_pendingGlyph, _pendingText);
                _hideTimer.Stop();
                _hideTimer.Start();
            };
        }

        private void StartFadeOut()
        {
            CancelAnimations();
            _fadeTimer.Start();
        }

        public void RequestShow(string glyph, string text)
        {
            Dispatcher.BeginInvoke(new System.Action(() =>
            {
                _pendingGlyph = glyph;
                _pendingText = text;
                _delayTimer.Stop();
                _delayTimer.Start();
            }));
        }

        public void RequestHide()
        {
            Dispatcher.BeginInvoke(new System.Action(HideGlyph));
        }
    }
}
