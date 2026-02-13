using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace PvfCode.ViewModels.DocumentFolder.PreviewControls.Ani
{
    /// <summary>
    /// ALS脚本解析器 - 用于解析动画层脚本(.ani.als文件)
    /// </summary>
    public class AlsScriptParser
    {
        /// <summary>
        /// 引用的动画列表 (唯一名称 -> 动画路径)
        /// </summary>
        public Dictionary<string, string> UseAnimations { get; } = new Dictionary<string, string>();

        /// <summary>
        /// 添加动画层指令列表 (none effect add)
        /// </summary>
        public List<AlsAddCommand> AddCommands { get; } = new List<AlsAddCommand>();

        /// <summary>
        /// 创建绘制对象指令列表 (create draw only object)
        /// </summary>
        public List<AlsDrawObjectCommand> DrawObjectCommands { get; } = new List<AlsDrawObjectCommand>();

        /// <summary>
        /// 移除动画层指令列表
        /// </summary>
        public List<AlsRemoveCommand> RemoveCommands { get; } = new List<AlsRemoveCommand>();

        /// <summary>
        /// 解析ALS脚本内容
        /// </summary>
        /// <param name="scriptContent">ALS脚本内容</param>
        /// <returns>是否解析成功</returns>
        public bool Parse(string scriptContent)
        {
            if (string.IsNullOrWhiteSpace(scriptContent))
                return false;

            UseAnimations.Clear();
            AddCommands.Clear();
            DrawObjectCommands.Clear();
            RemoveCommands.Clear();

            var lines = scriptContent.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            string currentSection = null;
            List<string> sectionLines = new List<string>();

            for (int i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                var trimmedLine = line.Trim();

                // 跳过注释和空行和文件头
                if (string.IsNullOrEmpty(trimmedLine) ||
                    trimmedLine.StartsWith("//") ||
                    trimmedLine.StartsWith("/*") ||
                    trimmedLine.StartsWith("*") ||
                    trimmedLine == "#PVF_File")
                    continue;

                // 检测新的section开始
                if (trimmedLine.StartsWith("[") && trimmedLine.EndsWith("]"))
                {
                    // 处理之前的section
                    if (currentSection != null && sectionLines.Count > 0)
                    {
                        ProcessSection(currentSection, sectionLines);
                        sectionLines.Clear();
                    }

                    currentSection = trimmedLine.ToLower();
                }
                else if (currentSection != null)
                {
                    // 收集section内容行
                    sectionLines.Add(trimmedLine);
                }
            }

            // 处理最后一个section
            if (currentSection != null && sectionLines.Count > 0)
            {
                ProcessSection(currentSection, sectionLines);
            }

            return UseAnimations.Count > 0;
        }

        /// <summary>
        /// 处理解析的section
        /// </summary>
        private void ProcessSection(string sectionName, List<string> lines)
        {
            switch (sectionName)
            {
                case "[use animation]":
                    ParseUseAnimation(lines);
                    break;
                case "[none effect add]":
                    ParseNoneEffectAdd(lines);
                    break;
                case "[create draw only object]":
                    ParseCreateDrawOnlyObject(lines);
                    break;
                case "[add]":
                    ParseAddCommand(lines);
                    break;
                case "[remove]":
                    ParseRemoveCommand(lines);
                    break;
            }
        }

        /// <summary>
        /// 解析 [use animation] 指令
        /// 格式:
        /// [use animation]
        ///     `路径`
        ///     `唯一名称`
        /// </summary>
        private void ParseUseAnimation(List<string> lines)
        {
            if (lines.Count < 2)
                return;

            string aniPath = null;
            string uniqueName = null;

            foreach (var line in lines)
            {
                var match = Regex.Match(line, @"`([^`]*)`");
                if (match.Success)
                {
                    if (aniPath == null)
                    {
                        aniPath = match.Groups[1].Value;
                    }
                    else if (uniqueName == null)
                    {
                        uniqueName = match.Groups[1].Value;
                    }
                }
            }

            if (!string.IsNullOrEmpty(aniPath) && !string.IsNullOrEmpty(uniqueName))
            {
                if (!UseAnimations.ContainsKey(uniqueName))
                {
                    UseAnimations[uniqueName] = aniPath;
                }
            }
        }

        /// <summary>
        /// 解析 [none effect add] 指令
        /// 格式:
        /// [none effect add]
        ///     帧号  层号
        ///     `唯一名称`
        /// </summary>
        private void ParseNoneEffectAdd(List<string> lines)
        {
            if (lines.Count < 2)
                return;

            int frameIndex = 0;
            int layerIndex = 0;
            string uniqueName = null;

            foreach (var line in lines)
            {
                // 尝试解析帧号和层号
                var parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2 && int.TryParse(parts[0], out int f) && int.TryParse(parts[1], out int l))
                {
                    frameIndex = f;
                    layerIndex = l;
                }

                // 尝试解析唯一名称
                var match = Regex.Match(line, @"`([^`]*)`");
                if (match.Success)
                {
                    uniqueName = match.Groups[1].Value;
                }
            }

            if (!string.IsNullOrEmpty(uniqueName))
            {
                AddCommands.Add(new AlsAddCommand
                {
                    FrameIndex = frameIndex,
                    LayerIndex = layerIndex,
                    UniqueName = uniqueName
                });
            }
        }

        /// <summary>
        /// 解析 [create draw only object] 指令
        /// 格式:
        /// [create draw only object]
        ///     帧号
        ///     `唯一名称`  参数1  参数2  参数3
        /// </summary>
        private void ParseCreateDrawOnlyObject(List<string> lines)
        {
            if (lines.Count < 2)
                return;

            int frameIndex = 0;
            string uniqueName = null;

            foreach (var line in lines)
            {
                // 尝试解析单独的帧号行
                var parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 1 && int.TryParse(parts[0], out int f))
                {
                    frameIndex = f;
                    continue;
                }

                // 尝试解析唯一名称
                var match = Regex.Match(line, @"`([^`]*)`");
                if (match.Success)
                {
                    uniqueName = match.Groups[1].Value;
                }
            }

            if (!string.IsNullOrEmpty(uniqueName))
            {
                DrawObjectCommands.Add(new AlsDrawObjectCommand
                {
                    FrameIndex = frameIndex,
                    UniqueName = uniqueName
                });
            }
        }

        /// <summary>
        /// 解析 [add] 指令
        /// 格式:
        /// [add]
        ///     帧号  层号
        ///     `唯一名称`
        /// </summary>
        private void ParseAddCommand(List<string> lines)
        {
            if (lines.Count < 2)
                return;

            int frameIndex = 0;
            int layerIndex = 0;
            string uniqueName = null;

            foreach (var line in lines)
            {
                // 尝试解析帧号和层号
                var parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2 && int.TryParse(parts[0], out int f) && int.TryParse(parts[1], out int l))
                {
                    frameIndex = f;
                    layerIndex = l;
                }

                // 尝试解析唯一名称
                var match = Regex.Match(line, @"`([^`]*)`");
                if (match.Success)
                {
                    uniqueName = match.Groups[1].Value;
                }
            }

            if (!string.IsNullOrEmpty(uniqueName))
            {
                AddCommands.Add(new AlsAddCommand
                {
                    FrameIndex = frameIndex,
                    LayerIndex = layerIndex,
                    UniqueName = uniqueName
                });
            }
        }

        /// <summary>
        /// 解析 [remove] 指令
        /// </summary>
        private void ParseRemoveCommand(List<string> lines)
        {
            foreach (var line in lines)
            {
                var parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 3)
                {
                    if (int.TryParse(parts[0], out int frameIndex) && int.TryParse(parts[1], out int layerIndex))
                    {
                        var uniqueNameMatch = Regex.Match(parts[2], @"`([^`]*)`");
                        if (uniqueNameMatch.Success)
                        {
                            RemoveCommands.Add(new AlsRemoveCommand
                            {
                                FrameIndex = frameIndex,
                                LayerIndex = layerIndex,
                                UniqueName = uniqueNameMatch.Groups[1].Value
                            });
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 获取指定帧上活跃的动画层
        /// </summary>
        /// <param name="frameIndex">帧索引</param>
        /// <returns>活跃的动画层列表（按层号排序）</returns>
        public List<AlsActiveLayer> GetActiveLayersAtFrame(int frameIndex)
        {
            var activeLayers = new Dictionary<string, AlsActiveLayer>();

            // 处理 none effect add 指令
            foreach (var addCmd in AddCommands)
            {
                if (addCmd.FrameIndex <= frameIndex)
                {
                    // 检查是否在此帧之前被移除
                    bool isRemoved = false;
                    foreach (var removeCmd in RemoveCommands)
                    {
                        if (removeCmd.UniqueName == addCmd.UniqueName &&
                            removeCmd.FrameIndex <= frameIndex &&
                            removeCmd.FrameIndex > addCmd.FrameIndex)
                        {
                            isRemoved = true;
                            break;
                        }
                    }

                    if (!isRemoved && UseAnimations.TryGetValue(addCmd.UniqueName, out var aniPath))
                    {
                        activeLayers[addCmd.UniqueName] = new AlsActiveLayer
                        {
                            UniqueName = addCmd.UniqueName,
                            AniPath = aniPath,
                            LayerIndex = addCmd.LayerIndex,
                            StartFrame = addCmd.FrameIndex
                        };
                    }
                }
            }

            // 处理 create draw only object 指令
            foreach (var drawCmd in DrawObjectCommands)
            {
                if (drawCmd.FrameIndex <= frameIndex)
                {
                    if (UseAnimations.TryGetValue(drawCmd.UniqueName, out var aniPath))
                    {
                        if (!activeLayers.ContainsKey(drawCmd.UniqueName))
                        {
                            activeLayers[drawCmd.UniqueName] = new AlsActiveLayer
                            {
                                UniqueName = drawCmd.UniqueName,
                                AniPath = aniPath,
                                LayerIndex = 0, // draw object 默认层号为0
                                StartFrame = drawCmd.FrameIndex
                            };
                        }
                    }
                }
            }

            var result = new List<AlsActiveLayer>(activeLayers.Values);
            result.Sort((a, b) => a.LayerIndex.CompareTo(b.LayerIndex));
            return result;
        }
    }

    /// <summary>
    /// ALS添加指令 (none effect add)
    /// </summary>
    public class AlsAddCommand
    {
        /// <summary>
        /// 父动画的帧号
        /// </summary>
        public int FrameIndex { get; set; }

        /// <summary>
        /// 层号
        /// </summary>
        public int LayerIndex { get; set; }

        /// <summary>
        /// 动画唯一名称
        /// </summary>
        public string UniqueName { get; set; }
    }

    /// <summary>
    /// ALS创建绘制对象指令 (create draw only object)
    /// </summary>
    public class AlsDrawObjectCommand
    {
        /// <summary>
        /// 父动画的帧号
        /// </summary>
        public int FrameIndex { get; set; }

        /// <summary>
        /// 动画唯一名称
        /// </summary>
        public string UniqueName { get; set; }
    }

    /// <summary>
    /// ALS移除指令
    /// </summary>
    public class AlsRemoveCommand
    {
        /// <summary>
        /// 父动画的帧号
        /// </summary>
        public int FrameIndex { get; set; }

        /// <summary>
        /// 层号（无意义）
        /// </summary>
        public int LayerIndex { get; set; }

        /// <summary>
        /// 动画唯一名称
        /// </summary>
        public string UniqueName { get; set; }
    }

    /// <summary>
    /// 活跃的动画层
    /// </summary>
    public class AlsActiveLayer
    {
        /// <summary>
        /// 动画唯一名称
        /// </summary>
        public string UniqueName { get; set; }

        /// <summary>
        /// 动画文件路径
        /// </summary>
        public string AniPath { get; set; }

        /// <summary>
        /// 层号
        /// </summary>
        public int LayerIndex { get; set; }

        /// <summary>
        /// 开始帧
        /// </summary>
        public int StartFrame { get; set; }
    }
}
