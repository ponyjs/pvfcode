using Microsoft.VisualBasic.Logging;
using Newtonsoft.Json;
using pvfUtility.WebApi.Dto.Res;
using System.Security.Permissions;
using WinCopies.Util;

namespace pvfUtility.WebApi.Client
{
    public partial class Form1 : Form
    {
        private WebApi Api { get; set; }

        public Form1()
        {
            InitializeComponent();
            Api = new WebApi(27000);
        }

        //批量导入文件
        private async void button1_Click(object sender, EventArgs e)
        {
            List<ImportFileRes> res = new List<ImportFileRes>();
            res.Add(new ImportFileRes
            {
                FilePath = "Test/file1.equ",
                FileContent = "#PVF_File\r\n[name]\t`asdfasdf`"
            });
            res.Add(new ImportFileRes
            {
                FilePath = "Test/file2.equ",
                FileContent = "#PVF_File\r\n[name2]\t`asdfasdfsadf`"
            });
            var re = await this.Api.ImportFiles(res);
            Logger(re);
        }

        private void Logger(string mess)
        {
            richTextBox1.AppendText(mess + "\r\n");
        }

        private void Logger(object o)
        {
            Logger(JsonConvert.SerializeObject(o));
        }

        //封包另存为
        private async void button2_Click(object sender, EventArgs e)
        {
            var re = await this.Api.SaveAsPvfFile(@"J:\360MoveData\Users\Administrator\Desktop\新建文件夹\newFile.pvf");
            Logger(re);
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            //this.Logger(new GetFileContentRes
            //{
            //    FileList = new List<string>()
            //     {
            //         "creature/aquajello/aquajello.cre","creature/aquajello/attackinfo/overskill.atk"
            //     },
            //    UseCompatibleDecompiler = false
            //});
            //return;
            var re = await this.Api.GetFileContents(new GetFileContentRes
            {
                FileList = new List<string>()
                 {
                     "creature/aquajello/aquajello.cre","creature/aquajello/attackinfo/overskill.atk"
                 },
                UseCompatibleDecompiler = false
            });

            this.Logger(re);
        }

        private async void button4_Click(object sender, EventArgs e)
        {
            //this.Logger(new PvfCode.Services.SearchModel.SearchConfig
            //{
            //    Keyword = "[width]",
            //    IsStartMatch = false,
            //    IsUseLikeSearchPath = false,
            //    NormalUsing = PvfCode.Services.SearchModel.SearchNormalUsing.Like,
            //    ScriptContentSearchMode = PvfCode.Services.SearchModel.Enums.ScriptContentSearchMode.基于文本,
            //    RemoveOrKeep = PvfCode.Models.Pvf.Enums.RemoveOrKeepFileType.保留,
            //    SourceType = PvfCode.Services.SearchModel.SearchSourceType.AllFiles,
            //    Trait = false,
            //    Type = PvfCode.Services.SearchModel.SearchType.Strings,
            //    WholeWordMatch = false
            //});
            //return;
            var re = await this.Api.SearchPvf(new PvfCode.Services.SearchModel.SearchConfig
            {
                Keyword = "[width]",
                IsStartMatch = false,
                IsUseLikeSearchPath = false,
                NormalUsing = PvfCode.Services.SearchModel.SearchNormalUsing.Like,
                ScriptContentSearchMode = PvfCode.Services.SearchModel.Enums.ScriptContentSearchMode.基于文本,
                RemoveOrKeep = PvfCode.Models.Pvf.Enums.RemoveOrKeepFileType.保留,
                SourceType = PvfCode.Services.SearchModel.SearchSourceType.AllFiles,
                Trait = false,
                Type = PvfCode.Services.SearchModel.SearchType.Strings,
                WholeWordMatch = false
            });
            var dt = re.Data;
            List<string> s = new List<string>();
            for (int i = 0; i < 3; i++)
            {
                s.Add(dt.ToArray()[i]);
            }
            re.Data = s;
            this.Logger(re);
        }

