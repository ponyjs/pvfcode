using BootstrapBlazor.Components;
using Microsoft.AspNetCore.Components;
using PvfCodeApi.Models.Desktop;

namespace PvfCode.Admin.Blazor.Pages
{
    public partial class CodeCompletionPage
    {
        private Table<CodeCompletionData> TB { get; set; }

        private bool IsSearchAll { get; set; }

        [Inject]
        public PvfCodeApi.Services.ServiceDesktop ServiceDesktop { get; set; }

        private async Task<QueryData<CodeCompletionData>> OnQueryAsync(QueryPageOptions options)
        {
            IEnumerable<CodeCompletionData> items;
            if (this.IsSearchAll)
            {
                items = await this.ServiceDesktop.GetCodeCompletionDatas();
            }
            else
            {
                items = await this.ServiceDesktop.GetNotShareCodeCompletionDataS();
            }
            //items = await ServiceDesktop.Db.Queryable<CodeCompletionData>().Where(it => it.HighlightingType == Dot.Desktop.Enums.HighlightingType.String).ToListAsync();
            return new QueryData<CodeCompletionData>()
            {
                Items = items,
                //TotalCount = Sear.Page.Total,
                IsSorted = true,
                IsFiltered = true,
                IsSearch = true,
            };
        }

        private async Task<bool> DeleteAsync(IEnumerable<CodeCompletionData> items)
        {
            return await this.ServiceDesktop.DeleteCodeCompletionData(items);
        }

        private async void Search(bool isSearchAll)
        {
            this.IsSearchAll = isSearchAll;
            await this.TB.QueryAsync();
        }

        private CodeCompletionData AuditItem { get; set; }

        private async Task OnAudit(CodeCompletionData item)
        {
            AuditItem = item;
        }

        private async void Test()
        {
            var db = this.ServiceDesktop.Db;
            var list = await db.Queryable<CodeCompletionData>().Where(it => it.HighlightingType == Dot.Desktop.Enums.HighlightingType.String).ToListAsync();
            var dels = new List<CodeCompletionData>();
            foreach (var item in list.ToArray())
            {
                if (ContainsNumber(item.Text))
                {
                    dels.Add(item);
                }
            }
            if (dels.Count > 0)
            {
                foreach (var item in dels)
                {
                    item.IsShare = false;
                }
                //await db.Updateable(dels).ExecuteCommandAsync();
                await db.Deleteable(dels).ExecuteCommandAsync();
            }
        }

        /// <summary>
        /// 判断是否包含数字
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        private bool ContainsNumber(string text)
        {
            foreach (var item in text)
            {
                if (char.IsNumber(item))
                {
                    return true;
                }
            }
            return false;
        }
    }
}