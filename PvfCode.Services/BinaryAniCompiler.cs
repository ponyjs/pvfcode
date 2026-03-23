using Collections.Pooled;
using DevExpress.Mvvm.Native;
using PvfCode.Dot;
using PvfCode.LoggerBase;
using PvfCode.Models.Pvf;
using PvfCode.NPK.Utils.AniModel;
using PvfCode.NPK.Utils.AniModel.Enums;
using PvfCode.Services.PvfParsingNew.EditorPrivew;
using SqlSugar;

using System.Text;
using System.Windows.Media;
using WinCopies.Util;

namespace PvfCode.Services
{
    public static class BinaryAniCompiler
    {
        private static LoggerBase.Ilogger _Logger;

        private static LoggerBase.Ilogger Logger
        {
            get
            {
                if (_Logger == null) _Logger = AppSetting.Instance.GetService<LoggerBase.Ilogger>();
                return _Logger;
            }
        }

        /// <summary>
        /// 将字符串ani文件转换为ani数据模型
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static bool FileTextConvertAniFile(string text, string fileName, out AniFile anifile)
        {
            var compileResult = CompileBinaryAni(text, fileName);
            if (!compileResult.success)
            {
                anifile = new AniFile();
                Logger.Error(errs: new List<ErrorItem>() { compileResult.error });
                return false;
            }
            if (compileResult.data == null || compileResult.data.Length <= 0)
            {
                anifile = new AniFile();
                return true;
            }

            return DecompileAniToModel(compileResult.data, fileName, out anifile);
        }

        public static (bool success, string text) DecompileBinaryAni(PvfFile file)
        {
            if (file.Data == null || file.DataLen <= 0) return (true, "");
            return DecompileBinaryAni(file.Data, file.FileName);
        }

        /// <summary>
        ///     解密ANI
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public static (bool success, string text) DecompileBinaryAni(byte[] fileData, string fileName)
        {
            try
            {
                var imgList = new List<string>();
                var stream = new MemoryStream(fileData);
                var stringBuilder = new StringBuilder("#PVF_File\r\n\r\n"); //内容构建器
                var frameMax = ReadUInt16(stream);
                var imgCount = ReadUInt16(stream);
                //读取img列表
                for (var i = 0; i < imgCount; i++)
                    imgList.Add(ReadString(ReadInt32(stream), stream));
                //读取全局项目
                var aniOverallItem = ReadUInt16(stream);
                for (var j = 0; j < aniOverallItem; j++)
                {
                    var data = ReadUInt16(stream);
                    switch (data)
                    {
                        case (ushort)ANIData.LOOP:
                        case (ushort)ANIData.SHADOW:
                            stringBuilder.Append($"[{(ANIData)data}]\r\n\t{ReadByte(stream)}\r\n");
                            break;

                        case (ushort)ANIData.COORD:
                        case (ushort)ANIData.OPERATION:
                            stringBuilder.Append($"[{(ANIData)data}]\r\n\t{ReadUInt16(stream)}\r\n");
                            break;

                        case (ushort)ANIData.SPECTRUM:
                            stringBuilder.Append($"[SPECTRUM]\r\n\t{ReadByte(stream)}");
                            stringBuilder.Append($"\r\n\t[SPECTRUM TERM]\r\n\t\t{ReadInt32(stream)}");
                            stringBuilder.Append($"\r\n\t[SPECTRUM LIFE TIME]\r\n\t\t{ReadInt32(stream)}");
                            stringBuilder.Append("\r\n\t[SPECTRUM COLOR]\r\n\t\t");
                            stringBuilder.Append(
                                $"{Read256(stream)}\t{Read256(stream)}\t{Read256(stream)}\t{Read256(stream)}\r\n");
                            stringBuilder.Append(
                                $"\t[SPECTRUM EFFECT]\r\n\t\t`{(Effect_Item)ReadUInt16(stream)}`\r\n");
                            break;

                        default:
                            ErrorItem errorItem = new ErrorItem("", 0, fileName)
                            {
                                Description = string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_BinaryAniReadGlobalError"), stream.Position)
                            };
                            Logger.Error(new List<ErrorItem> { errorItem });
                            return (false, string.Empty);
                    }
                }

                //读取每一个image
                stringBuilder.Append($"[FRAME MAX]\r\n\t{frameMax}\r\n");
                for (var k = 0; k < frameMax; k++)
                {
                    stringBuilder.Append(string.Concat("\r\n[FRAME", k.ToString("D3"), "]\r\n"));
                    var aniBoxItem = ReadUInt16(stream);
                    var boxItemText = new StringBuilder();
                    for (var l = 0; l < aniBoxItem; l++)
                    {
                        var data = ReadUInt16(stream);
                        switch (data)
                        {
                            case (ushort)ANIData.ATTACK_BOX:
                                boxItemText.Append("\t[ATTACK BOX]\r\n\t");
                                break;

                            case (ushort)ANIData.DAMAGE_BOX:
                                boxItemText.Append("\t[DAMAGE BOX]\r\n\t");
                                break;

                            default:
                                Logger.Error(new List<ErrorItem>
                                {
                                    new ErrorItem("", 0, fileName)
                                    {
                                        Description =string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_BinaryAniReadFrameError"),k,stream.Position)
                                    }
                                });

                                return (false, string.Empty);
                        }
                        boxItemText.Append(
                            $"{ReadInt32(stream)}\t{ReadInt32(stream)}\t{ReadInt32(stream)}\t{ReadInt32(stream)}\t{ReadInt32(stream)}\t{ReadInt32(stream)}\r\n");
                    }

                    stringBuilder.Append("\t[IMAGE]\r\n");
                    var imgIndex = (int)ReadInt16(stream);
                    if (imgIndex >= 0)
                    {
                        if (imgIndex > imgList.Count - 1)
                        {
                            Logger.Error(new List<ErrorItem>
                            {
                                new ErrorItem("", 0, fileName)
                                {
                                    Description =string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_BinaryAniReadFrameImageError"),k,stream.Position)
                                }
                            });
                            //Logger.Error(
                            //    $"二进制Ani解析器 :: 文件 file://{file.FileName} 在读取[FRAME{k}]的IMAGE数据时时，第{stream.Position}字节错误。" +
                            //    imgIndex);
                            return (false, string.Empty);
                        }

                        stringBuilder.Append($"\t\t`{imgList[imgIndex]}`\r\n\t\t{ReadUInt16(stream)}\r\n");
                    }
                    else
                    {
                        stringBuilder.Append("\t\t``\r\n\t\t0\r\n");
                    }

                    stringBuilder.Append($"\t[IMAGE POS]\r\n\t\t{ReadInt32(stream)}\t{ReadInt32(stream)}\r\n");
                    var frameItem = ReadUInt16(stream);
                    for (var i = 0; i < frameItem; i++)
                    {
                        var data = ReadUInt16(stream);
                        switch (data)
                        {
                            //这里要增加一个搜索条件 来验证 例如：关键字出现次数
                            case (ushort)ANIData.LOOP:
                            case (ushort)ANIData.SHADOW:
                            case (ushort)ANIData.INTERPOLATION:
                                stringBuilder.Append($"\t[{(ANIData)data}]\r\n\t\t{ReadByte(stream)}\r\n");
                                break;

                            case (ushort)ANIData.COORD:
                                stringBuilder.Append($"\t[COORD]\r\n\t\t{ReadUInt16(stream)}\r\n");
                                break;

                            case (ushort)ANIData.PRELOAD:
                                stringBuilder.Append("\t[PRELOAD]\r\n\t\t1\r\n");
                                break;

                            case (ushort)ANIData.IMAGE_RATE:
                                stringBuilder.Append(
                                    $"\t[IMAGE RATE]\r\n\t\t{ReadFloat(stream)}\t{ReadFloat(stream)}\r\n");
                                break;

                            case (ushort)ANIData.IMAGE_ROTATE:
                                stringBuilder.Append($"\t[IMAGE ROTATE]\r\n\t\t{ReadFloat(stream)}\r\n");
                                break;

                            case (ushort)ANIData.RGBA:
                                stringBuilder.Append(
                                    $"\t[RGBA]\r\n\t\t{Read256(stream)}\t{Read256(stream)}\t{Read256(stream)}\t{Read256(stream)}\r\n");
                                break;

                            case (ushort)ANIData.GRAPHIC_EFFECT:
                                stringBuilder.Append("\t[GRAPHIC EFFECT]\r\n");
                                var effectIndex = ReadUInt16(stream);
                                stringBuilder.Append($"\t\t`{(Effect_Item)effectIndex}`\r\n");
                                if (effectIndex == (int)Effect_Item.MONOCHROME)
                                    stringBuilder.Append(
                                        $"\t\t{Read256(stream)}\t{Read256(stream)}\t{Read256(stream)}\r\n");
                                if (effectIndex == (int)Effect_Item.SPACEDISTORT)
                                    stringBuilder.Append($"\t\t{ReadInt16(stream)}\t{ReadInt16(stream)}\r\n");
                                break;

                            case (ushort)ANIData.DELAY:
                                stringBuilder.Append($"\t[DELAY]\r\n\t\t{ReadInt32(stream)}\r\n");
                                break;

                            case (ushort)ANIData.DAMAGE_TYPE:
                                stringBuilder.Append(
                                    $"\t[DAMAGE TYPE]\r\n\t\t`{(DAMAGE_TYPE_Item)ReadUInt16(stream)}`\r\n");
                                break;

                            case (ushort)ANIData.PLAY_SOUND:
                                stringBuilder.Append(
                                    $"\t[PLAY SOUND]\r\n\t\t`{ReadString(ReadInt32(stream), stream)}`\r\n");
                                break;

                            case (ushort)ANIData.SET_FLAG:
                                stringBuilder.Append($"\t[SET FLAG]\r\n\t\t{ReadInt32(stream)}\r\n");
                                break;

                            case (ushort)ANIData.FLIP_TYPE:
                                stringBuilder.Append(
                                    $"\t[FLIP TYPE]\r\n\t\t`{(FLIP_TYPE_Item)ReadUInt16(stream)}`\r\n");
                                break;

                            case (ushort)ANIData.LOOP_START:
                                stringBuilder.Append("\t[LOOP START]\r\n");
                                break;

                            case (ushort)ANIData.LOOP_END:
                                stringBuilder.Append($"\t[LOOP END]\r\n\t\t{ReadInt32(stream)}\r\n");
                                break;

                            case (ushort)ANIData.CLIP:
                                stringBuilder.Append(
                                    $"\t[CLIP]\r\n\t\t{ReadInt16(stream)}\t{ReadInt16(stream)}\t{ReadInt16(stream)}\t{ReadInt16(stream)}\r\n");
                                break;

                            default:
                                ErrorItem errorItem = new ErrorItem("", 0, fileName)
                                {
                                    Description = string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_BinaryAniReadFrameSubError"), k, stream.Position)
                                };
                                Logger.Error(new List<ErrorItem>() { errorItem });

                                return (false, string.Empty);
                        }
                    }

                    stringBuilder.Append(boxItemText);
                }

                return (true, stringBuilder.ToString());
            }
            catch (Exception ex)
            {
                Logger.Error(new List<ErrorItem> { new ErrorItem("", 0, fileName)
                {
                    Description =string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_BinaryAniReadError"),ex.Message)
                } });

                return (false, string.Empty);
            }
        }

