using System.Windows.Media;
using static PvfCode.ResPathBase;

namespace PvfCode.Images
{
    public class ResTreeFileTypes
    {
        private ImageSource _FolderClosed;

        public ImageSource FolderClosed
        {
            get
            {
                if (_FolderClosed == null)
                {
                    _FolderClosed = Res.Instance.GetSvgImage(ResPathTreeFileTypes.FolderClosed);
                    _FolderClosed.Freeze();
                }
                return _FolderClosed;
            }
        }

        private ImageSource _FolderOpened;

        public ImageSource FolderOpened
        {
            get
            {
                if (_FolderOpened == null)
                {
                    _FolderOpened = Res.Instance.GetSvgImage(ResPathTreeFileTypes.FolderOpened);
                    _FolderOpened.Freeze();
                }
                return _FolderOpened;
            }
        }

        private ImageSource _Lst;

        public ImageSource Lst
        {
            get
            {
                if (_Lst == null)
                {
                    _Lst = Res.Instance.GetSvgImage(ResPathTreeFileTypes.Lst);
                    _Lst.Freeze();
                }
                return _Lst;
            }
        }

        private ImageSource _Script_16x;

        public ImageSource Script_16x
        {
            get
            {
                if (_Script_16x == null)
                {
                    _Script_16x = Res.Instance.GetSvgImage(ResPathTreeFileTypes.Script_16x);
                    _Script_16x.Freeze();
                }
                return _Script_16x;
            }
        }

        private ImageSource _Str;

        public ImageSource Str
        {
            get
            {
                if (_Str == null)
                {
                    _Str = Res.Instance.GetSvgImage(ResPathTreeFileTypes.Str);
                    _Str.Freeze();
                }
                return _Str;
            }
        }

        private ImageSource _Ani;

        public ImageSource Ani
        {
            get
            {
                if (_Ani == null)
                {
                    _Ani = Res.Instance.GetSvgImage(ResPathTreeFileTypes.Ani);
                    _Ani.Freeze();
                }
                return _Ani;
            }
        }

        private ImageSource _Ui;

        public ImageSource Ui
        {
            get
            {
                if (_Ui == null)
                {
                    _Ui = Res.Instance.GetSvgImage(ResPathTreeFileTypes.Ui);
                    _Ui.Freeze();
                }
                return _Ui;
            }
        }

        public ImageSource GetFileIcon(bool isfile, PvfFileType? fileType)
        {
            if (isfile)
            {
                switch (fileType)
                {
                    case PvfFileType.lst:
                        return this.Lst;

                    case PvfFileType.str:
                        return this.Str;

                    case PvfFileType.ani:

                        return this.Ani;

                    case PvfFileType.ui:

                        return this.Ui;

                    default:
                        return this.Script_16x;
                }
            }
            else
            {
                return this.FolderClosed;
            }
        }
    }
}