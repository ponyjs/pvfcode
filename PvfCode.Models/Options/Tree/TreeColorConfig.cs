using DevExpress.Mvvm;
using Newtonsoft.Json;
using PvfCode.Models.Enums;
using System.Windows.Input;
using System.Windows.Media;

namespace PvfCode
{
    /// <summary>
    /// 树配色
    /// </summary>
    [JsonObject(MemberSerialization.OptOut)]
    public class TreeColorConfig : BindableBase
    {
        public ThemeType ThemeTypeChina { get; set; }

        public TreeColorConfig(ThemeType themeTypeChina)
        {
            this.ThemeTypeChina = themeTypeChina;
        }

        private SolidColorBrush ToColor(string htmlColor)
        {
            return new SolidColorBrush((Color)ColorConverter.ConvertFromString(htmlColor));
        }

        private SolidColorBrush _NewFileFlagBrush;

        /// <summary>
        /// 新文件标志颜色
        /// </summary>
        public SolidColorBrush NewFileFlagBrush
        {
            get
            {
                if (_NewFileFlagBrush == null)
                {
                    _NewFileFlagBrush = ToColor("Red");
                }
                return _NewFileFlagBrush;
            }
            set
            {
                _NewFileFlagBrush = value;
                this.RaisePropertyChanged(nameof(NewFileFlagBrush));
            }
        }

        private SolidColorBrush _FileNameBrush;

        /// <summary>
        /// 文件名前景色
        /// </summary>
        public SolidColorBrush FileNameBrush
        {
            get
            {
                if (_FileNameBrush == null)
                {
                    switch (this.ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _FileNameBrush = ToColor("black");

                            break;

                        case ThemeType.VS2019Dark:
                            _FileNameBrush = ToColor("White");
                            break;

                        case ThemeType.VS2019Light:
                            _FileNameBrush = ToColor("black");

                            break;
                    }
                }
                return _FileNameBrush;
            }
            set
            {
                _FileNameBrush = value;
                this.RaisePropertyChanged(nameof(FileNameBrush));
            }
        }

        private SolidColorBrush _ItemNameBrush;

        /// <summary>
        /// 物品名称前景色
        /// </summary>
        public SolidColorBrush ItemNameBrush
        {
            get
            {
                if (_ItemNameBrush == null)
                {
                    switch (this.ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _ItemNameBrush = ToColor("#a31515");

                            break;

                        case ThemeType.VS2019Dark:
                            _ItemNameBrush = ToColor("#af7a66");
                            break;

                        case ThemeType.VS2019Light:
                            _ItemNameBrush = ToColor("#a31515");

                            break;
                    }
                }
                return _ItemNameBrush;
            }
            set
            {
                _ItemNameBrush = value;
                this.RaisePropertyChanged(nameof(ItemNameBrush));
            }
        }

        private SolidColorBrush _ItemCodeBrush;

        /// <summary>
        /// 物品代码前景色
        /// </summary>
        public SolidColorBrush ItemCodeBrush
        {
            get
            {
                if (_ItemCodeBrush == null)
                {
                    switch (this.ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _ItemCodeBrush = ToColor("#5b2da8");

                            break;

                        case ThemeType.VS2019Dark:
                            _ItemCodeBrush = ToColor("#b5cea8");
                            break;

                        case ThemeType.VS2019Light:
                            _ItemCodeBrush = ToColor("#5b2da8");

                            break;
                    }
                }
                return _ItemCodeBrush;
            }
            set
            {
                _ItemCodeBrush = value;
                this.RaisePropertyChanged(nameof(ItemCodeBrush));
            }
        }

        private SolidColorBrush _CommentBrush;

        /// <summary>
        /// 注释 前景色
        /// </summary>
        public SolidColorBrush CommentBrush
        {
            get
            {
                if (_CommentBrush == null)
                {
                    switch (this.ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _CommentBrush = ToColor("gray");

                            break;

                        case ThemeType.VS2019Dark:
                            _CommentBrush = ToColor("gray");
                            break;

                        case ThemeType.VS2019Light:
                            _CommentBrush = ToColor("gray");

                            break;
                    }
                }
                return _CommentBrush;
            }
            set
            {
                _CommentBrush = value;
                this.RaisePropertyChanged(nameof(CommentBrush));
            }
        }

        private SolidColorBrush? _SelectedBackBrush;