        private async void button5_Click(object sender, EventArgs e)
        {
            ItemCodesToFileInfosRes itemCodesToFileInfosRes = new ItemCodesToFileInfosRes()
            {
                ItemCodes = new List<int>(),
                lstNames = new List<string>()
            };
            itemCodesToFileInfosRes.lstNames.Add("equipment");
            itemCodesToFileInfosRes.lstNames.Add("stackable");
            itemCodesToFileInfosRes.ItemCodes.Add(1251);
            itemCodesToFileInfosRes.ItemCodes.Add(27098);

            this.Logger(Utools.ObjectConversion.ToJson(itemCodesToFileInfosRes) + "\r\n\r\n");
            var result = await this.Api.ItemCodesToFileInfos(itemCodesToFileInfosRes);

            this.Logger(Utools.ObjectConversion.ToJson(result));
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private async void button6_Click(object sender, EventArgs e)
        {
            List<string> fileList = new List<string>();
            fileList.Add("passiveobject/kcontents3/themineofabyss/nillbassgracia_imposters/dropstone/animation/groop_attack04_stone03_02.ani");
            fileList.Add("passiveobject/kcontents3/themineofabyss/nillbassgracia_imposters/dropstone/animation/groop_attack04_stone03_02.ani");
            fileList.Add("passiveobject/kcontents3/themineofabyss/nillbassgracia_imposters/dropstone/animation/groop_attack04_stone01_02.ani");
            fileList.Add("passiveobject/kcontents3/themineofabyss/nillbassgracia_imposters/dropstone/animation/groop_attack04_stone01_02.ani");
            fileList.Add("passiveobject/kcontents3/themineofabyss/nillbassgracia_imposters/dropstone/animation/groop_attack04_stone01_04.ani");
            fileList.Add("passiveobject/kcontents3/themineofabyss/nillbassgracia_imposters/dropstone/animation/groop_attack04_stone01_04.ani");
            fileList.Add("passiveobject/kcontents3/themineofabyss/nillbassgracia_imposters/dropstone/animation/groop_attack04_stone01_07.ani");
            fileList.Add("passiveobject/kcontents3/themineofabyss/nillbassgracia_imposters/dropstone/animation/groop_attack04_stone01_07.ani");
            fileList.Add("passiveobject/kcontents3/themineofabyss/nillbassgracia_imposters/dropstone/animation/groop_attack04_stone03_09.ani");
            fileList.Add("passiveobject/kcontents3/themineofabyss/nillbassgracia_imposters/dropstone/animation/groop_attack04_stone03_09.ani");
            fileList.Add("passiveobject/kcontents3/themineofabyss/nillbassgracia_imposters/dropstone/animation/dropstone1.ani");
            fileList.Add("passiveobject/kcontents3/themineofabyss/nillbassgracia_imposters/dropstone/animation/dropstone1.ani");
            fileList.Add("passiveobject/kcontents3/themineofabyss/nillbassgracia_imposters/dropstone/animation/groop_attack04_stone01_08.ani");
            fileList.Add("passiveobject/kcontents3/themineofabyss/nillbassgracia_imposters/dropstone/animation/groop_attack04_stone01_08.ani");
            Dictionary<string, string> fileContents = new Dictionary<string, string>();//记录拿到的文件内容再上传回去
            foreach (var filePath in fileList)
            {
                var result = await this.Api.GetFileContent(filePath, false);
                if (result.IsError)
                {
                    this.Logger($"错误：{result.Msg}");
                }
                else
                {
                    if (!fileContents.ContainsKey(filePath))
                    {
                        fileContents.Add(filePath, result.Data);
                    }
                    this.Logger(result.Data + "\r\n\r\n\r\n");
                }
            }
            //再上传回拿到的文件内容
            foreach (var item in fileContents)
            {
                var result = await Api.ImportFile(item.Key, item.Value);
                this.Logger(result.IsError ? $"上传失败：{result.Msg}" : "上传成功");
            }
        }

        private async void fileListToLstRows_Click(object sender, EventArgs e)
        {
            var re = await this.Api.FileListToLstRows(new List<string>()
            {
            "equipment/character/common/amulet/100300001.equ",
                    "equipment/character/common/amulet/100300004.equ",
                    "equipment/character/common/amulet/100300008.equ",
            });
            this.Logger(re.Data);
        }

        private async void button7_Click(object sender, EventArgs e)
        {
            var re = await this.Api.GetAllLstFileList();
            this.Logger(re);
        }
    }
}