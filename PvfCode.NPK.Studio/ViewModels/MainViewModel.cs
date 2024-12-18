using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Utils.Extensions;
using DevExpress.Xpf.Core;
using DevExpress.XtraCharts.Native;
using DevExpress.XtraScheduler.Data;
using Microsoft.WindowsAPICodePack.Dialogs;
using Nito.AsyncEx;
using PvfCode.NPK.Studio.Command;
using PvfCode.NPK.Studio.Controls;
using PvfCode.NPK.Studio.MvvmServices;
using PvfCode.NPK.Studio.ViewModels.NpkTreeVms;
using PvfCode.NPK.Utils;
using PvfCode.NPK.Utils.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace PvfCode.NPK.Studio.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        #region IService

        public ITreeListService ServiceNpkTree
        { get { return this.GetService<ITreeListService>(); } }

        public IServiceGridControl ServiceImgList
        { get { return this.GetService<IServiceGridControl>(); } }

        #endregion IService

        #region 消息弹窗

        /// <summary>
        /// 消息弹窗服务
        /// </summary>
        public virtual IMessageBoxService MessageBoxService
        { get { return GetService<IMessageBoxService>(); } }

        public void ShowMessage(string message, bool isError, string? caption = null)
        {
            MessageIcon messageIcon = MessageIcon.Information;
            if (isError)
            {
                messageIcon = MessageIcon.Error;
            }
            if (caption == null)
            {
                caption = AppsettingNpk.Instance.AppName;
            }
            App.Current.Dispatcher.Invoke(() =>
            {
                MessageBoxService.ShowMessage(message, caption, MessageButton.OK, messageIcon);
            });
        }

        #endregion 消息弹窗

        public NpkTreeGroup TreeGroup { get; set; }

        #region 标尺

        public CultureInfo CultureUs { get; } = new CultureInfo("en-us");
        public Func<double, double> ValueStepTransform { get; }
        public IEnumerable<int> MajorStep { get; } = new[] { 1, 2, 5 };

        #endregion 标尺

        /// <summary>
        /// 显示真实坐标
        /// </summary>
        public bool RealLocation
        {
            get { return GetProperty(() => RealLocation); }
            set { SetProperty(() => RealLocation, value); }
        }

        public MainViewModel()
        {
            SelectedImgFiles = new List<ImgFile>();
            this.TreeGroup = new NpkTreeGroup();
        }

        public List<ImgFile> SelectedImgFiles { get; set; }

        #region Commands

        [Command]
        public void OnOpenNpkFile(string? filePath = null)
        {
            if (filePath == null)
            {
                var dialog = new Microsoft.WindowsAPICodePack.Dialogs.CommonOpenFileDialog
                {
                    Title = "选择NPK文件",
                    IsFolderPicker = false,
                    Multiselect = false,
                    AllowPropertyEditing = true,
                    EnsurePathExists = true,
                    EnsureValidNames = true,
                };

                dialog.Filters.Add(new CommonFileDialogFilter("DNF模型补丁NPK", ".npk"));
                if (dialog.ShowDialog() != CommonFileDialogResult.Ok)
                {
                    return;
                }
                filePath = dialog.FileName;
            }
            if (!System.IO.File.Exists(filePath))
            {
                return;
            }
            var images = PvfCode.NPK.Utils.NpkCoder.ReadNpk(filePath);
            var npk = new NpkFile(filePath, images);

            this.TreeGroup.Add(filePath, npk);
            var row = TreeGroup.GetNpkFileRow(filePath);
            if (row != null)
            {
                this.ServiceNpkTree.ExtractNode(row.Value);
                //选中时默认选中第一个ImagePack 如果没有ImagePack 则默认选中文件
                object selectedItem = row.Value.Value.Count == 0 ? row.Value : row.Value.Value.Items[0];
                this.ServiceNpkTree.SetFocusableNode(selectedItem);
            }
        }

        public void NpkTreeListDrop(object sender, DragEventArgs e)
        {
            var fileData = e.Data.GetData(DataFormats.FileDrop);
            if (fileData != null)
            {
                var arr = ((string[])e.Data.GetData(DataFormats.FileDrop));

                foreach (var filePath in arr)
                {
                    var images = PvfCode.NPK.Utils.NpkCoder.ReadNpk(filePath);
                    var npk = new NpkFile(filePath, images);

                    this.TreeGroup.Add(filePath, npk);
                }
            }
        }

        [Command]
        public void OnPlay(bool isStop)
        {
            if (isStop)
            {
                TokenSource?.Cancel();
            }
            else
            {
                PlayStart(false);
            }
        }

        [Command]
        public void OnCloseNpkFile(KeyValuePair<string, NpkFile> row)
        {
            var isCtrl = (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control;
            if (!isCtrl) return;
            if (AppCore.ShowDialogResult($"您确定要关闭该文件？\r\n\r\n{row.Key}") == MessageResult.Yes)
            {
                this.TreeGroup.Remove(row.Key);
            }
        }

        #region 文件资源管理器 选择项改变事件

        private ICommand<object> _TreeListSelectedItemChangedCommand;

        public ICommand<object> TreeListSelectedItemChangedCommand
        {
            get
            {
                if (_TreeListSelectedItemChangedCommand == null)
                {
                    _TreeListSelectedItemChangedCommand = new DelegateCommand<object>(TreeListSelectedItemChanged);
                }
                return _TreeListSelectedItemChangedCommand;
            }
        }

        public void TreeListSelectedItemChanged(object obj)
        {
            if (obj is ImagePack pack)
            {
                if (pack.Count > 0)
                {
                }
            }
            else
            {
            }
        }

        #endregion 文件资源管理器 选择项改变事件

        #endregion Commands

        #region 贴图列表上下文菜单 Command

        [Command]
        public void OnImgListGridSelectedAll()
        {
            ServiceImgList.SelectAll();
        }

        [Command]
        public void OnImgListGridUnselectAll()
        {
            ServiceImgList.UnselectAll();
        }

        //删除选中贴图
        [Command]
        public void OnImgListGridDeleteSelectedRows(List<ImgFile> imgList)
        {
            if (imgList != null && imgList.Any())
            {
                if (AppCore.ShowDialogResult($"确定要删除选中的({imgList.Count})个贴图？") != MessageResult.Yes)
                {
                    return;
                }
                if (this.TreeGroup.SelectedItem is ImagePack pack)
                {
                    pack.Delete(imgList);
                }
            }
        }

        /// <summary>
        /// 隐藏选中贴图
        /// </summary>
        [Command]
        public void OnHideImgs(IList<ImgFile> imgs)
        {
            if (imgs != null && this.TreeGroup.GetSelectedImagePack(out var pack))
            {
                if (AppCore.ShowDialogResult($"确定要隐藏选中的({imgs.Count})个贴图") == MessageResult.Yes)
                {
                    foreach (var item in imgs)
                    {
                        item.Hide();
                    }
                    //pack.HideImage(img);
                }
            }
        }

        /// <summary>
        /// 贴图另存为
        /// </summary>
        [Command]
        public void OnSelectedImgsSaveAs(IList<ImgFile> imgs)
        {
            if (imgs != null && this.TreeGroup.GetSelectedImagePack(out var pack))
            {
                var dialog = new CommonOpenFileDialog
                {
                    IsFolderPicker = true,
                    Title = "请选择贴图保存目录"
                };
                if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
                {
                    string target = Path.Combine(dialog.FileName, pack.Name);
                    if (!Directory.Exists(target))
                    {
                        Directory.CreateDirectory(target);
                    }

                    foreach (var item in imgs)
                    {
                        item.ImgSaveFileAs(Path.Combine(target, item.Index.ToString() + ".png"));
                    }
                }
            }
        }

        #endregion 贴图列表上下文菜单 Command

        #region 播放动画

        public bool IsPlay
        {
            get { return GetProperty(() => IsPlay); }
            set { SetProperty(() => IsPlay, value); }
        }

        private CancellationTokenSource TokenSource { get; set; }
        private readonly AsyncLock _mutex = new AsyncLock();

        /// <summary>
        /// 播放开始
        /// </summary>
        public async void PlayStart(bool isStop)
        {
            if (isStop)
            {
                TokenSource?.Cancel();
            }
            else
            {
                using (await _mutex.LockAsync())
                {
                    while (this.IsPlay)
                    {
                        if (!this.TokenSource.IsCancellationRequested)
                        {
                            TokenSource?.Cancel();
                        }
                        await Task.Delay(10);
                    }

                    //TokenSource.Dispose();
                    TokenSource = new CancellationTokenSource();

                    await Task.Run(() => PlayTask());
                }
            }
        }

        /// <summary>
        /// 播放任务
        /// </summary>
        public async void PlayTask()
        {
            IsPlay = true;

            try
            {
                while (TokenSource != null && !TokenSource.IsCancellationRequested)
                {
                    this.ServiceImgList.MoveNextRow();
                    await Task.Delay(100);
                    App.Current.Dispatcher.Invoke(() =>
                    {
                        if (ServiceImgList.CurrentItemIsLast())
                        {
                            ServiceImgList.MoveFirstRow();
                        }
                    });
                }
            }
            catch (Exception ex)
            {
            }
            IsPlay = false;
        }

        #endregion 播放动画

        [Command]
        public void Test()
        {
            var source = this.TreeGroup.Items.FirstOrDefault().Value.Items.ToList();
            this.TreeGroup.Items.FirstOrDefault().Value.Items.Clear();
            this.TreeGroup.Items.FirstOrDefault().Value.Items.AddRange(source.ToList().Where(it => it.Count > 0).ToList());

            TreeGroup.Items.NotifyObserversOfChange();
        }
    }
}