        /// <summary>
        /// 选中行背景色
        /// </summary>
        public SolidColorBrush SelectedBackBrush
        {
            get
            {
                if (_SelectedBackBrush == null)
                {
                    switch (this.ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _SelectedBackBrush = ToColor("#d8daeb");

                            break;

                        case ThemeType.VS2019Dark:
                            _SelectedBackBrush = ToColor("#404040");
                            break;

                        case ThemeType.VS2019Light:
                            _SelectedBackBrush = ToColor("#c9def5");

                            break;
                    }
                }
                return _SelectedBackBrush;
            }
            set
            {
                _SelectedBackBrush = value;
                this.RaisePropertyChanged(nameof(SelectedBackBrush));
            }
        }

        private SolidColorBrush? _FocusedBackBrush;

        /// <summary>
        /// 焦点行背景色
        /// </summary>
        public SolidColorBrush FocusedBackBrush
        {
            get
            {
                if (_FocusedBackBrush == null)
                {
                    switch (this.ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _FocusedBackBrush = ToColor("#d8daeb");

                            break;

                        case ThemeType.VS2019Dark:
                            _FocusedBackBrush = ToColor("#404040");
                            break;

                        case ThemeType.VS2019Light:
                            _FocusedBackBrush = ToColor("#c9def5");

                            break;
                    }
                }
                return _FocusedBackBrush;
            }
            set
            {
                _FocusedBackBrush = value;
                this.RaisePropertyChanged(nameof(FocusedBackBrush));
            }
        }

        private SolidColorBrush? _RarityColor0;

        /// <summary>
        /// RarityColor:普通
        /// </summary>
        public SolidColorBrush RarityColor0
        {
            get
            {
                if (_RarityColor0 == null)
                {
                    switch (this.ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _RarityColor0 = FileNameBrush;

                            break;

                        case ThemeType.VS2019Dark:
                            _RarityColor0 = FileNameBrush;
                            break;

                        case ThemeType.VS2019Light:
                            _RarityColor0 = FileNameBrush;

                            break;
                    }
                }
                return _RarityColor0;
            }
            set
            {
                _RarityColor0 = value;
                this.RaisePropertyChanged(nameof(RarityColor0));
            }
        }

        private SolidColorBrush? _RarityColor1;

        /// <summary>
        /// RarityColor:高级
        /// </summary>
        public SolidColorBrush RarityColor1
        {
            get
            {
                if (_RarityColor1 == null)
                {
                    switch (this.ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _RarityColor1 = ToColor("#68D5ED");

                            break;

                        case ThemeType.VS2019Dark:
                            _RarityColor1 = ToColor("#68D5ED");
                            break;

                        case ThemeType.VS2019Light:
                            _RarityColor1 = ToColor("#68D5ED");

                            break;
                    }
                }
                return _RarityColor1;
            }
            set
            {
                _RarityColor1 = value;
                this.RaisePropertyChanged(nameof(RarityColor1));
            }
        }

        private SolidColorBrush? _RarityColor2;

        /// <summary>
        /// RarityColor:稀有  传承
        /// </summary>
        public SolidColorBrush RarityColor2
        {
            get
            {
                if (_RarityColor2 == null)
                {
                    switch (this.ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _RarityColor2 = ToColor("#B36BFF");

                            break;

                        case ThemeType.VS2019Dark:
                            _RarityColor2 = ToColor("#B36BFF");
                            break;

                        case ThemeType.VS2019Light:
                            _RarityColor2 = ToColor("#B36BFF");

                            break;
                    }
                }
                return _RarityColor2;
            }
            set
            {
                _RarityColor2 = value;
                this.RaisePropertyChanged(nameof(RarityColor2));
            }
        }

        private SolidColorBrush? _RarityColor3;

        /// <summary>
        /// RarityColor:神器
        /// </summary>
        public SolidColorBrush RarityColor3
        {
            get
            {
                if (_RarityColor3 == null)
                {
                    switch (this.ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _RarityColor3 = ToColor("#DC007E");

                            break;

                        case ThemeType.VS2019Dark:
                            _RarityColor3 = ToColor("#DC007E");
                            break;

                        case ThemeType.VS2019Light:
                            _RarityColor3 = ToColor("#DC007E");

                            break;
                    }
                }
                return _RarityColor3;
            }
            set
            {
                _RarityColor3 = value;
                this.RaisePropertyChanged(nameof(RarityColor3));
            }
        }

        private SolidColorBrush? _RarityColor4;

