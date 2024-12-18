using System.ComponentModel;

namespace PvfCode
{
    public class ModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public void DoNotify(string properName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(properName));
        }
    }

    public struct ModelBaseStruct : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
    }
}