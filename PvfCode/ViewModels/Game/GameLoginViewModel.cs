using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;

using PvfCode.Dot;

using PvfCode.Models.Options;
using PvfCode.Services.GMTool;
using System;
using System.Collections.Generic;
using System.Diagnostics;

using System.Security.Cryptography;

using System.Threading.Tasks;

namespace PvfCode.ViewModels.Game
{
    public class GameLoginViewModel : ViewModelBase
    {
        public GameLoginViewModel()
        {
            IsSavePvfFile = true;
        }

        public bool GameIsStart
        {
            get { return GetProperty(() => GameIsStart); }
            set { SetProperty(() => GameIsStart, value); }
        }

        /// <summary>
        /// 启动游戏时是否封装PVF
        /// </summary>
        public bool IsSavePvfFile
        {
            get { return GetProperty(() => IsSavePvfFile); }
            set { SetProperty(() => IsSavePvfFile, value); }
        }

        #region Commands

        /// <summary>
        /// 启动或停止游戏
        /// </summary>
        [Command]
        public async void OnStart(bool isStop)
        {
            if (isStop)
            {
                StopGame();
            }
            else
            {
                if (string.IsNullOrEmpty(AppSetting.Instance.GameOptions.GameClientPath))
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSetClientDirInLoginSetting"));
                    return;
                }
                if (this.IsSavePvfFile)
                {
                    if (!AppCore.ViewModelBase.PVF.PvfIsOpen)
                    {
                        AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseLoadPvfPackWhenStartUp"), true);

                        return;
                    }
                    if (!System.IO.Directory.Exists(System.IO.Path.Combine(AppSetting.Instance.GameOptions.GameClientPath)))
                    {
                        AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_PathNotExist"), System.IO.Path.Combine(AppSetting.Instance.GameOptions.GameClientPath)));
                        return;
                    }

                    await Task.Run(async () =>
                    {
                        await AppCore.ViewModelBase.PVF.SavePvfPack(System.IO.Path.Combine(AppSetting.Instance.GameOptions.GameClientPath, "script.pvf"), false, AppCore.ViewModelBase.MainProgress);
                    });
                }
                StopGameA();
                var loading = AppCore.CreateLoading(AppSetting.Instance.GetIlogger()?.GetStr("mess_LoginLoading"), App.Current.MainWindow);
                loading.Show();
                var id = await Task.Run(() => Login(AppSetting.Instance.GameOptions.GameUserA));
                AppSetting.Instance.GameOptions.GameUserA.ProcessId = id;
                loading.Close();
            }
        }

        private void StopGameA()
        {
            List<Process> processs = new List<Process>();
            foreach (var item in Process.GetProcesses())
            {
                if (item.ProcessName.ToLower() == "dnf")
                {
                    if (AppSetting.Instance.GameOptions.GameUserA.ProcessId == item.Id)
                    {
                        item.Kill();
                        return;
                    }
                    else
                    {
                        processs.Add(item);
                    }
                }
            }
            foreach (var item in processs)
            {
                item.Kill();
            }
        }

        [Command]
        public async void OnStart2()
        {
            var loading = AppCore.CreateLoading(AppSetting.Instance.GetIlogger()?.GetStr("mess_LoginLoading"), App.Current.MainWindow);
            loading.Show();
            var id = await Task.Run(() => Login(AppSetting.Instance.GameOptions.GameUserB));
            AppSetting.Instance.GameOptions.GameUserB.ProcessId = id;
            loading.Close();
        }

        #endregion Commands

        #region 终结游戏

        private void StopGame()
        {
            foreach (var item in Process.GetProcesses())
            {
                if (item.ProcessName.ToLower() == "dnf")
                {
                    item.Kill();
                }
            }
        }

        #endregion 终结游戏

        #region 启动游戏

