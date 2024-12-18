using DevExpress.Mvvm;
using ICSharpCode.AvalonEdit.Document;
using System.Collections.Concurrent;

namespace PvfCode.Models.Pvf.SearchItemCodeModels
{
    public class SearchItemCodeConfig : ViewModelBase
    {
        private TextDocument _Document { get; set; }

        public TextDocument Document
        {
            get
            {
                if (_Document == null)
                {
                    _Document = new TextDocument
                    {
                        Text =AppSetting.Instance.GetIlogger()?.GetStr("mess_SearchCode")
                    };
                }
                return _Document;
            }
            set
            {
                _Document = value; this.RaisePropertyChanged(nameof(_Document));
            }
        }

        public List<int> GetItemCodes()
        {
            var Keyword = Document.Text;
            if (string.IsNullOrEmpty(Keyword))
            {
                return new();
            }
            string[] sp = new string[] { "\t", " ", "\r\n" };
            var items = Keyword.Split(sp, StringSplitOptions.RemoveEmptyEntries);
            if (items == null)
            {
                return new();
            }

            ConcurrentBag<int> result = new ConcurrentBag<int>();

            Parallel.ForEach(items, item =>
            {
                if (int.TryParse(item, out int itemCode))
                {
                    result.Add(itemCode);
                }
            });

            return result.ToHashSet().ToList();
        }
    }
}