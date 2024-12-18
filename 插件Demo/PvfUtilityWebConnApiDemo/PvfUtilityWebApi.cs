using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PvfUtilityWebApi
{
    public class Command
    {
        public string Data { get; set; }
        public bool IsError { get; set; }
        public string Msg { get; set; }
    }
    public class CommandList
    {
        public string[] Data { get; set; }
        public bool IsError { get; set; }
        public string Msg { get; set; }
    }
    public class PostStr
    {
        public List<string> FileList { get; set; }
        public bool UseCompatibleDecompiler { get; set; }
    }
    public class UploadStr
    {
        public string FilePath { get; set; }
        public string FileContent { get; set; }  

    }
    public class CommandItem
    {
        public Item Data { get; set; }
        public bool IsError { get; set; }
        public string Msg { get; set; }
    }
    public class Item
    {
        public int ItemCode { get; set; }
        public string ItemName { get; set; } 
    }
    public class CommandItemLst
    {
        public Dictionary<string,Item> Data { get; set; }
        public bool IsError { get; set; }
        public string Msg { get; set; }
    }
    public class CommandPath
    {
        public Dictionary<string,Dictionary<int,string>> Data { get; set; }
        public bool IsError { get; set; }
        public string Msg { get; set; }
    }
    public class CommandPvf
    {
        /// <summary>
        /// 搜索目录
        /// </summary>
        public string SearchFolder { get; set; }
        /// <summary>
        /// 搜索关键字
        /// </summary>
        public string Keyword { get; set; }
        /// <summary>
        /// 搜索类型 整数？字符串？名称？脚本文件内容？
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 搜索源类型 0=全部文件 1=在搜索结果删除 2=在搜索结果查找
        /// </summary>
        public int SourceType { get; set; }
        /// <summary>
        /// 搜索时 是否模糊搜索 是否使用正则
        /// </summary>
        public int NormalUsing { get; set; }
        /// <summary>
        /// 开头匹配
        /// </summary>
        public bool IsStartMatch { get; set; }
        /// <summary>
        /// 要进行筛选的搜索结果集合 如果是从查找结果二次搜索 请在此处传入要搜索的文件路径集合
        /// </summary>
        public string SearchResult { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int ScriptContentSearchMode { get; set; }
        /// <summary>
        /// 搜索路径
        /// </summary>
        public bool IsUseLikeSearchPath { get; set; }
        /// <summary>
        /// 特征搜索
        /// </summary>
        public bool Trait { get; set; }
        /// <summary>
        /// 使用正则表达式
        /// </summary>
        public bool UseRegularExpression { get; set; }
        /// <summary>
        /// 全词匹配
        /// </summary>
        public bool WholeWordMatch { get; set; }
        /// <summary>
        /// 文件类型排除还是保留
        /// </summary>
        public int RemoveOrKeep { get; set; }
        /// <summary>
        /// 要保留或排除的文件类型集合 .equ .ani 如无需使用保持NULL
        /// </summary>
        public string FileTypesString { get; set; }
        /// <summary>
        /// 脚本文件搜索内容
        /// </summary>
        public string ScriptContent { get; set; }
        /// <summary>
        /// 特征搜索 开始内容
        /// </summary>
        public string ScriptContentStart { get; set; }
        /// <summary>
        /// 特征搜索 结束内容
        /// </summary>
        public string ScriptContentStop { get; set; }

    }

    public class PvfUtilityWebApi : WebConn
    {
        /// <summary>
        /// 获取文件列表
        /// </summary>
        /// <param name="dirName"></param>
        /// <param name="port"></param>
        /// <param name="fileType"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static CommandList GetFileList(string dirName, int port, string fileType)
        {
            CommandList resultData = null;

            try
            {
                
                string url = "http://127.0.0.1:" + port.ToString() + "/Api/PvfUtiltiy/GetFileList?dirName=" + dirName + "&retutrnType=1&fileType=" + fileType;
                string jsonPath = HttpRequestGet(url);
                resultData = JsonConvert.DeserializeObject<CommandList>(jsonPath);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            return resultData;

        }
        /// <summary>
        /// 获取文件内容
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="port"></param>
        /// <param name="useCompatibleDecompiler"></param>
        /// <returns></returns>
        public static Command GetFileText(string filePath, int port, bool useCompatibleDecompiler)
        {
            Command result = null;
            try
            {
                string url = "http://127.0.0.1:" + port.ToString() + "/Api/PvfUtiltiy/GetFileContent?filePath=" + filePath + "&useCompatibleDecompiler=" + useCompatibleDecompiler.ToString();
                string jsonPath = HttpRequestGet(url);
                result = JsonConvert.DeserializeObject<Command>(jsonPath);
                return result;
            }
            catch (Exception)
            {
                //MessageBox.Show("获取文件内容失败");
                return null;
            }

        }

        /// <summary>
        /// 批量获取文件内容(？该API可能存在BUG)
        /// </summary>
        /// <param name="port"></param>
        /// <param name="post"></param>
        /// <returns></returns>
        public static CommandList GetFilesText(int port, PostStr post)
        {
            CommandList resultData = null;
            try
            {
                string url = "http://127.0.0.1:" + port.ToString() + "/Api/PvfUtiltiy/GetFileContents";
                string str = JsonConvert.SerializeObject(post);
                string jsonPath = HttpRequestPost(url, str);
                resultData = JsonConvert.DeserializeObject<CommandList>(jsonPath);

            }
            catch (Exception)
            {


            }
            return resultData;
        }

        /// <summary>
        /// 获取主要的lst文件列表
        /// </summary>
        /// <param name="port"></param>
        /// <returns></returns>
        public static CommandList GetMainFileLst(int port)
        {
            CommandList resultData = null;
            try
            {
                string url = "http://localhost:27000/Api/PvfUtiltiy/GetAllLstFileList";
                string jsonPath = HttpRequestGet(url);
                resultData = JsonConvert.DeserializeObject<CommandList>(jsonPath);
                return resultData;
            }
            catch(Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// 删除文件
        /// </summary>
        /// <param name="port"></param>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static bool DeleteFile(int port, string filePath)
        {
            bool result = false;
            try
            {
                string url = "http://localhost:" + port.ToString() + "/Api/PvfUtiltiy/DeleteFile?filePath=" + filePath;
                string jsonPath = HttpRequestGet(url);
                var resultData = JsonConvert.DeserializeObject<Command>(jsonPath);
                if (resultData.IsError == false)
                {
                    result = true;
                    return result;
                }
                else if (resultData.IsError == true)
                {
                    result = false;
                    return result;
                }
            }
            catch(Exception)
            {
                result = false;
            }


            return result;
        }

        /// <summary>
        /// 批量删除文件
        /// </summary>
        /// <param name="port"></param>
        /// <param name="list"></param>
        /// <returns></returns>
        public static CommandList DeleteFiles(int port,List<string> list)
        {
            CommandList commandList = null;

            try
            {
                string url = "http://localhost:" + port.ToString() + "/Api/PvfUtiltiy/DeleteFiles";
                string postStr = JsonConvert.SerializeObject(list);
                string jsonPath= HttpRequestPost(url, postStr);
                commandList = JsonConvert.DeserializeObject<CommandList>(jsonPath);
                return commandList;

            }
            catch(Exception)
            {
                return null;
            }

        }

        /// <summary>
        /// 上传新的文件内容
        /// </summary>
        /// <param name="port"></param>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static bool UploadNewFile(int port,string filePath)
        {
            bool result = false;    

            try
            {
                string url = "http://localhost:" + port.ToString() + "/Api/PvfUtiltiy/ImportFile?filePath=" + filePath;
                string fileText = File.ReadAllText(filePath);
                string jsonPath= HttpRequestPost(url, fileText);    
                var resultData = JsonConvert.DeserializeObject<Command>(jsonPath);
                if(resultData.IsError == false)
                {
                    result = true;
                }
                else
                {
                    result = false;
                }
            }
            catch(Exception)
            {
                result = false;
            }

            return result;
        }

        /// <summary>
        /// 批量上传新的文件内容
        /// </summary>
        /// <param name="port"></param>
        /// <param name="list"></param>
        /// <returns></returns>
        public static bool UploadNewFiles(int port,List<UploadStr> list)
        {
            bool result = false;

            try
            {
                string url = "http://localhost:" + port.ToString() + "/Api/PvfUtiltiy/ImportFiles";
                string postStr = JsonConvert.SerializeObject(list);
                string jsonPath = HttpRequestPost(url, postStr);
                var resultData = JsonConvert.DeserializeObject<CommandList>(jsonPath);
                if (resultData.IsError == false)
                    result = true;
                else
                    result = false;

            }
            catch(Exception)
            {
                result = false;
            }

            return result;
        }

        /// <summary>
        /// 获取物品信息
        /// </summary>
        /// <param name="port"></param>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static CommandItem GetItemInfo(int port,string filePath)
        {
            CommandItem item = new CommandItem();   

            try
            {
                string url = @"http://localhost:" + port.ToString() + "/Api/PvfUtiltiy/GetItemInfo?filePath=" + filePath;
                string jsonPath = HttpRequestGet(url);
                item = JsonConvert.DeserializeObject<CommandItem>(jsonPath);
                return item;
            }
            catch(Exception)
            {
                return null;
            }

        }

        /// <summary>
        /// 批量获取物品信息
        /// </summary>
        /// <param name="port"></param>
        /// <param name="list"></param>
        /// <returns></returns>
        public static CommandItemLst GetItemsInfo(int port, List<string> list)
        {
            CommandItemLst resultData = null;
            try
            {
                string str = JsonConvert.SerializeObject(list);
                string url = "http://localhost:" + port.ToString() + "/Api/PvfUtiltiy/GetItemInfos";
                string jsonPath = HttpRequestPost(url, str);
                resultData = JsonConvert.DeserializeObject<CommandItemLst>(jsonPath);
                
            }
            catch(Exception)
            {
                return null ;
            }
            return resultData;
        }

        /// <summary>
        /// 获取文件资源管理器具有焦点的文件路径
        /// </summary>
        /// <param name="port"></param>
        public static Command GetTreeListFocusedFilePath(int port)
        {
            Command result = null;
            try
            {
                string url = "http://localhost:" + port.ToString() + "/Api/PvfUtiltiy/GetTreeListFocusedFilePath";
                string jsonPath = HttpRequestGet(url);
                result = JsonConvert.DeserializeObject<Command>(jsonPath);
            }
            catch(Exception)
            {
                result = null;
            }

            return result;
        }

        /// <summary>
        /// 获取查找面板文件资源管理器具有焦点的文件路径
        /// </summary>
        /// <param name="port"></param>
        /// <returns></returns>
        public static Command GetSearchPanelTreeListFocusedFilePath(int port)
        {
            Command result = null;
            try
            {
                string url = "http://localhost:" + port.ToString() + "/Api/PvfUtiltiy/GetSearchPanelTreeListFocusedFilePath";
                string jsonPath = HttpRequestGet(url);
                result = JsonConvert.DeserializeObject<Command>(jsonPath);
            }
            catch(Exception)
            {
                result = null;
            }

            return result;
        }

        /// <summary>
        /// 获取文档组 => 当前正在编辑的文档 => 文件路径
        /// </summary>
        /// <param name="port"></param>
        /// <returns></returns>
        public static Command GetActiveDocumentFilePath(int port)
        {

            Command result = null;
            try
            {
                string url = "http://localhost:" + port.ToString() + "/Api/PvfUtiltiy/GetActiveDocumentFilePath";
                string jsonPath = HttpRequestGet(url);
                result = JsonConvert.DeserializeObject<Command>(jsonPath);
            }
            catch (Exception)
            {
                result = null;
            }

            return result;
        }
        /// <summary>
        /// 文件路径集合
        /// </summary>
        /// <param name="port"></param>
        /// <returns></returns>
        public static CommandPath GetFileListToLstRows(int port,List<string> list)
        {
            CommandPath resultData = null;

            try
            {
                string url = "http://localhost:" + port.ToString() + "/Api/PvfUtiltiy/FileListToLstRows";
                string str = JsonConvert.SerializeObject(list);
                string jsonPath = HttpRequestPost(url, str);
                resultData = JsonConvert.DeserializeObject<CommandPath>(jsonPath);

            }
            catch(Exception)
            {
                resultData=null;
            }

            return resultData;
        }

        /// <summary>
        /// 确认文件是否存在
        /// </summary>
        /// <param name="port"></param>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static bool GetFileIsExists(int port,string filePath)
        {
            bool result = false;
            try
            {
                string url = "http://localhost:" + port.ToString() + "/Api/PvfUtiltiy/FileIsExists?filePath="+filePath;
                string jsonPath = HttpRequestGet(url);  
                var resultData = JsonConvert.DeserializeObject<Command>(jsonPath);
                if (resultData.IsError == false)
                    result = true;
                else
                    result = false;
            }
            catch(Exception)
            {
                result = false;
            }

            return result;
        }

        /// <summary>
        /// 获取文件资源管理器选中文件集合
        /// </summary>
        /// <param name="port"></param>
        /// <returns></returns>
        public static CommandList GetTreeSelectedFiles(int port)
        {
            CommandList resultData = null;
            try
            {
                string url = "http://localhost:" + port.ToString() + "/Api/PvfUtiltiy/GetTreeSelectedFiles";
                string jsonPath = HttpRequestGet(url);
                resultData= JsonConvert.DeserializeObject<CommandList>(jsonPath);
            }
            catch(Exception)
            {
                resultData = null;
            }

            return resultData;
        }

        /// <summary>
        /// 获取查找面板文件资源管理器选中文件集合
        /// </summary>
        /// <param name="port"></param>
        /// <returns></returns>
        public static CommandList GetSearchPanelSelectedFiles(int port)
        {
            CommandList resultData = null;
            try
            {
                string url = "http://localhost:" + port.ToString() + "/Api/PvfUtiltiy/GetSearchPanelSelectedFiles";
                string jsonPath = HttpRequestGet(url);
                resultData = JsonConvert.DeserializeObject<CommandList>(jsonPath);
            }
            catch (Exception)
            {
                resultData = null;
            }

            return resultData;
        }

        /// <summary>
        /// pvf封包另存为
        /// </summary>
        /// <param name="port"></param>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static Command SaveAsPvfFile(int port,string filePath)
        {
            Command result = null;

            try
            {
                string url = "http://localhost:" + port.ToString() + "/Api/PvfUtiltiy/SaveAsPvfFile?filePath=" + filePath;
                string jsonPath = HttpRequestGet(url);
                result = JsonConvert.DeserializeObject<Command>(jsonPath);

            }
            catch(Exception)
            {
                result = null;
            }

            return result;
        }

        /// <summary>
        /// 获取当前载入的封包文件路径
        /// </summary>
        /// <param name="port"></param>
        /// <returns></returns>
        public static Command GetPvfPackFilePath(int port)
        {
            Command result = null;
            try
            {
                string url = "http://localhost:" + port.ToString() + "/Api/PvfUtiltiy/GetPvfPackFilePath";
                string jsonPath = HttpRequestGet(url);
                result= JsonConvert.DeserializeObject<Command>(jsonPath);
            }
            catch(Exception)
            {
                result = null;
            }
            return result;
        }

        /// <summary>
        /// 搜索PVF(新版本才可用)
        /// </summary>
        /// <param name="port"></param>
        /// <param name="postStr"></param>
        /// <returns></returns>
        public static CommandList SearchPvf(int port,string postStr)
        {
            CommandList resultData = null;
            try
            {
                string url = "http://localhost:" + port.ToString() + "/Api/PvfUtiltiy/SearchPvf";
                string jsonPath = HttpRequestPost(url, postStr);
                resultData = JsonConvert.DeserializeObject<CommandList>(jsonPath);
            }
            catch(Exception)
            {
                resultData = null;
            }

            return resultData;
        }

    }
  
}
