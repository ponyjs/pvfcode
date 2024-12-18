using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PvfCode
{
    /// <summary>
    /// 接口：PvfFile
    /// </summary>
    public interface IPvfFile
    {
        int? ItemCode { get; set; }

        byte[] FileNameBytes { get; set; }
        int FileNameLen { get; set; }
        byte[] Data { get; set; }
        int DataLen { get; set; }
        long Offset { get; set; }
        uint Checksum { get; set; }
        uint FileNameBytesChecksum { get; set; }
        bool IsUpdated { get; set; }
        string FileName { get; set; }
        string DirectoryName { get; }
        string FilePathHeader { get; }
        string? SkillLstItemPath { get; set; }
        bool IsScriptFile { get; }
        bool IsBinaryAniFile { get; }
        string Extension { get; }
        PvfFileType FileType { get; }
        int GetBlockLength();
        void WriteFileData(byte[] fileData);
        void InitFile(byte[] bytes);
        void InitNewCopyFile(byte[] bytes, string name);
        void Rename(string newFileName);
        string GetFilePathHeader(string filePath);
        string LstItemPathToFilePath(string itemPath);
        bool IsSkillLst();
        string GetLstPathHeader();
        KeyValuePair<int, string>? ToLstItem();
        //void GetStringViewQuote(ConcurrentBag<KeyValuePair<int, int>> list, Stringtable stringtable);
        //int FindStringViewQuote(Stringtable stringtable, int viewId, int strTabId);
        //IList<int> GetStringDatas();
        void GetStringDatas(ConcurrentBag<int> list);
        string ToLstItemString();
        object Clone();
        IPvfFile CloneData();
        //bool GetRarity(PvfPack pvf, out int rarity);
    }
}