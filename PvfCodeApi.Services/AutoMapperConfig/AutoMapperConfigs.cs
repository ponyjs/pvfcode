using AutoMapper;
using PvfCode.Dot;
using PvfCode.Dot.Desktop;
using PvfCode.Dot.Desktop.AdvertisingPosition;
using PvfCodeApi.Models;
using PvfCodeApi.Models.Desktop;

namespace PvfCodeApi.Services.AutoMapperConfig
{
    public class AutoMapperConfigs : Profile
    {
        public AutoMapperConfigs()
        {
            CreateMap<TreelistComment, TreelistCommentRes>();
            CreateMap<TreelistCommentRes, TreelistComment>();
            CreateMap<PvfCommentDto, PvfComment>();
            CreateMap<PvfComment, PvfCommentDto>();

            CreateMap<RegIsteredAccountRes, Accounts>();

            CreateMap<CodeCompletionDataDto, CodeCompletionData>();
            CreateMap<CodeCompletionData, CodeCompletionDataDto>();
            CreateMap<MacroData, MacroDataRes>();
            CreateMap<MacroDataRes, MacroData>();

            CreateMap<BookMarkGroupDto, BookMarkGroup>();
            CreateMap<BookMarkGroup, BookMarkGroupDto>();
            CreateMap<ScriptFileContentFormattingRes, ScriptFileContentFormatting>();

            CreateMap<StoreList, StoreListDto>();
            CreateMap<StoreListDto, StoreList>();

            CreateMap<StoreListRes, StoreList>();

            CreateMap<AccountCloudBackupDto, AccountCloudBackup>();
            CreateMap<AccountCloudBackup, AccountCloudBackupDto>();
            CreateMap<AdvertisingPositionInfo, AdvertisingPositionInfoDto>();
            CreateMap<AdvertisingPositionInfoDto, AdvertisingPositionInfo>();

            CreateMap<SponsorInfo, SponsorInfoDto>();
            CreateMap<SponsorInfoDto, SponsorInfo>();

            CreateMap<ContributeInfo, ContributeInfoDto>();
            CreateMap<ContributeInfoDto, ContributeInfo>();
        }
    }
}