        public static bool DecompileAniToModel(PvfFile file, out AniFile anifile)
        {
            if (file.Data == null || file.DataLen <= 0)
            {
                anifile = new AniFile();

                return true;
            }
            return DecompileAniToModel(file.Data, file.FileName, out anifile);
        }

        /// <summary>
        ///     解密ANI 到数据模型
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public static bool DecompileAniToModel(byte[] fileData, string fileName, out AniFile aniFile)
        {
            aniFile = new AniFile();

            try
            {
                var imgList = new List<string>();
                var stream = new MemoryStream(fileData);
                var frameMax = ReadUInt16(stream);
                var imgCount = ReadUInt16(stream);
                //读取img列表
                for (var i = 0; i < imgCount; i++)
                    imgList.Add(ReadString(ReadInt32(stream), stream));
                //读取全局项目
                var aniOverallItem = ReadUInt16(stream);
                for (var j = 0; j < aniOverallItem; j++)
                {
                    var data = ReadUInt16(stream);
                    switch (data)
                    {
                        case (ushort)ANIData.LOOP:
                            aniFile.LOOP = bool.TryParse(ReadByte(stream).ToString(), out var LOOP) ? LOOP : false;
                            break;

                        case (ushort)ANIData.SHADOW:
                            aniFile.SHADOW = bool.TryParse(ReadByte(stream).ToString(), out var SHADOW) ? SHADOW : false;
                            break;

                        case (ushort)ANIData.COORD:
                            aniFile.COORD = ReadInt16(stream);
                            break;

                        case (ushort)ANIData.OPERATION:
                            aniFile.OPERATION = ReadUInt16(stream);
                            //stringBuilder.Append($"[{(ANIData)data}]\r\n\t{ReadUInt16(stream)}\r\n");
                            break;

                        case (ushort)ANIData.SPECTRUM:

                            aniFile.SPECTRUM = new SPECTRUM()
                            {
                                SPECTRUM_ = ReadByte(stream),
                                SPECTRUM_TERM = ReadInt32(stream),
                                SPECTRUM_LIFE_TIME = ReadInt32(stream),
                            };
                            var r = (byte)Read256(stream);
                            var G = (byte)Read256(stream);
                            var B = (byte)Read256(stream);
                            var A = (byte)Read256(stream);
                            aniFile.SPECTRUM.SPECTRUM_COLOR = new RGBA(r, G, B, A);
                            aniFile.SPECTRUM.SPECTRUM_EFFECT = (Effect_Item)ReadUInt16(stream);
                            break;

                        default:
                            ErrorItem errorItem = new ErrorItem("", 0, fileName)
                            {
                                Description = string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_BinaryAniReadGlobalError"), stream.Position)
                            };
                            Logger.Error(new List<ErrorItem> { errorItem });
                            return false;
                    }
                }

                //读取每一个image

                for (var k = 0; k < frameMax; k++)
                {
                    var itemModel = new FRAMEModel(k);
                    List<BOX_Base> boxList = new();

                    aniFile.Items.Add(itemModel);

                    var aniBoxItem = ReadUInt16(stream);
                    var boxItemText = new StringBuilder();
                    for (var l = 0; l < aniBoxItem; l++)
                    {
                        var data = ReadUInt16(stream);
                        switch (data)
                        {
                            case (ushort)ANIData.ATTACK_BOX:
                                boxList.Add(new ATTACK_BOX(ReadInt32(stream), ReadInt32(stream), ReadInt32(stream), ReadInt32(stream), ReadInt32(stream), ReadInt32(stream)));

                                break;

                            case (ushort)ANIData.DAMAGE_BOX:
                                boxList.Add(new DAMAGE_BOX(ReadInt32(stream), ReadInt32(stream), ReadInt32(stream), ReadInt32(stream), ReadInt32(stream), ReadInt32(stream)));
                                break;

                            default:
                                Logger.Error(new List<ErrorItem>
                                {
                                    new ErrorItem("", 0, fileName)
                                    {
                                        Description =string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_BinaryAniReadFrameError"),k,stream.Position)
                                    }
                                });

                                return false;
                        }
                    }

                    //[IMAGE]
                    var imgIndex = (int)ReadInt16(stream);
                    if (imgIndex >= 0)
                    {
                        if (imgIndex > imgList.Count - 1)
                        {
                            Logger.Error(new List<ErrorItem>
                            {
                                new ErrorItem("", 0, fileName)
                                {
                                    Description =string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_BinaryAniReadFrameImageError"),k,stream.Position)
                                }
                            });
                            //Logger.Error(
                            //    $"二进制Ani解析器 :: 文件 file://{file.FileName} 在读取[FRAME{k}]的IMAGE数据时时，第{stream.Position}字节错误。" +
                            //    imgIndex);
                            return false;
                        }
                        itemModel.Image = new AniImage(imgList[imgIndex], ReadUInt16(stream));
                    }
                    else
                    {
                        itemModel.Image = new AniImage("", 0);
                    }

                    itemModel.IMAGE_POS = new POINT(ReadInt32(stream), ReadInt32(stream));

                    var frameItem = ReadUInt16(stream);
                    for (var i = 0; i < frameItem; i++)
                    {
                        var data = ReadUInt16(stream);
                        switch (data)
                        {
                            //这里要增加一个搜索条件 来验证 例如：关键字出现次数
                            case (ushort)ANIData.LOOP:
                                itemModel.LOOP = bool.TryParse(ReadByte(stream).ToString(), out var LOOP) ? LOOP : false;
                                break;

                            case (ushort)ANIData.SHADOW:
                                itemModel.SHADOW = bool.TryParse(ReadByte(stream).ToString(), out var SHADOW) ? SHADOW : false;
                                break;

                            case (ushort)ANIData.INTERPOLATION:
                                itemModel.INTERPOLATION = ReadByte(stream);
                                break;

                            case (ushort)ANIData.COORD:
                                itemModel.COORD = ReadUInt16(stream);
                                break;

                            case (ushort)ANIData.PRELOAD:
                                itemModel.PRELOAD = true;
                                break;

                            case (ushort)ANIData.IMAGE_RATE:
                                itemModel.IMAGE_RATE = new ImageRate(ReadFloat(stream), ReadFloat(stream));
                                break;

                            case (ushort)ANIData.IMAGE_ROTATE:
                                itemModel.IMAGE_ROTATE = ReadFloat(stream);
                                break;

                            case (ushort)ANIData.RGBA:
                                var r = (byte)Read256(stream);
                                var G = (byte)Read256(stream);
                                var B = (byte)Read256(stream);
                                var A = (byte)Read256(stream);

                                itemModel.RGBA = new RGBA(r, G, B, A);
                                break;

                            case (ushort)ANIData.GRAPHIC_EFFECT:
                                var effectIndex = ReadUInt16(stream);
                                //itemModel.GRAPHIC_EFFECT = new KeyValue<Effect_Item, object>();

                                var GRAPHIC_EFFECTType = (Effect_Item)effectIndex;
                                if (GRAPHIC_EFFECTType == Effect_Item.MONOCHROME)
                                {
                                    itemModel.GRAPHIC_EFFECT = new GRAPHIC_EFFECT_Base()
                                    {
                                        Type = GRAPHIC_EFFECTType,
                                        RGB = new RGB(Read256(stream), Read256(stream), Read256(stream))
                                    };
                                }
                                else if (GRAPHIC_EFFECTType == Effect_Item.SPACEDISTORT)
                                {
                                    itemModel.GRAPHIC_EFFECT = new GRAPHIC_EFFECT_Base(ReadInt16(stream), ReadInt16(stream), GRAPHIC_EFFECTType);
                                }
                                else
                                {
                                    itemModel.GRAPHIC_EFFECT = new GRAPHIC_EFFECT_Base() { Type = GRAPHIC_EFFECTType };
                                }

                                break;

                            case (ushort)ANIData.DELAY:
                                itemModel.DELAY = ReadInt32(stream);
                                break;

                            case (ushort)ANIData.DAMAGE_TYPE:
                                itemModel.DAMAGE_TYPE = (DAMAGE_TYPE_Item)ReadUInt16(stream);
                                break;

                            case (ushort)ANIData.PLAY_SOUND:
                                itemModel.PLAY_SOUND = ReadString(ReadInt32(stream), stream);
                                break;

                            case (ushort)ANIData.SET_FLAG:
                                itemModel.SET_FLAG = ReadInt32(stream);
                                break;

                            case (ushort)ANIData.FLIP_TYPE:
                                itemModel.FLIP_TYPE = (FLIP_TYPE_Item)ReadUInt16(stream);
                                break;

                            case (ushort)ANIData.LOOP_START:
                                itemModel.LOOP_START = true;
                                break;

                            case (ushort)ANIData.LOOP_END:
                                itemModel.LOOP_END = ReadInt32(stream);
                                break;

                            case (ushort)ANIData.CLIP:
                                itemModel.CLIP = new CLIP(ReadInt16(stream), ReadInt16(stream), ReadInt16(stream), ReadInt16(stream));
                                break;

                            default:
                                ErrorItem errorItem = new ErrorItem("", 0, fileName)
                                {
                                    Description = string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_BinaryAniReadFrameSubError"), k, stream.Position)
                                };
                                Logger.Error(new List<ErrorItem>() { errorItem });

                                return false;
                        }
                    }
                    if (boxList.Count > 0)
                    {
                        itemModel.BOX_List = boxList;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                Logger.Error(new List<ErrorItem> { new ErrorItem("", 0, fileName)
                {
                    Description =string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_BinaryAniReadError"),ex.Message)
                } });

                return false;
            }
        }

        /// <summary>
        /// 获取ANI预览数据
        /// </summary>
        /// <returns></returns>
        public static (bool success, PooledList<PrivewAniData>) GetAniPrivewData(PvfFile file)
        {
            PooledList<PrivewAniData> re = new();
            try
            {
                if (file == null)
                {
                    return (true, re);
                }
                if (file.DataLen <= 0)
                    return (true, re);

                var imgList = new List<string>();
                var stream = new MemoryStream(file.Data);
                var stringBuilder = new StringBuilder("#PVF_File\r\n"); //内容构建器
                var frameMax = ReadUInt16(stream);
                var imgCount = ReadUInt16(stream);
                //读取img列表
                for (var i = 0; i < imgCount; i++)
                    imgList.Add(ReadString(ReadInt32(stream), stream));
                //读取全局项目
                var aniOverallItem = ReadUInt16(stream);
                for (var j = 0; j < aniOverallItem; j++)
                {
                    var data = ReadUInt16(stream);
                    switch (data)
                    {
                        case (ushort)ANIData.LOOP:
                        case (ushort)ANIData.SHADOW:
                            stringBuilder.Append($"[{(ANIData)data}]\r\n\t{ReadByte(stream)}\r\n");
                            break;

                        case (ushort)ANIData.COORD:
                        case (ushort)ANIData.OPERATION:
                            stringBuilder.Append($"[{(ANIData)data}]\r\n\t{ReadUInt16(stream)}\r\n");
                            break;

                        case (ushort)ANIData.SPECTRUM:
                            stringBuilder.Append($"[SPECTRUM]\r\n\t{ReadByte(stream)}");
                            stringBuilder.Append($"\r\n\t[SPECTRUM TERM]\r\n\t\t{ReadInt32(stream)}");
                            stringBuilder.Append($"\r\n\t[SPECTRUM LIFE TIME]\r\n\t\t{ReadInt32(stream)}");
                            stringBuilder.Append("\r\n\t[SPECTRUM COLOR]\r\n\t\t");
                            stringBuilder.Append(
                                $"{Read256(stream)}\t{Read256(stream)}\t{Read256(stream)}\t{Read256(stream)}\r\n");
                            stringBuilder.Append(
                                $"\t[SPECTRUM EFFECT]\r\n\t\t`{(Effect_Item)ReadUInt16(stream)}`\r\n");
                            break;

                        default:
                            ErrorItem errorItem = new ErrorItem("", 0, file.FileName)
                            {
                                Description = string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_BinaryAniReadGlobalError"), stream.Position)
                            };
                            Logger.Error(new List<ErrorItem> { errorItem });
                            return (false, null);
                    }
                }

                //读取每一个image
                stringBuilder.Append($"[FRAME MAX]\r\n\t{frameMax}\r\n");
                for (var k = 0; k < frameMax; k++)
                {
                    PrivewAniData privewAniData = new PrivewAniData();

                    stringBuilder.Append(string.Concat("\r\n[FRAME", k.ToString("D3"), "]\r\n"));
                    var aniBoxItem = ReadUInt16(stream);
                    var boxItemText = new StringBuilder();
                    for (var l = 0; l < aniBoxItem; l++)
                    {
                        var data = ReadUInt16(stream);
                        switch (data)
                        {
                            case (ushort)ANIData.ATTACK_BOX:
                                boxItemText.Append("\t[ATTACK BOX]\r\n\t");
                                break;

                            case (ushort)ANIData.DAMAGE_BOX:
                                boxItemText.Append("\t[DAMAGE BOX]\r\n\t");
                                break;

                            default:
                                Logger.Error(new List<ErrorItem> { new ErrorItem("", 0, file.FileName)
                {
                    Description =string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_BinaryAniReadFrameError"),k,stream.Position)
                } });
                                //Logger.Error(
                                //    $"二进制Ani解析器 :: 文件 file://{file.FileName} 在读取[FRAME{k}]的DAMAGE BOX & ATTACK BOX 数据时时，第{stream.Position}字节错误。");
                                return (false, null);
                        }

                        boxItemText.Append(
                            $"{ReadInt32(stream)}\t{ReadInt32(stream)}\t{ReadInt32(stream)}\t{ReadInt32(stream)}\t{ReadInt32(stream)}\t{ReadInt32(stream)}\r\n");
                    }

                    stringBuilder.Append("\t[IMAGE]\r\n");
                    var imgIndex = (int)ReadInt16(stream);
                    if (imgIndex >= 0)
                    {
                        if (imgIndex > imgList.Count - 1)
                        {
                            Logger.Error(new List<ErrorItem> { new ErrorItem("", 0, file.FileName)
                {
                    Description =string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_BinaryAniReadFrameImageError"),k,stream.Position)
                } });
                            //Logger.Error(
                            //    $"二进制Ani解析器 :: 文件 file://{file.FileName} 在读取[FRAME{k}]的IMAGE数据时时，第{stream.Position}字节错误。" +
                            //    imgIndex);
                            return (false, null);
                        }
                        var iconIndex = ReadUInt16(stream);
                        stringBuilder.Append($"\t\t`{imgList[imgIndex]}`\r\n\t\t{iconIndex}\r\n");
                        privewAniData.Icon = imgList[imgIndex];

                        privewAniData.IconIndex = iconIndex;
                    }
                    else
                    {
                        stringBuilder.Append("\t\t``\r\n\t\t0\r\n");
                    }

                    //读取特殊项目
                    stringBuilder.Append($"\t[IMAGE POS]\r\n\t\t{ReadInt32(stream)}\t{ReadInt32(stream)}\r\n");
                    var frameItem = ReadUInt16(stream);
                    for (var i = 0; i < frameItem; i++)
                    {
                        var data = ReadUInt16(stream);
                        switch (data)
                        {
                            case (ushort)ANIData.LOOP:
                            case (ushort)ANIData.SHADOW:
                            case (ushort)ANIData.INTERPOLATION:
                                stringBuilder.Append($"\t[{(ANIData)data}]\r\n\t\t{ReadByte(stream)}\r\n");
                                break;

                            case (ushort)ANIData.COORD:
                                stringBuilder.Append($"\t[COORD]\r\n\t\t{ReadUInt16(stream)}\r\n");
                                break;

                            case (ushort)ANIData.PRELOAD:
                                stringBuilder.Append("\t[PRELOAD]\r\n\t\t1\r\n");
                                break;

                            case (ushort)ANIData.IMAGE_RATE:
                                stringBuilder.Append(
                                    $"\t[IMAGE RATE]\r\n\t\t{ReadFloat(stream)}\t{ReadFloat(stream)}\r\n");
                                break;

                            case (ushort)ANIData.IMAGE_ROTATE:
                                stringBuilder.Append($"\t[IMAGE ROTATE]\r\n\t\t{ReadFloat(stream)}\r\n");
                                break;

                            case (ushort)ANIData.RGBA:
                                stringBuilder.Append(
                                    $"\t[RGBA]\r\n\t\t{Read256(stream)}\t{Read256(stream)}\t{Read256(stream)}\t{Read256(stream)}\r\n");
                                break;

                            case (ushort)ANIData.GRAPHIC_EFFECT:
                                stringBuilder.Append("\t[GRAPHIC EFFECT]\r\n");
                                var effectIndex = ReadUInt16(stream);
                                stringBuilder.Append($"\t\t`{(Effect_Item)effectIndex}`\r\n");
                                if (effectIndex == (int)Effect_Item.MONOCHROME)
                                    stringBuilder.Append(
                                        $"\t\t{Read256(stream)}\t{Read256(stream)}\t{Read256(stream)}\r\n");
                                if (effectIndex == (int)Effect_Item.SPACEDISTORT)
                                    stringBuilder.Append($"\t\t{ReadInt16(stream)}\t{ReadInt16(stream)}\r\n");
                                break;

                            case (ushort)ANIData.DELAY:
                                var delay = ReadInt32(stream);
                                stringBuilder.Append($"\t[DELAY]\r\n\t\t{delay}\r\n");
                                privewAniData.Delay = delay;
                                break;

                            case (ushort)ANIData.DAMAGE_TYPE:
                                stringBuilder.Append(
                                    $"\t[DAMAGE TYPE]\r\n\t\t`{(DAMAGE_TYPE_Item)ReadUInt16(stream)}`\r\n");
                                break;

                            case (ushort)ANIData.PLAY_SOUND:
                                stringBuilder.Append(
                                    $"\t[PLAY SOUND]\r\n\t\t`{ReadString(ReadInt32(stream), stream)}`\r\n");
                                break;

                            case (ushort)ANIData.SET_FLAG:
                                stringBuilder.Append($"\t[SET FLAG]\r\n\t\t{ReadInt32(stream)}\r\n");
                                break;

                            case (ushort)ANIData.FLIP_TYPE:
                                stringBuilder.Append(
                                    $"\t[FLIP TYPE]\r\n\t\t`{(FLIP_TYPE_Item)ReadUInt16(stream)}`\r\n");
                                break;

                            case (ushort)ANIData.LOOP_START:
                                stringBuilder.Append("\t[LOOP START]\r\n");
                                break;

                            case (ushort)ANIData.LOOP_END:
                                stringBuilder.Append($"\t[LOOP END]\r\n\t\t{ReadInt32(stream)}\r\n");
                                break;

                            case (ushort)ANIData.CLIP:
                                stringBuilder.Append(
                                    $"\t[CLIP]\r\n\t\t{ReadInt16(stream)}\t{ReadInt16(stream)}\t{ReadInt16(stream)}\t{ReadInt16(stream)}\r\n");
                                break;

                            default:
                                ErrorItem errorItem = new ErrorItem("", 0, file.FileName)
                                {
                                    Description = string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_BinaryAniReadFrameSubError"), k, stream.Position)
                                };
                                Logger.Error(new List<ErrorItem>() { errorItem });

                                return (false, null);
                        }
                    }

                    stringBuilder.Append(boxItemText);
                    re.Add(privewAniData);
                }

                return (true, re);
            }
            catch (Exception ex)
            {
                Logger.Error(new List<ErrorItem> { new ErrorItem("", 0, file.FileName)
                {
                    Description =string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_BinaryAniReadError"),ex.Message)
                } });

                return (false, re);
            }
        }

        public static (bool success, byte[]? data, ErrorItem error) CompileBinaryAni(string text, string fileName, bool compile70PlusAni = false)
        {
            try
            {
                if (string.IsNullOrEmpty(text))
                {
                    return (true, new byte[0], null);
                }
                //compile70PlusAni = true;
                //编译70+ANI
                if (compile70PlusAni || ContainsExtendedAniSyntax(text))
                {
                    var status = Convert85PlusAniTo70Ani(text);
                    if (status.IsError)
                    {
                        var error = new ErrorItem("", 0, fileName)
                        {
                            Description = status.Msg,
                        };
                        return (false, null, error);
                    }
                    text = status.Data;
                    //使用85+ANI解析器
                }

                var data = new List<byte>();
                var imgList = new List<string>();
                var split = text.Split
                    (new[] { '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                var list = split.Select(t => t.TrimEnd())
                    .Where(text2 => text2 != "" && text2 != "#PVF_File").ToList();
                var count = list.Count;

                var frameIndex = new List<int>();
                for (var j = 0; j < count; j++)
                    if (list[j].Length > 6 && list[j].Substring(0, 6) == "[FRAME" && list[j] != "[FRAME MAX]")
                        frameIndex.Add(j);
                frameIndex.Add(count); //把文件结尾添加进来，确保最后一个FRAME没有遗漏
                data.AddRange(BitConverter.GetBytes((ushort)(frameIndex.Count - 1))); //写FRAME的个数

                for (var j = 0; j < count; j++)
                {
                    if (list[j] == "" || list[j] != "[IMAGE]") continue;
                    var imgFile = list[j + 1];
                    if (!imgList.Contains(imgFile) && imgFile != "``")
                        imgList.Add(imgFile);
                    if (imgFile == "``")
                        list[j + 1] = "-1";
                }

                data.AddRange(BitConverter.GetBytes((ushort)imgList.Count)); //写img个数
                //写所有img文件
                foreach (var t in imgList)
                {
                    var trueimgName = DataHelper.GetDataFromFormat(t, "`", "`"); //t.Substring(1, t.Length - 2);
                    data.AddRange(BitConverter.GetBytes(trueimgName.Length));
                    data.AddRange(Encoding.ASCII.GetBytes(trueimgName));
                }

                var overallTemp = new List<byte>();
                var overalltempCount = 0;
                for (var j = 0; j < frameIndex[0]; j++)
                {
                    if (list[j] == "" || list[j][0] != '[' ||
                        list[j].Length > 6 && list[j].Substring(0, 6) == "[FRAME") continue;
                    overalltempCount++;
                    switch (list[j])
                    {
                        case "[LOOP]":
                            overallTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.LOOP));
                            overallTemp.Add(byte.Parse(list[j + 1]));
                            break;

                        case "[SHADOW]":
                            overallTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.SHADOW));
                            overallTemp.Add(byte.Parse(list[j + 1]));
                            break;

                        case "[COORD]":
                            overallTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.COORD));
                            overallTemp.AddRange(BitConverter.GetBytes(ushort.Parse(list[j + 1])));
                            break;

                        case "[OPERATION]":
                            overallTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.OPERATION));
                            overallTemp.AddRange(BitConverter.GetBytes(ushort.Parse(list[j + 1])));
                            break;

