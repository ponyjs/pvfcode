using DevExpress.Mvvm;
using PvfCode.Dot.Desktop;
using System;
using System.Collections.Generic;
using System.Text;

namespace PvfCode.ViewModels.Store.Preview
{
    /// <summary>
    /// 预览 标签注释 ViewModel
    /// </summary>
    public class PreviewTabCommentViewViewModel : ViewModelBase
    {
        public string Count
        {
            get { return GetProperty(() => Count); }
            set { SetProperty(() => Count, value); }
        }

        public List<PvfCommentDto> Items { get; set; }

        public PvfCommentDto SelectedItem
        {
            get { return GetProperty(() => SelectedItem); }
            set
            {
                SetProperty(() => SelectedItem, value);
            }
        }

        public PreviewTabCommentViewViewModel(List<PvfCommentDto> items)
        {
            this.Items = items;

            this.Count = string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_Total"),items.Count)  ;
        }
    }
}