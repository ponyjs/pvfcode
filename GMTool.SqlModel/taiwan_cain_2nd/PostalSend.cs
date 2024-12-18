using DevExpress.Mvvm;
using GMTool.SqlModel.Enums;
using Newtonsoft.Json;
using SqlSugar;

namespace GMTool.SqlModel.taiwan_cain_2nd
{
    /// <summary>
    /// DNF邮件发送表
    /// </summary>
    [SugarTable("taiwan_cain_2nd.postal")]
    [Serializable]
    public class PostalSend : Postal, ICloneable
    {
        public PostalSend()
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
        public bool Best { get; set; }

        [SugarColumn(IsIgnore = true)]//Orm不处理该列
        public PostalType PostalType { get; set; }

        //internal List<CharacAllData> CharList;

        /// <summary>
        /// 发送单个邮件 多个角色
        /// </summary>
        /// <param name="db"></param>
        /// <param name="characID"></param>
        /// <returns></returns>
        internal async Task<bool> SendPostal(SqlSugarClient db, bool isEcho = true, bool isSetName = true)
        {
            //if (isSetName)
            //{
            //    db.Ado.ExecuteCommand("set names latin1;");
            //}
            //foreach (CharacAllData characID in CharList)
            //{
            //    this.occ_time = DateTime.Now;

            //    this.receive_charac_no = characID.charac_no;
            //    var exTime = DateTime.Now.AddDays(9999);
            //    switch (this.PostalType)
            //    {
            //        case PostalStyle.普通邮件:
            //            SetBest();
            //            break;

            //        case PostalStyle.时装邮件:
            //            this.avata_flag = true;
            //            this.add_info = await db.Insertable(new User_Items
            //            {
            //                charac_no = characID.charac_no,
            //                it_id = this.item_id,
            //                expire_date = exTime,
            //                reg_date = DateTime.Now,
            //                stat = 2,
            //                obtain_from = 1,
            //                hidden_option = (short)hidden_option
            //            }).ExecuteReturnIdentityAsync();
            //            break;

            //        case PostalStyle.宠物:
            //            this.creature_flag = true;
            //            SetBest();
            //            var creID0 = await db.Insertable(new Creature_Items
            //            {
            //                charac_no = characID.charac_no,
            //                creature_type = Creature_ItemsStyle.宠物,
            //                it_id = this.item_id,
            //                reg_date = DateTime.Now,
            //                stat = true,
            //                expire_date = exTime,
            //                delete_date = exTime,
            //                stomach = 100
            //            }).ExecuteReturnIdentityAsync();
            //            if (!this.Best)
            //            {
            //                this.add_info = creID0;
            //            }
            //            break;

            //        case PostalStyle.宠物蛋:
            //            this.seal_flag = true;
            //            this.creature_flag = true;
            //            this.add_info = await db.Insertable(new Creature_Items
            //            {
            //                charac_no = characID.charac_no,
            //                creature_type = Creature_ItemsStyle.宠物蛋,
            //                it_id = this.item_id,
            //                reg_date = DateTime.Now,
            //                stat = true,
            //                expire_date = exTime,
            //                delete_date = exTime
            //            }).ExecuteReturnIdentityAsync();

            //            break;

            //        default:
            //            break;
            //    }
            //    var letterdata = new Letter
            //    {
            //        charac_no = characID.charac_no,
            //        letter_text = this.SendText,
            //        send_charac_name = this.send_charac_name,
            //    };
            //    this.letter_id = await db.Insertable(letterdata).ExecuteReturnIdentityAsync();
            //    bool isOK = await db.Insertable(this).ExecuteCommandAsync() == 1;
            //    if (isEcho)
            //    {
            //        string msg = $"{characID.charac_name} {PostalType} 发送 [{this.ItemName}] ";
            //        msg += isOK ? "成功" : "失败";
            //        AppCore.Echo(msg);
            //    }
            //}
            return true;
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
        public object Clone()
        {
            return this.MemberwiseClone();
        }
    }

    /// <summary>
    /// 批量发送邮件操作类
    /// </summary>

    public class PostalArrHelper
    {
        /// <summary>
        /// 时装数据集合
        /// </summary>
        private List<User_ItemsArray> AvaDatas;

        /// <summary>
        /// 宠物数据集合
        /// </summary>
        private List<Creature_ItemsArray> CreDatas;

        /// <summary>
        /// 邮件文本信息集合
        /// </summary>
        private List<LetterArray> LetterDatas;

        /// <summary>
        /// 邮件集合
        /// </summary>
        public List<PostalSend> PostalDatas;

        ///// <summary>
        ///// 角色集合
        ///// </summary>
        //internal List<Models.UI.CharacAllData> CharDatas;

        /// <summary>
        /// 要发送的邮件数据
        /// </summary>
        private List<PostalSend> SendPostalDatas;

        /// <summary>
        /// 邮件发送标题
        /// </summary>
        internal string SendName
        {
            get; set;
        }

        /// <summary>
        /// 邮件发送内容
        /// </summary>
        internal string SendText
        {
            set; get;
        }

