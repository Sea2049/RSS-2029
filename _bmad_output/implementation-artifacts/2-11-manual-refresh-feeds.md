# Story 2.11: 手动刷新订阅源

Status: review

## Story

As a 用户,
I want 手动刷新订阅源获取最新文章,
so that 我可以及时获取最新内容。

## Acceptance Criteria

1. **AC1**: 工具栏有"刷新全部"按钮 ✅
2. **AC2**: 右键菜单有"刷新"选项 ✅
3. **AC3**: 刷新时显示加载状态 ✅
4. **AC4**: 刷新完成后更新文章列表 ✅
5. **AC5**: 显示刷新结果提示 ✅

## Tasks / Subtasks

- [x] Task 1: 添加刷新全部按钮 (AC: #1)
  - [x] 1.1 在 MainPage.xaml 工具栏添加"刷新全部"按钮
- [x] Task 2: 添加单个刷新菜单项 (AC: #2)
  - [x] 2.1 在右键菜单添加"刷新"选项
- [x] Task 3: 实现刷新逻辑 (AC: #3, #4, #5)
  - [x] 3.1 调用 FeedService.RefreshFeedAsync
  - [x] 3.2 调用 FeedService.RefreshAllFeedsAsync
  - [x] 3.3 显示刷新结果
- [x] Task 4: 验证实现
  - [x] 4.1 编译项目验证无错误

## Dev Notes

刷新功能已在之前的故事中实现：
- OnRefreshAllClicked: 刷新所有订阅源
- OnRefreshFeedClicked: 刷新单个订阅源

## Dev Agent Record

### Agent Model Used

GLM-4

### Completion Notes List

1. ✅ 工具栏"刷新全部"按钮已实现
2. ✅ 右键菜单"刷新"选项已实现
3. ✅ FeedService.RefreshFeedAsync 已实现
4. ✅ FeedService.RefreshAllFeedsAsync 已实现
5. ✅ 刷新结果提示已实现
6. ✅ 项目编译成功

### File List

**已实现文件:**
- `src/NetNewsWire.Windows/MainPage.xaml` - 刷新全部按钮
- `src/NetNewsWire.Windows/MainPage.xaml.cs` - 刷新事件处理
- `src/NetNewsWire.Windows/Services/FeedService.cs` - 刷新业务逻辑
