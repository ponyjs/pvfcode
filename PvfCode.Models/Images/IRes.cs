using System.Windows.Media;

namespace PvfCode.Models.Images
{
    public interface IRes
    {
        /// <summary>
        /// 图标
        /// </summary>
        ImageSource VisualStudioBlendLogo2015Pre_16x { get; }

        ImageSource ErrorIcon { get; }

        ImageSource HigSectionIcon { get; }

        ImageSource MethodSealed { get; }
        ImageSource String { get; }
        ImageSource ReadNull { get; }
    }
}