using BootstrapBlazor.Components;
using Microsoft.AspNetCore.Components;
using PvfCodeApi.Models.Desktop;

namespace PvfCode.Admin.Blazor.Pages.PvfCommentPages
{
    public partial class PvfCommentPage
    {
        private bool IsSearchAll = false;

        private Table<PvfComment> TB { get; set; }

        [Inject]
        public PvfCodeApi.Services.ServiceDesktop ServiceDesktop { get; set; }

        /// <summary>
        /// 获取素有注释
        /// </summary>
        private async void GetAllPvfComment()
        {
            IsSearchAll = true;
            await TB.QueryAsync();
        }

        /// <summary>
        /// 获取未审核的注释
        /// </summary>
        private async void GetNotShareComments()
        {
            IsSearchAll = false;
            await TB.QueryAsync();
        }

        private async Task<QueryData<PvfComment>> OnQueryAsync(QueryPageOptions options)
        {
            IEnumerable<PvfComment> items;
            if (this.IsSearchAll)
            {
                items = await this.ServiceDesktop.GetAllComments();
            }
            else
            {
                items = await this.ServiceDesktop.GetNotShareComments();
            }
            return new QueryData<PvfComment>()
            {
                Items = items,
                //TotalCount = Sear.Page.Total,
                IsSorted = true,
                IsFiltered = true,
                IsSearch = true,
            };
        }

        private async Task<bool> OnDeleteAsync(IEnumerable<PvfComment> items)
        {
            return await this.ServiceDesktop.DeletePvfComment(items);
        }



        private async Task<bool> OnEditAsync(PvfComment item, ItemChangedType changedType)
        {

            return await this.ServiceDesktop.UpdatePvfComment(item);
        }


        private async Task<bool> SaveItemAsync(PvfComment item)
        {
            return await this.ServiceDesktop.UpdatePvfComment(item);
        }

        private async Task<bool> SaveItemAsync(IEnumerable<PvfComment> items)
        {
            foreach (var item in items)
            {
                item.IsShare = true;
            }

            var re = await this.ServiceDesktop.UpdatePvfComment(items);
            await this.ModalAudit.Toggle();
            return re;
        }

        #region 审核
        private async Task<bool> OnDeleteAuditItemAsync(PvfComment item)
        {
            var re = await this.ServiceDesktop.DeletePvfComment(item);
            if (re)
            {

                this.AuditItems.Remove(item);
            }
            this.StateHasChanged();
            return re;
        }


        /// <summary>
        /// 审核对象
        /// </summary>
        private List<PvfComment> AuditItems { get; set; }

        private Modal ModalAudit { get; set; }


        /// <summary>
        /// 审核
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task OnAudit(PvfComment item)
        {
            this.AuditItems = await ServiceDesktop.GetTheSamePvfComments(item);

            await ModalAudit.Toggle();
            this.StateHasChanged();
            //await AuditTable.QueryAsync();
        }

        #endregion 审核

        #region 编辑

        private PvfComment EditItem { get; set; }
        private Modal ModalEditItem { get; set; }

        private async Task OnEditItem(PvfComment item)
        {
            EditItem = item;
        }

        #endregion 编辑
    }
}