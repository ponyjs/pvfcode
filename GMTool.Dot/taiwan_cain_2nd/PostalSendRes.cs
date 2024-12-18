using GMTool.SqlModel.Enums;
using GMTool.SqlModel.taiwan_cain_2nd;
using Newtonsoft.Json;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace GMTool.Dot.taiwan_cain_2nd
{
    [JsonObject(MemberSerialization.OptOut)]
    [SugarTable("taiwan_cain_2nd.postal")]
    public class PostalSendRes : Postal
    {
        public PostalSendRes()
        {
            PostalType = PostalType.普通邮件;
            amplify_option = Amplify_optionStyle.无红字;
        }

        /// <summary>
        ///
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int postal_id { get; set; }

        /// <summary>
        /// 最上级
        /// </summary>
        // [SugarColumn(IsIgnore = !_beset)]//Orm不处理该列
        [SugarColumn(IsIgnore = true)]//Orm不处理该列
        public bool Best
        {
            get { return GetProperty(() => Best); }
            set { SetProperty(() => Best, value); }
        }

        [SugarColumn(IsIgnore = true)]//Orm不处理该列
        public PostalType PostalType
        {
            get { return GetProperty(() => PostalType); }
            set { SetProperty(() => PostalType, value); }
        }

        [SugarColumn(IsIgnore = true)]//Orm不处理该列
        public string SendText
        {
            get { return GetProperty(() => SendText); }
            set { SetProperty(() => SendText, value); }
        }

        [SugarColumn(IsIgnore = true)]//Orm不处理该列
        public string SendTite
        {
            get { return GetProperty(() => SendTite); }
            set { SetProperty(() => SendTite, value); }
        }

        /// <summary>
        /// 设置最上级
        /// </summary>
        public void SetBest()
        {
            if (Best)
            {
                this.add_info = 1013038648;
            }
        }

        public void Set_avata_flag()
        {
            avata_flag = true;
        }

        /// <summary>
        /// 克隆
        /// </summary>
        /// <returns></returns>
        public PostalSendRes Clone()
        {
            // New一个新的对象并赋值返回
            return new PostalSendRes()
            {
                Best = this.Best,
                PostalType = this.PostalType,
                SendText = this.SendText,
                SendTite = this.SendTite,
                amplify_option = this.amplify_option,
                avata_flag = this.avata_flag,
                creature_flag = this.creature_flag,
                postal_id = this.postal_id,
                seal_flag = this.seal_flag,
                add_info = this.add_info,
                item_id = this.item_id,
                receive_charac_no = this.receive_charac_no,
                amplify_value = this.amplify_value,
                delete_flag = this.delete_flag,
                endurance = this.endurance,
                gold = this.gold,
                hidden_option = this.hidden_option,
                IsEqu = this.IsEqu,
                
                occ_time = this.occ_time,
                Parameter = this.Parameter,
                postal = this.postal,
                receive_time = this.receive_time,
                send_charac_name = this.send_charac_name,
                send_charac_no = this.send_charac_no,
                seperate_upgrade = this.seperate_upgrade,
                upgrade = this.upgrade,
                ItemName = this.ItemName,
                 
            };
        }

        [SugarColumn(IsIgnore = true)]//Orm不处理该列
        public bool? IsEqu { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string ItemName { get; set; }

        public void Init()
        {
            switch (this.PostalType)
            {
                case PostalType.普通邮件:
                    if (IsEqu != null)
                    {
                        if (IsEqu.Value)
                        {
                            this.SetBest();
                        }
                    }
                    else
                    {
                        this.SetBest();
                    }
                    break;

                case PostalType.时装邮件:
                    this.avata_flag = true;
                    break;

                case PostalType.宠物:
                    this.creature_flag = true;

                    if (IsEqu != null)
                    {
                        if (IsEqu.Value)
                        {
                            this.SetBest();
                        }
                    }
                    else
                    {
                        this.SetBest();
                    }
                    break;

                case PostalType.宠物蛋:
                    this.seal_flag = true;
                    this.creature_flag = true;
                    break;
            }
        }

        public string GetSendLog(string characName)
        {
            return $"为：'{characName}' 发送：'{this.PostalType}' {this.ItemName}<{this.item_id}> 成功";
        }
    }
}