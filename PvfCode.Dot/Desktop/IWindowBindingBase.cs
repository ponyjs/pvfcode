namespace PvfCode
{
    /// <summary>
    /// 和窗体交互时使用 比如 CloseAction
    /// </summary>
    public interface IWindowBindingBase
    {
        Action CloseAction { get; set; }
    }
}