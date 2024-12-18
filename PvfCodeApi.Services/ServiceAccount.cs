using AutoMapper;
using PvfCode.Dot;
using PvfCode.Dot.Desktop;
using PvfCodeApi.Models;

namespace PvfCodeApi.Services
{
    public class ServiceAccount : Repository<Accounts>
    {
        private readonly IMapper Mapper;

        public ServiceAccount(IMapper mapper)
        {
            this.Mapper = mapper;
        }

        public async Task<ResultData<LoginResultDto>> Login(LoginAccountRes dto, string baseUri)
        {
            ResultData<LoginResultDto> re = new ResultData<LoginResultDto>
            {
                Data = new LoginResultDto()
                {
                    TokenData = new TokenResultDot()
                }
            };
            try
            {
                var user = await base.Context.Queryable<Accounts>().Where(it => it.UserName == dto.UserName && it.Password == dto.Password)
                    .FirstAsync();
                if (user == null)
                {
                    re.Msg = "账号或密码错误。";
                    return re;
                };

                re.Data.UserName = user.UserName;
                re.Data.NickName = user.NickName;
                re.Data.Avatar = Appsetting.Instance.GetAvatar(baseUri, user.InfoId.ToString());
                re.Data.UserId = user.Uid;
                re.Data.IsAdmin = user.IsAdmin;
                re.Data.Phone = user.Phone;
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }

        public async Task<LoginResultDto> TokenLogin(int userId, string baseUri)
        {
            LoginResultDto re = new LoginResultDto();
            var user = await base.Context.Queryable<Accounts>().Where(it => it.Uid == userId)
                      .FirstAsync();
            if (user == null)
            {
                return null;
            }
            re.UserName = user.UserName;
            re.NickName = user.NickName;
            re.Avatar = Appsetting.Instance.GetAvatar(baseUri, user.InfoId.ToString());
            re.UserId = user.Uid;
            return re;
        }

        public async Task<ResultData> Registered(RegIsteredAccountRes res)
        {
            ResultData re = new ResultData();
            if (await base.AnyAsync(it => it.UserName == res.UserName))
            {
                re.Msg = "账号重复，请重新输入账号！";
                return re;
            }
            if (await base.AnyAsync(it => it.NickName == res.NickName))
            {
                re.Msg = "昵称重复，请重新输入！";
                return re;
            }
            var user = this.Mapper.Map<Accounts>(res);
            user.Create = DateTime.Now;
            user.IsAdmin = false;
            if (!await base.Add(user))
            {
                re.Msg = "注册失败，请重试";
            }
            return re;
        }

        public async Task<ResultData> ForgetPassword(RegIsteredAccountRes res)
        {
            ResultData re = new ResultData();
            try
            {
                if (await base.Context.Queryable<Accounts>().Where(it => it.UserName == res.UserName && it.Phone == 0).AnyAsync())
                {
                    re.Msg = "您的账户暂未设定手机号码，请先设定手机号码！";
                    return re;
                }

                var user = await base.Context.Queryable<Accounts>().Where(it => it.UserName == res.UserName && it.Phone == res.Phone).FirstAsync();
                if (user == null)
                {
                    re.Msg = "提供信息错误无法找回";
                    return re;
                }
                await base.Context.Updateable<Accounts>().UpdateColumns(it => new Accounts() { Password = res.Password }).ExecuteCommandAsync();
                return re;
            }
            catch (Exception)
            {
                re.Msg = "密码找回失败，未知错误";
                return re;
            }
        }

        public async Task<ResultData> SaveUserInfo(EditUserInfoRes res, int userId)
        {
            ResultData re = new ResultData();
            try
            {
                var user = await base.UserIdToUser(userId);
                if (user == null)
                {
                    re.Msg = "登录状态已失效，请重新登录！";
                    return re;
                }

                if (user.NickName != res.NickName && await base.AnyAsync(it => it.NickName == res.NickName))
                {
                    re.Msg = "昵称重复！请重新输入";
                    return re;
                }
                var upUser = base.Context.Updateable<Accounts>();
                bool updateUser = false;
                if (user.Phone == 0 && res.Phone > 0)
                {
                    user.Phone = res.Phone;
                    upUser.SetColumns(it => it.Phone == res.Phone);
                    updateUser = true;
                }
                if (user.NickName != res.NickName)
                {
                    user.NickName = res.NickName;

                    upUser.SetColumns(it => it.NickName == res.NickName);
                    updateUser = true;
                }
                if (updateUser)
                {
                    await upUser.Where(it => it.Uid == user.Uid).ExecuteCommandAsync();
                }
                if (res.AvatarBytes != null)
                {
                    if (res.AvatarBytes.Length > 1048576)
                    {
                        re.Msg = "头像不能大于1MB";
                        return re;
                    }
                    var imageVal = Utools.ImageUpload.IsAllowedExtension(res.AvatarBytes);
                    if (imageVal != Utools.ValImageResult.OK)
                    {
                        re.Msg = imageVal.ToString();
                        return re;
                    }

                    if (await base.Context.Queryable<Avatar>().AnyAsync(it => it.UserId == user.Uid))
                    {
                        await base.Context.Updateable<Avatar>().SetColumns(it => new Avatar() { AvatarBytes = res.AvatarBytes }).Where(it => it.UserId == user.Uid).ExecuteCommandAsync();
                    }
                    else
                    {
                        var avatar = new Avatar
                        {
                            AvatarBytes = res.AvatarBytes,
                            UserId = userId,
                        };
                        await base.Context.Insertable(avatar).ExecuteCommandAsync();
                    }
                    var info = await base.Context.Queryable<Avatar>().Where(it => it.UserId == userId).FirstAsync();
                    if (info != null)
                    {
                        await base.Context.Updateable<Accounts>().SetColumns(it => new Accounts() { InfoId = info.Id })
                              .Where(it => it.Uid == info.UserId).ExecuteCommandAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                re.Msg = ex.Message;
            }
            return re;
        }

        public async Task<byte[]> GetAvatar(int id)
        {
            var avatar = await base.Context.Queryable<Avatar>().Where(it => it.Id == id).FirstAsync();
            if (avatar == null)
            {
                return null;
            }
            return avatar.AvatarBytes;
        }
    }
}