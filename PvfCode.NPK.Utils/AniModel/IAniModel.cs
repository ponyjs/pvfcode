using DevExpress.Mvvm;
using PvfCode.NPK.Utils.AniModel;
using PvfCode.NPK.Utils.AniModel.Enums;
using PvfCode.NPK.Utils.Lib;
using PvfCode.NPK.Utils.Models;
using System.ComponentModel;
using System.Text;
using System.Windows.Media;

namespace PvfCode
{
    public class AniFile : ViewModelBase
    {
        public AniFile()
        {
            Items = new List<FRAMEModel>();
        }

        /// <summary>
        ///     [FRAME MAX] 最大帧数
        /// </summary>
        public int Count
        {
            get
            {
                return Items.Count;
            }
        }

        /// <summary>
        /// 帧列表
        /// </summary>
        public List<FRAMEModel> Items
        {
            get
            {
                return GetProperty(() => Items);
            }
            set
            {
                SetProperty(() => Items, value);
                this.RaisePropertyChanged(nameof(Count));
            }
        }

        #region 全局属性

        /// <summary>
        /// 循环 value byte
        /// </summary>
        public bool LOOP { get; set; }

        /// <summary>
        /// 开启阴影 Value:byte
        /// </summary>
        public bool SHADOW { get; set; }

        /// <summary>
        /// 单色效果 [COORD] value:int16
        /// </summary>
        public short? COORD { get; set; }

        /// <summary>
        ///  [OPERATION] value:int16
        /// </summary>
        public ushort? OPERATION { get; set; }

        public SPECTRUM? SPECTRUM { get; set; }

        #endregion 全局属性

        public override string ToString()
        {
            StringBuilder bui = new StringBuilder("#PVF_File\r\n\r\n");

            #region 全局属性

            if (LOOP)
            {
                bui.AppendLine($"[LOOP]\r\n\t1");
            }
            if (SHADOW)
            {
                bui.AppendLine($"[SHADOW]\r\n\t1");
            }
            if (COORD != null)
            {
                bui.AppendLine($"[COORD]\r\n\t{this.COORD}");
            }
            if (this.OPERATION != null)
            {
                bui.AppendLine($"[OPERATION]\r\n\t{this.OPERATION}");
            }
            if (this.SPECTRUM != null)
            {
                bui.AppendLine($"[SPECTRUM]\r\n\t{SPECTRUM.SPECTRUM_}");
                bui.AppendLine($"[SPECTRUM TERM]\t{SPECTRUM.SPECTRUM_TERM}");
                bui.AppendLine($"[SPECTRUM LIFE TIME]\t{SPECTRUM.SPECTRUM_LIFE_TIME}");
                bui.AppendLine($"[SPECTRUM COLOR]\t{SPECTRUM.SPECTRUM_COLOR.ToString()}");
                bui.AppendLine($"[SPECTRUM COLOR]\t{SPECTRUM.SPECTRUM_COLOR.ToString()}");
                bui.AppendLine($"\t{SPECTRUM.SPECTRUM_EFFECT}");
            }

            #endregion 全局属性

            bui.AppendLine($"[FRAME MAX]\r\n\t{this.Count}\r\n");
            foreach (var item in this.Items)
            {
                bui.AppendLine(item.ToString());
            }
            bui.AppendLine($"");
            return bui.ToString();
        }
    }
}