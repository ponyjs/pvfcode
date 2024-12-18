using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Management;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace Utools
{
    /// <summary>
    /// Windows系统的系列方法
    /// </summary>
    public static class WindowsEx
    {
        /// <summary>
        /// 跨平台调用C++的方法
        /// </summary>
        /// <param name="hwProc">程序句柄</param>
        /// <returns></returns>
        [DllImport("psapi.dll")]
        private static extern int EmptyWorkingSet(IntPtr hwProc);

        /// <summary>
        /// 清理系统内存，返回优化内存后的内存占用率
        /// </summary>
        /// <returns>优化内存后的内存占用率</returns>
        public static double ClearMemory()
        {
            ClearMemorySilent();
            Thread.Sleep(1000);
            return SystemInfo.GetRamInfo().MemoryUsage;
        }

        /// <summary>
        /// 静默清理系统内存
        /// </summary>
        public static void ClearMemorySilent()
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            foreach (var p in Process.GetProcesses())
            {
                using (p)
                {
                    if ((p.ProcessName.Equals("System")) && (p.ProcessName.Equals("Idle")))
                    {
                        //两个系统的关键进程，不整理
                        continue;
                    }

                    try
                    {
                        EmptyWorkingSet(p.Handle);
                    }
                    catch
                    {
                        // ignored
                    }
                }
            }
            GC.Collect();
        }

        /// <summary>
        /// 静默清理系统内存
        /// </summary>
        public static void ClearMemorySilent(string processName)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            foreach (var p in Process.GetProcesses())
            {
                using (p)
                {
                    if (p.ProcessName.Equals(processName))
                    {
                        try
                        {
                            EmptyWorkingSet(p.Handle);
                        }
                        catch
                        {
                            // ignored
                        }
                    }
                }
            }
            GC.Collect();
        }

        private static object o = new object();

        public static void ClearMemorySilent(Process process)
        {
            lock (o)
            {
                //GC.Collect();
                //GC.WaitForPendingFinalizers();
                foreach (var p in Process.GetProcesses())
                {
                    using (p)
                    {
                        if ((p.ProcessName.Equals("System")) && (p.ProcessName.Equals("Idle")))
                        {
                            //两个系统的关键进程，不整理
                            continue;
                        }
                        //未完成
                        if (p.ProcessName.ToLower().Contains("pvfutility"))
                        {
                            try
                            {
                                if (p.Id == process.Id)
                                {
                                    EmptyWorkingSet(p.Handle);
                                }
                            }
                            catch
                            {
                                // ignored
                            }
                        }
                        else
                        {
                            //try
                            //{
                            //    EmptyWorkingSet(p.Handle);
                            //}
                            //catch (Exception)
                            //{
                            //}
                        }
                    }
                }
            }
            //GC.Collect();
        }

        /// <summary>
        /// 运行一个控制台程序并返回其输出参数。
        /// </summary>
        /// <param name="filename">程序名</param>
        /// <param name="arguments">输入参数</param>
        /// <param name="recordLog">是否在控制台输出日志</param>
        /// <returns></returns>
        public static string RunApp(string filename, string arguments, bool recordLog)
        {
            try
            {
                if (recordLog)
                {
                    Trace.WriteLine(filename + " " + arguments);
                }

                using var proc = new Process
                {
                    StartInfo =
                    {
                        FileName = filename,
                        CreateNoWindow = true,
                        Arguments = arguments,
                        RedirectStandardOutput = true,
                        UseShellExecute = false
                    }
                };
                proc.Start();

                using var sr = new System.IO.StreamReader(proc.StandardOutput.BaseStream, Encoding.Default);

                //上面标记的是原文，下面是我自己调试错误后自行修改的
                Thread.Sleep(100); //貌似调用系统的nslookup还未返回数据或者数据未编码完成，程序就已经跳过直接执行
                if (!proc.HasExited) //在无参数调用nslookup后，可以继续输入命令继续操作，如果进程未停止就直接执行
                {
                    proc.Kill();
                }

                string txt = sr.ReadToEnd();
                if (recordLog)
                {
                    Trace.WriteLine(txt);
                }

                return txt;
            }
            catch (Exception ex)
            {
                Trace.WriteLine(ex);
                return ex.Message;
            }
        }

        /// <summary>
        /// 获取操作系统版本
        /// </summary>
        /// <returns></returns>
        public static string GetOsVersion()
        {
            try
            {
                return Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion")?.GetValue("ProductName").ToString();
            }
            catch
            {
                return Environment.OSVersion.VersionString;
            }
        }

        /// <summary>
        /// 获取当前进程的CPU使用率
        /// </summary>
        /// <returns></returns>
        public static float GetCpuUsageForProcess()
        {
            using var process = Process.GetCurrentProcess();
            var currentProcessName = process.ProcessName;
            using var cpuCounter = new PerformanceCounter("Process", "% Processor Time", currentProcessName);
            cpuCounter.NextValue();
            return cpuCounter.NextValue();
        }

        /// <summary>
        /// 获取进程的CPU使用率
        /// </summary>
        /// <param name="processName">进程名字</param>
        /// <returns></returns>
        public static float GetCpuUsageForProcess(string processName)
        {
            using var cpuCounter = new PerformanceCounter("Process", "% Processor Time", processName);
            cpuCounter.NextValue();
            return cpuCounter.NextValue();
        }

        /// <summary>
        /// 检查是否安装MicrosoftEdgeRuntime
        /// </summary>
        /// <returns></returns>
        public static bool CheckIsInsertMicrosoftEdgeRuntime()
        {
            bool isX64 = Environment.Is64BitProcess;

            var subKey1 = @"SOFTWARE\WOW6432Node\Microsoft\EdgeUpdate\Clients\{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}";

            var subKey2 = @"Software\Microsoft\EdgeUpdate\Clients\{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}";
            if (!isX64)
            {
                subKey1 = @"SOFTWARE\Microsoft\EdgeUpdate\Clients\{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}";
                subKey2 = @"Software\Microsoft\EdgeUpdate\Clients\{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}";
            }
            bool reg1 = false;
            bool reg2 = false;
            using (var reg = Registry.LocalMachine?.OpenSubKey(subKey1))
            {
                reg1 = reg != null;
            }
            using (var reg = Registry.CurrentUser?.OpenSubKey(subKey2))
            {
                reg2 = reg != null;
            }
            bool isInsert = reg1 || reg2;
            return isInsert;
        }

        //1. 取得设备硬盘的物理序列号    仅支持windows桌面程序(unity用不了)
        public static List<string> GetSerialNumber()
        {
            List<string> serial_number_list = new List<string>();
            try
            {
                //Win32_PhysicalMedia或者 Win32_DiskDrive
                ManagementObjectSearcher searcher =
                new ManagementObjectSearcher("SELECT * FROM Win32_PhysicalMedia");

                foreach (ManagementObject info in searcher.Get())
                {
                    //info.Properties["SerialNumber"].ToString().Trim();
                    string serial_number = info["SerialNumber"].ToString().Trim();
                    serial_number_list.Add(serial_number);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return serial_number_list;
        }

        //2. 取得设备硬盘的物理序列号   unity可用
        public static string GetSerialNumberByCmd()
        {
            string strInput = "wmic diskdrive get SerialNumber";
            Process p = new Process();
            //设置要启动的应用程序
            p.StartInfo.FileName = "cmd.exe";
            //是否使用操作系统shell启动
            p.StartInfo.UseShellExecute = false;
            // 接受来自调用程序的输入信息
            p.StartInfo.RedirectStandardInput = true;
            //输出信息
            p.StartInfo.RedirectStandardOutput = true;
            // 输出错误
            p.StartInfo.RedirectStandardError = true;
            //不显示程序窗口
            p.StartInfo.CreateNoWindow = true;
            //启动程序
            p.Start();

            Thread.Sleep(1000);
            //向cmd窗口发送输入信息
            p.StandardInput.WriteLine(strInput + "&exit");

            p.StandardInput.AutoFlush = true;

            //获取输出信息
            string strOuput = p.StandardOutput.ReadToEnd();
            //等待程序执行完退出进程
            p.WaitForExit();
            p.Close();

            List<string> serialNumbers = new List<string>();
            string[] temps = strOuput.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < temps.Length; i++)
            {
                serialNumbers.Add(temps[i].Trim());
            }

            if (serialNumbers.Count > 4)
            {
                return serialNumbers[4];
            }
            else
            {
                return "";
            }
        }
    }
}