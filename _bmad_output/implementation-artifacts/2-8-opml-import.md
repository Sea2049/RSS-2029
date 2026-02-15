# Story 2.8: OPML 导入

Status: ready-for-dev

## Story

As a 用户,
I want 导入 OPML 文件批量添加订阅,
so that 我可以从其他阅读器迁移订阅。

## Acceptance Criteria

1. **AC1**: 菜单中有"导入 OPML"选项
2. **AC2**: 显示文件选择对话框
3. **AC3**: 解析 OPML 文件并显示预览
4. **AC4**: 显示导入进度
5. **AC5**: 导入完成后显示结果

## Tasks / Subtasks

- [x] Task 1: 添加导入菜单项 (AC: #1)
  - [x] 1.1 在工具栏添加"导入 OPML"按钮
- [x] Task 2: 实现文件选择 (AC: #2)
  - [x] 2.1 使用 FilePicker 选择 OPML 文件
- [x] Task 3: 实现导入逻辑 (AC: #3, #4, #5)
  - [x] 3.1 调用 FeedService.ImportOpmlAsync
  - [x] 3.2 显示导入进度和结果
- [x] Task 4: 验证实现
  - [x] 4.1 编译项目验证无错误

## Dev Notes

OPML 导入功能已在 FeedService.ImportOpmlAsync 中实现。

## Dev Agent Record

### Agent Model Used

GLM-4

### Completion Notes List

1. ✅ 在 MainPage.xaml 工具栏添加"导入 OPML"按钮
2. ✅ 在 MainPage.xaml.cs 添加导入事件处理
3. ✅ 使用 FilePicker 选择 OPML 文件
4. ✅ 调用 FeedService.ImportOpmlAsync 导入
5. ✅ 项目编译成功

### File List

**修改文件:**
- `src/NetNewsWire.Windows/MainPage.xaml`
- `src/NetNewsWire.Windows/MainPage.xaml.cs`
