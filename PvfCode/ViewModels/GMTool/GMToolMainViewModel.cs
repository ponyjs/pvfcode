using DevExpress.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GMTool.Services;
using GMTool.Dot.QueryModel;
using GMTool.Dot;
using Swordfish.NET.Collections;
using DevExpress.Mvvm.DataAnnotations;
using GMTool.Dot.QueryModel.Enums;
using System.Windows.Media;
using DevExpress.Mvvm.Xpf;
using PvfCode.ViewModels.DocumentFolder.KorElementGenerator;
using DevExpress.Xpf.PdfViewer;
using GMTool.Dot.taiwan_cain_2nd;
using System.Security.RightsManagement;
using PvfCode.Services.SearchModel;
using DevExpress.Mvvm.Native;
using PvfCode.Services.GMTool.Models;
using GMTool.SqlModel.Enums;
using WinCopies.Util;
using Utools;

namespace PvfCode.ViewModels.GMTool
{
    public class GMToolMainViewModel : ViewModelBase
    {
        public ConcurrentObservableCollection<AccountDto> AccountItems { get; set; }
        public List<AccountDto> SelectedAccountItems { get; set; }
        public ConcurrentObservableCollection<CharacInfoDto> CharacItems { get; set; }
        public List<CharacInfoDto> SelectedCharacInfoItems { get; set; }

        public ConcurrentObservableCollection<ItemCodePostalData> PostalItemCodeItems { get; set; }
        public List<ItemCodePostalData> SelectedPostalItemCodeItems { get; set; }

        /// <summary>
        /// 查找账户 数据模型
        /// </summary>
        public FindUserDto FindDto { get; set; }

        public ItemCodeFindRes ItemCodeFindRes { get; set; }

        /// <summary>
        /// 发送邮件数据
        /// </summary>
        public PostalSendRes PostaSendResData { get; set; }

        public OutPutViewModel OutPutViewModel { get; set; }

        public GMToolMainViewModel()
        {
            OutPutViewModel = new OutPutViewModel();
            this.SelectedAccountItems = new List<AccountDto>();
            this.SelectedCharacInfoItems = new List<CharacInfoDto>();
            this.SelectedPostalItemCodeItems = new List<ItemCodePostalData>();
            FindDto = new FindUserDto();
            AccountItems = new ConcurrentObservableCollection<AccountDto>();
            CharacItems = new ConcurrentObservableCollection<CharacInfoDto>();
            PostaSendResData = new PostalSendRes()
            {
                add_info = 1
            };
            PostalItemCodeItems = new();
            ItemCodeFindRes = new ItemCodeFindRes();
        }

        [Command]
        public async void OnFind(FindUserType? findUserType = null)
        {
            //var fDto = Utools.ObjectConversion.DeepCopy(this.FindDto);
            var fDto = (FindUserDto)this.FindDto.Clone();
            if (fDto.Keyword == null)
            {
                fDto.Keyword = string.Empty;
            }

            if (findUserType != null)
            {
                fDto.FindUserType = findUserType.Value;
            }
            else
            {
                fDto.FindUserType = FindDto.FindUserType;
            }
            switch (fDto.FindUserType)
            {
                case FindUserType.UserName:
                case FindUserType.IP:
                case FindUserType.UID:
                case FindUserType.RegTime:
                case FindUserType.OnLineUser:
                    AccountItems?.Clear();
                    this.AccountItems.AddRange(await new DnfSqlService(AppSetting.Instance.GameOptions.GameServerOptions.GetDb()).FindUserFromUserName(fDto));
                    break;

                case FindUserType.CharacName:
                case FindUserType.CharacId:
                case FindUserType.OnLineCharac:
                    CharacItems?.Clear();
                    this.CharacItems.AddRange(await new DnfSqlService(AppSetting.Instance.GameOptions.GameServerOptions.GetDb()).FindCharac(fDto));
                    break;
            }
        }

        [Command]
        public async void UserGridDoubleClick(RowClickArgs nodeClickArgs)
        {
            if (nodeClickArgs.Item == null) return;

            var rootData = nodeClickArgs.Item;
            if (rootData is AccountDto dto)
            {
                //查询角色
                CharacItems?.Clear();
                FindUserDto qu = new FindUserDto()
                {
                    FindUserType = FindUserType.UidFindCharacs,
                    Keyword = dto.UID.ToString()
                };
                this.CharacItems.AddRange(await new DnfSqlService(AppSetting.Instance.GameOptions.GameServerOptions.GetDb()).FindCharac(qu));
            }
        }

        [Command]
        public async void CharacGridDoubleClick(RowClickArgs nodeClickArgs)
        {
            if (nodeClickArgs.Item == null) return;

            var rootData = nodeClickArgs.Item;
            if (rootData is CharacInfoDto dto)
            {
                //CID查询账户
                FindUserDto qu = new FindUserDto()
                {
                    FindUserType = FindUserType.UID,
                    Keyword = dto.UID.ToString()
                };
                AccountItems?.Clear();
                this.AccountItems.AddRange(await new DnfSqlService(AppSetting.Instance.GameOptions.GameServerOptions.GetDb()).FindUserFromUserName(qu));
            }
        }

