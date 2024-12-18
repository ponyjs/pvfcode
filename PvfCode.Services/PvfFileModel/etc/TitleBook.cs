using Microsoft.WindowsAPICodePack.Win32Native.NamedPipe;
using PvfCode.Services.PvfParsingNew;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Services.PvfFileModel.etc
{
    /// <summary>
    /// 称号簿
    /// </summary>
    public class TitleBook
    {
        private readonly PvfFile File;
        private readonly PvfGroup Pvf;
        private List<TitleCollectionInfo> TitleCollectionInfoList = new List<TitleCollectionInfo>();
        public TitleBook(PvfFile file,PvfGroup pvf)
        {
            File = file;
            this.Pvf = pvf;
            Parser();
        }
        void Parser()
        {
            Services.PvfParsingNew.ScriptFileParserNew scriptFileParserNew = new PvfParsingNew.ScriptFileParserNew(this.File, this.Pvf);
            scriptFileParserNew.PraseStructureMain();
            foreach (var item in scriptFileParserNew.Sections)
            {
                if (item.GetSectionName() == "[title collection info]")
                {
                    ParserTitleCollectionInfo(item);
                }
            }

        }
        private void ParserTitleCollectionInfo(SectionBase section)
        {
            var count = section.Children.Count;
            if (section.HasEndSection()) count--;
          
           
            //取标签名
            string sectionName = section.GetSectionName();
   
       
            int nowLenght = 0;

            bool init = false;
            int sectionLen = count - 1;
            TitleCollectionInfoItem infoValue = new TitleCollectionInfoItem();
            TitleCollectionInfo info = new TitleCollectionInfo();
          
            for (var index = 1; index < count; index++)
            {
                var item = section.Children[index];
                ScriptItem? nextItem = item.Item.Type == ScriptType.StringLinkIndex ? section.Children[index + 1].Item : null;
                string value = item.Item.GetItemText(Pvf, nextItem);
                nowLenght++;


                if (!init)
                {
                    if (nowLenght == 1)
                    {
                        info.Header = new TitleCollectionInfoHead()
                        {
                            Str = value,
                        };
                    }
                    else if (nowLenght == 2)
                    {
                        info.Header.Value = int.Parse(value);
                        init = true;
                        nowLenght = 0;
                        
                    }

                }
                else
                {
                    if (nowLenght == 1)
                    {
                        infoValue.Index = int.Parse(value);
                    }
                    else if (nowLenght == 2)
                    {
                        infoValue.Open = int.Parse(value) == -1 ? false : true;
                    }
                    else if (nowLenght == 3)
                    {
                        infoValue.QstCode = int.Parse(value);
                    }
                    else if (nowLenght == 4)
                    {
                        infoValue.Value3 = int.Parse(value);

                    }
                    else if (nowLenght == 5)
                    {
                        infoValue.TitleEquCode = int.Parse(value);
                    }
                    else
                    {
                        throw new Exception("称号簿模型解析失败 [title collection info]中不应出现第6个数据");
                    }


                    if (int.TryParse(value, out int val) && val == -1 && nowLenght == 2)
                    {
                        nowLenght = 0;
                        info.Items.Add(infoValue);
                        infoValue = new TitleCollectionInfoItem();
                    }
                    else if (nowLenght == 5)
                    {
                        nowLenght = 0;
                        info.Items.Add(infoValue);
                        infoValue = new TitleCollectionInfoItem();
                    }


                   
                }
            }

            TitleCollectionInfoList.Add(info);
        }

        public List<int> ExtractQstCodeList()
        {
            var codes = TitleCollectionInfoList
                .SelectMany(item => item.Items)
                .Where(row => row.Open)
                .Select(row => row.QstCode)
                .ToList();

            return codes;
        }
        public List<int> ExtractTitleEquCodeList()
        {
            var codes = TitleCollectionInfoList
                .SelectMany(item => item.Items)
                .Where(row => row.Open)
                .Select(row => row.TitleEquCode)
                .ToList();

            return codes;
        }
  
    }
    /// <summary>
    /// [title collection info]
    /// </summary>
    public class TitleCollectionInfo
    {
        public TitleCollectionInfoHead Header { get; set; }
        public List<TitleCollectionInfoItem> Items { get; set; }
        public TitleCollectionInfo()
        {
            Items = new List<TitleCollectionInfoItem>();
            Header = new TitleCollectionInfoHead();

        }


    }
    //TitleCollectionInfo 前两位的数据
    public class TitleCollectionInfoHead
    {
        public string Str { get; set; }
        public int Value { get; set; }


    }
    public class TitleCollectionInfoItem
    {
        private readonly PvfGroup Pvf;
        /// <summary>
        /// 编号
        /// </summary>
        public int Index { get; set; }
        /// <summary>
        /// 是否开启
        /// </summary>
        public bool Open { get; set; }
        /// <summary>
        /// 任务代码
        /// </summary>
        public int QstCode { get; set; }
        //第四个数据 默认1 
        public int Value3 { get; set; }
        /// <summary>
        /// 称号代码
        /// </summary>
        public int TitleEquCode { get; set; }

        /// <summary>
        /// 任务最低等级
        /// </summary>
        public int QstMinLevel
        {
            get
            {
                if (!Open) return -1;
                var qstPath = QstFilePath;
                if (qstPath == null) return -1;
   
                var file = Pvf.GetFile(qstPath);
                return file.GetSectionIntValue("[level]", Pvf, out int minLevel) ? minLevel : -1;
            }
        }

        public string? QstFilePath
        {
            get
            {
                if (!Open) return null;

                return   Pvf.ListFileTable.ItemCodeConvertFilePath("quest", QstCode);
            }
        }

    }
}