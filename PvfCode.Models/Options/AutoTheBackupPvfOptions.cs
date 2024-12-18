using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using Microsoft.WindowsAPICodePack.Dialogs;
using Newtonsoft.Json;
using PvfCode.Models.Pvf;

namespace PvfCode
{
    /// <summary>
    /// 自动备份PVF选项
    /// </summary>
    [JsonObject(MemberSerialization.OptOut)]
    public class AutoTheBackupPvfOptions : ViewModelBase
    {
        private bool? _AutoTheBackupPvfIsOpen;

        /// <summary>
        /// 启用自动备份PVF
        /// </summary>
        public bool AutoTheBackupPvfIsOpen
        {
            get
            {
                if (_AutoTheBackupPvfIsOpen == null)
                {
                    _AutoTheBackupPvfIsOpen = true;
                }
                return _AutoTheBackupPvfIsOpen.Value;
            }
            set { _AutoTheBackupPvfIsOpen = value; this.RaisePropertyChanged(nameof(AutoTheBackupPvfIsOpen)); }
        }

        private int? _SleepTimeMinutes;

        /// <summary>
        /// 每几分钟备份一次
        /// </summary>
        public int SleepTimeMinutes
        {
            get
            {
                if (_SleepTimeMinutes == null)
                {
                    _SleepTimeMinutes = 5;
                }
                if (_SleepTimeMinutes <= 0)
                {
                    _SleepTimeMinutes = 1;
                }

                return _SleepTimeMinutes.Value;
            }
            set { _SleepTimeMinutes = value; this.RaisePropertyChanged(nameof(SleepTimeMinutes)); }
        }

        private int _BackupPvfMaxCount;

        /// <summary>
        /// 最多备份几个PVF 如果设定2 备份时则优先覆盖旧的PVF
        /// </summary>
        public int BackupPvfMaxCount
        {
            get
            {
                if (_BackupPvfMaxCount <= 0)
                {
                    _BackupPvfMaxCount = 1;
                }
                return _BackupPvfMaxCount;
            }
            set { _BackupPvfMaxCount = value; this.RaisePropertyChanged(nameof(BackupPvfMaxCount)); }
        }

        private bool _BackupSuccessLog;

        /// <summary>
        /// 备份成功后输出提示
        /// </summary>
        public bool BackupSuccessLog
        {
            get { return _BackupSuccessLog; }
            set { _BackupSuccessLog = value; this.RaisePropertyChanged(nameof(BackupSuccessLog)); }
        }

        private string _BackupPath;

        /// <summary>
        /// 备份路径
        /// </summary>
        public string BackupPath
        {
            get
            {
                if (string.IsNullOrEmpty(_BackupPath))
                {
                    _BackupPath = Path.Combine(AppSetting.AppBasePath, "BackupPvf");
                }
                if (!System.IO.Directory.Exists(_BackupPath))
                {
                    Utools.FileHelper.CheckDir(_BackupPath);
                }
                if (!System.IO.Directory.Exists(_BackupPath))
                {
                    _BackupPath = Path.Combine(AppSetting.AppBasePath, "BackupPvf");
                    Utools.FileHelper.CheckDir(_BackupPath);
                }

                return _BackupPath;
            }
            set { _BackupPath = value; this.RaisePropertyChanged(nameof(BackupPath)); }
        }

        /// <summary>
        /// 在当前打开的PVF所在目录下进行备份
        /// </summary>
        public BackUpPvfModel BackUpPvfModel
        {
            get { return GetProperty(() => BackUpPvfModel); }
            set { SetProperty(() => BackUpPvfModel, value); this.RaisePropertyChanged(nameof(ShowBackUpDirName)); }
        }

        private string _BackUpDirName;

        /// <summary>
        /// 在当前打开的PVF所在目录下进行备份时的文件夹名称
        /// </summary>
        public string BackUpDirName
        {
            get
            {
                if (string.IsNullOrEmpty(_BackUpDirName))
                {
                    _BackUpDirName = "pvfUtility_BackUpPvf";
                }
                return _BackUpDirName;
            }
            set
            {
                _BackUpDirName = value;
                this.RaisePropertyChanged(nameof(BackUpDirName));
            }
        }

        public string CreateFilePath(PvfPack pack)
        {
            return System.IO.Path.Combine(GetBackUpPath(pack), $"script_{Utools.TimeHelper.ToLogTime(DateTime.Now)}.pvf");
        }

        public string GetBackUpPath(PvfPack pack)
        {
            string path;
            if (AppSetting.Instance.PvfConfig.AutoTheBackupPvfConfig.BackUpPvfModel == BackUpPvfModel.在当前打开的PVF所在目录下进行备份)
            {

                path = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(pack.PvfPackFilePath), AppSetting.Instance.PvfConfig.AutoTheBackupPvfConfig.BackUpDirName);
            }
            else
            {
                path = AppSetting.Instance.PvfConfig.AutoTheBackupPvfConfig.BackupPath;
            }
            if (!System.IO.Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            return path;
        }

        /// <summary>
        /// 在UI设置界面显示备份路径
        /// </summary>
        public bool ShowBackUpDirName
        {
            get { return BackUpPvfModel == BackUpPvfModel.在当前打开的PVF所在目录下进行备份; }
        }

        [Command]
        public void OpenBackupPath()
        {
            try
            {
                Utools.FileHelper.OpenFolderAndSelectFile(this.BackupPath);
            }
            catch (Exception ex)
            {
                AppSetting.Instance.GetIlogger()?.ShowMsg(ex.Message, true);
            }
        }

        [Command]
        public void OnSelectBackupPath()
        {
            CommonOpenFileDialog dialog = new CommonOpenFileDialog()
            {
                IsFolderPicker = true,
                Title = AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectPvfPath")
            };

            var openResult = dialog.ShowDialog();
            if (openResult == CommonFileDialogResult.Ok)
            {
                BackupPath = dialog.FileName;
            }
        }
    }

    public enum BackUpPvfModel
    {
        在当前打开的PVF所在目录下进行备份,
        固定目录进行备份
    }
}