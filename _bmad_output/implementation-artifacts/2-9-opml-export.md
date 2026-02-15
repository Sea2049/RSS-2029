# Story 2.9: OPML 导出

Status: ready-for-dev

## Story

As a 用户,
I want 导出订阅列表为 OPML 文件,
so that 我可以备份订阅或迁移到其他阅读器。

## Acceptance Criteria

1. **AC1**: 菜单中有"导出 OPML"选项
2. **AC2**: 显示文件保存对话框
3. **AC3**: 导出包含所有订阅源和文件夹结构
4. **AC4**: 导出完成后显示成功提示

## Tasks / Subtasks

- [x] Task 1: 添加导出菜单项 (AC: #1)
  - [x] 1.1 在工具栏添加"导出 OPML"按钮
- [x] Task 2: 实现文件保存 (AC: #2)
  - [x] 2.1 使用 FileSaver 保存 OPML 文件
- [x] Task 3: 实现导出逻辑 (AC: #3, #4)
  - [x] 3.1 调用 FeedService.ExportOpmlAsync
  - [x] 3.2 显示导出结果
- [x] Task 4: 验证实现
  - [x] 4.1 编译项目验证无错误

## Dev Notes

OPML 导出功能已在 FeedService.ExportOpmlAsync 中实现。

## Dev Agent Record

### Agent Model Used

GLM-4

### Completion Notes List

1. ✅ 在 MainPage.xaml 工具栏添加"导出 OPML"按钮
2. ✅ 在 MainPage.xaml.cs 添加导出事件处理
3. ✅ 使用 FileSaver 保存 OPML 文件
4. ✅ 调用 FeedService.ExportOpmlAsync 导出
5. ✅ 项目编译成功

### File List

**修改文件:**
- `src/NetNewsWire.Windows/MainPage.xaml`
- `src/NetNewsWire.Windows/MainPage.xaml.cs`
