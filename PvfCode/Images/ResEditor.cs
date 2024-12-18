using System.Windows.Media;
using static PvfCode.ResPathBase;

namespace PvfCode.Images
{
    public class ResEditor
    {
        private ImageSource _SaveAll_16x;

        public ImageSource SaveAll_16x
        {
            get
            {
                if (_SaveAll_16x == null)
                {
                    _SaveAll_16x = Res.Instance.GetSvgImage(ResEditorPathBase.SaveAll_16x);
                }
                return _SaveAll_16x;
            }
        }

        private ImageSource _SaveAll_16x_2;

        public ImageSource SaveAll_16x_2
        {
            get
            {
                if (_SaveAll_16x_2 == null)
                {
                    _SaveAll_16x_2 = Res.Instance.GetSvgImage(ResEditorPathBase.SaveAll_16x_2);
                }
                return _SaveAll_16x_2;
            }
        }

        private ImageSource _SaveFileDialogControl_16x;

        public ImageSource SaveFileDialogControl_16x
        {
            get
            {
                if (_SaveFileDialogControl_16x == null)
                {
                    _SaveFileDialogControl_16x = Res.Instance.GetSvgImage(ResEditorPathBase.SaveFileDialogControl_16x);
                }
                return _SaveFileDialogControl_16x;
            }
        }

        private ImageSource _SaveFileDialogControl_16x_2;

        public ImageSource SaveFileDialogControl_16x_2
        {
            get
            {
                if (_SaveFileDialogControl_16x_2 == null)
                {
                    _SaveFileDialogControl_16x_2 = Res.Instance.GetSvgImage(ResEditorPathBase.SaveFileDialogControl_16x_2);
                }
                return _SaveFileDialogControl_16x_2;
            }
        }

        private ImageSource _HighImportance;

        /// <summary>
        /// 高度重要性 大红色 感叹号
        /// </summary>
        public ImageSource HighImportance
        {
            get
            {
                if (_HighImportance == null)
                {
                    _HighImportance = Res.Instance.GetSvgImage(ResEditorPathBase.HighImportance);
                    _HighImportance.Freeze();
                }
                return _HighImportance;
            }
        }
    }
}