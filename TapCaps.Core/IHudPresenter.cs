namespace TapCaps.Core
{
    /// <summary>
    /// 状态提示窗口抽象。UI 层实现它，Core 只要知道如何显示/隐藏提示。
    /// </summary>
    public interface IHudPresenter
    {
        void Show(string glyph, string text);
        void Hide();
    }
}
