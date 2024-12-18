using PvfCode.Dot;
using PvfCode.Models.Pvf.Enums;
using PvfCode.ViewModels.VsCodeEditorViewModels.Enums;
using SevenZip;
using System.Text;

namespace PvfCode.ViewModels.Diff
{
    public class DiffSource : ModelBase
    {
        public DiffSource(PvfGroup pvf, string filePath)
        {
            this.Pvf = pvf;
            this.FilePath = filePath;
            this.Is7z = false;
        }

        public DiffSource(string filePath)
        {
            this.FilePath = filePath;
            this.Is7z = false;
        }

        public DiffSource(string filePath, string filePath7z)
        {
            this.FilePath = filePath;
            this.Is7z = true;
            this.FilePath7z = filePath7z;
        }

        public PvfGroup Pvf { get; set; }

        private string _FilePath;

        public string FilePath
        {
            get { return _FilePath; }
            set { _FilePath = value; this.DoNotify(nameof(FilePath)); }
        }

        public string FilePath7z { get; set; }

        /// <summary>
        /// 是否为7Z压缩包
        /// </summary>
        public bool Is7z { get; set; }

        public PvfFileType FileType
        {
            get
            {
                return AppSetting.Instance.PvfConfig.GetPvfFileType(System.IO.Path.GetExtension(this.FilePath));
            }
        }

        public ResultData<string> GetFileText(EncodingType encodingType)
        {
            ResultData<string> re = new ResultData<string>();
            if (Pvf != null)
            {
                //从PVF获取
                if (Pvf.FileAny(this.FilePath))
                {
                    re.Data = Pvf.GetFileText(FilePath, encodingType);
                }
                else
                {
                    re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExist"), FilePath);//文件不存在
                }
            }
            else
            {
                var encoding = Encoding.GetEncoding((int)encodingType);
                if (Is7z)
                {
                    var status = SevenZipHelper.Get7zipFileBytes(FilePath7z, FilePath);
                    if (status.IsError)
                    {
                        re.Msg = status.Msg;
                        return re;
                    }
                    var bytes = status.Data;
                    if (bytes != null && bytes.Length > 0)
                    {
                        re.Data = encoding.GetString(bytes).TrimEnd(new char[1]);
                    }
                    else
                    {
                        re.Data = "";
                    }
                }
                else
                {
                    if (System.IO.File.Exists(this.FilePath))
                    {
                        re.Data = System.IO.File.ReadAllText(this.FilePath, encoding);
                    }
                    else
                    {
                        re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_FileNotExist"), FilePath);//文件不存在
                    }
                }
            }
            return re;
        }

        /// <summary>
        /// 获取VS编辑器语言类型
        /// </summary>
        /// <returns></returns>
        public LanguageType GetLanguageType()
        {
            if (FileType == PvfFileType.kor)
            {
                return LanguageType.Kor;
            }
            else if (FileType == PvfFileType.nut)
            {
                return LanguageType.Squirrel;
            }
            else
            {
                return LanguageType.ScriptLanguage;
            }
        }

        private bool IsDisk
        {
            get
            {
                return this.Pvf == null;
            }
        }

        public ResultData SaveFileText(string newText)
        {
            ResultData re = new ResultData();
            try
            {
                if (this.Is7z)
                {
                    re.Msg = AppSetting.Instance.GetIlogger()?.GetStr("mess_7zNotSupport");//7Z暂不支持
                    return re;
                }
                if (IsDisk)
                {
                    System.IO.File.WriteAllText(this.FilePath, newText, encoding: Encoding.UTF8);
                }
                else
                {
                    Pvf.SaveFileText(this.FilePath, newText);
                }
            }
            catch (System.Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }
    }
}