                        case "[SPECTRUM]":
                            overallTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.SPECTRUM));
                            overallTemp.Add(byte.Parse(list[j + 1]));
                            if (list[j + 2][0] != '[' || list[j + 4][0] != '[' || list[j + 6][0] != '[' ||
                                list[j + 11][0] != '[')
                                break;
                            overallTemp.AddRange(BitConverter.GetBytes(uint.Parse(list[j + 3])));
                            overallTemp.AddRange(BitConverter.GetBytes(uint.Parse(list[j + 5])));
                            overallTemp.Add(byte.Parse(list[j + 7]));
                            overallTemp.Add(byte.Parse(list[j + 8]));
                            overallTemp.Add(byte.Parse(list[j + 9]));
                            overallTemp.Add(byte.Parse(list[j + 10]));
                            switch (list[j + 12])
                            {
                                case "`NONE`":
                                    overallTemp.AddRange(BitConverter.GetBytes((ushort)Effect_Item.NONE));
                                    break;

                                case "`DODGE`":
                                    overallTemp.AddRange(BitConverter.GetBytes((ushort)Effect_Item.DODGE));
                                    break;

                                case "`LINEARDODGE`":
                                    overallTemp.AddRange(BitConverter.GetBytes((ushort)Effect_Item.LINEARDODGE));
                                    break;

                                case "`DARK`":
                                    overallTemp.AddRange(BitConverter.GetBytes((ushort)Effect_Item.DARK));
                                    break;

                                case "`MONOCHROME`":
                                    overallTemp.AddRange(BitConverter.GetBytes((ushort)Effect_Item.MONOCHROME));
                                    break;

                                default:
                                    goto ERROR;
                            }

                            list[j + 2] = "";
                            list[j + 4] = "";
                            list[j + 6] = "";
                            list[j + 11] = "";
                            break;

                        default:
                        ERROR:
                            var error = new ErrorItem("", 0, fileName)
                            {
                                Description = string.Format(AppSetting.Instance.GetIlogger()?.GetStrNoReplace("mess_BinaryAniReadGlobalError2"), list[j])
                            ,
                            };
                            return (false, null, error);
                    }
                }

                data.AddRange(BitConverter.GetBytes((ushort)overalltempCount));
                data.AddRange(overallTemp);

                for (var i = 1; i < frameIndex.Count; i++) //从第一个分割点开始处理每个FRAME
                {
                    var boxTemp = new List<byte>();
                    var boxCount = 0;

                    var startIndex = frameIndex[i - 1];
                    var stopIndex = frameIndex[i];

                    var imgFile = "-1";
                    var imgFileIndex = "0";

                    var imgPos1 = "0";
                    var imgPos2 = "0";
                    //预处理 BOX IMAGE　POS
                    for (var j = startIndex; j < stopIndex; j++)
                    {
                        if (list[j] == "" || list[j][0] != '[')
                            continue;
                        if (list[j] == "[DAMAGE BOX]" || list[j] == "[ATTACK BOX]")
                        {
                            if (list[j] == "[DAMAGE BOX]")
                                boxTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.DAMAGE_BOX));
                            else if (list[j] == "[ATTACK BOX]")
                                boxTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.ATTACK_BOX));

                            boxTemp.AddRange(BitConverter.GetBytes(int.Parse(list[j + 1])));
                            boxTemp.AddRange(BitConverter.GetBytes(int.Parse(list[j + 2])));
                            boxTemp.AddRange(BitConverter.GetBytes(int.Parse(list[j + 3])));
                            boxTemp.AddRange(BitConverter.GetBytes(int.Parse(list[j + 4])));
                            boxTemp.AddRange(BitConverter.GetBytes(int.Parse(list[j + 5])));
                            boxTemp.AddRange(BitConverter.GetBytes(int.Parse(list[j + 6])));
                            list[j] = "";
                            boxCount++;
                        }

                        switch (list[j])
                        {
                            case "[IMAGE]":
                                list[j] = "";
                                imgFile = list[j + 1];
                                imgFileIndex = list[j + 2];
                                break;

                            case "[IMAGE POS]":
                                list[j] = "";
                                imgPos1 = list[j + 1];
                                imgPos2 = list[j + 2];
                                break;
                        }
                    }

                    data.AddRange(BitConverter.GetBytes((ushort)boxCount));
                    if (boxCount > 0)
                        data.AddRange(boxTemp);

                    if (imgFile != "-1") // 写img数据
                    {
                        var index = imgList.FindIndex(item => item == imgFile);
                        data.AddRange(BitConverter.GetBytes(Convert.ToInt16(index)));
                        data.AddRange(BitConverter.GetBytes(short.Parse(imgFileIndex)));
                    }
                    else
                    {
                        data.AddRange(BitConverter.GetBytes(short.Parse(imgFile)));
                    }
                    data.AddRange(BitConverter.GetBytes(int.Parse(imgPos1))); //写 IMAGE POS
                    data.AddRange(BitConverter.GetBytes(int.Parse(imgPos2)));

                    var frameItemTemp = new List<byte>();
                    var frameItemCount = 0;

                    for (var j = startIndex; j < stopIndex; j++) // 现在开始写一般项
                    {
                        if (list[j].Length > 6 && list[j].Substring(0, 6) == "[FRAME")
                            continue;
                        if (list[j] == "" || list[j][0] != '[') continue;
                        frameItemCount++;
                        switch (list[j])
                        {
                            case "[LOOP]":
                                frameItemTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.LOOP));
                                frameItemTemp.Add(byte.Parse(list[j + 1]));
                                break;

                            case "[SHADOW]":
                                frameItemTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.SHADOW));
                                frameItemTemp.Add(byte.Parse(list[j + 1]));
                                break;

                            case "[PRELOAD]":
                                frameItemTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.PRELOAD));
                                break;

                            case "[COORD]":
                                frameItemTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.COORD));
                                frameItemTemp.AddRange(BitConverter.GetBytes(ushort.Parse(list[j + 1])));
                                break;

                            case "[IMAGE RATE]":
                                frameItemTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.IMAGE_RATE));
                                frameItemTemp.AddRange(BitConverter.GetBytes(float.Parse(list[j + 1])));
                                frameItemTemp.AddRange(BitConverter.GetBytes(float.Parse(list[j + 2])));
                                break;

                            case "[IMAGE ROTATE]":
                                frameItemTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.IMAGE_ROTATE));
                                frameItemTemp.AddRange(BitConverter.GetBytes(float.Parse(list[j + 1])));
                                break;

                            case "[CLIP]":
                                frameItemTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.CLIP));
                                frameItemTemp.AddRange(BitConverter.GetBytes(short.Parse(list[j + 1])));
                                frameItemTemp.AddRange(BitConverter.GetBytes(short.Parse(list[j + 2])));
                                frameItemTemp.AddRange(BitConverter.GetBytes(short.Parse(list[j + 3])));
                                frameItemTemp.AddRange(BitConverter.GetBytes(short.Parse(list[j + 4])));
                                break;

                            case "[RGBA]":
                                frameItemTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.RGBA));
                                frameItemTemp.Add(byte.Parse(list[j + 1]));
                                frameItemTemp.Add(byte.Parse(list[j + 2]));
                                frameItemTemp.Add(byte.Parse(list[j + 3]));
                                frameItemTemp.Add(byte.Parse(list[j + 4]));
                                break;

                            case "[INTERPOLATION]":

                                frameItemTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.INTERPOLATION));
                                frameItemTemp.Add(byte.Parse(list[j + 1]));
                                //不再适配70+ANI吧
                                //string INTERPOLATIONValue = list[j + 1];
                                //if (string.IsNullOrEmpty(INTERPOLATIONValue) || INTERPOLATIONValue[0] == '[')
                                //{
                                //    Logger.Warning(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_BinaryAniReadGlobalError5"), fileName));
                                //    INTERPOLATIONValue = "0";
                                //}
                                //if (!byte.TryParse(INTERPOLATIONValue, out byte INTERPOLATIONValueByte))
                                //{
                                //    Logger.Warning(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_BinaryAniReadGlobalError6"), fileName));
                                //    INTERPOLATIONValueByte = 0;
                                //}
                                //frameItemTemp.Add(INTERPOLATIONValueByte);
                                break;

                            case "[DELAY]":
                                frameItemTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.DELAY));
                                frameItemTemp.AddRange(BitConverter.GetBytes(Convert.ToUInt32(list[j + 1])));
                                //不再适配70+ANI
                                //string delayStrValue = list[j + 1];
                                //if (!uint.TryParse(delayStrValue, out uint delayVal))
                                //{
                                //    delayVal = 1;
                                //    Logger.Warning(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_BinaryAniReadGlobalError7"), delayStrValue, 1, fileName));
                                //}
                                //if (delayVal == 0)
                                //{
                                //    Logger.Warning(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_BinaryAniReadGlobalError8"), 1, fileName));
                                //}
                                //frameItemTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.DELAY));
                                //frameItemTemp.AddRange(BitConverter.GetBytes(delayVal));
                                break;

                            case "[SET FLAG]":
                                frameItemTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.SET_FLAG));
                                frameItemTemp.AddRange(BitConverter.GetBytes(uint.Parse(list[j + 1])));
                                break;

                            case "[LOOP START]":
                                frameItemTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.LOOP_START));
                                break;

                            case "[LOOP END]":
                                frameItemTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.LOOP_END));
                                frameItemTemp.AddRange(BitConverter.GetBytes(uint.Parse(list[j + 1])));
                                //不再适配70+ANI
                                //frameItemTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.LOOP_END));

                                //if (!uint.TryParse(list[j + 1], out uint LOOPVal))
                                //{
                                //    Logger.Warning($"70PlusAni转换时 [LOOP END]值为：{list[j + 1]} 已自动设置为默认值：1 file://{fileName}");
                                //    LOOPVal = 1;
                                //}
                                //frameItemTemp.AddRange(BitConverter.GetBytes(LOOPVal));
                                break;

                            case "[PLAY SOUND]":
                                frameItemTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.PLAY_SOUND));
                                var tempSound = list[j + 1].Substring(1, list[j + 1].Length - 2);
                                frameItemTemp.AddRange(BitConverter.GetBytes(tempSound.Length));
                                frameItemTemp.AddRange(Encoding.ASCII.GetBytes(tempSound));
                                break;

                            case "[GRAPHIC EFFECT]":
                                frameItemTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.GRAPHIC_EFFECT));
                                switch (list[j + 1].ToUpper())
                                {
                                    case "`NONE`":
                                        frameItemTemp.AddRange(BitConverter.GetBytes((ushort)Effect_Item.NONE));
                                        break;

                                    case "`DODGE`":
                                        frameItemTemp.AddRange(BitConverter.GetBytes((ushort)Effect_Item.DODGE));
                                        break;

                                    case "`LINEARDODGE`":
                                        frameItemTemp.AddRange(BitConverter.GetBytes((ushort)Effect_Item.LINEARDODGE));
                                        break;

                                    case "`DARK`":
                                        frameItemTemp.AddRange(BitConverter.GetBytes((ushort)Effect_Item.DARK));
                                        break;

                                    case "`XOR`":
                                        frameItemTemp.AddRange(BitConverter.GetBytes((ushort)Effect_Item.XOR));
                                        break;

                                    case "`MONOCHROME`":
                                        frameItemTemp.AddRange(BitConverter.GetBytes((ushort)Effect_Item.MONOCHROME));
                                        frameItemTemp.Add(byte.Parse(list[j + 2]));
                                        frameItemTemp.Add(byte.Parse(list[j + 3]));
                                        frameItemTemp.Add(byte.Parse(list[j + 4]));
                                        break;

                                    case "`SPACEDISTORT`":
                                        frameItemTemp.AddRange(
                                            BitConverter.GetBytes((ushort)Effect_Item.SPACEDISTORT));
                                        frameItemTemp.AddRange(BitConverter.GetBytes(short.Parse(list[j + 2])));
                                        frameItemTemp.AddRange(BitConverter.GetBytes(short.Parse(list[j + 3])));
                                        break;

                                    default:
                                        goto ERROR;
                                }

                                break;

                            case "[DAMAGE TYPE]":
                                frameItemTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.DAMAGE_TYPE));
                                switch (list[j + 1])
                                {
                                    case "`SUPERARMOR`":
                                        frameItemTemp.AddRange(
                                            BitConverter.GetBytes((ushort)DAMAGE_TYPE_Item.SUPERARMOR));
                                        break;

                                    case "`NORMAL`":
                                        frameItemTemp.AddRange(BitConverter.GetBytes((ushort)DAMAGE_TYPE_Item.NORMAL));
                                        break;

                                    case "`UNBREAKABLE`":
                                        frameItemTemp.AddRange(
                                            BitConverter.GetBytes((ushort)DAMAGE_TYPE_Item.UNBREAKABLE));
                                        break;

                                    default:
                                        goto ERROR;
                                }

                                break;

                            case "[FLIP TYPE]":
                                frameItemTemp.AddRange(BitConverter.GetBytes((ushort)ANIData.FLIP_TYPE));
                                switch (list[j + 1])
                                {
                                    case "`ALL`":
                                        frameItemTemp.AddRange(BitConverter.GetBytes((ushort)FLIP_TYPE_Item.ALL));
                                        break;

                                    case "`HORIZON`":
                                        frameItemTemp.AddRange(BitConverter.GetBytes((ushort)FLIP_TYPE_Item.HORIZON));
                                        break;

                                    case "`VERTICAL`":
                                        frameItemTemp.AddRange(BitConverter.GetBytes((ushort)FLIP_TYPE_Item.VERTICAL));
                                        break;

                                    default:
                                        goto ERROR;
                                }

                                break;

                            default:
                            ERROR:
                                var error = new ErrorItem("", 0, fileName)
                                {
                                    Description = string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_BinaryAniReadFrameError2"), i, list[j]),
                                };
                                return (false, null, error);
                        }
                    }

                    data.AddRange(BitConverter.GetBytes((ushort)frameItemCount));
                    data.AddRange(frameItemTemp);
                }

                return (true, data.ToArray(), null);
            }
            catch (Exception ex)
            {
                Logger.Error(string.Format(AppSetting.Instance.GetIlogger()?.GetStr("mess_BinaryAniSaveError"), fileName, ex.Message));
                return (false, null, null);
            }
        }

        private static bool ContainsExtendedAniSyntax(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            return text.IndexOf("[IMAGE PATH]", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   text.IndexOf("[/IMAGE PATH]", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   text.IndexOf("[IMAGE EX]", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        /// <summary>
        /// 转换器 85ANI转70ANI
        /// </summary>
        public static ResultData<string> Convert85PlusAniTo70Ani(string text)
        {
            ResultData<string> re = new ResultData<string>();

            try
            {
                List<string> imagePaths = new List<string>();

                int imagePathIndex = text.IndexOf("[IMAGE PATH]");
                int imagePathEndIndex = text.IndexOf("[/IMAGE PATH]");
                string aniKey = "FRAME";
                if (imagePathIndex != -1 && imagePathEndIndex != -1)
                {
                    string pathText = text.Substring(imagePathIndex, imagePathEndIndex - imagePathIndex + "[/IMAGE PATH]".Length);
                    text = text.Replace(pathText, "\r\n");

                    pathText = pathText.Replace("[IMAGE PATH]", string.Empty).Replace("[/IMAGE PATH]", string.Empty);

                    var pathArr = pathText.Split(new[] { '\r', '\n', '\t' }, options: StringSplitOptions.RemoveEmptyEntries);
                    if (pathArr != null)
                    {
                        imagePaths = pathArr.ToList();
                    }
                }

                var arr = text.Replace("#PVF_File", string.Empty).Split(new[] { '\r', '\n', '\t' }, options: StringSplitOptions.RemoveEmptyEntries)
                    .Select(t => t.TrimEnd())
                    .ToList();

                List<AniSection> sections = new List<AniSection>();
                AniSection aniSection = null;
                foreach (var line in arr)
                {
                    if (line.Length > 3 && line[0] == '[')
                    {
                        //判断是否为[FRAME000]
                        if (line.Contains(aniKey) && line.Length > 7 && !line.Contains(" "))
                        {
                            break;
                        }

                        aniSection = new AniSection
                        {
                            SectionName = line
                        };
                        sections.Add(aniSection);
                    }
                    else
                    {
                        if (aniSection != null)
                        {
                            aniSection.Values.Add(line);
                        }
                    }
                }
                bool start = false;

                aniSection = new AniSection();
                aniSection = null;
                AniSection section2 = null;
                foreach (var line in arr)
                {
                    if (line.Contains(aniKey) && line.Length > 7 && !line.Contains(" "))
                    {
                        aniSection = new AniSection()
                        {
                            SectionName = line,
                            IsFRAME = true
                        };
                        sections.Add(aniSection);
                        start = true;
                    }
                    else
                    {
                        if (!start)
                        {
                            continue;
                        }
                        if (line.Length > 3 && line[0] == '[')
                        {
                            section2 = new AniSection()
                            {
                                SectionName = line
                            };
                            aniSection.Children.Add(section2);
                        }
                        else
                        {
                            section2.Values.Add(line);
                        }
                    }
                }

                StringBuilder bui = new StringBuilder();
                foreach (var section in sections)
                {
                    var status = section.Append(bui, imagePaths);
                    if (status.IsError)
                    {
                        return new ResultData<string>
                        {
                            Msg = status.Msg
                        };
                    }
                }

                return new ResultData<string>
                {
                    Data = bui.ToString()
                };
            }
            catch (Exception ex)
            {
                re.Msg = $"70PlusAni转换失败：{ex.Message}";
                return re;
            }
        }

        //读6 个为读4个float，读3个为读2个Int
        private static byte ReadByte(Stream stream)
        {
            return (byte)stream.ReadByte();
        }

        private static ushort ReadUInt16(Stream stream)
        {
            var bytes = new byte[2];
            stream.Read(bytes, 0, 2);
            return BitConverter.ToUInt16(bytes, 0);
        }

        private static short ReadInt16(Stream stream)
        {
            var bytes = new byte[2];
            stream.Read(bytes, 0, 2);
            return BitConverter.ToInt16(bytes, 0);
        }

        private static int ReadInt32(Stream stream)
        {
            var bytes = new byte[4];
            stream.Read(bytes, 0, 4);
            return BitConverter.ToInt32(bytes, 0);
        }

        private static float ReadFloat(Stream stream)
        {
            var bytes = new byte[4];
            stream.Read(bytes, 0, 4);
            return BitConverter.ToSingle(bytes, 0);
        }

        private static double Read256(Stream stream)
        {
            return (256.0 + ReadByte(stream)) % 256.0;
        }

        private static string ReadString(int len, Stream stream)
        {
            var temp = new byte[len];
            stream.Read(temp, 0, len);
            return Encoding.ASCII.GetString(temp);
        }

        private class AniSection
        {
            public AniSection()
            {
                Children = new List<AniSection>();
                Values = new List<string>();
            }

            public string SectionName { get; set; }

            public List<string> Values { get; set; }
            public List<AniSection> Children { get; set; }

            public bool IsFRAME { get; set; }

            public ResultData Append(StringBuilder builder, List<string> imgPaths)
            {
                ResultData re = new ResultData();
                if (this.IsFRAME)
                {
                    builder.AppendLine(SectionName);
                    foreach (var section in Children)
                    {
                        var status = section.Append(builder, imgPaths);
                        if (status.IsError)
                        {
                            return status;
                        }
                    }
                }
                else
                {
                    if (AppSetting.Instance.PvfConfig.AniSectionNames.Contains(SectionName))
                    {
                        if (SectionName == "[IMAGE POS]")
                        {
                            builder.AppendLine(SectionName);
                            List<int> posList = new List<int>();
                            foreach (var item in Values)
                            {
                                if (double.TryParse(item, out double f))
                                {
                                    try
                                    {
                                        posList.Add((int)f);
                                    }
                                    catch (Exception)
                                    {
                                        re.Msg = $"转换失败 [IMAGE POS] 下的值：{item}不正确";
                                        return re;
                                    }
                                }
                                else
                                {
                                    re.Msg = $"转换失败 [IMAGE POS] 下的值：{item}不正确";
                                    return re;
                                }
                            }

                            if (posList.Count == 2)
                            {
                                builder.AppendLine($"{posList[0].ToString()}\t{posList[1].ToString()}");
                            }
                            else
                            {
                                re.Msg = $"转换失败 [IMAGE POS] 下的值应为2个一组";
                                return re;
                            }
                        }
                        else
                        {
                            builder.AppendLine(SectionName);
                            builder.AppendLine(string.Join("\r\n", Values));
                        }
                    }
                    else if (SectionName == "[IMAGE EX]")
                    {
                        if (Values.Count == 0)
                        {
                            re.Msg = "[IMAGE EX]下的值不正确 应为 2个一组";
                            return re;
                        }
                        builder.AppendLine("[IMAGE]");
                        if (Values[0] == "-1")
                        {
                            builder.AppendLine("``");
                            builder.AppendLine("0");
                            return re;
                        }
                        int pos = 0;
                        if (Values.Count == 2)
                        {
                            var index = Values[0];
                            var status = ToIMAGEValue(imgPaths, index, builder);
                            if (status.IsError)
                            {
                                return status;
                            }
                            pos = int.TryParse(Values[1], out int val) ? val : 0;
                        }
                        else
                        {
                            re.Msg = "[IMAGE EX]下的值不正确 应为 2个一组";
                            return re;
                        }

                        builder.AppendLine(pos.ToString());
                    }
                }
                return re;
            }

            private ResultData ToIMAGEValue(List<string> imgPaths, string indexStr, StringBuilder bui)
            {
                ResultData re = new ResultData();
                if (!int.TryParse(indexStr, out var index))
                {
                    re.Msg = "[IMAGE EX]下的Img路径索引编号不是Int32请检查";
                    return re;
                }
                else
                {
                    if (index >= imgPaths.Count)
                    {
                        re.Msg = "[IMAGE EX]下的Img路径索引编号大于实际路径数量";
                        return re;
                    }
                    else
                    {
                        bui.AppendLine(imgPaths[index]);
                    }
                }
                return re;
            }
        }
    }
}
