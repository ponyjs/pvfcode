using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PvfUtilityWebApi
{
    public partial class MainForm : Form
    {
        public int port;

        public MainForm()
        {
            InitializeComponent();
            this.EventInit();
            port = int.Parse(this.Port.Text);
        }

        private void EventInit()
        {
            this.BtnConn.Click += new EventHandler(BtnConnClick);
            this.Port.TextChanged += new EventHandler(PortTextChanged);
            this.BtnGetFileText.Click += new EventHandler(BtnGetFileTextClick);
            this.BtnGetFileList.Click += new EventHandler(BtnGetFileListClick);
            this.BtnGetFilesText.Click += new EventHandler(BtnGetFilesTextClick);
            this.BtnGetMainLst.Click += new EventHandler(BtnGetMainLstClick);
            this.BtnDeleteFile.Click += new EventHandler(BtnDeleteFileClick);
            this.BtnDeleteFiles.Click += new EventHandler(BtnDeleteFilesClick);
            this.BtnUploadNewFile.Click += new EventHandler(BtnUploadNewFileClick);
            this.BtnUploadNewFiles.Click += new EventHandler(BtnUploadNewFilesClick);
            this.BtnGetItemInfo.Click += new EventHandler(BtnGetItemInfoClick);
            this.BtnGetItemsInfo.Click += new EventHandler(BtnGetItemsInfoClick);
            this.BtnGetTreeListFocusedFilePath.Click += new EventHandler(BtnGetTreeListFocusedFilePathClick);
            this.BtnGetSearchPanelTreeListFocusedFilePath.Click += new EventHandler(BtnGetSearchPanelTreeListFocusedFilePathClick);
            this.BtnGetActiveDocumentFilePath.Click += new EventHandler(BtnGetActiveDocumentFilePathClick);
            this.BtnGetFileListToLstRows.Click += new EventHandler(BtnGetFileListToLstRowsClick);
            this.BtnGetFileIsExists.Click += new EventHandler(BtnGetFileIsExistsClick);
            this.BtnGetTreeSelectedFiles.Click += new EventHandler(BtnGetTreeSelectedFilesClick);
            this.BtnGetSearchPanelSelectedFiles.Click += new EventHandler(BtnGetSearchPanelSelectedFilesClick);
            this.BtnSaveAsPvfFile.Click += new EventHandler(BtnSaveAsPvfFileClick);
            this.BtnGetPvfPackFilePath.Click += new EventHandler(BtnGetPvfPackFilePathClick);
            this.BtnSearchPvf.Click += new EventHandler(BtnSearchPvfClick);
        }

        private void PortTextChanged(object sender, EventArgs e)
        {
            port = int.Parse(this.Port.Text);
        }

        private void BtnConnClick(object sender, EventArgs e)
        {
            this.TextOutput.Text = String.Empty;
            var result = PvfUtilityWebApi.GetFileText("equipment/character/swordman/weapon/katana/kat_sstardrop.equ", port, false);
            this.TextOutput.Text = result != null ? "连接成功" : "连接失败";
        }

        private void BtnGetFileTextClick(object sender, EventArgs e)
        {
            this.TextOutput.Text = String.Empty;
            var result = PvfUtilityWebApi.GetFileText("equipment/character/swordman/weapon/katana/kat_sstardrop.equ", port, false);
            this.TextOutput.Text = result != null ? result.Data : "获取失败";
        }

        private void BtnGetFileListClick(object sender, EventArgs e)
        {
            this.TextOutput.Text = String.Empty;
            var result = PvfUtilityWebApi.GetFileList("equipment/character/swordman/weapon/beamsword", port, ".equ");
            StringBuilder sb = new StringBuilder();
            foreach (var item in result.Data)
            {
                sb.AppendLine(item);
            }
            this.TextOutput.Text = sb.ToString();
        }

        private void BtnGetFilesTextClick(object sender, EventArgs e)
        {
            this.TextOutput.Text = String.Empty;
            PostStr postStr = new PostStr()
            {
                FileList = new List<string> { "equipment/100_wq/2020722.equ", "equipment/100_wq/3020722.equ" },
                UseCompatibleDecompiler = false
            };

            var result = PvfUtilityWebApi.GetFilesText(port, postStr);

            //该API可能存在BUG，所以后面反序列化后的内容没有续写
            this.TextOutput.Text = result != null ? result.Data.ToString() : "未获取到列表(该Api可能存在BUG)";
        }

        private void BtnGetMainLstClick(object sender, EventArgs e)
        {
            var result = PvfUtilityWebApi.GetMainFileLst(port);
            StringBuilder sb = new StringBuilder();
            foreach (var item in result.Data)
            {
                sb.AppendLine(item);
            }
            this.TextOutput.Text = sb.ToString();
        }

        private void BtnDeleteFileClick(object sender, EventArgs e)
        {
            var result = PvfUtilityWebApi.DeleteFile(port, "equipment/character/swordman/weapon/beamsword/101040332.equ");
            this.TextOutput.Text = result == true ? "true" : "false";
        }

        private void BtnDeleteFilesClick(object sender, EventArgs e)
        {
            List<string> list = new List<string>()
            {
                "equipment/character/swordman/weapon/beamsword/101040033.equ",
                "equipment/character/swordman/weapon/beamsword/101040034.equ",
                "equipment/character/swordman/weapon/beamsword/101040035.equ"
            };

            var result = PvfUtilityWebApi.DeleteFiles(port, list);
            if (result != null)
            {
                StringBuilder sb = new StringBuilder();
                if (result.Data != null)
                {
                    foreach (var item in result.Data)
                    {
                        sb.AppendLine(item);
                    }
                }
                else
                {
                    sb.AppendLine("已成功删除文件");
                }
                this.TextOutput.Text = sb.ToString();
            }
        }

        private void BtnUploadNewFileClick(object sender, EventArgs e)
        {
            bool result = PvfUtilityWebApi.UploadNewFile(port, @"C:\Users\Administrator\Desktop\equipment\character\swordman\weapon\beamsword\20110034.equ");
            this.TextOutput.Text = result.ToString();
        }

        private void BtnUploadNewFilesClick(object sender, EventArgs e)
        {
            List<UploadStr> list = new List<UploadStr>()
            {
                new UploadStr{FilePath=@"C:\Users\Administrator\Desktop\equipment\character\swordman\weapon\beamsword\11542.equ",FileContent=File.ReadAllText(@"C:\Users\Administrator\Desktop\equipment\character\swordman\weapon\beamsword\11542.equ")},
                new UploadStr{FilePath=@"C:\Users\Administrator\Desktop\equipment\character\swordman\weapon\beamsword\11543.equ",FileContent=File.ReadAllText(@"C:\Users\Administrator\Desktop\equipment\character\swordman\weapon\beamsword\11543.equ")},
                new UploadStr{FilePath=@"C:\Users\Administrator\Desktop\equipment\character\swordman\weapon\beamsword\11758.equ",FileContent=File.ReadAllText(@"C:\Users\Administrator\Desktop\equipment\character\swordman\weapon\beamsword\11758.equ")},
            };

            bool result = PvfUtilityWebApi.UploadNewFiles(port, list);
            this.TextOutput.Text = result.ToString();
        }

        private void BtnGetItemInfoClick(object sender, EventArgs e)
        {
            var result = PvfUtilityWebApi.GetItemInfo(port, "equipment/100ss/300042004.equ");
            this.TextOutput.Text = result.Data.ItemCode.ToString() + "-------" + result.Data.ItemName;
        }

        private void BtnGetItemsInfoClick(object sender, EventArgs e)
        {
            List<string> list = new List<string>
            {
                "equipment/character/common/amulet/100300001.equ",
                "equipment/character/common/amulet/100300004.equ",
                "equipment/character/common/amulet/100300008.equ"
            };
            var result = PvfUtilityWebApi.GetItemsInfo(port, list);
            StringBuilder sb = new StringBuilder();
            foreach (KeyValuePair<string, Item> kv in result.Data)
            {
                sb.AppendLine(kv.Value.ItemCode.ToString() + "---" + kv.Value.ItemName);
            }
            this.TextOutput.Text = sb.ToString();
        }

        private void BtnGetTreeListFocusedFilePathClick(object sender, EventArgs e)
        {
            var result = PvfUtilityWebApi.GetTreeListFocusedFilePath(port);
            this.TextOutput.Text = result != null ? result.Data : "当前未选中文件";
        }

        private void BtnGetSearchPanelTreeListFocusedFilePathClick(object sender, EventArgs e)
        {
            var result = PvfUtilityWebApi.GetSearchPanelTreeListFocusedFilePath(port);
            this.TextOutput.Text = result != null ? result.Data : "当前未选中文件";
        }

        private void BtnGetActiveDocumentFilePathClick(object sender, EventArgs e)
        {
            var result = PvfUtilityWebApi.GetActiveDocumentFilePath(port);
            this.TextOutput.Text = result != null ? result.Data : "当前未编辑文档";
        }

        private void BtnGetFileListToLstRowsClick(object sender, EventArgs e)
        {
            List<string> list = new List<string>
            {
                "equipment/character/common/amulet/100300001.equ",
                "equipment/character/common/amulet/100300004.equ",
                "equipment/character/common/amulet/100300008.equ"
            };
            var result = PvfUtilityWebApi.GetFileListToLstRows(port, list);
            StringBuilder sb = new StringBuilder();
            foreach (var kv in result.Data)
            {
                sb.AppendLine(kv.Key);
                foreach (var item in kv.Value)
                {
                    sb.AppendLine(item.Key + "\t" + $"`{item.Value}`");
                }
            }
            this.TextOutput.Text = sb.ToString();
        }

        private void BtnGetFileIsExistsClick(object sender, EventArgs e)
        {
            var result = PvfUtilityWebApi.GetFileIsExists(port, "equipment/character/common/amulet/1003000045.equ");
            this.TextOutput.Text = result.ToString();
        }

        private void BtnGetTreeSelectedFilesClick(object sender, EventArgs e)
        {
            var result = PvfUtilityWebApi.GetTreeSelectedFiles(port);
            if (result.Data.Length > 0)
            {
                StringBuilder sb = new StringBuilder();
                foreach (var item in result.Data)
                {
                    sb.AppendLine(item);
                }
                this.TextOutput.Text = sb.ToString();
            }
        }

        private void BtnGetSearchPanelSelectedFilesClick(object sender, EventArgs e)
        {
            var result = PvfUtilityWebApi.GetSearchPanelSelectedFiles(port);
            if (result.Data.Length > 0)
            {
                StringBuilder sb = new StringBuilder();
                foreach (var item in result.Data)
                {
                    sb.AppendLine(item);
                }
                this.TextOutput.Text = sb.ToString();
            }
        }

        private void BtnSaveAsPvfFileClick(object sender, EventArgs e)
        {
            Thread t = new Thread(SavePvfFile);
            t.IsBackground = true;
            t.Start();
        }

        private void SavePvfFile()
        {
            this.Invoke(new Action(() =>
                {
                    FolderBrowserDialog dlg = new FolderBrowserDialog()
                    {
                        Description = "选中保存的文件夹",
                    };

                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        string savePath = dlg.SelectedPath + @"\.Script.Pvf";
                        var result = PvfUtilityWebApi.SaveAsPvfFile(port, savePath);
                        if (result.IsError == false)
                            this.TextOutput.Text = "保存成功";
                        else
                            this.TextOutput.Text = "保存失败";
                    }
                }));
        }

        private void BtnGetPvfPackFilePathClick(object sender, EventArgs e)
        {
            var result = PvfUtilityWebApi.GetPvfPackFilePath(port);
            this.TextOutput.Text = result.Data.ToString();
        }

        private void BtnSearchPvfClick(object sender, EventArgs e)
        {
            CommandPvf commandPvf = new CommandPvf()
            {
                SearchFolder = "",
                Keyword = "[width]",
                Type = 1,
                SourceType = 1,
                NormalUsing = 0,
                IsStartMatch = false,
                SearchResult = null,
                ScriptContentSearchMode = 1,
                IsUseLikeSearchPath = false,
                Trait = false,
                UseRegularExpression = false,
                WholeWordMatch = false,
                RemoveOrKeep = 1,
                FileTypesString = null,
                ScriptContent = "",
                ScriptContentStart = "",
                ScriptContentStop = ""
            };

            var postStr = JsonConvert.SerializeObject(commandPvf);
            var result = PvfUtilityWebApi.SearchPvf(port, postStr);

            StringBuilder sb = new StringBuilder();
            if (result != null)
            {
                foreach (var item in result.Data)
                {
                    sb.AppendLine(item);
                }
                this.TextOutput.Text = sb.ToString();
            }
            else
            {
                this.TextOutput.Text = "未搜索到";
            }
        }
    }
}