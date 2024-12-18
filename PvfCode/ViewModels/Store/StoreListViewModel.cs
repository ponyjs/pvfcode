using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using Newtonsoft.Json;
using PvfCode.Dot;
using PvfCode.Dot.Desktop;
using PvfCode.Dot.Desktop.Enums;
using PvfCode.Models.Macro;
using PvfCode.Models.Options.Editor.ItemCodeHoverConfigModels;
using PvfCode.ViewModels.DocumentFolder;
using PvfCode.Views.BookMark;
using PvfCode.Views.Store;
using PvfCode.Views.Store.Preview;
using Swordfish.NET.Collections;

using System.Collections.Generic;

using System.Threading.Tasks;

using System.Xml;
using Utools;

namespace PvfCode.ViewModels.Store
{
    public class StoreListViewModel : DocumentBase
    {
        private bool IsLoaded;
        public ConcurrentObservableCollection<StoreListDto> Items { get; set; }

        public StoreListDto SelectedItem { get; set; }

        /// <summary>
        /// 查询数据
        /// </summary>
        public GetStoreListQueryData QueryData { get; set; }

        public StoreListViewModel(StoreType storeType) : base(AppSetting.Instance.GetIlogger()?.GetStr("DocumentName_ExtensionStore"))
        {
            this.DocumentType = DocumentFolder.Enums.PvfFileDocumentType.商店;
            QueryData = new GetStoreListQueryData
            {
                Type = storeType
            };
            Items = new ConcurrentObservableCollection<StoreListDto>();
        }

        [Command]
        public void Loaded()
        {
            this.QueryData.StoreTypeChanged += QueryData_StoreTypeChanged;
            if (!IsLoaded)
            {
                IsLoaded = true;
                lock (this)
                {
                    //this.OnRefSource();
                    QueryData_StoreTypeChanged(this.QueryData.Type);
                }
            }
        }

        /// <summary>
        /// 预览按钮是否可见
        /// </summary>
        public bool PreviewButtonVisibility
        {
            get { return GetProperty(() => PreviewButtonVisibility); }
            set { SetProperty(() => PreviewButtonVisibility, value); }
        }

        private void QueryData_StoreTypeChanged(StoreType storeType)
        {
            //设定预览按钮是否可见
            switch (storeType)
            {
                case StoreType.书签:
                case StoreType.代码智能提示:
                case StoreType.文件资源管理器注释:
                case StoreType.脚本文件标签翻译:
                    PreviewButtonVisibility = true;
                    break;

                default:
                    PreviewButtonVisibility = false;
                    break;
            }
            lock (this)
            {
                this.OnRefSource();
            }
        }

        #region Command

        /// <summary>
        /// 下载
        /// </summary>
        [Command]
        public async void OnDown(StoreListDto storeListDto)
        {
            var dt = storeListDto == null ? SelectedItem : storeListDto;
            if (dt == null)
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectDownloadData"));
                return;
            }
            this.IsLoading = true;
            var win = AppCore.CreateLoading(AppSetting.Instance.GetIlogger()?.GetStr("mess_Downloading"), App.Current.MainWindow);
            win.Show();
            var result = await ServiceCloud.Instance.GetStoreData(dt.Id);
            if (result.IsError)
            {
                win.Close();
                AppCore.ShowMsg(result.Msg, true);
            }
            else
            {
                win.Close();
                switch (result.Data.Type)
                {
                    case StoreType.书签:
                        await this.DownLoadBookMark(result.Data);
                        break;

                    case StoreType.宏:
                        await this.DownLoadMacro(result.Data);
                        break;

                    case StoreType.文件资源管理器注释:
                        await DownLoadFileListComment(result.Data);
                        break;

                    case StoreType.脚本文件标签翻译:
                        await DownLoadTabComment(result.Data);
                        break;

                    case StoreType.代码智能提示:
                        await DownLoadItemCodeHoverConfig(result.Data);
                        break;

                    default:
                        break;
                }
                //处理下载
            }
            this.IsLoading = false;
        }

