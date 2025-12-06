namespace PvfCode.Models.Pvf
{
    /// <summary>
    /// lst 列表 Item
    /// </summary>
    public class LstItem
    {
        public readonly int ItemCode;

        public readonly string ItemPath;

        public readonly string Header;

        public string FullPath
        {
            get
            {
                var rightPath = ItemPath;
                if (!string.IsNullOrEmpty(rightPath) && rightPath[0] == '/')
                {
                    rightPath = rightPath.Remove(0, 1);
                }
                if (AppSetting.Instance.PvfConfig.DefaultVersionType == Enums.PvfVersionType.V110_NOW && Header !="skill") {
                    return (rightPath).ToLower().Replace("\\", "/");
                }
                else {
                    return (Header + "/" + rightPath).ToLower().Replace("\\", "/");
                }
            }
        }

        public string GetFullPath(PvfPack pvf, PvfFile lstFile)
        {
            pvf.GetLstFullPath(lstFile, this.ItemPath, out var path);
            return path;
        }

        public string ToLstRow()
        {
            return $"{ItemCode}\t`{ItemPath}`";
        }

        public LstItem(string header, string itemPath, int itemCode)
        {
            this.ItemCode = itemCode;
            this.ItemPath = itemPath;

            this.Header = header;
        }
    }
}