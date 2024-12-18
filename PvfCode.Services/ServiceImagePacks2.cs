namespace PvfCode
{
    ///// <summary>
    ///// NPK数据库操作类
    ///// </summary>
    //public class ServiceImagePacks2
    //{
    //    private static ServiceImagePacks2 _Instance;
    //    public static string DbPath = AppSetting.AppBasePath + @"\ImagePacks2.bin";

    //    public static ServiceImagePacks2 Instance
    //    {
    //        get
    //        {
    //            if (_Instance == null)
    //            {
    //                _Instance = new ServiceImagePacks2();
    //                _Instance.CreateTab();
    //            }
    //            return _Instance;
    //        }
    //    }

    //    private SqlSugarClient Db
    //    {
    //        get
    //        {
    //            string ConnectionString = @"DataSource=" + DbPath;
    //            //创建数据库对象
    //            return new SqlSugarClient(new ConnectionConfig()
    //            {
    //                ConnectionString = ConnectionString,
    //                DbType = DbType.Sqlite,
    //                IsAutoCloseConnection = true
    //            });
    //        }
    //    }

    //    public void CreateTab()
    //    {
    //        try
    //        {
    //            var db = this.Db;
    //            db.CodeFirst.InitTables(typeof(ImgSqlInfo));
    //        }
    //        catch (Exception ex)
    //        {
    //            AppSetting.Instance.GetIlogger()?.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_CreateImagePacks2Error"), ex.Message));
    //        }
    //    }

    //    private bool TabIsAny(SqlSugarClient db)
    //    {
    //        return db.DbMaintenance.IsAnyTable("ImgSqlInfo", false);
    //    }

    //    public void Clear(SqlSugarClient? db = null)
    //    {
    //        if (db == null)
    //        {
    //            db = this.Db;
    //        }
    //        db.DbMaintenance.TruncateTable(nameof(ImgSqlInfo));//清空表
    //    }

    //    public async Task<ResultData> AddRange(List<ImgSqlInfo> imgSqlInfos)
    //    {
    //        ResultData resultData = new ResultData();
    //        try
    //        {
    //            CreateTab();

    //            var db = this.Db;
    //            this.Clear(db);
    //            await db.Insertable(imgSqlInfos).ExecuteCommandAsync();
    //        }
    //        catch (Exception ex)
    //        {
    //            resultData.Msg = ex.Message;
    //        }
    //        return resultData;
    //    }

    //    public async Task<ResultData<List<ImgSqlInfo>>> QueryList(SqlQueryData sqlQueryData)
    //    {
    //        ResultData<List<ImgSqlInfo>> re = new ResultData<List<ImgSqlInfo>>()
    //        {
    //        };
    //        try
    //        {
    //            if (sqlQueryData.IsLike)
    //            {
    //                re.Data = await Db.Queryable<ImgSqlInfo>().
    //                    WhereIF(!string.IsNullOrEmpty(sqlQueryData.ImgName), it => it.ImgPath.Contains(sqlQueryData.ImgName)).
    //                    WhereIF(!string.IsNullOrEmpty(sqlQueryData.NpkName), it => it.NpkFilePath.Contains(sqlQueryData.NpkName))
    //                    .ToListAsync();
    //            }
    //            else
    //            {
    //                re.Data = await Db.Queryable<ImgSqlInfo>().
    //          WhereIF(!string.IsNullOrEmpty(sqlQueryData.ImgName), it => it.ImgPath == sqlQueryData.ImgName).
    //          WhereIF(!string.IsNullOrEmpty(sqlQueryData.NpkName), it => it.NpkFilePath == sqlQueryData.NpkName)
    //          .ToListAsync();
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_QueryNpkError"), ex.Message);
    //        }
    //        return re;
    //    }

    //    public async Task<ResultData<ImgSqlInfo>> FirstAsync(SqlQueryData sqlQueryData)
    //    {
    //        ResultData<ImgSqlInfo> re = new ResultData<ImgSqlInfo>();

    //        try
    //        {
    //            var db = this.Db;
    //            if (!this.TabIsAny(db))
    //            {
    //                re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_ImagePacks2NotCreated");
    //                return re;
    //            }
    //            if (sqlQueryData.IsLike)
    //            {
    //                re.Data = await Db.Queryable<ImgSqlInfo>().
    //                    WhereIF(!string.IsNullOrEmpty(sqlQueryData.ImgName), it => it.ImgPath.Contains("sprite/" + sqlQueryData.ImgName.ToLower())).
    //                    WhereIF(!string.IsNullOrEmpty(sqlQueryData.NpkName), it => it.NpkFilePath.Contains(sqlQueryData.NpkName))
    //                    .FirstAsync();
    //            }
    //            else
    //            {
    //                var list = await Db.Queryable<ImgSqlInfo>().ToListAsync();
    //                re.Data = await Db.Queryable<ImgSqlInfo>().
    //          WhereIF(!string.IsNullOrEmpty(sqlQueryData.ImgName), it => it.ImgPath == "sprite/" + sqlQueryData.ImgName.ToLower()).
    //          WhereIF(!string.IsNullOrEmpty(sqlQueryData.NpkName), it => it.NpkFilePath == sqlQueryData.NpkName)
    //          .FirstAsync();
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_QueryNpkError2"), ex.Message);
    //        }
    //        return re;
    //    }

    //    public async Task<ResultData<Bitmap>> GetImage(string imgPath, int index)
    //    {
    //        ResultData<Bitmap> re = new ResultData<Bitmap>();
    //        try
    //        {
    //            var db = this.Db;
    //            if (!this.TabIsAny(db))
    //            {
    //                //re.Msg = "模型数据库尚未创建，请先载入image2模型目录";
    //                return re;
    //            }

    //            var sqlInfo = await db.Queryable<ImgSqlInfo>().Where(it => it.ImgPath == "sprite/" + imgPath.ToLower()).FirstAsync();

    //            if (sqlInfo == null)
    //            {
    //                return re;
    //            }
    //            if (!System.IO.File.Exists(sqlInfo.NpkFilePath))
    //            {
    //                re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_NpkNotExist"), sqlInfo.NpkFilePath);
    //                return re;
    //            }

    //            try
    //            {
    //                using (Stream stream = File.OpenRead(sqlInfo.NpkFilePath))
    //                {
    //                    var imgs = NpkCoder.ReadNpk(stream);
    //                    if (imgs != null && imgs.Count > 0)
    //                    {
    //                        var img = imgs.Find(it => it.Path == sqlInfo.ImgPath.ToLower());
    //                        if (img != null && index < img.Count)
    //                        {
    //                            re.Data = img.List[index].Picture;
    //                        }
    //                    }
    //                }
    //            }
    //            catch (Exception)
    //            {
    //                return new ResultData<Bitmap>();
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            re.Msg = ex.Message;
    //        }
    //        return re;
    //    }

    //    /// <summary>
    //    /// 确认指定IMG是否存在
    //    /// </summary>
    //    /// <param name="imgName"></param>
    //    /// <param name="index"></param>
    //    /// <returns></returns>
    //    public async Task<bool> Any(string imgName, int index)
    //    {
    //        return await Db.Queryable<ImgSqlInfo>().Where(it => it.ImgPath == "sprite/" + imgName.ToLower() && it.Count > index).AnyAsync();
    //    }

    //    public async Task<ResultData> ImgGotoNpkFile(string imgPath)
    //    {
    //        ResultData re = new ResultData();
    //        try
    //        {
    //            var db = this.Db;
    //            if (!this.TabIsAny(db))
    //            {
    //                re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_ImagePacks2NotCreated");
    //                return re;
    //            }

    //            var queryResult = await this.FirstAsync(new SqlQueryData
    //            {
    //                ImgName = imgPath.ToLower(),
    //                IsLike = false
    //            });
    //            if (queryResult.IsError)
    //            {
    //                return queryResult;
    //            }
    //            var imgData = queryResult.Data;
    //            if (imgData == null)
    //            {
    //                re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr(""), imgPath);
    //                return re;
    //            }
    //            if (!File.Exists(imgData.NpkFilePath))
    //            {
    //                re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_NpkNotExists"), imgData.NpkFilePath);
    //                return re;
    //            }
    //            Utools.FileHelper.OpenFolderAndSelectFile(imgData.NpkFilePath);
    //        }
    //        catch (Exception ex)
    //        {
    //            re.Msg = ex.Message;
    //        }
    //        return re;
    //    }

    //    public async Task<ResultData<Dictionary<string, ImgSqlInfo>>> PrivewAniGetList(List<string> imgList)
    //    {
    //        ResultData<Dictionary<string, ImgSqlInfo>> re = new ResultData<Dictionary<string, ImgSqlInfo>>();
    //        try
    //        {
    //            var db = this.Db;
    //            if (!this.TabIsAny(db))
    //            {
    //                re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_ImagePacks2NotCreated");
    //                return re;
    //            }
    //            var list = await Db.Queryable<ImgSqlInfo>().Where(it => imgList.Contains(it.ImgPath)).ToListAsync();
    //            if (list == null)
    //            {
    //                list = new List<ImgSqlInfo>();
    //            }
    //            re.Data = new Dictionary<string, ImgSqlInfo>();
    //            foreach (var item in list)
    //            {
    //                if (!re.Data.ContainsKey(item.ImgPath))
    //                {
    //                    re.Data.Add(item.ImgPath, item);
    //                }
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            re.Msg = ex.Message;
    //        }
    //        return re;
    //    }

    //    /// <summary>
    //    /// 判断是否初始化NPK以及是否有NPK！
    //    /// </summary>
    //    /// <returns></returns>
    //    public bool IsLoaded()
    //    {
    //        try
    //        {
    //            var count = this.Db.Queryable<ImgSqlInfo>().Count();

    //            return count > 0;
    //        }
    //        catch (Exception)
    //        {
    //            return false;
    //        }
    //    }
    //}
}