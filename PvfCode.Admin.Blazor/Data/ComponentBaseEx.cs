using BootstrapBlazor.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using System.Diagnostics.CodeAnalysis;

namespace PvfCode.Admin.Blazor
{
    public class ComponentBaseEx : ComponentBase
    {
        [Inject]
        [NotNull]
        protected IWebHostEnvironment WebHost { get; set; }

        [Inject]
        protected NavigationManager Navigation { get; set; }

        [CascadingParameter]
        protected Task<AuthenticationState> AuthState { get; set; }

        [Inject]
        protected Microsoft.JSInterop.IJSRuntime jsRuntime { get; set; }

        public bool IsLoaded { get; set; } = false;

        public string ToBaseUri()
        {
            return Navigation.BaseUri;
        }

        public string ToRootPath()
        {
            return WebHost.WebRootPath;
        }

        /// <summary>
        /// 刷新页面
        /// </summary>
        /// <returns></returns>
        public void RefPage()
        {
            this.Navigation.NavigateTo(this.Navigation.Uri, true);
        }

        public async Task<bool> IsLogin()
        {
            var authState = await AuthState;

            var user = authState.User;
            return user.Identity.IsAuthenticated;
        }

        /// <summary>
        /// 客户信息服务
        /// </summary>
        [Inject]
        [NotNull]
        public WebClientService? ClientService { get; set; }

        private bool ClientServiceIsNull = true;

        /// <summary>
        /// 获取客户端信息服务
        /// </summary>
        /// <returns></returns>
        public async Task GetWebClientService()
        {
            if (ClientServiceIsNull)
            {
                await ClientService.GetClientInfo();
                ClientServiceIsNull = false;
                StateHasChanged();
            }
        }

        /// <summary>
        /// 合成链接
        /// </summary>
        /// <param name="rightUrl"></param>
        /// <returns></returns>
        public string CombineUrl(string rightUrl)
        {
            return $"{this.ToBaseUri()}{rightUrl}";
        }
    }
}