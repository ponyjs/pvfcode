using Collections.Pooled;
using DevExpress.Mvvm;

using Swordfish.NET.Collections;
using System.Windows;
using System.Windows.Threading;

namespace PvfCode.LoggerBase
{
    public interface Ilogger
    {
        /// <summary>
        /// 任务取消令牌
        /// </summary>
        CancellationTokenSource TaskCancellationTokenSource { get; set; }

        /// <summary>
        /// 线程是否正在工作
        /// </summary>
        bool TaskIsWork { get; set; }

        void TaskTokenStart();

        void TaskTokenStop();

        ConcurrentObservableCollection<ErrorItem> ErrorItems { get; set; }

        /// <summary>
        /// 全局进度条更新
        /// </summary>
        void ProgressUpdate(double value);

        public void Debug(string msg);

        public void Debug(object obj);

        public void Warning(string msg);

        void Success(string msg);

        public void Error(string msg);

        void ErrorUploadDialog(Exception e, string caption);

        public void Error(List<ErrorItem> errs);

        void ShowMsg(string msg, bool isError = false, string? caption = null, bool loggerError = false);

        /// <summary>
        /// 确认返回 Yes
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="caption"></param>
        /// <returns></returns>
        MessageResult ShowDialog(string msg, string? caption = null);

        MessageResult ShowDialogResult(IMessageBoxService service, string msg, string? caption = null);

        /// <summary>
        /// 显示右下角通知
        /// </summary>
        Task ShowNotification(NotificationViewModel vm);

        /// <summary>
        /// 显示右下角通知
        /// </summary>
        Task ShowNotification<TIcommandParm>(NotificationViewModel<TIcommandParm> vm);

        void ClearMessage();

        /// <summary>
        /// 文件资源管理器 添加节点
        /// </summary>
        /// <param name="fileList"></param>
        Task TreeListAddFiles(PooledList<string> fileList);

        /// <summary>
        /// 创建 Loading页面
        /// </summary>
        /// <param name="title"></param>
        /// <param name="owner"></param>
        /// <returns></returns>
        Window CreateLoadingWindow(string title, Window? owner = null);

        /// <summary>
        /// 显示Loading页面
        /// </summary>
        /// <param name="win"></param>
        void ShowLoadingWindow(Window win);

        /// <summary>
        /// 关闭Loading页面
        /// </summary>
        /// <param name="win"></param>
        void CloseLoadingWindow(Window win);

        /// <summary>
        /// 显示封装PVF选项
        /// </summary>
        void ShowSavePvfPackOptionsDialog();

        /// <summary>
        /// 添加文件到查找视图
        /// </summary>
        /// <param name="filleList"></param>
        void AddFileListToSearchPanel(IEnumerable<string> filleList);

        /// <summary>
        /// 添加文件到当前查找视图
        /// </summary>
        /// <param name="filleList"></param>
        Task AddFileListToCurrentSearchPanel(IEnumerable<string> filleList, bool expandAllNodes = true);

        /// <summary>
        /// 添加文件到查找视图 并新建
        /// </summary>
        /// <param name="filleList"></param>
        /// <param name="title"></param>
        void AddFileListToNewSearchPanel(IEnumerable<string> filleList, string title);

        /// <summary>
        /// 转到文件资源管理器指定节点
        /// </summary>
        /// <param name="filePath"></param>
        void GoToTreeListNode(string filePath);

        /// <summary>
        /// 获取语言包字符串
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        string GetStr(string key);

        /// <summary>
        /// 获取语言报字符串 不替换特殊字符 效率更高
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        string GetStrNoReplace(string key);

        void OpenPvfFileDocument(string filePath, bool gotoNode = false);

        void SetDocumentFocused(string filePath, bool goToNode = false);
        void OpenNpcShopEditor(string filePath);

        Dispatcher GetAppDispatcher();
    }
}