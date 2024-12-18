using SqlSugar;
using Utools;

namespace PvfCodeApi.Models
{
    [SugarTable("accounts", "账户表")]
    public class Accounts
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "Uid")]
        public int Uid { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }

        private string _NickName;

        [SugarColumn(IsNullable = true)]
        public string NickName
        {
            get
            {
                if (string.IsNullOrEmpty(_NickName))
                {
                    return UserName.Mask();
                }

                return _NickName;
            }

            set { _NickName = value; }
        }

        /// <summary>
        /// 头像
        /// </summary>
        [SugarColumn(IsNullable = true)]
        public string Picture { get; set; }

        public int InfoId { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime Create { get; set; }

        [SugarColumn(ColumnDataType = "tinyint(1)")]
        public bool IsAdmin { get; set; }

        public long Phone { get; set; }
    }
}