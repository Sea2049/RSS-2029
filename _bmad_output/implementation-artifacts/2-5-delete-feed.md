# Story 2.5: 删除订阅源

Status: review

## Story

As a 用户,
I want 删除不需要的订阅源,
so that 我的订阅列表保持整洁。

## Acceptance Criteria

1. **AC1**: 右键点击订阅源显示上下文菜单 ✅
2. **AC2**: 上下文菜单包含"删除"选项 ✅
3. **AC3**: 点击删除显示确认对话框 ✅
4. **AC4**: 确认后删除订阅源及其所有文章 ✅
5. **AC5**: 订阅列表自动更新 ✅

## Tasks / Subtasks

- [x] Task 1: 创建 FeedListItemView (AC: #1, #2)
  - [x] 1.1 更新 MainPage.xaml 添加列表项模板
  - [x] 1.2 设计订阅源列表项模板
  - [x] 1.3 添加右键菜单

- [x] Task 2: 创建删除确认对话框 (AC: #3)
  - [x] 2.1 使用 DisplayAlert 实现确认对话框
  - [x] 2.2 设计确认对话框内容
  - [x] 2.3 添加确认/取消按钮

- [x] Task 3: 实现删除逻辑 (AC: #4, #5)
  - [x] 3.1 在 MainPage 添加删除命令
  - [x] 3.2 调用 FeedService.DeleteFeedAsync
  - [x] 3.3 刷新订阅源列表

- [x] Task 4: 验证实现 (AC: #5)
  - [x] 4.1 编译项目验证无错误
  - [x] 4.2 测试删除流程

## Dev Notes

### 右键菜单实现

MAUI 中使用 FlyoutBase.ContextFlyout 实现右键菜单：

```xml
<Grid>
    <FlyoutBase.ContextFlyout>
        <MenuFlyout>
            <MenuFlyoutItem Text="刷新" Clicked="OnRefreshFeedClicked" />
            <MenuFlyoutItem Text="标记全部已读" Clicked="OnMarkAllReadClicked" />
            <MenuFlyoutSeparator />
            <MenuFlyoutItem Text="删除" Clicked="OnDeleteFeedClicked" />
        </MenuFlyout>
    </FlyoutBase.ContextFlyout>
    <!-- 列表项内容 -->
</Grid>
```

### 确认对话框

使用 DisplayAlert 实现确认对话框：

```csharp
private async void OnDeleteFeedClicked(object? sender, EventArgs e)
{
    if (sender is MenuFlyoutItem item && item.CommandParameter is Feed feed)
    {
        var confirm = await DisplayAlert(
            "确认删除",
            $"确定要删除订阅源 \"{feed.Title}\" 吗？\n\n此操作将同时删除该订阅源下的所有文章，且无法恢复。",
            "删除",
            "取消");

        if (confirm)
        {
            await _feedService.DeleteFeedAsync(feed.Id);
            Feeds.Remove(feed);
        }
    }
}
```

### 项目结构更新

```
src/NetNewsWire.Windows/
├── Converters/
│   ├── GreaterThanZeroConverter.cs
│   └── StringToBoolConverter.cs
├── Views/
│   ├── MainPage.xaml
│   └── MainPage.xaml.cs
└── ViewModels/
    └── ...
```

### 架构约束

- **MVVM 模式**: 使用 CommunityToolkit.Mvvm
- **异步操作**: 使用 async/await
- **用户体验**: 确认对话框防止误删

### 命名规范

- **View**: XxxView (如 FeedListItemView)
- **Command**: XxxCommand (如 DeleteCommand)

### References

- [Source: architecture-netnewswire-windows.md#UI Layer]
- [Source: epics-netnewswire-windows.md#Story 2.5]

## Dev Agent Record

### Agent Model Used

GLM-4

### Debug Log References

无编译错误，所有功能一次性实现成功。

### Completion Notes List

1. ✅ 更新 MainPage.xaml
   - 添加订阅源列表项模板 (FeedItemTemplate)
   - 添加右键菜单 (MenuFlyout)
   - 添加未读计数徽章
   - 添加错误指示器
2. ✅ 创建 GreaterThanZeroConverter.cs 转换器
3. ✅ 创建 StringToBoolConverter.cs 转换器
4. ✅ 更新 MainPage.xaml.cs
   - 添加订阅源集合 (ObservableCollection<Feed>)
   - 添加 LoadFeedsAsync 加载方法
   - 添加 OnFeedSelectionChanged 选择事件
   - 添加 OnRefreshFeedClicked 刷新菜单项事件
   - 添加 OnMarkAllReadClicked 标记已读菜单项事件
   - 添加 OnDeleteFeedClicked 删除菜单项事件
   - 使用 DisplayAlert 实现确认对话框
5. ✅ 项目编译成功 (0 错误, 0 警告)

### File List

**新建文件:**
- `src/NetNewsWire.Windows/Converters/GreaterThanZeroConverter.cs` - 大于零转换器
- `src/NetNewsWire.Windows/Converters/StringToBoolConverter.cs` - 字符串转布尔值转换器

**修改文件:**
- `src/NetNewsWire.Windows/MainPage.xaml` - 添加列表项模板和右键菜单
- `src/NetNewsWire.Windows/MainPage.xaml.cs` - 添加删除和刷新逻辑

**功能统计:**
- 右键菜单项: 4 个 (刷新、标记全部已读、分隔符、删除)
- 转换器: 2 个
- 事件处理: 5 个
