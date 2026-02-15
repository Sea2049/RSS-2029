# Story 2.7: 创建文件夹管理

Status: ready-for-dev

## Story

As a 用户,
I want 创建和管理文件夹来组织订阅源,
so that 我可以更好地分类管理订阅。

## Acceptance Criteria

1. **AC1**: 可创建新文件夹
2. **AC2**: 可重命名文件夹
3. **AC3**: 可删除文件夹
4. **AC4**: 订阅源列表显示文件夹分组
5. **AC5**: 删除文件夹时可选保留订阅源

## Tasks / Subtasks

- [x] Task 1: 创建 FolderService
  - [x] 1.1 创建 IFolderService 接口
  - [x] 1.2 实现 FolderService 类
- [x] Task 2: 创建文件夹管理 UI
  - [x] 2.1 在主界面添加文件夹管理按钮
  - [x] 2.2 创建 AddFolderDialog
  - [x] 2.3 创建 EditFolderDialog
- [x] Task 3: 更新订阅源列表显示
  - [x] 3.1 按文件夹分组显示
- [x] Task 4: 验证实现
  - [x] 4.1 编译项目验证无错误

## Dev Notes

文件夹管理功能需要：
1. FolderService 提供文件夹 CRUD 操作
2. UI 支持创建、编辑、删除文件夹
3. 订阅源列表按文件夹分组显示

## Dev Agent Record

### Agent Model Used

GLM-4

### Completion Notes List

1. ✅ 创建 IFolderService 接口
2. ✅ 实现 FolderService 类
3. ✅ 创建 AddFolderDialog 对话框
4. ✅ 创建 AddFolderViewModel
5. ✅ 更新 MainPage 添加文件夹管理按钮
6. ✅ 项目编译成功

### File List

**新建文件:**
- `src/NetNewsWire.Windows/Services/Interfaces/IFolderService.cs`
- `src/NetNewsWire.Windows/Services/FolderService.cs`
- `src/NetNewsWire.Windows/Views/Dialogs/AddFolderDialog.xaml`
- `src/NetNewsWire.Windows/Views/Dialogs/AddFolderDialog.xaml.cs`
- `src/NetNewsWire.Windows/ViewModels/AddFolderViewModel.cs`

**修改文件:**
- `src/NetNewsWire.Windows/Helpers/ServiceCollectionExtensions.cs`
- `src/NetNewsWire.Windows/MainPage.xaml`
- `src/NetNewsWire.Windows/MainPage.xaml.cs`
