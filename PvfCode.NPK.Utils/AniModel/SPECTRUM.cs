using PvfCode.NPK.Utils.AniModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.NPK.Utils.AniModel
{
    /// <summary>
    /// 光谱
    /// </summary>
    public class SPECTRUM
    {
        public SPECTRUM()
        {
        }

        /// <summary>
        /// [SPECTRUM] Value:byte
        /// </summary>
        public byte SPECTRUM_ { get; set; }

        /// <summary>
        /// [SPECTRUM TERM] Value:int32
        /// </summary>
        public Int32 SPECTRUM_TERM { get; set; }

        /// <summary>
        /// [SPECTRUM LIFE TIME] Value:int32
        /// </summary>

        public Int32 SPECTRUM_LIFE_TIME { get; set; }

        /// <summary>
        /// [SPECTRUM COLOR]
        /// </summary>
        public RGBA? SPECTRUM_COLOR { get; set; }

        /// <summary>
        /// [SPECTRUM EFFECT] Value:int16
        /// </summary>
        public Effect_Item SPECTRUM_EFFECT { get; set; }

        public override string ToString()
        {
            return $"[SPECTRUM]\r\n\t{SPECTRUM_}\r\n\t[SPECTRUM TERM]\r\n\t\t{SPECTRUM_TERM}\r\n\t[SPECTRUM LIFE TIME]\r\n\t\t{SPECTRUM_LIFE_TIME}\r\n\t[SPECTRUM COLOR]\r\n\t\t{SPECTRUM_COLOR.ToString()}\r\n\t[SPECTRUM EFFECT]\r\n\t\t`{SPECTRUM_EFFECT}`";
        }
    }
}