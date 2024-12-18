using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using PvfCode.Dot;

namespace PvfCode.Services.PreviewPvfFileFolder.Stackable.Models
{
    /// <summary>
    /// 设计图数据
    /// </summary>
    public class RecipeViewModel
    {
        //设计图 所需物品 集合
        public List<RecipeItem> Items { get; set; }

        //设计图 设计结果物品 集合
        public RecipeItem ResultItem { get; set; }

        //设计图 副职业信息
        public RecipeSubJob? SubJob { get; set; }

        //是否有副职业信息
        public bool HasSubJob { get; set; }

        //如果有副职业信息 数据最后一位代表副职业类型
        public RecipeSubJobType SubJobType { get; set; }

        public static ResultData<RecipeViewModel> Create(List<int> datas, PvfGroup pvf)
        {
            ResultData<RecipeViewModel> re = new ResultData<RecipeViewModel>() { };
            if (datas.Count == 0)
            {
                re.Msg = "设计图所需物品 数据错误 长度不正确 0";
                return re;
            }
            int index = 0;
            RecipeViewModel result = new RecipeViewModel();
            //所需物品数组为 datas[0] 两个一组 一个是物品id 一个是数量
            int count = datas[index];
            if (count * 2 + 1 > datas.Count)
            {
                re.Msg = "设计图所需物品 数据错误 长度不正确";
                return re;
            }
            result.Items = new List<RecipeItem>();
            index += count * 2;

            for (int i = 1; i < count * 2; i += 2)
            {
                result.Items.Add(new RecipeItem(datas[i], datas[i + 1], pvf));
            }
            index += 1;
            //验证设计结果数量 数据长度
            if (count * 2 + 2 > datas.Count)
            {
                re.Msg = "数据错误 设计结果物品 长度不正确";
                return re;
            }
            //获取设计图 设计结果数量
            int resultCount = datas[index];

            if (count * 2 + 2 + resultCount + 2 > datas.Count)
            {
                re.Msg = "设计图设计结果物品 数据错误 长度不正确";
                return re;
            }
            //获取设计图 设计结果物品信息 RecipeItem
            index += 1;

            result.ResultItem = new RecipeItem(datas[index], datas[index + 1], pvf);
            index += 2;

            //index += resultCount * 2;
            //index += 1;
            //获取是否有副职业信息 0 无 1 有
            result.HasSubJob = datas[index] == 1;

            if (result.HasSubJob)
            {
                if (index > datas.Count)
                {
                    re.Msg = "设计图副职业信息 数据错误 长度不正确";
                    return re;
                }
                //获取副职业信息
                result.SubJob = new RecipeSubJob()
                {
                    SubJobSkillCode = datas[index + 1],
                    SubJobLevel = datas[index + 2]
                };
                //SubJobSuccessRate
                index += 3;
                if (index > datas.Count)
                {
                    re.Msg = "设计图副职业信息 数据错误 长度不正确2";
                    return re;
                }
                result.SubJobType = (RecipeSubJobType)datas[index];
            }
            re.Data = result;
            return re;
        }
    }

    public class RecipeItem : ViewModelBase
    {
        private readonly PvfGroup Pvf;

        public int ItemCode { get; set; }

        public int NeedCount { get; set; }

        public string? ItemName
        {
            get
            {
                var file = this.GetFile();
                if (file == null) return null;
                string name = Pvf.GetItemName(file);
                if (string.IsNullOrEmpty(name))
                {
                    name = this.ItemCode.ToString();
                }
                else
                {
                    name = name.Replace("\\n", "");
                }
                return name;
            }
        }

        public string NeedCountString
        {
            get
            {
                return $"0/{NeedCount}";
            }
        }

        public RecipeItem(int itemCode, int needCount, PvfGroup pvf)
        {
            ItemCode = itemCode;
            NeedCount = needCount;
            this.Pvf = pvf;
        }

        public PvfFile? GetFile()
        {
            var filePath = Pvf.ListFileTable.ItemCodeConvertFilePath(this.ItemCode);
            if (filePath == null) return null;

            if (Pvf.FileList.TryGetValue(filePath, out var file))
            {
                return file;
            }
            return null;
        }

        public FilePreviewDataBase? PreviewBase
        {
            get
            {
                var file = this.GetFile();
                if (file == null) return null;

                ImagePack2Service.Instance.TreeGetIcon(this.Pvf, file, out var img);
                return FilePreviewDataBase.Create(this.Pvf, file, img);
            }
        }

        [Command]
        public void OnOpenFile()
        {
            var file = this.GetFile();
            var logger = AppSetting.Instance.GetIlogger();
            if (file == null)
            {
                logger?.Error($"找不到对应的文件 代码：{this.ItemCode}");
                return;
            }
            logger.OpenPvfFileDocument(file.FileName);
        }
    }

    //设计图的副职业信息对象
    public class RecipeSubJob
    {
        //副职业技能id
        public int SubJobSkillCode { get; set; }

        public int SubJobLevel { get; set; }
    }

    /// <summary>
    /// 设计图副职业类型
    /// </summary>
    public enum RecipeSubJobType
    {
        None = 0,
        附魔师 = 1,
        炼金术师 = 2,
        分解师 = 3,
        控偶师 = 4
    }
}