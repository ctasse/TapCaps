using TapCaps.Core;

namespace TapCaps.UI
{
    /// <summary>
    /// 把 Core 的 HUD 请求转发给现有 WinForms 状态窗口。
    /// </summary>
    public class WinFormsHudPresenter : IHudPresenter
    {
        public void Show(string glyph, string text)
        {
            StateHUD.ShowState(glyph, text);
        }

        public void Hide()
        {
            StateHUD.HideState();
        }
    }
}
