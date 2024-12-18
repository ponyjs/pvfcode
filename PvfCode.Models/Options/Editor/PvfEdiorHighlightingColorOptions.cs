using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using Newtonsoft.Json;
using PvfCode.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace PvfCode.Models.Options.Editor
{
    /// <summary>
    /// PVF文本编辑器颜色选项
    /// </summary>
    [JsonObject(MemberSerialization.OptOut)]
    public class PvfEdiorHighlightingColorOptions : ViewModelBase
    {
        public ThemeType ThemeTypeChina { get; set; }

        public PvfEdiorHighlightingColorOptions(ThemeType themeTypeChina)
        {
            ThemeTypeChina = themeTypeChina;
        }

        private SolidColorBrush? _Header;

        public SolidColorBrush Header
        {
            get
            {
                if (_Header == null)
                {
                    switch (ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _Header = AppSetting.Instance.ToColor("Gray");
                            break;

                        case ThemeType.VS2019Dark:
                            _Header = AppSetting.Instance.ToColor("Gray");
                            break;

                        case ThemeType.VS2019Light:
                            _Header = AppSetting.Instance.ToColor("Gray");
                            break;
                    }
                }
                return _Header;
            }
            set { _Header = value; RaisePropertyChanged(nameof(Header)); }
        }

        private SolidColorBrush? _Section;

        public SolidColorBrush Section
        {
            get
            {
                if (_Section == null)
                {
                    switch (ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _Section = AppSetting.Instance.ToColor("#f92672");
                            break;

                        case ThemeType.VS2019Dark:
                            _Section = AppSetting.Instance.ToColor("#f92672");
                            break;

                        case ThemeType.VS2019Light:
                            _Section = AppSetting.Instance.ToColor("#f92672");
                            break;
                    }
                }
                return _Section;
            }
            set { _Section = value; RaisePropertyChanged(nameof(Section)); }
        }

        private SolidColorBrush? _String;

        public SolidColorBrush String
        {
            get
            {
                if (_String == null)
                {
                    switch (ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _String = AppSetting.Instance.ToColor("#a31515");
                            break;

                        case ThemeType.VS2019Dark:
                            _String = AppSetting.Instance.ToColor("#af7a66");
                            break;

                        case ThemeType.VS2019Light:
                            _String = AppSetting.Instance.ToColor("#a31515");
                            break;
                    }
                }
                return _String;
            }
            set { _String = value; RaisePropertyChanged(nameof(String)); }
        }

        private SolidColorBrush? _FilePath;

        public SolidColorBrush FilePath
        {
            get
            {
                if (_FilePath == null)
                {
                    switch (ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _FilePath = AppSetting.Instance.ToColor("#a31515");
                            break;

                        case ThemeType.VS2019Dark:
                            _FilePath = AppSetting.Instance.ToColor("#af7a66");
                            break;

                        case ThemeType.VS2019Light:
                            _FilePath = AppSetting.Instance.ToColor("#a31515");
                            break;
                    }
                }
                return _FilePath;
            }
            set { _FilePath = value; RaisePropertyChanged(nameof(FilePath)); }
        }

        private SolidColorBrush? _Digits;

        public SolidColorBrush Digits
        {
            get
            {
                if (_Digits == null)
                {
                    switch (ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _Digits = AppSetting.Instance.ToColor("#5b2da8");
                            break;

                        case ThemeType.VS2019Dark:
                            _Digits = AppSetting.Instance.ToColor("#b5cea8");
                            break;

                        case ThemeType.VS2019Light:
                            _Digits = AppSetting.Instance.ToColor("#5b2da8");
                            break;
                    }
                }
                return _Digits;
            }
            set { _Digits = value; RaisePropertyChanged(nameof(Digits)); }
        }

        private SolidColorBrush? _Comment;

        public SolidColorBrush Comment
        {
            get
            {
                if (_Comment == null)
                {
                    switch (ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _Comment = AppSetting.Instance.ToColor("Green");
                            break;

                        case ThemeType.VS2019Dark:
                            _Comment = AppSetting.Instance.ToColor("#3f9b4a");
                            break;

                        case ThemeType.VS2019Light:
                            _Comment = AppSetting.Instance.ToColor("Green");
                            break;
                    }
                }
                return _Comment;
            }
            set { _Comment = value; RaisePropertyChanged(nameof(Comment)); }
        }

        private SolidColorBrush _KorStringMarkSymbol;

        /// <summary>
        /// Kor尖括号
        /// </summary>
        public SolidColorBrush KorStringMarkSymbol
        {
            get
            {
                if (_KorStringMarkSymbol == null)
                {
                    switch (ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _KorStringMarkSymbol = AppSetting.Instance.ToColor("#8064A2");
                            break;

                        case ThemeType.VS2019Dark:
                            _KorStringMarkSymbol = AppSetting.Instance.ToColor("#85A543");
                            break;

                        case ThemeType.VS2019Light:
                            _KorStringMarkSymbol = AppSetting.Instance.ToColor("#8064A2");
                            break;
                    }
                }
                return _KorStringMarkSymbol;
            }
            set
            {
                _KorStringMarkSymbol = value; RaisePropertyChanged(nameof(KorStringMarkSymbol));
            }
        }

        private SolidColorBrush _KorName;

        /// <summary>
        /// Kor名称_引用编号
        /// </summary>
        public SolidColorBrush KorName
        {
            get
            {
                if (_KorName == null)
                {
                    switch (ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _KorName = AppSetting.Instance.ToColor("#0A588C");
                            break;

                        case ThemeType.VS2019Dark:
                            _KorName = AppSetting.Instance.ToColor("#C0504D");
                            break;

                        case ThemeType.VS2019Light:
                            _KorName = AppSetting.Instance.ToColor("#0A588C");
                            break;
                    }
                }
                return _KorName;
            }
            set
            {
                _KorName = value; RaisePropertyChanged(nameof(KorName));
            }
        }

        private SolidColorBrush _KorColon;

        /// <summary>
        /// Kor冒号
        /// </summary>
        public SolidColorBrush KorColon
        {
            get
            {
                if (_KorColon == null)
                {
                    switch (ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _KorColon = AppSetting.Instance.ToColor("#FF9B98");
                            break;

                        case ThemeType.VS2019Dark:
                            _KorColon = AppSetting.Instance.ToColor("#4BACC6");
                            break;

                        case ThemeType.VS2019Light:
                            _KorColon = AppSetting.Instance.ToColor("#FF9B98");
                            break;
                    }
                }
                return _KorColon;
            }
            set
            {
                _KorColon = value; RaisePropertyChanged(nameof(KorColon));
            }
        }

        private SolidColorBrush? _Curlybraces;

        /// <summary>
        /// Script的大括号
        /// </summary>
        public SolidColorBrush Curlybraces
        {
            get
            {
                if (_Curlybraces == null)
                {
                    switch (ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _Curlybraces = AppSetting.Instance.ToColor("#007acc");
                            break;

                        case ThemeType.VS2019Dark:
                            _Curlybraces = AppSetting.Instance.ToColor("#ffc813");
                            break;

                        case ThemeType.VS2019Light:
                            _Curlybraces = AppSetting.Instance.ToColor("#007acc");
                            break;
                    }
                }
                return _Curlybraces;
            }
            set { _Curlybraces = value; RaisePropertyChanged(nameof(Curlybraces)); }
        }

        private SolidColorBrush? _Punctuation;

        /// <summary>
        /// 标点符号
        /// </summary>
        public SolidColorBrush Punctuation
        {
            get
            {
                if (_Punctuation == null)
                {
                    switch (ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _Punctuation = AppSetting.Instance.ToColor("#000000");
                            break;

                        case ThemeType.VS2019Dark:
                            _Punctuation = AppSetting.Instance.ToColor("#b4b4b4");
                            break;

                        case ThemeType.VS2019Light:
                            _Punctuation = AppSetting.Instance.ToColor("#000000");
                            break;
                    }
                }
                return _Punctuation;
            }
            set { _Punctuation = value; RaisePropertyChanged(nameof(Punctuation)); }
        }

        private SolidColorBrush? _MethodCall;

        /// <summary>
        /// 方法
        /// </summary>
        public SolidColorBrush MethodCall
        {
            get
            {
                if (_MethodCall == null)
                {
                    switch (ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _MethodCall = AppSetting.Instance.ToColor("#74531f");
                            break;

                        case ThemeType.VS2019Dark:
                            _MethodCall = AppSetting.Instance.ToColor("#FFdcdcaa");
                            break;

                        case ThemeType.VS2019Light:
                            _MethodCall = AppSetting.Instance.ToColor("#74531f");
                            break;
                    }
                }
                return _MethodCall;
            }
            set { _MethodCall = value; RaisePropertyChanged(nameof(MethodCall)); }
        }

        private SolidColorBrush? _GGenObject;

        /// <summary>
        ///
        /// </summary>
        public SolidColorBrush GGenObject
        {
            get
            {
                if (_GGenObject == null)
                {
                    switch (ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _GGenObject = AppSetting.Instance.ToColor("Teal");
                            break;

                        case ThemeType.VS2019Dark:
                            _GGenObject = AppSetting.Instance.ToColor("#FFd8a0df");
                            break;

                        case ThemeType.VS2019Light:
                            _GGenObject = AppSetting.Instance.ToColor("Teal");
                            break;
                    }
                }
                return _MethodCall;
            }
            set { _GGenObject = value; RaisePropertyChanged(nameof(GGenObject)); }
        }

        private SolidColorBrush? _Keywords;

        /// <summary>
        ///关键字
        /// </summary>
        public SolidColorBrush Keywords
        {
            get
            {
                if (_Keywords == null)
                {
                    switch (ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _Keywords = AppSetting.Instance.ToColor("#8f08c4");
                            break;

                        case ThemeType.VS2019Dark:
                            _Keywords = AppSetting.Instance.ToColor("#D8A0CC");
                            break;

                        case ThemeType.VS2019Light:
                            _Keywords = AppSetting.Instance.ToColor("#8f08c4");
                            break;
                    }
                }
                return _Keywords;
            }
            set { _Keywords = value; RaisePropertyChanged(nameof(Keywords)); }
        }

        private SolidColorBrush? _Keywords2;

        /// <summary>
        ///关键字2
        /// </summary>
        public SolidColorBrush Keywords2
        {
            get
            {
                if (_Keywords2 == null)
                {
                    switch (ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _Keywords2 = AppSetting.Instance.ToColor("#0000ff");
                            break;

                        case ThemeType.VS2019Dark:
                            _Keywords2 = AppSetting.Instance.ToColor("#569CD6");
                            break;

                        case ThemeType.VS2019Light:
                            _Keywords2 = AppSetting.Instance.ToColor("#0000ff");
                            break;
                    }
                }
                return _Keywords2;
            }
            set { _Keywords2 = value; RaisePropertyChanged(nameof(Keywords2)); }
        }

        private SolidColorBrush? _LstItemNameForeBrush;

        /// <summary>
        /// lst列表 物品名称颜色
        /// </summary>
        public SolidColorBrush LstItemNameForeBrush
        {
            get
            {
                if (_LstItemNameForeBrush == null)
                {
                    switch (ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _LstItemNameForeBrush = AppSetting.Instance.ToColor("Gray");
                            break;

                        case ThemeType.VS2019Dark:
                            _LstItemNameForeBrush = AppSetting.Instance.ToColor("Gray");
                            break;

                        case ThemeType.VS2019Light:
                            _LstItemNameForeBrush = AppSetting.Instance.ToColor("Gray");
                            break;
                    }
                }

                return _LstItemNameForeBrush;
            }
            set
            {
                _LstItemNameForeBrush = value;
                RaisePropertyChanged(nameof(LstItemNameForeBrush));
            }
        }

        private SolidColorBrush? _KorStrIndex;

        /// <summary>
        /// .kor.str 索引
        /// </summary>
        public SolidColorBrush KorStrIndex
        {
            get
            {
                if (_KorStrIndex == null)
                {
                    switch (ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            KorStrIndex = AppSetting.Instance.ToColor("#f92672");
                            break;

                        case ThemeType.VS2019Dark:
                            KorStrIndex = AppSetting.Instance.ToColor("#f92672");
                            break;

                        case ThemeType.VS2019Light:
                            KorStrIndex = AppSetting.Instance.ToColor("#f92672");
                            break;
                    }
                }

                return _KorStrIndex;
            }
            set
            {
                _KorStrIndex = value;
                RaisePropertyChanged(nameof(KorStrIndex));
            }
        }

        private SolidColorBrush? _KorStrValue;

        /// <summary>
        /// .kor.str 值
        /// </summary>
        public SolidColorBrush KorStrValue
        {
            get
            {
                if (_KorStrValue == null)
                {
                    switch (ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _KorStrValue = AppSetting.Instance.ToColor("#a31515");
                            break;

                        case ThemeType.VS2019Dark:
                            _KorStrValue = AppSetting.Instance.ToColor("#af7a66");
                            break;

                        case ThemeType.VS2019Light:
                            _KorStrValue = AppSetting.Instance.ToColor("#a31515");
                            break;
                    }
                }

                return _KorStrValue;
            }
            set
            {
                _KorStrValue = value;
                RaisePropertyChanged(nameof(KorStrValue));
            }
        }

        private SolidColorBrush? _KorStrAngleBrackets;

        /// <summary>
        /// .kor.str 尖括号
        /// </summary>
        public SolidColorBrush KorStrAngleBrackets
        {
            get
            {
                if (_KorStrAngleBrackets == null)
                {
                    switch (ThemeTypeChina)
                    {
                        case ThemeType.VS2019Blue:
                            _KorStrAngleBrackets = AppSetting.Instance.ToColor("#5b2da8");
                            break;

                        case ThemeType.VS2019Dark:
                            _KorStrAngleBrackets = AppSetting.Instance.ToColor("#b5cea8");
                            break;

                        case ThemeType.VS2019Light:
                            _KorStrAngleBrackets = AppSetting.Instance.ToColor("#5b2da8");
                            break;
                    }
                }

                return _KorStrAngleBrackets;
            }
            set
            {
                _KorStrAngleBrackets = value;
                RaisePropertyChanged(nameof(KorStrAngleBrackets));
            }
        }

        /// <summary>
        /// 重置
        /// </summary>
        [Command]
        public void ResSet()
        {
            Header = null;
            Section = null;
            MethodCall = null;
            Comment = null;
            Curlybraces = null;
            Digits = null;
            FilePath = null;
            GGenObject = null;
            Keywords = null;
            Keywords2 = null;
            MethodCall = null;
            Parameter = null;
            Punctuation = null;
            String = null;
            LstItemNameForeBrush = null;
            this.KorStringMarkSymbol = null;
            this.KorName = null;
            this.KorColon = null;
            KorStrIndex = null;
            KorStrValue = null;
            KorStrAngleBrackets = null;
        }
    }
}