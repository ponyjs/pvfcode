using System;
using System.Text.RegularExpressions;
using System.Windows.Media;

namespace PvfCode.ViewModels.Bars
{
    public abstract class ViewModel : ModelBase, IDisposable
    {
        public string BindableName
        { get { return GetBindableName(DisplayName); } }
        public virtual string DisplayName { get; protected set; }
        public virtual ImageSource Glyph { get; set; }

        private string GetBindableName(string name)
        { return "_" + Regex.Replace(name, @"\W", ""); }

        #region IDisposable Members

        public void Dispose()
        {
            OnDispose();
        }

        protected virtual void OnDispose()
        { }

#if DEBUG

        ~ViewModel()
        {
            string msg = string.Format("{0} ({1}) ({2}) Finalized", GetType().Name, DisplayName, GetHashCode());
            System.Diagnostics.Debug.WriteLine(msg);
        }

#endif
        #endregion IDisposable Members

    }
}