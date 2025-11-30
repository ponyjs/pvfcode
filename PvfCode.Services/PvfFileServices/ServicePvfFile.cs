using PvfCode.Models.Pvf;
using PvfCode.Services.PvfParsingNew;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Services.PvfFileServices
{
    public class ServicePvfFile
    {
        private readonly PvfFile File;
        private readonly PvfGroup Pvf;
        private Dictionary<ScriptType, PvfFileSection> DIC;

        public ServicePvfFile(PvfGroup pvf, PvfFile file)
        {
            this.Pvf = pvf; this.File = file;
            if (file.Data == null || file.DataLen < 7) return;
            List<ScriptItem> items = new List<ScriptItem>();
            for (var index = AppSetting.Instance.PvfConfig.DefaultcodeOffset; index < file.DataLen - 4; index += 5)
            {
                var type = file.Data[index];

                if (type < 2 || type > 10)
                    // MainPresenter.Instance.View.DockErrorList.
                    //     AddError(_file.FileName, $"未能识别的类型值：{type}数据参考：{data}::`{GetStringItem(data)}`", "");
                    continue;
                var item = new ScriptItem
                {
                    Type = (ScriptType)type,
                    Data = BitConverter.ToInt32(file.Data, index + 1)
                };
                items.Add(item);
            }

            foreach (var item in items)
            {
            }
        }
    }

    public class PvfFileSection : PvfFileSectionBase
    {
        public string SectionName { get; set; }

        public bool HasEnding { get; set; }

        public Dictionary<ScriptType, PvfFileSection> Items { get; set; }
    }

    public class PvfFileSectionBase
    {
        public int Data { get; set; }
    }
}