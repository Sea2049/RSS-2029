# Story 2.6: 编辑订阅源

Status: ready-for-dev

## Story

As a 用户,
I want 编辑订阅源的名称和分类,
so that 我可以更好地组织我的订阅。

## Acceptance Criteria

1. **AC1**: 右键菜单包含"编辑"选项
2. **AC2**: 显示编辑对话框
3. **AC3**: 可修改订阅源名称
4. **AC4**: 可修改所属文件夹
5. **AC5**: 保存后列表自动更新

## Tasks / Subtasks

- [x] Task 1: 添加编辑菜单项 (AC: #1)
  - [x] 1.1 在 MainPage.xaml 右键菜单添加"编辑"选项
- [x] Task 2: 创建编辑对话框 (AC: #2, #3, #4)
  - [x] 2.1 创建 EditFeedDialog.xaml
  - [x] 2.2 创建 EditFeedViewModel.cs
- [x] Task 3: 实现编辑逻辑 (AC: #5)
  - [x] 3.1 在 MainPage 添加编辑事件处理
  - [x] 3.2 调用 FeedService.UpdateFeedAsync
- [x] Task 4: 验证实现
  - [x] 4.1 编译项目验证无错误

## Dev Notes

编辑功能已在 Story 2.5 中实现了右键菜单框架，只需添加编辑菜单项和对话框即可。

## Dev Agent Record

### Agent Model Used

GLM-4

### Completion Notes List

1. ✅ 在 MainPage.xaml 右键菜单添加"编辑"选项
2. ✅ 创建 EditFeedDialog.xaml 对话框
3. ✅ 创建 EditFeedViewModel.cs
4. ✅ 更新 MainPage.xaml.cs 添加编辑事件处理
5. ✅ 项目编译成功

### File List

**新建文件:**
- `src/NetNewsWire.Windows/Views/Dialogs/EditFeedDialog.xaml`
- `src/NetNewsWire.Windows/Views/Dialogs/EditFeedDialog.xaml.cs`
- `src/NetNewsWire.Windows/ViewModels/EditFeedViewModel.cs`

**修改文件:**
- `src/NetNewsWire.Windows/MainPage.xaml`
- `src/NetNewsWire.Windows/MainPage.xaml.cs`
- `src/NetNewsWire.Windows/Helpers/ServiceCollectionExtensions.cs`