        internal SqlSugar.SqlSugarClient DB;

        private async Task<int> GetLetterIdMax()
        {
            int max = await DB.Queryable<Letter>().MaxAsync<int>(it => it.letter_id) + 1;
            Random rand = new Random(Guid.NewGuid().GetHashCode());
            var value = rand.Next(2, 100);
            int value2 = rand.Next(99, 9999);
            return max + value * 1000 + value2;
        }

        private async Task<int> GetCreMaxId()
        {
            int max = await DB.Queryable<Creature_Items>().MaxAsync<int>(it => it.ui_id) + 1;
            Random rand = new Random(Guid.NewGuid().GetHashCode());
            var value = rand.Next(2, 100);
            int value2 = rand.Next(99, 9999);
            return max + value * 1000 + value2;
        }

        private async Task<int> GetAvaMaxId()
        {
            int max = await DB.Queryable<User_Items>().MaxAsync<int>(it => it.ui_id) + 1;
            Random rand = new Random(Guid.NewGuid().GetHashCode());
            var value = rand.Next(2, 100);
            int value2 = rand.Next(99, 9999);
            return max + value * 1000 + value2;
        }

        public async Task<int> Send()
        {
            return 0;
            //var db = AppCore.NowSql.Db(Database.taiwan_cain_2nd);

            //this.DB = db;
            //int letterMax = await GetLetterIdMax();
            //int creMax = await GetCreMaxId();
            //int avaMax = await GetAvaMaxId();

            //AvaDatas = new List<User_ItemsArray>();
            //CreDatas = new List<Creature_ItemsArray>();
            //LetterDatas = new List<LetterArray>();
            //SendPostalDatas = new List<PostalSend>();
            //DateTime nowTime = DateTime.Now;
            //var exTime = DateTime.Now.AddDays(9999);
            //foreach (CharacAllData charData in CharDatas)
            //{
            //    foreach (var postal in PostalDatas)
            //    {
            //        postal.receive_charac_no = charData.charac_no;

            //        postal.occ_time = nowTime;

            //        postal.send_charac_name = this.SendName;
            //        postal.letter_id = letterMax;
            //        LetterDatas.Add(new LetterArray
            //        {
            //            charac_no = charData.charac_no,
            //            send_charac_name = this.SendName,
            //            letter_text = this.SendText,
            //            letter_id = letterMax
            //        });
            //        switch (postal.PostalType)
            //        {
            //            case PostalStyle.普通邮件:
            //                postal.SetBest();
            //                break;

            //            case PostalStyle.时装邮件:
            //                postal.Set_avata_flag();
            //                AvaDatas.Add(new User_ItemsArray
            //                {
            //                    charac_no = charData.charac_no,
            //                    it_id = postal.item_id,
            //                    expire_date = exTime,
            //                    reg_date = DateTime.Now,
            //                    stat = 2,
            //                    obtain_from = 1,
            //                    ui_id = avaMax
            //                });
            //                postal.add_info = avaMax;
            //                avaMax++;
            //                break;

            //            case PostalStyle.宠物:
            //                postal.creature_flag = true;
            //                postal.SetBest();
            //                CreDatas.Add(new Creature_ItemsArray
            //                {
            //                    charac_no = charData.charac_no,
            //                    creature_type = Creature_ItemsStyle.宠物,
            //                    it_id = postal.item_id,
            //                    reg_date = DateTime.Now,
            //                    stat = true,
            //                    expire_date = exTime,
            //                    delete_date = exTime,
            //                    stomach = 100,
            //                    ui_id = creMax
            //                });
            //                if (!postal.Best)
            //                {
            //                    postal.add_info = creMax;
            //                    Console.WriteLine("CreMax:" + creMax);
            //                }
            //                creMax++;
            //                break;

            //            case PostalStyle.宠物蛋:

            //                postal.seal_flag = true;
            //                postal.creature_flag = true;
            //                CreDatas.Add(new Creature_ItemsArray
            //                {
            //                    charac_no = charData.charac_no,
            //                    creature_type = Creature_ItemsStyle.宠物蛋,
            //                    it_id = postal.item_id,
            //                    reg_date = DateTime.Now,
            //                    stat = true,
            //                    expire_date = exTime,
            //                    delete_date = exTime,
            //                    ui_id = creMax
            //                });

            //                postal.add_info = creMax;
            //                creMax++;
            //                break;
            //        }

            //        SendPostalDatas.Add(postal.Clone() as PostalSend);
            //        letterMax++;
            //    }
            //}
            //if (LetterDatas.Count == 1)//如果发送数量只有一个 就需要先set names
            //{
            //    await db.Ado.ExecuteCommandAsync("set names latin1");
            //}
            //else
            //{
            //    StrHelper.CodeSql(db);
            //}

            //await db.Insertable(LetterDatas).ExecuteCommandAsync();

            //if (CreDatas.Count > 0)
            //{
            //    await db.Insertable(CreDatas).ExecuteCommandAsync();
            //}
            //if (AvaDatas.Count > 0)
            //{
            //    await db.Insertable(AvaDatas).ExecuteCommandAsync();
            //}
            //foreach (var item in SendPostalDatas)
            //{
            //    Console.WriteLine($"Cid:{item.receive_charac_no}:" + item.item_id);
            //}
            //return await db.Insertable(SendPostalDatas).ExecuteCommandAsync();
        }
    }

