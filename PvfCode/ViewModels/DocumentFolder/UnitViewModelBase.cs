using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnitComboLib.ViewModels;

namespace PvfCode.ViewModels.DocumentFolder
{
    public class UnitViewModelBase
    {
        /// <summary>
        /// 编辑器字体大小ComboBox绑定数据
        /// </summary>
        public IUnitViewModel SizeUnitLabel
        {
            get; set;
        }

        public UnitViewModelBase()
        {
            InitUnitView();
        }

        private void InitUnitView()
        {
            var items = new ObservableCollection<UnitComboLib.Models.ListItem>(GenerateScreenUnitList());
            SizeUnitLabel = UnitComboLib.UnitViewModeService.CreateInstance(items, new UnitComboLib.Models.Unit.Screen.ScreenConverter(), 0);
        }

        /// <summary>
        /// Initialize Scale View with useful units in percent and font point size
        /// </summary>
        /// <returns></returns>
        public static IEnumerable<UnitComboLib.Models.ListItem> GenerateScreenUnitList()
        {
            List<UnitComboLib.Models.ListItem> unitList = new List<UnitComboLib.Models.ListItem>();

            var percentDefaults = new ObservableCollection<string>() { "25", "50", "75", "100", "125", "150", "175", "200", "300", "400", "500" };
            var pointsDefaults = new ObservableCollection<string>() { "3", "6", "8", "9", "10", "12", "14", "16", "18", "20", "24", "26", "32", "48", "60" };

            unitList.Add(new UnitComboLib.Models.ListItem(UnitComboLib.Models.Unit.Itemkey.ScreenPercent, "Percent", "%", percentDefaults));
            //unitList.Add(new UnitComboLib.Models.ListItem(UnitComboLib.Models.Unit.Itemkey.ScreenFontPoints, "Point", "pt", pointsDefaults));

            return unitList;
        }
    }
}