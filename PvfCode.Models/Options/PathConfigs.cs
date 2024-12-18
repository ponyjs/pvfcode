using DevExpress.Mvvm;
using Newtonsoft.Json;
using Swordfish.NET.Collections;
using System.Windows.Input;

namespace PvfCode
{
    [JsonObject(MemberSerialization.OptOut)]
    public class PathConfigs : ModelBase
    {
        private ConcurrentObservableDictionary<string, DateTime> _PvfOpenLog;

        /// <summary>
        /// PVF打开记录
        /// </summary>
        public ConcurrentObservableDictionary<string, DateTime> PvfOpenLog
        {
            get
            {
                if (_PvfOpenLog == null)
                {
                    _PvfOpenLog = new();
                }
                return _PvfOpenLog;
            }
            set { _PvfOpenLog = value; this.DoNotify(nameof(PvfOpenLog)); }
        }

        public void AddPvfOpenLog(string filePath)
        {
            if (PvfOpenLog.ContainsKey(filePath))
            {
                PvfOpenLog.Remove(filePath);
            }
            PvfOpenLog.Add(filePath, DateTime.Now);
            if (PvfOpenLog.Count > 20)
            {
                PvfOpenLog.Remove(PvfOpenLog.Keys[0]);
            }
        }

        /// <summary>
        /// 清空PVF打开记录
        /// </summary>
        public void ClearPvfOpenLog()
        {
            PvfOpenLog = null;
        }

        private ICommand _ClearPvfOpenLogcCommand;

        [JsonIgnore]
        public ICommand ClearPvfOpenLogcCommand
        {
            get
            {
                if (_ClearPvfOpenLogcCommand == null)
                {
                    _ClearPvfOpenLogcCommand = new DelegateCommand(ClearPvfOpenLog);
                }
                return _ClearPvfOpenLogcCommand;
            }
        }
    }
}