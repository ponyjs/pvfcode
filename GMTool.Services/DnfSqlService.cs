using GMTool.Dot;
using GMTool.Dot.taiwan_cain_2nd;
using GMTool.SqlModel.d_taiwan;
using GMTool.SqlModel.Enums;
using GMTool.SqlModel.taiwan_cain_2nd;
using PvfCode.Dot;
using SqlSugar;
using System.Text;

namespace GMTool.Services
{
    public class DnfSqlService : Repository<accounts>
    {
        public DnfSqlService(ISqlSugarClient context) : base(context)
        {
        }

        /// <summary>
        /// 发送邮件
        /// </summary>
        /// <param name="characList"></param>
        /// <param name="postalItems"></param>
        /// <returns></returns>
        public async Task<ResultData<string>> SendPostal(IList<CharacInfoDto> characList, IList<PostalSendRes> postalItems, string sendTitle = null, string? sendText = null)
        {
            ResultData<string> result = new ResultData<string>();
            bool isSendLetter = !string.IsNullOrEmpty(sendTitle) || !string.IsNullOrEmpty(sendText);
            var idsStatus = await GetSendPostalId(true, true, isSendLetter);
            if (idsStatus.IsError)
            {
                result.Msg = idsStatus.Msg;
                return result;
            }
            var idsData = idsStatus.Data;
            StringBuilder sendLog = new StringBuilder();

            //整理邮件类型 例如时装 宠物邮件 就先批量插入获得返回的ID随后更新原字段
            List<PostalSendRes> avatarItems = null;//时装邮件
            List<PostalSendRes> petItems = null;//宠物邮件
            List<Task> tasks = new List<Task>();
            tasks.Add(Task.Run(async () =>
            {
                avatarItems = await CreateAvatarPostalModels(characList, postalItems, sendTitle, idsData.AvatarId, sendLog);
            }));
            tasks.Add(Task.Run(async () =>
            {
                petItems = await CreatePetPostalModels(characList, postalItems, sendTitle, idsData.CreateId, sendLog);
            }));

            List<PostalSendRes> defaultItems = new List<PostalSendRes>();
            var defList = postalItems.Where(it => it.PostalType == SqlModel.Enums.PostalType.普通邮件 || it.PostalType == SqlModel.Enums.PostalType.金币).ToList();
            if (defList != null && defList.Count > 0)
            {
                foreach (var charac in characList)
                {
                    foreach (var item in defList)
                    {
                        var po = item.Clone();
                        po.receive_charac_no = charac.charac_no;
                        sendLog.AppendLine(po.GetSendLog(charac.charac_name));
                        defaultItems.Add(po);
                    }
                }
            }

            await Task.WhenAll(tasks);
            if (avatarItems != null)
            {
                defaultItems.AddRange(avatarItems);
            }
            if (petItems != null)
            {
                defaultItems.AddRange(petItems);
            }
            List<LetterArray> letters = new List<LetterArray>();
            if (isSendLetter)
            {
                int letterCurrentId = idsData.LetterId;
                foreach (var item in defaultItems)
                {
                    letterCurrentId++;
                    item.letter_id = letterCurrentId;
                    item.send_charac_name = sendTitle;

                    letters.Add(new LetterArray()
                    {
                        letter_id = letterCurrentId,
                        charac_no = item.receive_charac_no,
                        letter_text = sendTitle,
                        send_charac_name = sendText,
                    });
                }
            }
            else
            {
                defaultItems.ForEach(it => it.send_charac_name = sendTitle);
            }
            List<Task> task2 = new List<Task>();
            if (letters.Count > 0)
            {
                task2.Add
                (
                    Task.Run(async () =>
                    {
                        await idsData.LetterDb.Insertable(letters).ExecuteCommandAsync();
                    })
                );
            }

            task2.Add
            (
                Task.Run(async () =>
                {
                    var sendCount = await this.Db.Insertable(defaultItems).ExecuteCommandAsync();
                    sendLog.AppendLine($"本次共发送邮件：{sendCount}封");
                })
            );
            await Task.WhenAll(task2);
            result.Data = sendLog.ToString();
            return result;
        }