        /// <summary>
        /// 预览
        /// </summary>
        [Command]
        public async void OnPreview(StoreListDto storeListDto)
        {
            var dt = storeListDto == null ? SelectedItem : storeListDto;
            if (dt == null)
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSelectPreviewData"));
                return;
            }
            this.IsLoading = true;
            var win = AppCore.CreateLoading(AppSetting.Instance.GetIlogger()?.GetStr("mess_Loading"), App.Current.MainWindow);
            win.Show();
            var result = await ServiceCloud.Instance.GetPreviewStoreData(dt.Id);
            if (result.IsError)
            {
                win.Close();
                AppCore.ShowMsg(result.Msg, true);
            }
            else
            {
                win.Close();
                if (result.Data == null)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PreviewFailed"));
                }
                else
                {
                    //处理预览
                    switch (result.Data.Type)
                    {
                        case StoreType.书签:
                            this.PreviewBookMark(result.Data);
                            break;

                        case StoreType.宏:

                            break;

                        case StoreType.文件资源管理器注释:
                            PreviewFileListDescription(result.Data);
                            break;

                        case StoreType.脚本文件标签翻译:
                            PreviewTabComment(result.Data);
                            break;

                        case StoreType.代码智能提示:
                            PreviewItemCodeHoverConfig(result.Data);
                            break;

                        default:
                            break;
                    }
                }
            }
            this.IsLoading = false;
        }

        /// <summary>
        /// 刷新数据源
        /// </summary>
        [Command]
        public async void OnRefSource()
        {
            this.Items.Clear();
            this.IsLoading = true;
            var result = await ServiceCloud.Instance.GetStoreListData(this.QueryData);
            if (result.IsError)
            {
                AppCore.ShowMsg(result.Msg, true);
            }
            else
            {
                this.Items.AddRange(result.Data);
            }
            this.IsLoading = false;
        }

        [Command]
        public async void OnDelete()

        {
            if (this.SelectedItem != null)
            {
                var re = await ServiceCloud.Instance.DeleteStoreData(this.SelectedItem.Id);
                if (re.IsError)
                {
                    AppCore.ShowMsg(re.Msg, true);
                }
                else
                {
                    this.Items?.Remove(SelectedItem);
                }
            }
        }

        #endregion Command

        #region 方法

        #region 预览

        /// <summary>
        /// 预览书签
        /// </summary>
        private void PreviewBookMark(StoreListDto item)
        {
            BookMarkGroupDto group = new()
            {
                Trees = item.ToData<ObservableConcurrentDictionaryEx<string, BookMarkDto>>()
            };
            new BookMarkEditView(false, true, group)
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner
            }.Show();
        }

        /// <summary>
        /// 预览文件资源管理器注释
        /// </summary>
        /// <param name="item"></param>
        private void PreviewFileListDescription(StoreListDto item)
        {
            var data = item.ToData<Dictionary<string, TreelistCommentRes>>();
            PreviewFileListComment view = new PreviewFileListComment(data)
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner
            };
            view.Show();
        }

        private void PreviewTabComment(StoreListDto item)
        {
            var data = item.ToData<List<PvfCommentDto>>();
            new PreviewTabCommentView(data)
            {
                Owner = App.Current.MainWindow,
                WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner
            }.Show();
        }

        private void PreviewItemCodeHoverConfig(StoreListDto item)
        {
            JsonSerializerSettings settings = new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All };
            var r = item.Data.ToString();

            var data = JsonConvert.DeserializeObject<Dictionary<string, List<KeyValuePair<string, ItemCodeHoverInfoBase>>>>(item.Data.ToString(), settings);
            //var data = item.ToData<Dictionary<string, List<KeyValuePair<string, ItemCodeHoverInfoBase>>>>();
            PreviewItemCodeHoverView view = new PreviewItemCodeHoverView(AppSetting.Instance.EditConfig.ItemCodeConvertItemNameConfiger.ModelToXml(data));
            view.Owner = App.Current.MainWindow;
            view.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
            view.Show();
        }

        #endregion 预览

        #region 下载

        /// <summary>
        /// 下载代码智能提示
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task DownLoadItemCodeHoverConfig(StoreListDto item)
        {
            bool isMerge = new StoreDownLoadOptions(AppSetting.Instance.GetIlogger()?.GetStr("mess_MergeConfig"), AppSetting.Instance.GetIlogger()?.GetStr("mess_OverrideConfig"))
            {
                WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner,
                Owner = App.Current.MainWindow
            }.ShowDialog().Value;
            JsonSerializerSettings settings = new JsonSerializerSettings() { TypeNameHandling = TypeNameHandling.All };

            var data = JsonConvert.DeserializeObject<Dictionary<string, List<KeyValuePair<string, ItemCodeHoverInfoBase>>>>(item.Data.ToString(), settings);
            if (isMerge)
            {
                var xmldoc = new XmlDocument();

                var xmldecl = xmldoc.CreateXmlDeclaration("1.0", "UTF-8", null);
                xmldoc.AppendChild(xmldecl);

                var rootElement = xmldoc.CreateElement("", "root", "");
                xmldoc.AppendChild(rootElement);
                foreach (var row in data)
                {
                    //检查文件名
                    if (AppSetting.Instance.EditConfig.ItemCodeConvertItemNameConfiger.DIC.ContainsKey(row.Key))
                    {
                        var source = AppSetting.Instance.EditConfig.ItemCodeConvertItemNameConfiger.DIC[row.Key];
                        foreach (var s2 in row.Value)
                        {
                            List<KeyValuePair<string, ItemCodeHoverInfoBase>>? dts = source.FindAll(it => it.Key == s2.Key);
                            if (dts == null)
                            {
                                source.Add(s2);
                            }
                            else
                            {
                                bool add = true;
                                foreach (var dt in dts)
                                {
                                    if (dt.Value.EqualsData(dt, xmldoc, xmldoc.CreateElement("File"), s2))
                                    {
                                        add = false; break;
                                    }
                                }
                                if (add)
                                {
                                    source.Add(s2);
                                }
                            }
                        }
                    }
                    else
                    {
                        AppSetting.Instance.EditConfig.ItemCodeConvertItemNameConfiger.DIC.Add(row.Key, row.Value);
                    }
                }
            }
            else
            {
                //覆盖已有注释
                AppSetting.Instance.EditConfig.ItemCodeConvertItemNameConfiger.DIC = data;
            }
;
            var xmlString = AppSetting.Instance.EditConfig.ItemCodeConvertItemNameConfiger.ModelToXml(data);
            await System.IO.File.WriteAllTextAsync(AppSetting.Instance.EditConfig.ItemCodeConvertItemNameConfiger.SavePath, xmlString);

            AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_DownloadSuccess"));
        }

        private async Task DownLoadTabComment(StoreListDto item)
        {
            var data = item.ToData<List<PvfCommentDto>>();
            bool isMerge = new StoreDownLoadOptions(AppSetting.Instance.GetIlogger()?.GetStr("mess_MergeConfigComment"), AppSetting.Instance.GetIlogger()?.GetStr("mess_OverrideConfigComment"))
            {
                WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner,
                Owner = App.Current.MainWindow
            }.ShowDialog().Value;
            if (isMerge)
            {
                //合并已有注释
                foreach (var row in data)
                {
                    await ServicePvfTabComment.Instance.AddComment(row);
                    //AppSetting.Instance.PvfConfig.SavePvfComment(row, true);
                }
            }
            else
            {
                await ServicePvfTabComment.Instance.ClearAddRanged(data);
                //覆盖已有注释
                //AppSetting.Instance.PvfConfig.PvfComments = data;
            }
            //AppSetting.Instance.PvfConfig.PvfComments = (await ServiceCloud.Instance.GetAllComment()).Data.ToList();
            await AppSetting.Instance.SaveSetting();

            AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_DownloadSuccess"));
        }

        /// <summary>
        /// 下载文件资源管理器注释
        /// </summary>
        private async Task DownLoadFileListComment(StoreListDto item)
        {
            bool isMerge = new StoreDownLoadOptions(AppSetting.Instance.GetIlogger()?.GetStr("mess_MergeConfigComment"), AppSetting.Instance.GetIlogger()?.GetStr("mess_OverrideConfigComment"))
            {
                WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner,
                Owner = App.Current.MainWindow
            }.ShowDialog().Value;
            var data = item.ToData<Dictionary<string, TreelistCommentRes>>();

            if (isMerge)
            {
                //合并已有注释
                foreach (var row in data)
                {
                    if (!AppSetting.Instance.PvfConfig.TreelistCommentDic.ContainsKey(row.Key))
                    {
                        AppSetting.Instance.PvfConfig.TreelistCommentDic.Add(row.Key, row.Value);
                    }
                }
            }
            else
            {
                //覆盖已有注释
                AppSetting.Instance.PvfConfig.TreelistCommentDic = data;
            }

            await AppSetting.Instance.SaveSetting();
            AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_DownloadSuccess"));
        }

        /// <summary>
        /// 下载书签
        /// </summary>
        private async Task DownLoadBookMark(StoreListDto item)
        {
            bool isMerge = new WinDownLoadBookMarkOptions()
            {
                WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen,
                Owner = App.Current.MainWindow
            }.ShowDialog().Value;    //是否合并书签

            AppSetting.Instance.BookMarkGroup.DownSaveBookMark(item.ToData<ObservableConcurrentDictionaryEx<string, BookMarkDto>>(), isMerge);

            await AppSetting.Instance.SaveSetting();
            AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_DownloadSuccess"));
        }

        /// <summary>
        /// 下载宏
        /// </summary>
        /// <returns></returns>
        private async Task DownLoadMacro(StoreListDto item)
        {
            var newData = item.ToData<MacroData>();

            await AppCore.SaveMacroData(newData, item.Title, AppCore.MainWin, false);
            await AppSetting.Instance.SaveSetting();
        }

        /// <summary>
        /// 卸载时调用
        /// </summary>
        [Command]
        public void Unloaded()
        {
            this.QueryData.StoreTypeChanged -= QueryData_StoreTypeChanged;
        }

        #endregion 下载

        #endregion 方法

        public override void Dispose()
        {
        }
    }
}