        private async Task<int> Login(GameLoginAccountInfo loginUser)
        {
            ResultData<string> loginData;
            if (loginUser.UseUIDLogin)
            {
                if (string.IsNullOrEmpty(loginUser.UID))
                {
                    AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_LoginUIDNotSet"), true);
                    return -1;
                }
                loginData = UidToLoginCmdString(loginUser.UID);
            }
            else
            {
                var user = await new GmtoolService().GameLogin(loginUser.UserName, loginUser.Password);
                if (user.IsError)
                {
                    AppCore.Logger.Error(user.Msg);
                    AppCore.ShowMsg(user.Msg, true);
                    return -1;
                }
                loginData = UidToLoginCmdString(user.Data.UID.ToString());
            }
            if (loginData.IsError)
            {
                AppCore.ShowMsg(loginData.Msg, true);
                return -1;
            }
            if (string.IsNullOrEmpty(AppSetting.Instance.GameOptions.GameClientPath))
            {
                AppCore.ShowMsg(AppSetting.Instance.GetIlogger()?.GetStr("mess_PleaseSetClientDirInLoginSetting"));
                return -1;
            }
            if (!System.IO.File.Exists(System.IO.Path.Combine(AppSetting.Instance.GameOptions.GameClientPath, "dnf.exe")))
            {
                AppCore.ShowMsg(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_NotFoundDNFExe"), AppSetting.Instance.GameOptions.GameClientPath), true);
                return -1;
            }

            string clientPath = string.IsNullOrEmpty(loginUser.ClientPath) ? AppSetting.Instance.GameOptions.GameClientPath : loginUser.ClientPath;

            var prog = Process.Start(new ProcessStartInfo()
            {
                FileName = System.IO.Path.Combine(clientPath, "dnf.exe"),
                WorkingDirectory = clientPath,
                Arguments = loginData.Data
            });
            return prog == null ? -1 : prog.Id;
        }

        private string string_2 = "1FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF00";
        private string string_3 = "010101010101010101010101010101010101010101010101010101010101010155914510010403030101";
        /// <summary>

        /// UID获取登录参数
        /// </summary>
        private ResultData<string> UidToLoginCmdString(string uid)
        {
            ResultData<string> re = new ResultData<string>();

            try
            {
                string string_0 = uid;
                if (string.IsNullOrEmpty(AppSetting.Instance.GameOptions.GameServerOptions.PemPrivateKey))
                {
                    re.Msg = AppSetting.Instance.GetIlogger().GetStr("mess_PleaseSetPrivateKeyInLoginSetting");
                    return re;
                }
                RSAParameters rsaparameters = this.ConvertFromPemPrivateKey(AppSetting.Instance.GameOptions.GameServerOptions.PemPrivateKey);
                var bigInteger_0 = new BigInteger(rsaparameters.Modulus);
                var bigInteger_1 = new BigInteger(rsaparameters.Exponent);
                var bigInteger_2 = new BigInteger(rsaparameters.D);
                string_0 = int.Parse(string_0).ToString("X8");
                var string_1 = string_2 + string_0 + string_3;
                var string_4 = smethod_0(string_1, bigInteger_2, bigInteger_0);
                BigInteger bigInteger = new BigInteger(string_4, 16);
                re.Data = Convert.ToBase64String(bigInteger.getBytes());
            }
            catch (Exception ex)
            {
                re.Msg = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_GenerateLoginParamError"), ex.Message);
            }
            return re;
        }

        public RSAParameters ConvertFromPemPrivateKey(string pemFileConent)
        {
            if (string.IsNullOrEmpty(pemFileConent))
            {
                throw new ArgumentNullException("pemFileConent", "This arg cann't be empty.");
            }
            pemFileConent = pemFileConent.Replace("-----BEGIN RSA PRIVATE KEY-----", "").Replace("-----END RSA PRIVATE KEY-----", "").Replace("\n", "").Replace("\r", "");
            byte[] array = Convert.FromBase64String(pemFileConent);
            bool flag;
            int num = (flag = (array.Length == 609 || array.Length == 610)) ? 11 : 12;
            byte[] array2 = flag ? new byte[128] : new byte[256];
            Array.Copy(array, num, array2, 0, array2.Length);
            num += array2.Length;
            num += 2;
            byte[] array3 = new byte[3];
            Array.Copy(array, num, array3, 0, 3);
            num += 3;
            num += 4;
            if (array[num] == 0)
            {
                int num2 = num;
                num = num2 + 1;
            }
            byte[] array4 = flag ? new byte[128] : new byte[256];
            Array.Copy(array, num, array4, 0, array4.Length);
            num += array4.Length;
            num += (flag ? ((array[num + 1] == 64) ? 2 : 3) : ((array[num + 2] == 128) ? 3 : 4));
            byte[] array5 = flag ? new byte[64] : new byte[128];
            Array.Copy(array, num, array5, 0, array5.Length);
            num += array5.Length;
            num += (flag ? ((array[num + 1] == 64) ? 2 : 3) : ((array[num + 2] == 128) ? 3 : 4));
            byte[] array6 = flag ? new byte[64] : new byte[128];
            Array.Copy(array, num, array6, 0, array6.Length);
            num += array6.Length;
            num += (flag ? ((array[num + 1] == 64) ? 2 : 3) : ((array[num + 2] == 128) ? 3 : 4));
            byte[] array7 = flag ? new byte[64] : new byte[128];
            Array.Copy(array, num, array7, 0, array7.Length);
            num += array7.Length;
            num += (flag ? ((array[num + 1] == 64) ? 2 : 3) : ((array[num + 2] == 128) ? 3 : 4));
            byte[] array8 = flag ? new byte[64] : new byte[128];
            Array.Copy(array, num, array8, 0, array8.Length);
            num += array8.Length;
            num += (flag ? ((array[num + 1] == 64) ? 2 : 3) : ((array[num + 2] == 128) ? 3 : 4));
            byte[] array9 = flag ? new byte[64] : new byte[128];
            Array.Copy(array, num, array9, 0, array9.Length);
            return new RSAParameters
            {
                Modulus = array2,
                Exponent = array3,
                D = array4,
                P = array5,
                Q = array6,
                DP = array7,
                DQ = array8,
                InverseQ = array9
            };
        }

        private static string smethod_0(string string_8, BigInteger bigInteger_3, BigInteger bigInteger_4)
        {
            BigInteger bigInteger = new BigInteger(string_8, 16);
            BigInteger bigInteger2 = bigInteger.modPow(bigInteger_3, bigInteger_4);
            return bigInteger2.ToHexString();
        }

        #endregion 启动游戏
    }
}