using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace Utools
{
    /// <summary>
    /// 文件类型
    /// </summary>
    public enum FileExtension
    {
        JPG = 255216,
        GIF = 7173,
        BMP = 6677,
        PNG = 13780,
        RAR = 8297,
        jpg = 255216,
        exe = 7790,
        xml = 6063,
        html = 6033,
        aspx = 239187,
        cs = 117115,
        js = 119105,
        txt = 210187,
        sql = 255254
    }

    /// <summary>
    /// 效验图片返回值
    /// </summary>
    public enum ValImageResult
    {
        OK,
        尚不支持的格式,
        不安全的图片,
        空字节的图片无法上传
    }

    public static class ImageUpload
    {
        private static readonly HashSet<string> ImgFileExList = new() { ".gif", ".png", ".jpeg", ".jpg", ".bmp" };

        /// <summary>
        /// 是否允许上传
        /// </summary>
        /// <param name="imgArray">上传的文件</param>
        /// <param name="fileEx">允许上传的格式 默认为图片</param>
        /// <returns></returns>
        public static ValImageResult IsAllowedExtension(this byte[] imgArray, FileExtension[] fileEx = null)
        {
            if (fileEx == null)
            {
                fileEx = new FileExtension[]
                {
                     FileExtension.BMP,
                      FileExtension.GIF,
                       FileExtension.jpg,
                        FileExtension.jpg,
                         FileExtension.PNG,
                };
            }
            if (imgArray == null || imgArray.Length == 0)
            {
                return ValImageResult.空字节的图片无法上传;
            }
            MemoryStream ms = new(imgArray);
            System.IO.BinaryReader br = new(ms);
            string fileclass = "";
            byte buffer;
            try
            {
                buffer = br.ReadByte();
                fileclass = buffer.ToString();
                buffer = br.ReadByte();
                fileclass += buffer.ToString();
            }
            catch { }
            br.Close();
            ms.Close();

            foreach (FileExtension fe in fileEx)
            {
                if (int.Parse(fileclass) == (int)fe)
                {
                    return IsSecureUpfilePhoto(imgArray) ? ValImageResult.OK : ValImageResult.不安全的图片;
                }
            }
            return ValImageResult.尚不支持的格式;
        }

        public static FileExtension? GetImageType(this byte[] imgArray)
        {
            if (imgArray == null || imgArray.Length == 0)
            {
                return null;
            }
            MemoryStream ms = new(imgArray);
            System.IO.BinaryReader br = new(ms);
            string fileclass = "";
            byte buffer;
            try
            {
                buffer = br.ReadByte();
                fileclass = buffer.ToString();
                buffer = br.ReadByte();
                fileclass += buffer.ToString();
            }
            catch { }
            br.Close();
            ms.Close();
            if (string.IsNullOrEmpty(fileclass)) return null;
            if (int.TryParse(fileclass,out var val))
            {
                try
                {
                    return (FileExtension)val;
                }
                catch (Exception)
                {

                }

            }

            return null;
        }
        /// <summary>
        /// 上传后的图片是否安全
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        public static bool IsSecureUpfilePhoto(this byte[] bytes)
        {
            var stream = bytes.BytesToStream();
            StreamReader sr = new(stream, System.Text.Encoding.Default);
            return IsSecureUpfilePhoto(sr);
        }

        /// <summary>
        /// 上传后的图片是否安全 本地
        /// </summary>
        /// <param name="photoFile">物理地址</param>
        public static bool IsSecureUpfilePhoto(this string photoFile)
        {
            bool isPhoto = false;
            string Img = "Yes";
            string fileExtension = System.IO.Path.GetExtension(photoFile).ToLower();
            string[] allowedExtensions = { ".gif", ".png", ".jpeg", ".jpg", ".bmp" };
            for (int i = 0; i < allowedExtensions.Length; i++)
            {
                if (fileExtension == allowedExtensions[i])
                {
                    isPhoto = true;
                    break;
                }
            }
            if (!isPhoto)
            {
                return true;
            }
            StreamReader sr = new StreamReader(photoFile, System.Text.Encoding.Default);
            string strContent = sr.ReadToEnd();
            sr.Close();
            string str = "request|<script|.getfolder|.createfolder|.deletefolder|.createdirectory|.deletedirectory|.saveas|wscript.shell|script.encode|server.|.createobject|execute|activexobject|language=";
            foreach (string s in str.Split('|'))
            {
                if (strContent.ToLower().IndexOf(s) != -1)
                {
                    File.Delete(photoFile);
                    Img = "No";
                    break;
                }
            }
            return (Img == "Yes");
        }

        public static bool IsSecureUpfilePhoto(StreamReader sr)
        {
            string Img = "Yes";
            string strContent = sr.ReadToEnd();
            sr.Close();
            string str = "request|<script|.getfolder|.createfolder|.deletefolder|.createdirectory|.deletedirectory|.saveas|wscript.shell|script.encode|server.|.createobject|execute|activexobject|language=";
            foreach (string s in str.Split('|'))
            {
                if (strContent.ToLower().IndexOf(s) != -1)
                {
                    Img = "No";
                    break;
                }
            }
            return (Img == "Yes");
        }

        ///// <summary>
        ///// 是否允许上传 Blaozr
        ///// </summary>
        ///// <param name="file"></param>
        ///// <param name="fileEx"></param>
        ///// <returns></returns>
        //public static async Task<ValImageResult> IsAllowExension(this IBrowserFile file, FileExtension[] fileEx = null)
        //{
        //    long max = 512000 * 10;//5.2MB
        //    if (!ImgFileExList.Contains(Path.GetExtension(file.Name.ToLower())))
        //    {
        //        return ValImageResult.尚不支持的格式;
        //    }
        //    var bytes = await file.OpenReadStream(max).TreamToBytes();

        //    return IsAllowedExtension(bytes, fileEx);
        //}
    }
}