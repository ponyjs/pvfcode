using SqlSugar.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utools;

namespace GMTool.Dot
{
    public class CharacInfoDto : ICloneable
    {
        //public Image Img
        //{
        //    get
        //    {
        //        return Res.GetCharacJobImg(this.job, CharacIslLogin);
        //    }
        //}

        public bool CharacOnLine
        {
            get; set;
        }

        public int UID { get; set; }

        public int charac_no { get; set; }

        public string CharName { get; set; }

        public string charac_name
        {
            // get { return turnlatin1string(CharName); }
            get
            {
                return Utools.CodingHelper.Latin1ToGbkNew(CharName);
            }
            set { CharName = value; }
        }

        //public string charac_name { get; set; }
        public int lev { get; set; }

        public int job { get; set; }
        public int grow_type { get; set; }
        public bool delete_flag { get; set; }

        public string JobTypeStr
        {
            get
            {
                if (delete_flag)
                {
                    return "角色已删除";
                }
                else
                {
                    return DnfHelper.GetCharGrowType(this.job, this.grow_type);
                }
            }
        }

        public string accountname { get; set; }

        /// <summary>
        /// 账户是否在线
        /// </summary>
        public bool UserOnLine { get; set; }

        public DateTime last_play_time { get; set; }

        public object Clone()
        {
            return this.MemberwiseClone();
        }
    }
}