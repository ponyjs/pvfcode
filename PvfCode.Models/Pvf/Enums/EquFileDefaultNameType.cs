using Microsoft.WindowsAPICodePack.Win32Native.NamedPipe;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Models.Pvf.Enums
{
    /// <summary>
    /// 装备文件 默认名称
    /// </summary>
    public enum EquipmentType
    {
        /// <summary>
        /// [title name]
        /// </summary>
        称号,
        /// <summary>
        /// [weapon]
        /// </summary>
        武器,

        /// <summary>
        /// [coat]
        /// </summary>
        上衣,
        /// <summary>
        /// [pants]
        /// </summary>
        下衣,//
        /// <summary>
        /// [shoulder]
        /// </summary>
        护肩,
        /// <summary>
        /// [waist]
        /// </summary>
        腰带,
        /// <summary>
        /// [shoes]
        /// </summary>
        鞋,
        /// <summary>
        /// [amulet]
        /// </summary>
        项链,
        /// <summary>
        /// [wrist]
        /// </summary>
        手镯,
        /// <summary>
        /// [ring]
        /// </summary>
        戒指,
        /// <summary>
        /// [support]
        /// </summary>
        辅助装备,

        /// <summary>
        /// [magic stone]
        /// </summary>
        魔法石,
        /// <summary>
        /// [creature]
        /// </summary>
        宠物,
        /// <summary>
        /// sub type = 1
        /// </summary>
        宠物蛋,
        /// <summary>
        /// [artifact red]
        /// </summary>
        宠物装备_红,
        /// <summary>
        /// [artifact blue]
        /// </summary>
        宠物装备_蓝,
        /// <summary>
        /// [artifact green]
        /// </summary>
        宠物装备_绿,

        /// <summary>
        /// [aurora avatar]
        /// </summary>
        光环装扮,
        /// <summary>
        /// [skin avatar]
        /// </summary>
        皮肤装扮,
        /// <summary>
        /// [waist avatar]
        /// </summary>
        腰部装扮,
        /// <summary>
        /// [hat avatar]
        /// </summary>
        帽子装扮,
        /// <summary>
        /// [coat avatar]
        /// </summary>
        上衣装扮,
        /// <summary>
        /// [face avatar]
        /// </summary>
        脸部装扮,
        /// <summary>
        /// [hair avatar]
        /// </summary>
        头部装扮,
        /// <summary>
        /// [breast avatar]
        /// </summary>
        胸部装扮,

        /// <summary>
        /// [pants avatar]
        /// </summary>
        下装装扮,
        /// <summary>
        /// [shoes avatar]
        /// </summary>
        鞋装扮


    }
}
