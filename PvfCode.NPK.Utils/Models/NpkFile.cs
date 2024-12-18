using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Swordfish.NET.Collections;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using Swordfish.NET.Collections.Auxiliary;
using System.Windows.Markup;

namespace PvfCode.NPK.Utils.Models
{
    public class NpkFile : NpkTreeBase, System.IDisposable
    {
        public string FilePath { get; set; }
        /// <summary>
        /// 文件大小
        /// </summary>
        public long Size { get; set; }
        public string SizeStr
        {
            get
            {
                return "";
            }
        }

        public string FileName
        {
            get { return System.IO.Path.GetFileName(FilePath); }
        }

        public int Count
        {
            get
            {
                return this.Items == null ? 0 : Items.Count;
            }
        }

        private void UpdateCount()
        {
            this.RaisePropertyChanged(nameof(Count));
        }

        private ConcurrentObservableCollection<ImagePack> _Items;

        /// <summary>
        /// 包数据
        /// </summary>
        public ConcurrentObservableCollection<ImagePack> Items
        {
            get { return _Items; }
            set { _Items = value; UpdateCount(); }
        }

        public NpkFile(string filePath, IEnumerable<ImagePack> packs)
        {
            Items = new ConcurrentObservableCollection<ImagePack>();
            Items.AddRange(packs);
            this.FilePath = filePath;
        }

        [Command]
        public void OnOpen()
        {
        }

        [Command]
        public void OnClose()
        {
        }

        public void Dispose()
        {
            this.Items = null;
        }
    }
}