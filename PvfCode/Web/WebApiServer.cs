using AutoMapper;
using PvfCode.Dot;
using PvfCode.Services.PvfParsingNew;
using PvfCode.Services.SearchModel;
using PvfCode.ViewModels.DocumentFolder;
using PvfCode.Web.PvfEditHttpServiceModels;
using pvfUtility.WebApi.Dto;
using pvfUtility.WebApi.Dto.Res;
using SqlSugar;
using SqlSugar.Extensions;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

using Utools;
using static PvfCode.ImagePack2Service;

namespace PvfCode
{
    public class WebApiServer
    {
        private static IMapper? _Mapper;

        private static IMapper Mapper
        {
            get
            {
                if (_Mapper == null)
                {
                    _Mapper = new MapperConfiguration(cfg =>
                    {
                        cfg.CreateMap<WebApiFileData, WebApiFileRootSectionData>();
                    }).CreateMapper();
                }
                return _Mapper;
            }
        }

        private static WebApiServer instance;

        public static WebApiServer Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new WebApiServer();
                }
                return instance;
            }
        }

        private HttpListener HttpServer { get; set; }

        public WebApiServer()
        {
            HttpServer = new HttpListener();
        }

        private PvfGroup Pvf
        {
            get
            {
                return AppCore.ViewModelBase.PVF;
            }
        }

        public Task<ResultData> Start()
        {
            ResultData re = new ResultData();
            AppSetting.Instance.ClientApiOptions.StartLoading = true;

            lock (this)
            {
                Stop();
                CheckPort();

                try
                {
                    HttpServer = new HttpListener();
                    //HttpServer.AuthenticationSchemes = AuthenticationSchemes.Anonymous;
                    HttpServer.Prefixes.Add($"http://127.0.0.1:{AppSetting.Instance.ClientApiOptions.Port}/");
                    HttpServer.Prefixes.Add($"http://localhost:{AppSetting.Instance.ClientApiOptions.Port}/");

                    //HttpServer.Prefixes.Add($"https://*:{AppSetting.Instance.ClientApiOptions.Port}/");
                    HttpServer.Start(); // 创建Http监听器

                    AppCore.Logger.Success(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_HTTPServiceStarted"), AppSetting.Instance.ClientApiOptions.Port));

                    HttpServer.BeginGetContext(HandleIncomingConnections, HttpServer);
                }
                catch (Exception ex)
                {
                    re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_HTTPServiceStartError"), ex.Message);
                    AppCore.Logger.Error(re.Msg);
                }
                AppSetting.Instance.ClientApiOptions.StartLoading = false;
            }

            return Task.FromResult(re);
        }

        public void Stop()
        {
            //this.HttpServer.Stop();
            //this.HttpServer.Abort();

            try
            {
                this.HttpServer.Close();
            }
            catch (Exception)
            {
            }
        }

        #region Const

        /// <summary>
        /// 获取文件列表
        /// </summary>
        private const string GetFileListUrl = "/Api/PvfUtiltiy/GetFileList";

        /// <summary>
        /// 获取主要的lst文件列表
        /// </summary>
        private const string GetAllLstFileListUrl = "/Api/PvfUtiltiy/GetAllLstFileList";

        /// <summary>
        /// 获取文件内容
        /// </summary>
        private const string GetFileContentUrl = "/Api/PvfUtiltiy/GetFileContent";

        /// <summary>
        /// 删除文件
        /// </summary>
        private const string DeleteFileUrl = "/Api/PvfUtiltiy/DeleteFile";

        /// <summary>
        /// 批量删除文件 POST
        /// </summary>
        private const string DeleteFilesUrl = "/Api/PvfUtiltiy/DeleteFiles";

        /// <summary>
        /// 导入单个文件
        /// </summary>
        private const string ImportFileUrl = "/Api/PvfUtiltiy/ImportFile";

        /// <summary>
        /// 批量导入文件
        /// </summary>
        private const string ImportFilesUrl = "/Api/PvfUtiltiy/ImportFiles";

        /// <summary>
        /// 获取物品信息： 物品代码和物品名称
        /// </summary>
        private const string GetItemInfoUrl = "/Api/PvfUtiltiy/GetItemInfo";

        /// <summary>
        /// 获取物品信息 批量
        /// </summary>
        private const string GetItemInfosUrl = "/Api/PvfUtiltiy/GetItemInfos";

        /// <summary>
        /// 获取文件资源管理器选中文件
        /// </summary>
        private const string GetTreeListFocusedFilesUrl = "/Api/PvfUtiltiy/GetTreeListFocusedFilePath";

        /// <summary>
        /// 获取查找面板 文件资源管理器选中文件
        /// </summary>
        private const string GetSearchPanelTreeListFucusedFileListUrl = "/Api/PvfUtiltiy/GetSearchPanelTreeListFocusedFilePath";

        /// <summary>
        /// PVF文件另存为
        /// </summary>
        private const string SaveAsPvfFileUr = "/Api/PvfUtiltiy/SaveAsPvfFile";

        /// <summary>
        /// 获取当前载入的封包路径
        /// </summary>

        private const string GetPvfPackFilePathUrl = "/Api/PvfUtiltiy/GetPvfPackFilePath";

        /// <summary>
        /// 文件列表转换为Lst行
        /// </summary>
        private const string FileListToLstRowsUrl = "/Api/PvfUtiltiy/FileListToLstRows";

        /// <summary>
        /// 获取当前具有焦点的编辑器文档路径
        /// </summary>
        private const string GetActiveDocumentFilePathUrl = "/Api/PvfUtiltiy/GetActiveDocumentFilePath";

        /// <summary>
        /// 文件是否存在
        /// </summary>
        private const string FileIsExistsUrl = "/Api/PvfUtiltiy/FileIsExists";

        /// <summary>
        /// 获取文件资源管理器选中文件集合
        /// </summary>
        private const string GetTreeSelectedFilessUrl = "/Api/PvfUtiltiy/GetTreeSelectedFiles";

        /// <summary>
        /// 获取查找面板文件资源管理器选中文件集合
        /// </summary>
        private const string GetSearchPanelSelectedFilesUrl = "/Api/PvfUtiltiy/GetSearchPanelSelectedFiles";

        /// <summary>
        /// 批量获取文件内容
        /// </summary>
        private const string GetFileContentsUrl = "/Api/PvfUtiltiy/GetFileContents";

        private const string SearchPvfUrl = "/Api/PvfUtiltiy/SearchPvf";

        /// <summary>
        /// 使用物品代码转换物品信息 如文件名 物品名称
        /// </summary>
        private const string ItemCodeGetFileInfoUrl = "/Api/PvfUtiltiy/ItemCodeToFileInfo";

        /// <summary>
        /// 使用物品代码转换物品信息 批量
        /// </summary>

        private const string ItemCodesGetFileInfosUrl = "/Api/PvfUtiltiy/ItemCodesToFileInfos";

        private const string GetFileIconUrl = "/Api/PvfUtiltiy/getFileIcon";
        private const string GetVersionUrl = "/Api/PvfUtiltiy/getVersion";

        /// <summary>
        /// 获取PVF根目录
        /// </summary>
        private const string GetPvfRootDirectoryUrl = "/Api/PvfUtiltiy/getPvfRootDirectory";

        private const string GetLstFileInfoUrl = "/Api/PvfUtiltiy/getLstFileInfo";

        /// <summary>
        /// 获取字符串表 链接
        /// </summary>
        private const string GetStringTableUrl = "/Api/PvfUtiltiy/getStringTable";

        /// <summary>
        /// 获取PVF文件内容信息
        /// </summary>
        private const string GetFileDataUrl = "/Api/PvfUtiltiy/getFileData";

        private const string FilesToIconBase64 = "/Api/PvfUtiltiy/filesToIconBase64";

        private const string GoToTreeListNode = "/Api/PvfUtility/goToTreeListNode";

        private const string FolderExists = "/Api/PvfUtility/folderExists";

        private const string GetFileRootSestionInfoUrl = "/Api/PvfUtility/getFileRootSestionInfo";
        private const string FilesToIconBase64NewUrl = "/Api/PvfUtility/filesToIconBase64New";

        private ResultData OnFolderExists(string filePath)
        {
            ResultData re = new ResultData();
            try
            {
                if (!this.Pvf.PvfIsOpen)
                    re.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_PleaseLoadPvfPackFirst");
                if (string.IsNullOrEmpty(filePath))
                    throw new Exception("路径不能为空！");
                if (AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.FilePathGetTreeNode(filePath) == null)
                    re.Msg = "不存在";
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }

        /// <summary>
        /// 转到文件资源管理器节点
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <param name="openTextDocument">是否打开文档 0不打开 1 打开</param>
        /// <returns>若MSG存在错误则返回</returns>
        private ResultData OnGoToTreeListNode(string filePath, int openTextDocument)
        {
            ResultData re = new ResultData();
            try
            {
                if (!this.Pvf.PvfIsOpen)
                    re.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_PleaseLoadPvfPackFirst");
                if (string.IsNullOrEmpty(filePath))
                    throw new Exception("路径不能为空！");
                if (openTextDocument == 1)
                {
                    App.Current.Dispatcher.Invoke(() =>
                    {
                        AppCore.ViewModelBase.RootDocument.AddDocument(filePath, true);
                    });
                }
                else
                {
                    AppCore.ViewModelBase.PvfFileTreeViewModel.GoToNode(filePath);
                }
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }

        /// <summary>
        /// 批量获取文件图标
        /// </summary>
        /// <param name="files"></param>
        /// <returns></returns>
        private ResultData<Dictionary<string, string>> FilesToIconBase64Method(List<string> files)
        {
            return ImagePack2Service.Instance.FilesToIconBase64(files, this.Pvf);
        }

        private ResultData<Dictionary<int, FilesToIconBase64Reponse>> FilesToIconBase64NewMethod(List<string> files)
        {
            return ImagePack2Service.Instance.FilesToIconBase64New(files, this.Pvf);
        }

        private ResultData<IEnumerable<Services.PvfParsingNew.WebApiFileData>> GetFileData(string filePath)
        {
            ResultData<IEnumerable<Services.PvfParsingNew.WebApiFileData>> re = new();
            if (!this.Pvf.PvfIsOpen)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_PleaseLoadPvfPackFirst");
                return re;
            }
            if (string.IsNullOrEmpty(filePath))
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_FilePathCannotBeEmpty");
                return re;
            }
            var file = Pvf.GetFile(filePath);
            if (file == null)
            {
                re.Msg = AppSetting.Instance.GetIlogger()?.GetStr("mess_NotExist");
                return re;
            }
            ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.Pvf);
            scriptFileParserNew.PraseStructureMain();
            re.Data = scriptFileParserNew.WebApiGetFileData();
            return re;
        }

        private ResultData<List<WebApiFileRootSectionData>> GetFileRootSestionInfo(string filePath)
        {
            ResultData<List<Services.PvfParsingNew.WebApiFileRootSectionData>> re = new();
            if (!this.Pvf.PvfIsOpen)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_PleaseLoadPvfPackFirst");
                return re;
            }
            if (string.IsNullOrEmpty(filePath))
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_FilePathCannotBeEmpty");
                return re;
            }
            var file = Pvf.GetFile(filePath);
            if (file == null)
            {
                re.Msg = AppSetting.Instance.GetIlogger()?.GetStr("mess_NotExist");
                return re;
            }
            ScriptFileParserNew scriptFileParserNew = new ScriptFileParserNew(file, this.Pvf);
            scriptFileParserNew.PraseStructureMain();
            var items = scriptFileParserNew.WebApiGetFileData();
            if (items != null)
            {
                var te = Mapper.Map<List<WebApiFileRootSectionData>>(items);
                //移除 te中非 IsSection 的数据
                te.RemoveAll(x => !x.IsSection);
                re.Data = te;
            }
            return re;
        }

        //获取字符串表
        public ResultData<IEnumerable<string>> GetStringTable()
        {
            ResultData<IEnumerable<string>> re = new();
            if (!this.Pvf.PvfIsOpen)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_PleaseLoadPvfPackFirst");
                return re;
            }
            string filePath = "stringtable.bin";
            if (!this.Pvf.FileAny(filePath))
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_FileNotExistTitle");
                return re;
            }
            re.Data = Pvf.Strtable.WebApiGetStringTab();
            return re;
        }

        private async Task<ResultData<Dictionary<int, LstFileInfo>>> GetLstFileInfo(string filePath)
        {
            ResultData<Dictionary<int, LstFileInfo>> re = new();
            if (!this.Pvf.PvfIsOpen)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_PleaseLoadPvfPackFirst");
                return re;
            }
            if (!this.Pvf.FileAny(filePath))
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_FileNotExistTitle");
                return re;
            }

            var file = Pvf.GetFile(filePath);
            if (file.FileType != PvfFileType.lst)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_FileNotLst");
                return re;
            }
            var tables = await Pvf.LstFileToLstTab(file);
            if (tables == null)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_FileNoLst");
                return re;
            }

            Dictionary<int, LstFileInfo> dic = new Dictionary<int, LstFileInfo>();

            foreach (var item in tables)
            {
                if (!dic.ContainsKey(item.Key))
                {
                    dic.Add(item.Key, new LstFileInfo()
                    {
                        ItemCode = item.Key,
                        PathHeader = item.Value.Header,
                        ItemPath = item.Value.ItemPath,
                        FullPath = item.Value.GetFullPath(this.Pvf, file),
                        ItemName = Pvf.GetItemName(item.Value.FullPath)
                    });
                }
            }
            re.Data = dic;
            return re;
        }

        /// <summary>
        /// 获取PVF根目录
        /// </summary>
        /// <returns></returns>
        private ResultData<List<string>> GetPvfRootDirectory()
        {
            ResultData<List<string>> re = new ResultData<List<string>>();
            if (!this.Pvf.PvfIsOpen)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_PleaseLoadPvfPackFirst");
                return re;
            }
            List<string> fileList = new List<string>();
            foreach (var item in AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.Trees)
            {
                if (!item.Value.IsFile)
                {
                    fileList.Add(item.Value.FullPath);
                }
            }
            re.Data = fileList;
            return re;
        }

        /// <summary>
        /// 获取pvfUtility版本号
        /// </summary>
        /// <returns></returns>
        private ResultData<string> GetVersion()
        {
            return new ResultData<string>
            {
                Data = System.Windows.Application.ResourceAssembly.GetName().Version.ToString()
            };
        }

        /// <summary>
        ///获取ICON图标的时间限制记录
        /// </summary>
        private DateTime? GetIconTimeLog { get; set; }

        private async Task<ResultData<string>> GetFileIcon(string filePath)
        {
            ResultData<string> re = new ResultData<string>();
            if (!this.Pvf.PvfIsOpen)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_PleaseLoadPvfPackFirst");
                return re;
            }
            if (string.IsNullOrEmpty(filePath))
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_FilePathCannotBeEmpty");
                return re;
            }
            if (!Pvf.FileList.TryGetValue(filePath, out var file))
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_FileNotExistTitle");
                return re;
            }
            if (GetIconTimeLog != null)
            {
                if (GetIconTimeLog.Value.AddSeconds(0.5) > DateTime.Now)
                {
                    re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_Interval");
                    return re;
                }
            }
            if (AppSetting.Instance.ImagePacks2Options.ImgCount == 0)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_UserNotLoadImagePack2ModelDir");
                return re;
            }
            GetIconTimeLog = DateTime.Now;

            if (!file.GetIcon(this.Pvf, out var iconInfo))
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_FileNoIconTag");
                return re;
            }

            var iconData = ImagePack2Service.Instance.GetImage2(iconInfo.Value.Key, iconInfo.Value.Value);

            if (iconData == null || iconData.Data == null)
            {
                re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ImagePacks2ModelDirNoIcon"), iconInfo.Value.Key, iconInfo.Value.Value);
                return re;
            }

            re.Data = Utools.ImageHelper.BytesToBase64Image(ImageHelper.BitmapToBytes(iconData.Data));
            return re;
        }

        /// <summary>
        /// 使用物品代码转换物品信息
        /// </summary>
        /// <param name="lstName"></param>
        /// <param name="itemCode"></param>
        /// <returns></returns>
        private ResultData<ItemCodeToFileInfoDto> ItemCodeToFileInfo(string lstName, int? itemCode)
        {
            ResultData<ItemCodeToFileInfoDto> re = new ResultData<ItemCodeToFileInfoDto>();
            if (string.IsNullOrEmpty(lstName))
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_LstNameCannotBeEmpty");
                return re;
            }
            if (itemCode == null)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_ItemCodeCannotBeEmpty");
                return re;
            }
            var lstNames = lstName.Split(",", options: StringSplitOptions.RemoveEmptyEntries);
            var pvf = AppCore.ViewModelBase.PVF;
            if (!pvf.PvfIsOpen)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_PleaseLoadPvfPackFirst");
                return re;
            }

            var info = pvf.ListFileTable.GetLstItem(lstNames, itemCode.Value);
            if (info == null)
            {
                re.Msg = string.Format(AppSetting.Instance.GetIlogger().GetStr("mess_ItemCodeNoFound"), lstName, itemCode); return re;
            }

            re.Data = new ItemCodeToFileInfoDto
            {
                FilePath = info.FullPath,
                ItemName = pvf.GetItemName(info.FullPath),
                Path = info.ItemPath
            };
            return re;
        }

        private ResultData<ItemCodesToFileInfosDto> ItemCodesToFileInfos(ItemCodesToFileInfosRes res)
        {
            ResultData<ItemCodesToFileInfosDto> re = new ResultData<ItemCodesToFileInfosDto>()
            {
            };
            if (res.lstNames == null || res.lstNames.Count == 0)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_LstNameCannotBeEmpty2"); return re;
            }
            if (res.ItemCodes == null || res.ItemCodes.Count == 0)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_ItemCodesCannotBeEmpty"); return re;
            }
            var pvf = AppCore.ViewModelBase.PVF;
            if (!pvf.PvfIsOpen)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_PleaseLoadPvfPackFirst");
                return re;
            }
            var infos = new Dictionary<int, ItemCodeToFileInfoDto>();
            foreach (var itemCode in res.ItemCodes)
            {
                if (!infos.ContainsKey(itemCode))
                {
                    string? filePath = pvf.ListFileTable.ItemCodeConvertFilePath(res.lstNames, itemCode);
                    if (filePath != null)
                    {
                        infos.Add(itemCode, new ItemCodeToFileInfoDto
                        {
                            FilePath = filePath,
                            ItemName = pvf.GetItemName(filePath)
                        });
                    }
                }
            }
            re.Data = new ItemCodesToFileInfosDto
            {
                Infos = infos
            };
            return re;
        }

        /// <summary>
        /// 获取文件资源管理器选中文件集合
        /// </summary>
        /// <returns></returns>
        private ResultData<IEnumerable<string>> GetTreeSelectedFiles()
        {
            ResultData<IEnumerable<string>> re = new ResultData<IEnumerable<string>>();
            re.Data = AppCore.ViewModelBase.PvfFileTreeViewModel.GetSelectedFilePaths(ViewModels.TreeFolder.GetTreeType.File);
            return re;
        }

        /// <summary>
        /// 获取查找面板文件资源管理器选中文件集合
        /// </summary>
        /// <returns></returns>
        private ResultData<IEnumerable<string>> GetSearchPanelSelectedFiles()
        {
            ResultData<IEnumerable<string>> re = new ResultData<IEnumerable<string>>();
            re.Data = AppCore.ViewModelBase.SearchResultViewModel.TreeViewModel.GetSelectedFilePaths(ViewModels.TreeFolder.GetTreeType.File);
            return re;
        }

        /// <summary>
        /// 获取文件资源管理器选中文件路径
        /// </summary>
        /// <returns></returns>
        private ResultData<string?> GetTreeFocusedFilePath()
        {
            ResultData<string?> re = new ResultData<string?>()
            {
                Data = AppCore.ViewModelBase.PvfFileTreeViewModel.SelectedNodeBindgBase?.Value?.FullPath
            };
            return re;
        }

        /// <summary>
        /// 获取查找面板 文件资源管理器选中文件路径
        /// </summary>
        /// <returns></returns>
        private ResultData<string?> GetSearchPanelTreeFocusedFilePath()
        {
            ResultData<string?> re = new ResultData<string?>()
            {
                Data = AppCore.ViewModelBase?.SearchResultViewModel?.TreeViewModel?.SelectedNodeBindgBase?.Value?.FullPath
            };
            return re;
        }

        /// <summary>
        /// 文件是否存在
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public ResultData FileIsExists(string filePath)
        {
            ResultData re = new ResultData();
            if (!this.Pvf.PvfIsOpen)
                re.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_PleaseLoadPvfPackFirst");
            else
            {
                if (!Pvf.FileAny(filePath))
                    re.Msg = AppSetting.Instance.GetIlogger()?.GetStr("mess_NotExist");
            }
            return re;
        }

        /// <summary>
        /// 获取文件列表
        /// </summary>
        /// <param name="dirName">目录名称</param>
        /// <param name="returnType">返回类型 0= List<string> 1= string</param>
        /// <returns></returns>
        private object GetFileList(string? dirName, int returnType, string fileType)
        {
            PvfFileType? pvfFileType = null;
            if (!string.IsNullOrEmpty(fileType))
            {
                if (AppSetting.Instance.PvfConfig.PvfFileTypeDic.TryGetValue(fileType, out var filetype))
                {
                    pvfFileType = filetype;
                }
            }
            return returnType == 0 ? GetFileList(dirName, pvfFileType) : GetFileListText(dirName, pvfFileType);
        }

        /// <summary>
        /// 获取文件列表 返回集合
        /// </summary>
        /// <param name="dirName"></param>
        /// <returns></returns>
        private ResultData<IEnumerable<string>> GetFileList(string dirName, PvfFileType? fileType)
        {
            ResultData<IEnumerable<string>> result = new();
            if (!this.Pvf.PvfIsOpen)
            {
                result.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_PleaseLoadPvfPackFirst");
            }
            else
            {
                result.Data = Pvf.GetFiles(dirName, fileType);
            }
            return result;
        }

        /// <summary>
        /// 获取文件列表 返回TEXT
        /// </summary>
        /// <param name="dirName"></param>
        /// <returns></returns>
        private ResultData<string> GetFileListText(string dirName, PvfFileType? fileType)
        {
            ResultData<string> result = new();
            if (!this.Pvf.PvfIsOpen)
            {
                result.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_PleaseLoadPvfPackFirst");
            }
            else
            {
                var list = Pvf.GetFiles(dirName, fileType);
                if (list != null && list.Any())
                {
                    result.Data = string.Join("\r\n", list);
                }
            }
            return result;
        }

        /// <summary>
        /// 获取所有重要的 Lst文件
        /// </summary>
        /// <returns></returns>
        private ResultData<IEnumerable<string>> GetAllLstFileList()
        {
            ResultData<IEnumerable<string>> result = new();
            if (!this.Pvf.PvfIsOpen)
            {
                result.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_PleaseLoadPvfPackFirst");
                return result;
            }
            result.Data = Pvf.ListFileTable.LstFilePaths.Values;
            return result;
        }

        /// <summary>
        /// 获取文件内容
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <param name="useCompatibleDecompiler">使用兼容性反编译器</param>
        /// <returns></returns>
        private ResultData<string> GetFileContent(string filePath, bool useCompatibleDecompiler, string? encodingType)
        {
            ResultData<string> result = new ResultData<string>();
            if (!this.Pvf.PvfIsOpen)
            {
                result.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_PleaseLoadPvfPackFirst");
                return result;
            }
            if (!Pvf.FileAny(filePath))
            {
                result.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_FileNotExistTitle");
                return result;
            }
            Models.Pvf.Enums.EncodingType? encdoing = null;
            if (!string.IsNullOrEmpty(encodingType) && encodingType.ToLower() != "null")
            {
                if (Enum.TryParse(typeof(Models.Pvf.Enums.EncodingType), encodingType, out var val))
                {
                    encdoing = (Models.Pvf.Enums.EncodingType?)val;
                }
                else
                {
                    result.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_EncodingError");
                    return result;
                }
            }
            result.Data = Pvf.GetFileText(filePath, encdoing, useCompatibleDecompiler, false);
            return result;
        }

        private ResultData<FileContentListDto> GetFileContents(GetFileContentRes res)
        {
            ResultData<FileContentListDto> re = new ResultData<FileContentListDto>()
            {
                Data = new FileContentListDto
                {
                    FileContentData = new Dictionary<string, string>()
                }
            };
            if (res.FileList == null || !res.FileList.Any())
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_RequestContentCannotBeEmpty");
                return re;
            }
            if (!this.Pvf.PvfIsOpen)
            {
                re.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_PleaseLoadPvfPackFirst");
                return re;
            }
            FileContentListDto dto = new FileContentListDto()
            {
                FileContentData = new Dictionary<string, string>()
            };
            Models.Pvf.Enums.EncodingType? encdoing = null;
            if (!string.IsNullOrEmpty(res.EncodingType))
            {
                if (Enum.TryParse(typeof(Models.Pvf.Enums.EncodingType), res.EncodingType, out var val))
                {
                    encdoing = (Models.Pvf.Enums.EncodingType?)val;
                }
                else
                {
                    re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_EncodingError");
                    return re;
                }
            }

            foreach (var item in res.FileList)
            {
                if (Pvf.FileList.TryGetValue(item, out var file))
                {
                    var text = Pvf.GetFileText(file, encdoing, res.UseCompatibleDecompiler, false);
                    if (!dto.FileContentData.ContainsKey(item))
                    {
                        dto.FileContentData.Add(item, text);
                    }
                }
            }
            re.Data = dto;
            return re;
        }

        /// <summary>
        /// 获取物品信息
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        private ResultData<ItemInfoDto> GetItemInfo(string filePath)
        {
            ResultData<ItemInfoDto> result = new ResultData<ItemInfoDto>();
            if (!this.Pvf.PvfIsOpen)
            {
                result.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_PleaseLoadPvfPackFirst");
                return result;
            }
            if (Pvf.FileList.TryGetValue(filePath, out var file))
            {
                result.Data = new ItemInfoDto
                {
                    ItemCode = file.ItemCode,
                    ItemName = Pvf.GetItemName(file)
                };
            }
            else
            {
                result.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_FileNotExistTitle");
            }
            return result;
        }

        /// <summary>
        ///批量获取物品信息 若文件不存在则不会存在字典集合中！
        /// </summary>
        /// <returns></returns>
        private ResultData<Dictionary<string, ItemInfoDto>> GetItemInfos(IEnumerable<string> fileList)
        {
            ResultData<Dictionary<string, ItemInfoDto>> result = new ResultData<Dictionary<string, ItemInfoDto>>();
            if (!this.Pvf.PvfIsOpen)
            {
                result.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_PleaseLoadPvfPackFirst");
                return result;
            }
            Dictionary<string, ItemInfoDto> dic = new Dictionary<string, ItemInfoDto>();
            foreach (var filePath in fileList)
            {
                if (Pvf.FileList.TryGetValue(filePath, out var file))
                {
                    dic.Add(filePath, new ItemInfoDto()
                    {
                        ItemCode = file.ItemCode,
                        ItemName = Pvf.GetItemName(file)
                    });
                }
            }
            result.Data = dic;
            return result;
        }

        /// <summary>
        /// 删除文件
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        private ResultData DeleteFile(string filePath)
        {
            ResultData result = new ResultData();
            if (!this.Pvf.PvfIsOpen)
            {
                result.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_PleaseLoadPvfPackFirst");
                return result;
            }
            if (!this.Pvf.FileAny(filePath))
            {
                result.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_FileNotExistTitle");
            }
            else
            {
                lock (this)
                {
                    this.Pvf.DeleteFile(filePath);
                    AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.DeleteTreeNode(new List<string>() { filePath });
                }
            }
            return result;
        }

        /// <summary>
        /// 批量删除文件
        /// </summary>
        /// <param name="fileList"></param>
        /// <returns>返回未被删除的文件</returns>
        private ResultData<IEnumerable<string>> DeleteFiles(IEnumerable<string> fileList)
        {
            ResultData<IEnumerable<string>> result = new ResultData<IEnumerable<string>>();
            if (!this.Pvf.PvfIsOpen)
            {
                result.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_PleaseLoadPvfPackFirst");
                return result;
            }
            lock (this)
            {
                List<string> anyFiles = new List<string>();
                List<string> inexistenceFiles = new List<string>();

                foreach (var filePath in fileList)
                {
                    if (Pvf.FileAny(filePath))
                    {
                        anyFiles.Add(filePath);
                    }
                    else
                    {
                        inexistenceFiles.Add(filePath);
                    }
                }
                this.Pvf.DeleteFiles(anyFiles);
                AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.DeleteTreeNode(anyFiles);
                result.Data = inexistenceFiles;
            }
            return result;
        }

        /// <summary>
        /// PVF文件另存为
        /// </summary>
        /// <param name="filePath">另存为路径</param>
        /// <returns></returns>
        private async Task<ResultData> SaveAsPvfFile(string filePath)
        {
            ResultData result = new();

            if (string.IsNullOrEmpty(filePath))
            {
                result.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_FilePathCannotBeEmpty");
                return result;
            }
            if (string.IsNullOrEmpty(System.IO.Path.GetFileName(filePath)))
            {
                result.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_FilePathNoFileName");
                return result;
            }
            if (!this.Pvf.PvfIsOpen)
            {
                result.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_PleaseLoadPvfPackFirst");
                return result;
            }
            var status = await Task.Run(() => Pvf.SavePvfPack(filePath, false, AppCore.ViewModelBase.MainProgress));
            return status;
        }

        /// <summary>
        /// 获取当前载入的封包文件路径
        /// </summary>
        /// <returns></returns>
        private ResultData<string> GetPvfPackFilePath()
        {
            ResultData<string> result = new();
            if (!this.Pvf.PvfIsOpen)
            {
                result.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_PleaseLoadPvfPackFirst");
                return result;
            }
            result.Data = Pvf.PvfPackFilePath;
            return result;
        }

        /// <summary>
        /// 导入单个文件 若文件存在则更新 若文件不存在则会新增 无需刷新文件资源管理器
        /// </summary>
        /// <returns></returns>
        private async Task<ResultData> ImportFile(string filePath, Stream stream)
        {
            ResultData result = new();

            if (!this.Pvf.PvfIsOpen)
            {
                result.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_PleaseLoadPvfPackFirst");
                return result;
            }
            if (!await AppCore.ViewModelBase.PvfFileTreeViewModel.WebApiImportFile(stream, filePath))
            {
                result.Msg = AppSetting.Instance.GetIlogger()?.GetStr("mess_ImportFailed");
            }
            return result;
        }

        /// <summary>
        /// 批量导入文件 返回未成功导入的文件集合
        /// </summary>
        /// <param name="resList"></param>
        /// <returns></returns>
        private async Task<ResultData<IEnumerable<string>>> ImportFiles(IEnumerable<ImportFileRes> fileDataList)
        {
            return await AppCore.ViewModelBase.PvfFileTreeViewModel.WebApiImportFiles(fileDataList);
        }

        /// <summary>
        /// 获取对应文件的 lst
        /// </summary>
        /// <param name="fileList"></param>
        /// <returns></returns>
        private ResultData<ConcurrentDictionary<string, ConcurrentDictionary<int, string>>> FileListToLstRows(IEnumerable<string> fileList)
        {
            var result = new ResultData<ConcurrentDictionary<string, ConcurrentDictionary<int, string>>>();

            if (!this.Pvf.PvfIsOpen)
            {
                result.Msg = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_PleaseLoadPvfPackFirst");
                return result;
            }
            if (fileList == null || !fileList.Any())
            {
                result.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_FileListCannotBeEmpty");
                return result;
            }

            result.Data = Pvf.FilesToLstDic(fileList);
            return result;
        }

        /// <summary>
        /// 获取正在使用的编辑器文档文件路径
        /// </summary>
        /// <returns></returns>
        private ResultData<string> GetActiveDocumentFilePath()
        {
            ResultData<string> re = new ResultData<string>();
            var documents = AppCore.ViewModelBase.RootDocument.Documents;

            if (documents == null || !documents.Any())
            {
                return re;
            }
            foreach (var item in documents)
            {
                if (item is PvfFileDocument docu && docu.IsActive)
                {
                    re.Data = docu.FullPath;
                }
            }

            return re;
        }

        private async Task<ResultData<List<string>>> SearchPvf(SearchConfig searchConfig)
        {
            var result = await Task.Run(() => new SearchService(searchConfig, Pvf).Search());
            return new ResultData<List<string>>
            {
                Data = result.Data == null ? null : result.Data.ToList()
            };
        }

        #endregion Const

        /// <summary>
        /// 监听任务
        /// </summary>
        /// <param name="result"></param>
        private async void HandleIncomingConnections(IAsyncResult result)
        {
            HttpListenerResponse response = null;
            HttpListenerRequest request = null;
            bool isError = false;
            string errorMsg = null;
            try
            {
                if (HttpServer.IsListening)
                {
                    HttpServer.BeginGetContext(HandleIncomingConnections, null);

                    HttpListenerContext context = HttpServer.EndGetContext(result);

                    response = context.Response;
                    //解析Request请求
                    request = context.Request;
                    response.AppendHeader("Access-Control-Allow-Origin", "*");

                    using (var stream = new MemoryStream())
                    {
                        switch (request.HttpMethod)
                        {
                            case "POST":
                                {
                                    using (StreamReader reader = new StreamReader(context.Request.InputStream, Encoding.UTF8))
                                    {
                                        string postContext = await reader.ReadToEndAsync();

                                        switch (request.Url.AbsolutePath)
                                        {
                                            case "/file":
                                                if (Pvf.PvfIsOpen)
                                                {
                                                    await HttpImportFile(response, request.QueryString.Get("name"), Utools.BytesHelper.StringToStream(postContext));
                                                }
                                                break;

                                            case DeleteFilesUrl://批量删除文件

                                                this.WriteData(this.DeleteFiles(Utools.ObjectConversion.JsonToObject<IEnumerable<string>>(postContext)), stream);
                                                response.StatusCode = 200;

                                                break;

                                            case ImportFileUrl://导入单个文件

                                                WriteData(await this.ImportFile(request.QueryString.Get("filePath"), Utools.BytesHelper.StringToStream(postContext)), stream);
                                                response.StatusCode = 200;

                                                break;

                                            case ImportFilesUrl://批量导入文件
                                                WriteData(await ImportFiles(Utools.ObjectConversion.JsonToObject<IEnumerable<ImportFileRes>>(postContext)), stream);
                                                response.StatusCode = 200;

                                                break;

                                            case GetItemInfosUrl://批量获取物品信息
                                                this.WriteData(this.GetItemInfos(Utools.ObjectConversion.JsonToObject<IEnumerable<string>>(postContext)), stream);
                                                response.StatusCode = 200;

                                                break;

                                            case FileListToLstRowsUrl:
                                                this.WriteData(this.FileListToLstRows(Utools.ObjectConversion.JsonToObject<IEnumerable<string>>(postContext)), stream);
                                                response.StatusCode = 200;

                                                break;

                                            case GetFileContentsUrl:
                                                this.WriteData(this.GetFileContents(Utools.ObjectConversion.JsonToObject<GetFileContentRes>(postContext)), stream);
                                                response.StatusCode = 200;
                                                break;

                                            case SearchPvfUrl:
                                                this.WriteData(await this.SearchPvf(Utools.ObjectConversion.JsonToObject<SearchConfig>(postContext)), stream);
                                                response.StatusCode = 200;
                                                break;

                                            case ItemCodesGetFileInfosUrl:
                                                this.WriteData(this.ItemCodesToFileInfos(Utools.ObjectConversion.JsonToObject<ItemCodesToFileInfosRes>(postContext)), stream);
                                                response.StatusCode = 200;
                                                break;

                                            case FilesToIconBase64:
                                                this.WriteData(await Task.Run(() => this.FilesToIconBase64Method(Utools.ObjectConversion.JsonToObject<List<string>>(postContext))), stream);
                                                response.StatusCode = 200;
                                                break;

                                            case FilesToIconBase64NewUrl:
                                                this.WriteData(await Task.Run(() => this.FilesToIconBase64NewMethod(Utools.ObjectConversion.JsonToObject<List<string>>(postContext))), stream);
                                                response.StatusCode = 200;
                                                break;

                                            default:
                                                //PvfEdit的接口
                                                if (request.Url.AbsolutePath == null || request.Url.AbsolutePath.Length == 0 || request.Url.AbsolutePath == "/")
                                                {
                                                    var cmd = Utools.ObjectConversion.JsonToObject<PvfEditHttpCommand>(postContext);
                                                    string resultData = string.Empty;

                                                    if (!Pvf.PvfIsOpen)
                                                    {
                                                        cmd.ErrorStr = AppSetting.Instance.GetIlogger().GetStrNoReplace("mess_PleaseLoadPvfPackFirst");
                                                        resultData = PvfEditGetFileText(cmd);
                                                    }
                                                    else
                                                    {
                                                        switch (cmd.Cmd)
                                                        {
                                                            case Command.GetFileText:
                                                                resultData = PvfEditGetFileText(cmd);
                                                                break;

                                                            case Command.GetFilePaths:
                                                                resultData = PvfEditGetFilePaths(cmd, false);
                                                                break;

                                                            case Command.WriteFile:
                                                                resultData = await PvfEditWriteFile(cmd);
                                                                break;

                                                            case Command.GetItemNameAndItemCode:
                                                                resultData = GetItemCodeAndItemName(cmd);
                                                                break;

                                                            case Command.DeleteFiles:
                                                                resultData = PvfEditDeleteFile(cmd);
                                                                break;

                                                            case Command.GetNowPvfPath:
                                                                resultData = PvfEditGetNowPvfPath(cmd);
                                                                break;

                                                            case Command.RefTreeDatas:
                                                                App.Current.Dispatcher.Invoke(() =>
                                                                {
                                                                    AppCore.ViewModelBase.BarsVm.ApiRefTree();
                                                                });
                                                                break;

                                                            case Command.GetTreeCheckedFiles:
                                                                cmd.FilePaths = AppCore.ViewModelBase.PvfFileTreeViewModel.GetSelectedFilePaths(ViewModels.TreeFolder.GetTreeType.File);
                                                                cmd.Cmd = Command.GetFileText;
                                                                resultData = Utools.ObjectConversion.ToJson(cmd);
                                                                break;

                                                            case Command.GetTreeCheckedFilesFromSearchResult:
                                                                cmd.FilePaths = AppCore.ViewModelBase.SearchResultViewModel.TreeViewModel.GetSelectedFilePaths(ViewModels.TreeFolder.GetTreeType.File);

                                                                resultData = Utools.ObjectConversion.ToJson(cmd);
                                                                break;

                                                            case Command.GetFilePaths2:

                                                                resultData = PvfEditGetFilePaths(cmd, true);
                                                                break;

                                                            default:
                                                                cmd.ErrorStr = AppSetting.Instance.GetIlogger().GetStr("mess_UnrecognizedCommand");
                                                                resultData = Utools.ObjectConversion.ToJson(cmd);

                                                                break;
                                                        }
                                                    }

                                                    var listWriter = new StreamWriter(stream);
                                                    listWriter.Write(resultData);

                                                    listWriter.Flush();

                                                    response.StatusCode = 200;
                                                }

                                                break;
                                        }
                                    }
                                }
                                break;

                            case "GET":
                                {
                                    switch (request.Url.AbsolutePath)
                                    {
                                        case GetFileListUrl://获取文件列表
                                            var obj = this.GetFileList(request.QueryString.Get("dirName"), request.QueryString.Get("returnType").ToInt(), request.QueryString.Get("fileType"));
                                            WriteData(obj, stream);
                                            response.StatusCode = 200;
                                            break;

                                        case GetAllLstFileListUrl://获取所有重要的lst

                                            WriteData(this.GetAllLstFileList(), stream);
                                            response.StatusCode = 200;
                                            break;

                                        case GetFileContentUrl://获取文件内容
                                            WriteData(this.GetFileContent(request.QueryString.Get("filePath"), request.QueryString.Get("useCompatibleDecompiler").ToBoolen(), request.QueryString.Get("encodingType")), stream);
                                            response.StatusCode = 200;
                                            break;

                                        case DeleteFileUrl://删除文件
                                            WriteData(this.DeleteFile(request.QueryString.Get("filePath")), stream);
                                            response.StatusCode = 200;
                                            break;

                                        case GetItemInfoUrl:
                                            WriteData(this.GetItemInfo(request.QueryString.Get("filePath")), stream);
                                            response.StatusCode = 200;

                                            break;

                                        case GetTreeListFocusedFilesUrl://获取文件资源管理器选中文件
                                            WriteData(this.GetTreeFocusedFilePath(), stream);
                                            response.StatusCode = 200;

                                            break;

                                        case GetSearchPanelTreeListFucusedFileListUrl://获取查找面板文件资源管理器选中文件
                                            WriteData(this.GetSearchPanelTreeFocusedFilePath(), stream);
                                            response.StatusCode = 200;
                                            break;

                                        case GetActiveDocumentFilePathUrl://获取当前文档文件
                                            WriteData(this.GetActiveDocumentFilePath(), stream);
                                            response.StatusCode = 200;

                                            break;

                                        case SaveAsPvfFileUr://封包另存为
                                            this.WriteData(await this.SaveAsPvfFile(request.QueryString.Get("filePath")), stream);
                                            response.StatusCode = 200;

                                            break;

                                        case GetPvfPackFilePathUrl://获取当前载入的封包路径
                                            WriteData(this.GetPvfPackFilePath(), stream);
                                            response.StatusCode = 200;

                                            break;

                                        case FileIsExistsUrl://确定文件是否存在
                                            WriteData(this.FileIsExists(request.QueryString.Get("filePath")), stream);
                                            response.StatusCode = 200;
                                            break;

                                        case GetTreeSelectedFilessUrl://文件资源管理器选中文件集合
                                            WriteData(this.GetTreeSelectedFiles(), stream);
                                            response.StatusCode = 200;
                                            break;

                                        case GetSearchPanelSelectedFilesUrl://获取查找面板文件资源管理器选中文件集合
                                            WriteData(this.GetSearchPanelSelectedFiles(), stream);
                                            response.StatusCode = 200;
                                            break;

                                        case ItemCodeGetFileInfoUrl://使用物品代码转换物品信息
                                            string? itemCodeStr = request.QueryString.Get("itemCode");
                                            int? itemCode;
                                            if (itemCodeStr != null)
                                            {
                                                if (int.TryParse(itemCodeStr, out var val))
                                                {
                                                    itemCode = val;
                                                }
                                                else
                                                {
                                                    itemCode = null;
                                                }
                                            }
                                            else
                                            {
                                                itemCode = null;
                                            }
                                            WriteData(this.ItemCodeToFileInfo(request.QueryString.Get("lstNames"), itemCode), stream);
                                            response.StatusCode = 200;
                                            break;

                                        case GetVersionUrl:
                                            WriteData(this.GetVersion(), stream);
                                            response.StatusCode = 200;
                                            break;

                                        case GetFileIconUrl:
                                            WriteData(await this.GetFileIcon(request.QueryString.Get("filePath")), stream);

                                            response.StatusCode = 200;
                                            break;

                                        case GetPvfRootDirectoryUrl:
                                            WriteData(this.GetPvfRootDirectory(), stream);
                                            response.StatusCode = 200;

                                            break;

                                        case GetLstFileInfoUrl:
                                            WriteData(await this.GetLstFileInfo(request.QueryString.Get("filePath")), stream);
                                            response.StatusCode = 200;
                                            break;

                                        case GetStringTableUrl:
                                            WriteData(GetStringTable(), stream);
                                            response.StatusCode = 200;
                                            break;

                                        case GetFileDataUrl:
                                            WriteData(this.GetFileData(request.QueryString.Get("filePath")), stream);
                                            response.StatusCode = 200;
                                            break;

                                        case GetFileRootSestionInfoUrl:
                                            WriteData(this.GetFileRootSestionInfo(request.QueryString.Get("filePath")), stream);
                                            response.StatusCode = 200;
                                            break;

                                        case GoToTreeListNode:
                                            WriteData(this.OnGoToTreeListNode(request.QueryString.Get("filePath"), request.QueryString.Get("openTextDocument").ObjToInt()), stream);
                                            response.StatusCode = 200;
                                            break;

                                        case FolderExists:
                                            WriteData(this.OnFolderExists(request.QueryString.Get("filePath")), stream);
                                            response.StatusCode = 200;
                                            break;

                                        case "/file":

                                            HttpExtractFile(context.Response, stream, request.QueryString.Get("name"));

                                            break;

                                        case "/list":
                                            HttpListFile(request, stream, context.Response);
                                            break;

                                        case "/listSearch":
                                            HttpListSearch(request, stream, context.Response);
                                            break;
                                    }
                                }

                                break;

                            case "DELETE":

                                switch (request.Url.AbsolutePath)
                                {
                                    case "/file":
                                        HttpDeleteFile(request.QueryString.Get("name"), context.Response);
                                        break;

                                    default:
                                        break;
                                }

                                break;
                        }

                        //构造Response响应

                        response.ContentType = "application/json;charset=UTF-8";
                        response.ContentEncoding = Encoding.UTF8;
                        response.AppendHeader("Content-Type", "application/json;charset=UTF-8");
                        if (response.StatusCode != 200)
                        {
                            response.StatusCode = 404;
                        }
                        response.ContentLength64 = stream.Length;
                        //先设定长度 再写入数据

                        await response.OutputStream.WriteAsync(stream.GetBuffer(), 0, (int)stream.Length);
                    }
                }
            }
            catch (Exception ex)
            {
                isError = true;

                if (request != null)
                {
                    errorMsg = $"请求类型：{request.HttpMethod} Url：{request.Url.AbsolutePath}";
                }
                errorMsg += ex.Message;

                //出错后也要返回数据
                if (!(errorMsg.Contains("Cannot access a disposed object.\r\nObject name: 'System.Threading.ThreadPoolBoundHandle'.") || errorMsg.Contains("The IAsyncResult object was not returned from the corresponding asynchronous method on this class. (Parameter 'asyncResult')")))
                {
                    AppCore.Logger.Error(ex.Message);
                }
                else
                {
                    isError = false;
                }
            }
            finally
            {
                response?.Close();
                //if (isError && response != null)
                //{
                //    using (var stream = new MemoryStream())
                //    {
                //        response.ContentType = "application/json;charset=UTF-8";
                //        response.ContentEncoding = Encoding.UTF8;
                //        response.AppendHeader("Content-Type", "application/json;charset=UTF-8");
                //        response.StatusCode = 200;
                //        //response.ContentLength64 = stream.Length;
                //        var listWriter = new StreamWriter(stream);
                //        listWriter.Write(errorMsg);
                //        //先设定长度 再写入数据
                //        await response.OutputStream.WriteAsync(stream.GetBuffer(), 0, (int)stream.Length);
                //    }
                //}
            }
        }

        private void WriteData(object obj, Stream stream)
        {
            var listWriter = new StreamWriter(stream);
            listWriter.Write(Utools.ObjectConversion.ToJson(obj));

            listWriter.Flush();
        }

        private void HttpListSearch(HttpListenerRequest req, MemoryStream stream, HttpListenerResponse resp)
        {
            if (!this.Pvf.PvfIsOpen)
            {
                resp.StatusCode = 404;
                return;
            }
            var listWriter = new StreamWriter(stream);
            foreach (var item in this.Pvf.FileList.Keys)
                listWriter.WriteLine(item);

            listWriter.Flush();
            resp.StatusCode = (int)HttpStatusCode.OK;
            //Logger.Success("HTTP服务 :: 成功列出搜索结果");
        }

        /// <summary>
        ///     HTTP请求列出文件
        /// </summary>
        /// <param name="req"></param>
        /// <param name="stream"></param>
        /// <param name="resp"></param>
        private void HttpListFile(HttpListenerRequest req, MemoryStream stream, HttpListenerResponse resp)
        {
            if (this.Pvf.PvfIsOpen)
            {
                var pathName = req.QueryString.Get("path");
                var listWriter = new StreamWriter(stream);
                foreach (var item in this.Pvf.GetFileObjs(pathName)) listWriter.WriteLine(item.FileName);

                listWriter.Flush();
                resp.StatusCode = (int)HttpStatusCode.OK;
            }
            else
            {
                resp.StatusCode = 404;
            }
            //Logger.Success($"HTTP服务 :: 成功列出文件夹{pathName}");
        }

        /// <summary>
        ///     HTTP请求删除文件
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="fileName"></param>
        /// <param name="resp"></param>
        private void HttpDeleteFile(string fileName, HttpListenerResponse resp)
        {
            if (this.Pvf.PvfIsOpen)
            {
                resp.StatusCode = 404;
                return;
            }
            lock (this.Pvf)
            {
                //var writer = new StreamWriter(stream);
                this.Pvf.DeleteFile(fileName);
            }

            resp.StatusCode = (int)HttpStatusCode.OK;
            //Logger.Success($"HTTP服务 :: 成功删除文件(夹){fileName}");
        }

        /// <summary>
        ///     HTTP请求导入文件
        /// </summary>
        /// <param name="req"></param>
        /// <param name="file"></param>
        /// <param name="fileName"></param>
        /// <param name="resp"></param>
        /// <returns></returns>
        private async Task HttpImportFile(HttpListenerResponse req, string fileName, Stream source)
        {
            if (this.Pvf.PvfIsOpen)
            {
                await AppCore.ViewModelBase.PvfFileTreeViewModel.WebApiImportFile(source, fileName);

                req.StatusCode = (int)HttpStatusCode.OK;
            }
            else
            {
                req.StatusCode = 404;
            }
        }

        /// <summary>
        ///     HTTP请求提取文件
        /// </summary>
        /// <param name="file"></param>
        /// <param name="resp"></param>
        /// <param name="stream"></param>
        /// <param name="fileName"></param>
        private void HttpExtractFile(HttpListenerResponse resp, Stream stream, string fileName)
        {
            if (this.Pvf.PvfIsOpen)
            {
                var file = this.Pvf.GetFile(fileName);
                if (file == null)
                {
                    resp.StatusCode = (int)HttpStatusCode.NotFound;
                    return;
                }
                var data = Pvf.ExtractFile(stream, file,
              AppSetting.Instance.PvfConfig.ExtractConfig.DecompileBinaryAni, AppSetting.Instance.PvfConfig.ExtractConfig.DecompileScript,
              AppSetting.Instance.PvfConfig.ExtractConfig.ConvertConvertSimplifiedChinese, true);
                if (!data)
                {
                    resp.StatusCode = (int)HttpStatusCode.InternalServerError;
                    return;
                }
                resp.ContentType = "application/octet-stream";
                resp.ContentEncoding = null;
            }
            else
            {
                resp.StatusCode = (int)HttpStatusCode.NotFound;
            }
        }

        #region PvfEditHttp请求

        /// <summary>
        /// 获取文件集合
        /// </summary>
        /// <param name="cmd"></param>
        /// <returns></returns>
        private string PvfEditGetFilePaths(PvfEditHttpCommand cmd, bool isReturnTxt)
        {
            if (string.IsNullOrEmpty(cmd.Value))
            {
                cmd.ErrorStr = "文件路径不能为空！";
                return Utools.ObjectConversion.ToJson(cmd);
            }
            if (cmd.Value == "Full")
            {
                cmd.Value = string.Empty;
            }
            var paths = Pvf.GetFiles(cmd.Value).ToList();
            if (isReturnTxt)
            {
                if (paths == null || !paths.Any())
                {
                    return string.Empty;
                }
                return string.Join("\r\n", paths);
            }
            else
            {
                cmd.FilePaths = paths;
                return Utools.ObjectConversion.ToJson(cmd);
            }
        }

        /// <summary>
        /// 获取文件内容
        /// </summary>
        /// <param name="cmd"></param>
        /// <returns></returns>
        private string PvfEditGetFileText(PvfEditHttpCommand cmd)
        {
            if (string.IsNullOrEmpty(cmd.Value))
            {
                cmd.ErrorStr = "文件路径不能为空！";
                return Utools.ObjectConversion.ToJson(cmd);
            }
            if (!Pvf.FileAny(cmd.Value))
            {
                cmd.ErrorStr = "文件不存在！";
                return Utools.ObjectConversion.ToJson(cmd);
            }

            bool? UseDecompile = cmd.GetUseDecompile();
            if (AppSetting.Instance.ClientApiOptions.UseCompatibleDecompiler)
            {
                UseDecompile = true;
            }
            cmd.FileText = Pvf.GetFileText(cmd.Value, null, UseDecompile);
            //if (!string.IsNullOrEmpty(cmd.FileText))
            //{
            //    cmd.FileText = cmd.FileText.Replace("\r\n","\n");

            //}
            return Utools.ObjectConversion.ToJson(cmd);
        }

        /// <summary>
        /// 写入或更新文件内容
        /// </summary>
        /// <param name="cmd"></param>
        /// <returns></returns>
        public async Task<string> PvfEditWriteFile(PvfEditHttpCommand cmd)
        {
            if (string.IsNullOrEmpty(cmd.Value))
            {
                cmd.ErrorStr = "文件路径不能为空！";
                return Utools.ObjectConversion.ToJson(cmd);
            }
            if (Pvf.FileAny(cmd.Value))
            {
                var config = cmd.ExtractSet == null ? cmd.ExtractSet = new ExtractSetting() : cmd.ExtractSet;
                Pvf.ImportUpdateFile(Pvf.GetFile(cmd.Value), Utools.BytesHelper.StringToStream(cmd.FileText), cmd.Value, config.IsEncryptScript, config.IsEncryptAni, config.IsConvertChinese);
            }
            else
            {
                await AppCore.ViewModelBase.PvfFileTreeViewModel.WebApiImportFile(Utools.BytesHelper.StringToStream(cmd.Value), cmd.Value);
            }
            return Utools.ObjectConversion.ToJson(cmd);
        }

        private string GetItemCodeAndItemName(PvfEditHttpCommand cmd)
        {
            if (string.IsNullOrEmpty(cmd.Value))
            {
                cmd.ErrorStr = "文件路径不能为空！";
                return Utools.ObjectConversion.ToJson(cmd);
            }
            if (!Pvf.FileAny(cmd.Value))
            {
                cmd.ErrorStr = "文件不存在！";
                return Utools.ObjectConversion.ToJson(cmd);
            }
            cmd.ItemName = Pvf.GetItemName(cmd.Value);
            var code = Pvf.GetItemCode(cmd.Value);
            if (code == null)
            {
                cmd.ItemCode = -1;
            }
            else
            {
                cmd.ItemCode = code.Value;
            }

            return Utools.ObjectConversion.ToJson(cmd);
        }

        private string PvfEditDeleteFile(PvfEditHttpCommand cmd)
        {
            if (cmd.FilePaths == null || !cmd.FilePaths.Any())
            {
                cmd.ErrorStr = "文件路径不能为空！";
                return Utools.ObjectConversion.ToJson(cmd);
            }
            Pvf.DeleteFiles(cmd.FilePaths);
            AppCore.ViewModelBase.PvfFileTreeViewModel.TreeGroupData.DeleteTreeNode(cmd.FilePaths);
            return Utools.ObjectConversion.ToJson(cmd);
        }

        private string PvfEditGetNowPvfPath(PvfEditHttpCommand cmd)
        {
            cmd.Value = Pvf.PvfPackFilePath;
            return Utools.ObjectConversion.ToJson(cmd);
        }

        #endregion PvfEditHttp请求

        private static void CheckPort()
        {
            while (Utools.PortHelper.PortInUse(AppSetting.Instance.ClientApiOptions.Port))
            {
                AppSetting.Instance.ClientApiOptions.Port++;
            }
        }
    }
}