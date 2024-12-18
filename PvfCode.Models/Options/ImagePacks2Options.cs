using DevExpress.Mvvm;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Models.Options
{
    [JsonObject(MemberSerialization.OptOut)]
    public class ImagePacks2Options : ViewModelBase
    {
        /// <summary>
        /// DNF客户端模型目录
        /// </summary>
        public string ImagePacks2Path
        {
            get { return GetProperty(() => ImagePacks2Path); }
            set { SetProperty(() => ImagePacks2Path, value); }
        }

        /// <summary>
        /// 当前是否已载入模型目录
        /// </summary>
        [JsonIgnore]
        public bool IsLoaded
        {
            get
            {
                return GetProperty(() => IsLoaded);
            }
            set { SetProperty(() => IsLoaded, value); }
        }
        /// <summary>
        /// IMG总数
        /// </summary>
        public int ImgCount
        {
            get { return GetProperty(() => ImgCount); }
            set { SetProperty(() => ImgCount, value, Changed); }
        }
        private void Changed()
        {
            var r = this.ImgCount;
        }

    }
}