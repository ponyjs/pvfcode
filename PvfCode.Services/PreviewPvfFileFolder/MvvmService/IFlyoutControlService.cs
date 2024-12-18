using DevExpress.Mvvm.UI;
using DevExpress.Xpf.Editors.Flyout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode.Services.PreviewPvfFileFolder.MvvmService
{
    public interface IFlyoutControlService
    {
        void Open();
    }

    public class FlyoutControlService : ServiceBase, IFlyoutControlService
    {
        private FlyoutControl Flyout
        { get { return (FlyoutControl)AssociatedObject; } }

        public void Open()
        {
            Flyout.IsOpen = false;

            Flyout.Dispatcher.BeginInvoke(() =>
            {
                Flyout.IsOpen = true;
            });
        }
    }
}