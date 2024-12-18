using DevExpress.Mvvm.DataAnnotations;
using PvfCode.Models.Pvf.Enums;
using PvfCode.Services.PvfParsingNew;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace PvfCode.Services.PreviewPvfFileFolder
{
    public class StackableOrEquPreviewBase : FilePreviewDataBase
    {
        public StackableOrEquPreviewBase(PvfGroup pvf, PvfFile file, ImageSource? imageSource = null) : base(pvf, file, imageSource)
        {
        }

        private ScriptFileParserNew _ScriptFileParser;

        public ScriptFileParserNew ScriptFileParser
        {
            get
            {
                if (_ScriptFileParser == null)
                {
                    _ScriptFileParser = new ScriptFileParserNew(this.File, this.Pvf);
                    _ScriptFileParser.PraseStructureMain();
                }
                return _ScriptFileParser;
            }
        }

        public string ItemName
        {
            get
            {
                InitStackable();
                InitEquGroup();//在这里初始化套装信息 避免拖动文件资源管理器滚动条时创建
                string name = this.Pvf.GetItemName(this.File);
                return string.IsNullOrEmpty(name) ? "未设定Name" : name.Replace("\\n", "\r\n");
            }
        }

        /// <summary>
        /// 这是装备调用的
        /// </summary>
        public virtual void InitEquGroup()
        {
        }

        /// <summary>
        /// 初始化道具
        /// </summary>
        public virtual void InitStackable()
        {
        }

        public string ItemCode
        {
            get
            {
                return this.Pvf.GetItemCode(this.File)?.ToString();
            }
        }

        public string? Name2
        {
            get
            {
                return this.File.GetName(this.Pvf, Name_Type.name2, out string? val) ? val?.Replace("\\n", "\r\n") : string.Empty;
            }
        }

        /// <summary>
        /// 简要说明
        /// </summary>
        public string? Basic_explain
        {
            get
            {
                if (this.File.GetName(this.Pvf, Name_Type.basic_explain, out string? val) && !string.IsNullOrEmpty(val))
                {
                    return val?.Replace("\\n", "\r\n");
                }
       
                return null;
            }
        }

        /// <summary>
        /// 详细说明
        /// </summary>
        public string? Detail_Explain
        {
            get
            {
                if (this.File.GetName(this.Pvf, Name_Type.Detail_Explain, out string? val) && !string.IsNullOrEmpty(val))
                {
                    return val.Replace("\\n", "\r\n");
                }
                return   null;
            }
        }

        public string? explain
        {
            get
            {
                if (this.File.GetName(this.Pvf, Name_Type.explain, out string? val)  &&!string.IsNullOrEmpty(val))
                {
                    return val?.Replace("\\n", "\r\n");
                }
                return  null;
            }
        }

        public string? Flavor_text
        {
            get
            {
                return this.File.GetName(this.Pvf, Name_Type.flavor_text, out string? val) ? val?.Replace("\\n", "\r\n") : null;
            }
        }

        public string? UsableJobStr
        {
            get
            {
                if (this.File.GetUsableJob(this.Pvf, out var items))
                {
                    if (items != null && items.Count > 0)
                    {
                        var str = $"可用职业：{string.Join(",", items)}";
                        return str;
                    }
                }
                return null;
            }
        }

        /// <summary>
        /// 品级
        /// </summary>
        public RarityType? Rarity
        {
            get
            {
                this.File.GetRarity(this.Pvf, out RarityType? raritytype);
                return raritytype;
            }
        }

        /// <summary>
        /// 重量
        /// </summary>
        public string Weight
        {
            get
            {
                if (File.GetItemWeight(this.Pvf, out var weight))
                {
                    if (float.TryParse(weight, out var weightF))
                    {
                        return $"{weightF / 1000}kg";
                    }
                    else if (int.TryParse(weight, out var weightI))
                    {
                        return $"{Utools.StrHelper.ToFloat2(((float)weightI / 1000).ToString())}kg";
                    }
                }
                return null;
            }
        }

        /// <summary>
        /// 出售价格
        /// </summary>
        public string SalePrice
        {
            get
            {
                int p = 0;
                if (File.GetValuePrice(this.Pvf, out var value))
                {
                    return $"{ValueX(value, 0.2)}金币";
                }
                else if (File.GetPrice(this.Pvf, out var price))
                {
                    return $"{ValueX(price, 0.2)}金币";
                }
                return string.Empty;
            }
        }

        /// <summary>
        /// 交易类型
        /// </summary>
        public string AttachType
        {
            get
            {
                if (File.GetAttachType(this.Pvf, out var type))
                {
                    return File.ConvertAttachTypeToString(type.Value);
                }
                return null;
            }
        }

        /// <summary>
        /// 交易类型
        /// </summary>
        public AttachType? AttachTypeEnum
        {
            get
            {
                if (File.GetAttachType(this.Pvf, out var type))
                {
                    return type;
                }
                return null;
            }
        }

        /// <summary>
        /// 最低使用等级
        /// </summary>
        public string? MiniNumLevel
        {
            get
            {
                return !this.File.GetMiniNumLevel(this.Pvf, out var val) ? null : $"lv {val}以上可以使用";
            }
        }

        /// <summary>
        /// 显示详细说明
        /// </summary>
        public bool ShowDetail_Explain
        {
            get { return GetProperty(() => ShowDetail_Explain); }
            set { SetProperty(() => ShowDetail_Explain, value); }
        }

        /// <summary>
        /// 购买所需物品
        /// </summary>
        public string NeedMaterial
        {
            get
            {
                if (this.File.GetSectionIntValue2("[need material]", this.Pvf, out var row))
                {
                    if (!string.IsNullOrEmpty(row.Value.Key) && int.TryParse(row.Value.Key, out var itemCode))
                    {
                        var filePath = Pvf.ListFileTable.ItemCodeConvertFilePath(new string[] { "equipment", "stackable" }, itemCode);
                        if (!string.IsNullOrEmpty(filePath))
                        {
                            var itemName = Pvf.GetItemName(filePath);
                            if (!string.IsNullOrEmpty(itemName))
                            {
                                return $"[{itemName}]{row.Value.Value}个";
                            }
                        }
                        return $"[{itemCode}]{row.Value.Value}个";
                    }
                }
                return null;
            }
        }

        [Command]
        public void OnGoToNeedMaterialFile()
        {
            if (this.File.GetSectionIntValue2("[need material]", this.Pvf, out var row))
            {
                if (!string.IsNullOrEmpty(row.Value.Key) && int.TryParse(row.Value.Key, out var itemCode))
                {
                    var filePath = Pvf.ListFileTable.ItemCodeConvertFilePath(new string[] { "equipment", "stackable" }, itemCode);
                    if (!string.IsNullOrEmpty(filePath))
                    {
                        AppSetting.Instance.GetIlogger()?.OpenPvfFileDocument(filePath);
                    }
                }
            }
        }

        /// <summary>
        /// 切换描述显示 F4
        /// </summary>
        [Command]
        public void OnSwitchExplain()
        {
            if (!ShowDetail_Explain)
            {
                if (!string.IsNullOrEmpty(this.Basic_explain) && !string.IsNullOrEmpty(this.Detail_Explain))
                {
                    ShowDetail_Explain = true;
                }
            }
            else
            {
                ShowDetail_Explain = false;
            }
        }
    }
}