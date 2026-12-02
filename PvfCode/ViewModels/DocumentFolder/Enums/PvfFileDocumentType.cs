namespace PvfCode.ViewModels.DocumentFolder.Enums
{
    public enum PvfFileDocumentType
    {
        PVF文档,
        宏商店,
        书签商店,
        // 保留现有类型的数值，兼容旧版布局数据。
        PVF差异比较器 = 4,
        商店,
        发布,
        导入文件,
        chatGPT
    }
}