        //充值
        [Command]
        public void OnRecharge()
        {
            var options = AppSetting.Instance.GMToolOptions.TopUpOptions;
        }

        //清空充值
        [Command]
        public void OnCearRecharge()
        {
        }

        [Command]
        public async void OnSendPostal()
        {
            //var service2 = new DnfSqlService(AppSetting.Instance.GameOptions.GameServerOptions.GetDb());
            //var re = await service2.GetSendPostalId(true, true);
            //AppCore.ShowMsg(re.Data.ToJson());

            if (this.SelectedCharacInfoItems.Count == 0)
            {
                //未选择角色
                return;
            }
            var postalItems = GetSendPostalSource();
            var service = new DnfSqlService(AppSetting.Instance.GameOptions.GameServerOptions.GetDb());
            var result = await service.SendPostal(SelectedCharacInfoItems, postalItems, AppSetting.Instance.GMToolOptions.PostalSendTitle, AppSetting.Instance.GMToolOptions.PostalSendText);
            if (result.IsError)
            {
                AppCore.ShowMsg(result.Msg);
            }
            else
            {
                this.OutPutViewModel.Success(result.Data);
            }
        }

        private List<PostalSendRes> GetSendPostalSource()
        {
            List<PostalSendRes> resItems = new List<PostalSendRes>();
            var postalSendResSource = PostaSendResData;
            if (this.SelectedPostalItemCodeItems.Count == 1 && SelectedPostalItemCodeItems[0].ItemCode == PostaSendResData.item_id)
            {
                var codeInfo = SelectedPostalItemCodeItems[0];
                var postal = postalSendResSource.Clone();
                postal.IsEqu = codeInfo.IsEqu;
                postal.ItemName = codeInfo.ItemName;

                SetPostalType(postal, codeInfo);
                resItems.Add(postal);
            }
            else if (SelectedPostalItemCodeItems.Count > 1)
            {
                foreach (var codeInfo in SelectedPostalItemCodeItems)
                {
                    var item = postalSendResSource.Clone();
                    item.item_id = codeInfo.ItemCode;
                    item.IsEqu = codeInfo.IsEqu;
                    item.ItemName = codeInfo.ItemName;
                    SetPostalType(item, codeInfo);
                    resItems.Add(item);
                }
            }
            else
            {
                var postal = postalSendResSource.Clone();
                var pvf = AppCore.ViewModelBase.PVF;
                if (pvf.PvfIsOpen)
                {
                    var filePath = pvf.ListFileTable.ItemCodeConvertFilePath(new string[] { "equipment", "stackable" }, postal.item_id);
                    if (filePath != null)
                    {
                        postal.ItemName = pvf.GetItemName(filePath);
                    }
                }
                //从PVF 用代码获取物品名
                resItems.Add(postal);
            }
            return resItems;
        }

        private void SetPostalType(PostalSendRes postal, ItemCodePostalData codeInfo)
        {
            if (codeInfo.IsEqu)
            {
                switch (codeInfo.EquType)
                {
                    case Models.Pvf.Enums.EquTypeDefault.Default:
                        postal.PostalType = PostalType.普通邮件;
                        break;

                    case Models.Pvf.Enums.EquTypeDefault.Avatar:
                        postal.PostalType = PostalType.时装邮件;
                        break;

                    case Models.Pvf.Enums.EquTypeDefault.Pet:
                    case Models.Pvf.Enums.EquTypeDefault.PetEqu:
                        postal.PostalType = PostalType.宠物;
                        break;

                    case Models.Pvf.Enums.EquTypeDefault.PetEgg:
                        postal.PostalType = PostalType.宠物蛋;
                        break;
                }
            }
            postal.Init();
        }

        [Command]
        public void OnClearPostal()
        {
            Task.Run(FindPostalItemCodeTask);
        }

        #region Methods

        /// <summary>
        /// 查找代码
        /// </summary>
        public async Task FindPostalItemCodeTask()
        {
            PostalItemCodeItems.Clear();
            if (string.IsNullOrEmpty(ItemCodeFindRes.Keyword))
            {
                return;
            }
            var service = new Services.SearchModel.SearchService(new SearchConfig(), AppCore.ViewModelBase.PVF);
            var fileList = await service.SearchItemCode(ItemCodeFindRes.Keyword, ItemCodeFindRes.WholeWordMatch, ItemCodeFindRes.IsStartMatch);
            if (fileList.Data != null && fileList.Data.Any())
            {
                PostalItemCodeItems.AddRange(fileList.Data.ToList());
            }
        }

        #endregion Methods

        public string GetCharacImage(int job)
        {
            if (job < 10 && job > -1)
            {
                return $"/Images/Pngs/DnfCharacDefaultIcon/{job}.png";
            }
            return null;
        }
    }
}