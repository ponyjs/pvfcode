# `.obj` 文件悬浮预览（多层动画叠加）

本项目已支持在"文件资源管理器/文件树（TreeList）"中**鼠标悬浮预览 `.obj`**（被动对象脚本）。预览面板会解析 `.obj` 中引用的多个 `.ani`，并**叠加显示**所有动画层。

---

## 使用方式

1. 打开 PVF（确保 `PvfGroup.FileList` 已加载）。
2. 加载 `ImagePack2`（否则 `.ani`/`.obj` 的贴图会提示未加载）。
3. 在文件树中将鼠标悬浮在 `.obj` 文件上：
   - 会弹出预览浮窗（Placement=Bottom）。
   - 顶部显示对象名与文件路径。
   - 动画区域自动叠加显示所有引用的 `.ani`。
   - 底部可展开查看所有动画文件列表。

---

## 动画叠加规则

`.obj` 中的多个 `.ani` 会按以下规则叠加显示：

| 标签 | 作用 | 叠加层级 |
|------|------|----------|
| `[basic motion]` | 基础动画 | 底层（最先绘制） |
| `[etc motion]` | 附加动画 | 叠加层（在基础动画之上） |
| `[add object effect]` | 对象特效 | 叠加层（在基础动画之上） |
| `[string data]` 中的 `.ani` | 数据引用的动画 | 自动分配（第一个作为基础，其余作为叠加） |

### 示例 1：基础动画 + 附加动画

```text
[basic motion]
    `Animation/stone_niddle_normal.ani`

[etc motion]
    `Animation/stone_niddle_ldodge.ani`
[/etc motion]
```

结果：`stone_niddle_normal.ani` 作为底层，`stone_niddle_ldodge.ani` 叠加在其上方。

### 示例 2：基础动画 + 对象特效

```text
[basic motion]
    `Ani/BantuIceBreath1.ani`

[add object effect]
    1
    `Ani/BantuIceBreath2.ani`    100
[/add object effect]
```

结果：`BantuIceBreath1.ani` 作为底层，`BantuIceBreath2.ani` 叠加在其上方。

### 示例 3：string data 中的动画

```text
[string data]
`Animation/GranFlorisLeftWallU1.ani`
`Animation/GranFlorisLeftWallO1.ani`
[/string data]
```

结果：第一个 `.ani` 作为基础动画，后续的作为叠加层。

---

## 帧同步与循环

- **帧数**：取所有动画中最长的帧数作为总帧数
- **循环**：较短的动画会循环播放以匹配最长动画
- **延迟**：优先使用基础动画的帧延迟，若无基础动画则使用叠加层的延迟

---

## `%d` 占位符与 `[int data]` 的作用

某些 `.ani` 内引用的 `img` 路径带有 C 风格占位符，例如：

```text
[string data]
`Animation/GranFlorisLeftWallU1.ani`
`Animation/GranFlorisLeftWallO1.ani`
`Tile/LeftWall.til`
[/string data]

[int data]
0 5 0 5 0 19
[/int data]
```

`Map/PathGate/GranFlorisBush%d%d.img` 中的 `%d` 需要用 `[int data]` 来替换。

实现约定：

- **按顺序将 `[int data]` 以 2 个一组绑定到 `[string data]` 的每个条目**：
  - 第 0 条 string → (int0, int1)
  - 第 1 条 string → (int2, int3)
  - 第 2 条 string → (int4, int5)
- 真正替换发生在贴图加载阶段：把 `ImgFullPath` 中的 `%d` / `%02d` 等按顺序替换为这些整数

---

## UI 界面说明

预览界面包含以下元素：

- **头部区域**：蓝色 OBJ 图标 + 对象名称 + 文件路径
- **动画预览区**：自动计算尺寸，居中显示叠加后的动画
- **帧信息**：右下角显示当前帧/总帧数，如有叠加层会显示 `(+N层)`
- **动画文件列表**：可展开查看所有引用的 `.ani` 路径

---

## 相关代码位置

- `.obj` 预览 ViewModel：`PvfCode/ViewModels/Preview/FilePreviewData_Obj.cs`
  - 解析 `.obj` 文本，区分基础动画和叠加层
  - 构建合成帧列表 `ObjCompositeFrame`
  - 自动播放叠加动画
- `.ani` 预览 ViewModel：`PvfCode/ViewModels/Preview/FilePreviewData_Ani.cs`
  - 新增可选参数 `imgPathFormatArgs`，传递给 `AniFileGroup`
- `.ani` 贴图绑定（含 `%d` 替换）：`PvfCode/ViewModels/DocumentFolder/PreviewControls/Ani/AniPreviewGroup.cs`
  - `ApplyImgPathFormatArgs()` 负责替换 `%d` / `%02d` 等占位符
- 预览模板与选择器：
  - `PvfCode/Styles/PreviewItemStyle.xaml`：`ObjPreviewTemplate` 直接渲染叠加动画
  - `PvfCode/ViewModels/Preview/PvfFilePreviewContentTemplateSelector.cs`：新增 `ObjPreview`
  - `PvfCode/ViewModels/TreeFolder/PvfTreeFileBase.cs`：`PvfFileType.obj` 返回 `FilePreviewData_Obj`

---

## 常见问题

- **预览窗口空白/无贴图**
  - 先确认 ImagePack2 已加载
  - 确认 `.ani` 路径确实存在于 PVF 文件表中
  - 若 `.ani` 内含 `%d` 占位符，确认 `.obj` 的 `[int data]` 提供了足够的整数参数

- **动画不播放/只显示第一帧**
  - 检查是否正确加载了 ImagePack2
  - 确认 `.ani` 文件包含有效的帧数据

- **叠加层位置不对**
  - 各 `.ani` 文件的坐标系是独立的，预览会自动计算边界并居中显示
