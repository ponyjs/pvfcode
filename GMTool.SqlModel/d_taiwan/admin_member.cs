using System;
using System.Linq;
using System.Text;
using SqlSugar;

namespace GMTool.SqlModel.d_taiwan
{
    ///<summary>
    ///
    ///</summary>
    [SugarTable("admin_member")]
    public partial class admin_member
    {
        public admin_member()
        {
        }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int no { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        public string user_id { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        public string password { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:True
        /// </summary>
        public string email { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:True
        /// </summary>
        public string phone { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:True
        /// </summary>
        public string msn { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:True
        /// </summary>
        public string comment { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:True
        /// </summary>
        public int? reg_date { get; set; }

        /// <summary>
        /// Desc:
        /// Default:0
        /// Nullable:True
        /// </summary>
        public string confirm { get; set; }

        /// <summary>
        /// Desc:
        /// Default:
        /// Nullable:False
        /// </summary>
        public string level { get; set; }

        /// <summary>
        /// Desc:
        /// Default:_
        /// Nullable:False
        /// </summary>
        public string level_group1 { get; set; }

        /// <summary>
        /// Desc:
        /// Default:_
        /// Nullable:False
        /// </summary>
        public string level_group2 { get; set; }

        /// <summary>
        /// Desc:
        /// Default:_
        /// Nullable:False
        /// </summary>
        public string level_group3 { get; set; }

        /// <summary>
        /// Desc:
        /// Default:_
        /// Nullable:False
        /// </summary>
        public string level_group4 { get; set; }

        /// <summary>
        /// Desc:
        /// Default:_
        /// Nullable:False
        /// </summary>
        public string level_group5 { get; set; }

        /// <summary>
        /// Desc:
        /// Default:_
        /// Nullable:False
        /// </summary>
        public string level_group6 { get; set; }
    }
}