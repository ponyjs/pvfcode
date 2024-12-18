using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using PvfCode.Models.Macro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PvfCode
{
    public class MacroHelper : ViewModelBase
    {
        private static MacroHelper _Instance;

        public static MacroHelper Instance
        {
            get
            {
                if (_Instance == null)
                {
                    _Instance = new MacroHelper();
                }

                return _Instance;
            }
        }

        /// <summary>
        /// 执行宏
        /// </summary>
        [Command]
        public void OnRun(KeyValuePair<string, MacroData> data)
        {
            switch (data.Value.MacroType)
            {
                case Dot.Desktop.Enums.MacroType.全局搜索:
                    RunPublicSearch(data);
                    break;

                case Dot.Desktop.Enums.MacroType.批量处理:
                    RunBatchOperation(data);
                    break;

                default:
                    break;
            }
        }

        private async void RunPublicSearch(KeyValuePair<string, MacroData> macro)
        {
            var loading = AppCore.CreateLoading(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ExecutingMacro"), macro.Key), App.Current.MainWindow);
            loading.Show();
            try
            {
                await Task.Run(async () =>
                {
                    await AppCore.ViewModelBase.SearchResultViewModel.SearchUiViewModel.MacroSearchTask(macro);
                });
            }
            catch (Exception ex)
            {
                AppCore.ShowMsg(ex.Message, true);
            }
            loading.Close();
        }

        /// <summary>
        /// 执行批处理操作
        /// </summary>
        private async void RunBatchOperation(KeyValuePair<string, MacroData> macro)
        {
            var val = macro.Value;

            if (AppCore.Logger.ShowDialog(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ExecutingBatchProcessMacro"), macro.Key)) == MessageResult.Yes)
            {
                var nowSearchResultData = AppCore.ViewModelBase.SearchResultViewModel.TreeViewModel.TreeGroupData.GetAllFilePaths().ToHashSet();
                if (nowSearchResultData == null || nowSearchResultData.Count == 0)
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_SearchResultIsEmpty"));
                    return;
                }
                var macroList = val.GetBatchOperationMacro();
                foreach (var item in macroList)
                {
                    item.SourceFiles = nowSearchResultData;
                }
                var loading = AppCore.CreateLoading(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_ExecutingBatchProcessMacro2"), macro.Key), App.Current.MainWindow);
                loading.Show();

                var status = await AppCore.ViewModelBase.PVF.BatchOperation(macroList, AppCore.ShowBatchOperationDetailsCommand);
                if (status.IsError)
                {
                    AppCore.ShowMsg(status.Msg, true);
                }
                loading.Close();
                //直接执行宏
            }
        }
    }
}