    /// <summary>
    /// 邮件储存表 仅用于储存 不用于发送
    /// </summary>

    public class PostalSaveData : Postal
    {
        /// <summary>
        /// 储存邮件内容时的ID 发送邮件时应不处理
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Pid { get; set; }

        /// <summary>
        /// 最上级
        /// </summary>
        public bool Best { get; set; }

        public PostalType PostalType { get; set; }
    }

    /// <summary>
    /// 邮件键表 不包含特殊字段 以及自增ID
    /// </summary>
    [JsonObject(MemberSerialization.OptOut)]
    [Serializable]
    public class Postal : ViewModelBase
    {
        /// <summary>
        /// 发送时间 自动设置 无须赋值
        /// </summary>
        [SugarColumn(InsertServerTime = true)]
        public DateTime occ_time { get; set; }

        /// <summary>
        /// 发送者ID
        /// </summary>
        public int send_charac_no { get; set; }

        /// <summary>
        /// 发件人角色名
        /// </summary>
        [SqlSugar.SugarColumn(IsNullable = true)]
        public string send_charac_name
        {
            get { return GetProperty(() => send_charac_name); }
            set { SetProperty(() => send_charac_name, value); }
        }

        /// <summary>
        /// 接收CID
        /// </summary>
        public int receive_charac_no { get; set; }

        /// <summary>
        /// 物品ID
        /// </summary>
        public int item_id
        {
            get { return GetProperty(() => item_id); }
            set { SetProperty(() => item_id, value); }
        }

        //[SugarColumn(IsIgnore = true)]//Orm不处理该列
        //public string ItemName
        //{
        //    get
        //    {
        //        return AppCore.GMToolGameData.GetItemName(this.item_id);
        //    }
        //}

        /// <summary>
        /// 物品数量
        /// </summary>
        public int add_info
        {
            get { return GetProperty(() => add_info); }
            set { SetProperty(() => add_info, value); }
        }

        /// <summary>
        /// 耐久
        /// </summary>
        public int endurance
        {
            get { return GetProperty(() => endurance); }
            set { SetProperty(() => endurance, value); }
        }

        /// <summary>
        /// 强化
        /// </summary>
        public int upgrade
        {
            get { return GetProperty(() => upgrade); }
            set { SetProperty(() => upgrade, value); }
        }

        /// <summary>
        /// 红字类型
        /// </summary>
        public Amplify_optionStyle amplify_option
        {
            get
            {
                return GetProperty(() => amplify_option);
            }
            set
            {
                SetProperty(() => amplify_option, value);
                if (amplify_option == Amplify_optionStyle.无红字)
                {
                    amplify_value = 0;
                }
            }
        }

        /// <summary>
        /// 红字数值
        /// </summary>
        public int amplify_value
        {
            get { return GetProperty(() => amplify_value); }
            set { SetProperty(() => amplify_value, value); }
        }

        /// <summary>
        /// 金币
        /// </summary>
        public int gold
        {
            get { return GetProperty(() => gold); }
            set { SetProperty(() => gold, value); }
        }

        /// <summary>
        /// 接收时间
        /// </summary>
        public DateTime receive_time { get; set; }

        /// <summary>
        /// 是否领取
        /// </summary>
        public bool delete_flag { get; set; }

        /// <summary>
        /// 是否为时装邮件
        /// </summary>
        public bool avata_flag
        {
            get { return GetProperty(() => avata_flag); }
            set { SetProperty(() => avata_flag, value); }
        }

        /// <summary>
        /// 取消限制标记 默认值为1
        /// </summary>
        public bool unlimit_flag
        { get { return true; } }

        /// <summary>
        /// 封装标记
        /// </summary>
        public bool seal_flag
        {
            get { return GetProperty(() => seal_flag); }
            set { SetProperty(() => seal_flag, value); }
        }

        /// <summary>
        /// 宠物标记
        /// </summary>
        public bool creature_flag
        {
            get { return GetProperty(() => creature_flag); }
            set { SetProperty(() => creature_flag, value); }
        }

        /// <summary>
        ///
        /// </summary>
        public int postal { get; set; }

        /// <summary>
        ///
        /// </summary>
        public int letter_id { get; set; }

        /// <summary>
        /// 锻造
        /// </summary>
        public int seperate_upgrade
        {
            get { return GetProperty(() => seperate_upgrade); }
            set { SetProperty(() => seperate_upgrade, value); }
        }

        /// <summary>
        /// 时装潜能
        /// </summary>
        [SugarColumn(IsIgnore = true)]//Orm不处理该列
        public Amplify_optionStyle hidden_option
        {
            get { return GetProperty(() => hidden_option); }
            set { SetProperty(() => hidden_option, value); }
        }
    }
}