        /// <summary>
        /// 创建时装邮件数据
        /// </summary>
        /// <returns></returns>
        public async Task<List<PostalSendRes>> CreateAvatarPostalModels(IList<CharacInfoDto> characList, IList<PostalSendRes> postalItems, string sendTitle, int currentUiId, StringBuilder sendLog)
        {
            var targetPostal = new List<PostalSendRes>();
            var source = postalItems.Where(it => it.PostalType == PostalType.时装邮件);

            if (source == null || !source.Any())
            {
                return targetPostal;
            }
            List<User_ItemsArray> userItems = new List<User_ItemsArray>();
            var exTime = DateTime.Now.AddDays(9999);
            foreach (var charac in characList)
            {
                foreach (var postal in source)
                {
                    currentUiId++;

                    var po = postal.Clone();
                    po.receive_charac_no = charac.charac_no;
                    po.send_charac_name = sendTitle;
                    po.add_info = currentUiId;
                    targetPostal.Add(po);
                    sendLog.AppendLine(po.GetSendLog(charac.charac_name));
                    userItems.Add(new User_ItemsArray
                    {
                        ui_id = currentUiId,
                        charac_no = charac.charac_no,
                        it_id = postal.item_id,
                        expire_date = exTime,
                        stat = 2,
                        obtain_from = 1,
                        hidden_option = (short)postal.hidden_option
                    });
                }
            }
            using (var db = this.NewDb())
            {
                await db.Insertable(userItems).ExecuteCommandAsync();
            }

            return targetPostal;
        }

        /// <summary>
        /// 创建宠物邮件数据
        /// </summary>
        /// <param name="characList"></param>
        /// <param name="postalItems"></param>
        /// <param name="sendTitle"></param>
        /// <returns></returns>
        public async Task<List<PostalSendRes>> CreatePetPostalModels(IList<CharacInfoDto> characList, IList<PostalSendRes> postalItems, string sendTitle, int creId, StringBuilder sendLog)
        {
            var targetPostal = new List<PostalSendRes>();
            var source = postalItems.Where(it => it.PostalType == PostalType.宠物 || it.PostalType == PostalType.宠物蛋);

            if (source == null || !source.Any())
            {
                return targetPostal;
            }
            List<Creature_ItemsArray> userPets = new();
            var exTime = DateTime.Now.AddDays(9999);
            foreach (var charac in characList)
            {
                foreach (var postal in source)
                {
                    creId++;
                    var po = postal.Clone();
                    po.receive_charac_no = charac.charac_no;
                    po.send_charac_name = sendTitle;
                    if (po.PostalType == PostalType.宠物)
                    {
                        if (po.IsEqu != null && po.IsEqu.Value)
                        {
                            if (po.Best)
                            {
                                po.SetBest();
                            }
                            else
                            {
                                po.add_info = creId;
                            }
                        }
                        else
                        {
                            po.add_info = creId;
                        }
                    }
                    else
                    {
                        po.add_info = creId;
                    }
                    sendLog.AppendLine(po.GetSendLog(charac.charac_name));
                    po.add_info = creId;
                    targetPostal.Add(po);
                    userPets.Add(new Creature_ItemsArray
                    {
                        ui_id = creId,
                        charac_no = charac.charac_no,
                        creature_type = po.PostalType == PostalType.宠物 ? Creature_ItemsStyle.宠物 : Creature_ItemsStyle.宠物蛋,
                        it_id = postal.item_id,
                        stat = true,
                        expire_date = exTime,
                        delete_date = exTime,
                        stomach = 100
                    });
                }
            }
            using (var db = this.NewDb())
            {
                await db.Insertable(userPets).ExecuteCommandAsync();
            }

            return targetPostal;
        }

        /// <summary>
        /// 获取邮件ID
        /// </summary>
        /// <param name="getAvatarId"></param>
        /// <param name="getCreateId"></param>
        /// <returns></returns>
        public async Task<ResultData<PostalIdsData>> GetSendPostalId(bool getAvatarId, bool getCreateId, bool getLetterId)
        {
            ResultData<PostalIdsData> re = new ResultData<PostalIdsData>() { Data = new PostalIdsData() };

            try
            {
                List<Task> tasks = new List<Task>();
                if (getAvatarId)
                {
                    tasks.Add(Task.Run(async () =>
                    {
                        using (var db = this.NewDb())
                        {
                            re.Data.AvatarId = await db.Queryable<User_Items>().MaxAsync(it => it.ui_id);
                            re.Data.AvatarId += 1000;
                        }
                    }));
                }
                if (getCreateId)
                {
                    tasks.Add(Task.Run(async () =>
                    {
                        using (var db = this.NewDb())
                        {
                            re.Data.CreateId = await db.Queryable<Creature_Items>().MaxAsync(it => it.ui_id);
                            re.Data.CreateId += 1000;
                        }
                    }));
                }

                if (getLetterId)
                {
                    tasks.Add(Task.Run(async () =>
                    {
                        using (var db = this.NewDb())
                        {
                            re.Data.LetterId = await db.Queryable<Letter>().MaxAsync(it => it.letter_id);
                            re.Data.LetterId += 1000;
                        }
                    }));
                    //同时为当前DB设置编码
                    tasks.Add(Task.Run(async () =>
                    {
                        re.Data.LetterDb = this.NewDb();
                        await re.Data.LetterDb.Ado.ExecuteCommandAsync("set names latin1;");
                    }));
                }
                await Task.WhenAll(tasks);
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }

            return re;
        }
    }
}