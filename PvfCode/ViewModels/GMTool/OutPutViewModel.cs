using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.POCO;
using GMTool.SqlModel;
using HL.Interfaces;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Highlighting;
using ICSharpCode.AvalonEdit.Indentation.CSharp;
using PvfCode.LoggerBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utools;

namespace PvfCode.ViewModels.GMTool
{
    public class OutPutViewModel :ViewModelBase, GMToolLogger
    {
        private IHighlightingDefinition _Highlighting;

        public IHighlightingDefinition Highlighting
        {
            get { return _Highlighting; }
            set { _Highlighting = value; this.RaisePropertyChanged(nameof(Highlighting)); }
        }
        public TextDocument Document { get; set; }

        public OutPutViewModel()
        {
            this.Document = new TextDocument();
            var hi = AppSetting.Instance.GetService<IThemedHighlightingManager>();
            Highlighting = hi.GetDefinition("LOG");
        }

        public void Success(string msg)
        {
            AddInfo(msg);
        }

        public void Error(string msg)
        {
            AddInfo(msg);
        }

        private void AddInfo(string msg)
        {
            try
            {
                System.Diagnostics.Trace.WriteLine(msg);
                App.Current.Dispatcher.BeginInvoke(() =>
                {
                    this.Document.Insert(Document.TextLength, DateTime.Now.ToString("HH:mm:ss") + " " + msg + "\r\n");
                });
            }
            catch (Exception)
            {
            }
        }

        public void Debug(string msg)
        {
            AddInfo(msg);
        }

        public void Debug(object obj)
        {
            AddInfo(obj.ToJson());
        }

        public void Warning(string msg)
        {
            AddInfo(msg);
        }

        [Command]
        public void OnClear()
        {
            this.Document.Text = string.Empty;
        }
    }
}