        /// <summary>
        /// RarityColor:史诗
        /// </summary>
        public SolidColorBrush RarityColor4
        {
            get
            {
                if (_RarityColor4 == null)
                {
                    switch (this.ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _RarityColor4 = ToColor("#FFB100");

                            break;

                        case ThemeType.VS2019Dark:
                            _RarityColor4 = ToColor("#FFB100");
                            break;

                        case ThemeType.VS2019Light:
                            _RarityColor4 = ToColor("#FFB100");

                            break;
                    }
                }
                return _RarityColor4;
            }
            set
            {
                _RarityColor4 = value;
                this.RaisePropertyChanged(nameof(RarityColor4));
            }
        }

        private SolidColorBrush? _RarityColor5;

        /// <summary>
        /// RarityColor:勇者
        /// </summary>
        public SolidColorBrush RarityColor5
        {
            get
            {
                if (_RarityColor5 == null)
                {
                    switch (this.ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _RarityColor5 = ToColor("#FF6666");

                            break;

                        case ThemeType.VS2019Dark:
                            _RarityColor5 = ToColor("#FF6666");
                            break;

                        case ThemeType.VS2019Light:
                            _RarityColor5 = ToColor("#FF6666");

                            break;
                    }
                }
                return _RarityColor5;
            }
            set
            {
                _RarityColor5 = value;
                this.RaisePropertyChanged(nameof(RarityColor5));
            }
        }
        private SolidColorBrush? _RarityColor6;
        /// <summary>
        /// RarityColor:传说
        /// </summary>
        public SolidColorBrush RarityColor6
        {
            get
            {
                if (_RarityColor6 == null)
                {
                    switch (this.ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _RarityColor6 = ToColor("#D2691E");

                            break;

                        case ThemeType.VS2019Dark:
                            _RarityColor6 = ToColor("#D2691E");
                            break;

                        case ThemeType.VS2019Light:
                            _RarityColor6 = ToColor("#D2691E");

                            break;
                    }
                }
                return _RarityColor6;
            }
            set
            {
                _RarityColor6 = value;
                this.RaisePropertyChanged(nameof(RarityColor6));
            }
        }
        private SolidColorBrush? _RarityColor7;
        /// <summary>
        /// RarityColor:神话
        /// </summary>
        public SolidColorBrush RarityColor7
        {
            get
            {
                if (_RarityColor7 == null)
                {
                    switch (this.ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _RarityColor7 = ToColor("#A52A2A");

                            break;

                        case ThemeType.VS2019Dark:
                            _RarityColor7 = ToColor("#A52A2A");
                            break;

                        case ThemeType.VS2019Light:
                            _RarityColor7 = ToColor("#A52A2A");

                            break;
                    }
                }
                return _RarityColor7;
            }
            set
            {
                _RarityColor7 = value;
                this.RaisePropertyChanged(nameof(RarityColor7));
            }
        }
        private SolidColorBrush? _RarityColor8;
        /// <summary>
        /// RarityColor:太初
        /// </summary>
        public SolidColorBrush RarityColor8
        {
            get
            {
                if (_RarityColor8 == null)
                {
                    switch (this.ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _RarityColor8 = ToColor("#00FFD7");

                            break;

                        case ThemeType.VS2019Dark:
                            _RarityColor8 = ToColor("#00FFD7");
                            break;

                        case ThemeType.VS2019Light:
                            _RarityColor8 = ToColor("#00FFD7");

                            break;
                    }
                }
                return _RarityColor8;
            }
            set
            {
                _RarityColor8 = value;
                this.RaisePropertyChanged(nameof(RarityColor8));
            }
        }

        private ICommand _ResetCommand;

        [JsonIgnore]
        public ICommand ResetCommand
        {
            get
            {
                if (_ResetCommand == null)
                {
                    _ResetCommand = new DelegateCommand(Reset);
                }
                return _ResetCommand;
            }
        }

        /// <summary>
        /// 重置
        /// </summary>

        public void Reset()
        {
            NewFileFlagBrush = null; FileNameBrush = null; ItemNameBrush = null; ItemCodeBrush = null;
            CommentBrush = null; FocusedBackBrush = null; SelectedBackBrush = null;
            RarityColor0 = null;
            RarityColor1 = null;
            RarityColor2 = null;
            RarityColor3 = null;
            RarityColor4 = null;
            RarityColor5 = null;
        }
    }
}