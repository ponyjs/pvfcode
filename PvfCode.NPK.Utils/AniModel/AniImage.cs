using PvfCode.NPK.Utils.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode
{
    /// <summary>
    /// ani 贴图数据
    /// </summary>
    public class AniImage
    {
        /// <summary>
        /// 贴图路径
        /// </summary>
        public string Img { get; set; }

        /// <summary>
        /// 贴图索引
        /// </summary>
        public int Index { get; set; }

        public AniImage(string img, ushort index)
        {
            this.Img = img;
            this.Index = index;
        }

        /// <summary>
        /// img的完整路径
        /// </summary>
        public string ImgFullPath
        {
            get
            {
                if (string.IsNullOrEmpty(Img))
                {
                    return string.Empty;
                }

                var normalizedPath = Img
                    .Replace('\\', '/')
                    .ToLowerInvariant()
                    .Replace("%04d", "0001")
                    .Replace("%02d%02", "0001")
                    .Replace("%02d%02d", "0001");

                return $"sprite/{normalizedPath}";
            }
        }
     
     
        public override string ToString()
        {
            return $"{Index} {Img}";
        }

        public string GetStringData()
        {
            return $"\t[IMAGE]\r\n\t\t{Img}\r\n\t\t{Index}";
        }

        /// <summary>
        /// NPK的 IMG贴图
        /// </summary>
        public ImgFile? ImgFile { get; set; }
    }
}
