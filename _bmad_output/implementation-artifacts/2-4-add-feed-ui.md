# Story 2.4: 添加订阅源 UI

Status: review

## Story

As a 用户,
I want 通过 UI 添加新的 RSS 订阅源,
so that 我可以订阅感兴趣的内容源。

## Acceptance Criteria

1. **AC1**: 点击"添加订阅"按钮显示添加订阅对话框 ✅
2. **AC2**: 可输入订阅源 URL ✅
3. **AC3**: 自动获取订阅源标题 ✅
4. **AC4**: 验证 URL 格式有效性 ✅
5. **AC5**: 显示添加成功/失败提示 ✅
6. **AC6**: 支持选择文件夹分类 ✅

## Tasks / Subtasks

- [x] Task 1: 创建 AddFeedViewModel (AC: #2, #3, #4)
  - [x] 1.1 创建 ViewModels/AddFeedViewModel.cs
  - [x] 1.2 实现 FeedUrl 属性绑定
  - [x] 1.3 实现 Title 属性绑定
  - [x] 1.4 实现 IsLoading 状态
  - [x] 1.5 实现 AddCommand 命令
  - [x] 1.6 实现 CancelCommand 命令
  - [x] 1.7 实现 URL 验证逻辑

- [x] Task 2: 创建添加订阅对话框 XAML (AC: #1, #2, #6)
  - [x] 2.1 创建 Views/Dialogs/AddFeedDialog.xaml
  - [x] 2.2 设计对话框布局
  - [x] 2.3 添加 URL 输入框
  - [x] 2.4 添加标题输入框
  - [x] 2.5 添加文件夹选择下拉框
  - [x] 2.6 添加确定/取消按钮

- [x] Task 3: 实现自动获取标题功能 (AC: #3)
  - [x] 3.1 URL 变化时自动验证
  - [x] 3.2 调用 RssParser 获取标题
  - [x] 3.3 显示加载状态

- [x] Task 4: 集成到主界面 (AC: #1, #5)
  - [x] 4.1 在主界面添加"添加订阅"按钮
  - [x] 4.2 实现对话框显示逻辑
  - [x] 4.3 实现成功/失败提示

- [x] Task 5: 注册 ViewModel (AC: #1)
  - [x] 5.1 更新 ServiceCollectionExtensions
  - [x] 5.2 注册 AddFeedViewModel

- [x] Task 6: 验证实现 (AC: #5)
  - [x] 6.1 编译项目验证无错误
  - [x] 6.2 测试添加订阅流程

## Dev Notes

### AddFeedViewModel 设计

```csharp
public partial class AddFeedViewModel : ObservableObject
{
    [ObservableProperty]
    private string _feedUrl = string.Empty;

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private Folder? _selectedFolder;

    public ObservableCollection<Folder> Folders { get; }

    [RelayCommand]
    private async Task AddAsync() { ... }

    [RelayCommand]
    private void Cancel() { ... }

    partial void OnFeedUrlChanged(string value) { ... }
}
```

### XAML 对话框设计

```xml
<ContentPage x:Class="NetNewsWire.Windows.Views.Dialogs.AddFeedDialog"
             Title="添加订阅源">
    <StackLayout Padding="20">
        <Label Text="订阅源 URL:" />
        <Entry Text="{Binding FeedUrl}" 
               Placeholder="https://example.com/feed.xml" />
        
        <Label Text="标题:" />
        <Entry Text="{Binding Title}" />
        
        <Label Text="文件夹:" />
        <Picker ItemsSource="{Binding Folders}"
                SelectedItem="{Binding SelectedFolder}" />
        
        <ActivityIndicator IsRunning="{Binding IsLoading}" />
        
        <StackLayout Orientation="Horizontal">
            <Button Text="添加" Command="{Binding AddCommand}" />
            <Button Text="取消" Command="{Binding CancelCommand}" />
        </StackLayout>
    </StackLayout>
</ContentPage>
```

### URL 验证逻辑

```csharp
partial void OnFeedUrlChanged(string value)
{
    // 清除之前的错误
    UrlValidationMessage = string.Empty;

    // 验证 URL 格式
    if (!Uri.TryCreate(value, UriKind.Absolute, out var uri))
    {
        UrlValidationMessage = "请输入有效的 URL";
        return;
    }

    // 检查协议
    if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
    {
        UrlValidationMessage = "URL 必须以 http:// 或 https:// 开头";
        return;
    }

    // 自动获取标题
    _ = FetchTitleAsync(value);
}
```

### 项目结构更新

```
src/NetNewsWire.Windows/
├── Views/
│   ├── Dialogs/
│   │   ├── AddFeedDialog.xaml
│   │   └── AddFeedDialog.xaml.cs
│   ├── MainPage.xaml
│   └── MainPage.xaml.cs
├── ViewModels/
│   └── AddFeedViewModel.cs
├── Converters/
│   └── InvertedBoolConverter.cs
└── Helpers/
    └── ServiceCollectionExtensions.cs
```

### 架构约束

- **MVVM 模式**: 使用 CommunityToolkit.Mvvm
- **数据绑定**: 双向绑定用户输入
- **异步操作**: 使用 async/await
- **用户体验**: 显示加载状态

### 命名规范

- **ViewModel**: XxxViewModel (如 AddFeedViewModel)
- **View**: XxxDialog (如 AddFeedDialog)
- **Command**: XxxCommand (如 AddCommand)

### References

- [Source: architecture-netnewswire-windows.md#UI Layer]
- [Source: epics-netnewswire-windows.md#Story 2.4]

## Dev Agent Record

### Agent Model Used

GLM-4

### Debug Log References

修复了多个编译错误：
1. XAML 中中文引号导致解析错误，改为普通空格
2. 缺少 ObservableCollection 命名空间引用
3. Entry 控件不支持 AutoCorrect 属性，已移除
4. InitializeAsync 方法缺少 await，改为返回 Task.CompletedTask

### Completion Notes List

1. ✅ 创建 Views/Dialogs 目录
2. ✅ 创建 AddFeedDialog.xaml 对话框布局
3. ✅ 创建 AddFeedDialog.xaml.cs 代码隐藏文件
4. ✅ 创建 ViewModels 目录
5. ✅ 创建 AddFeedViewModel.cs
   - FeedUrl 属性绑定
   - Title 属性绑定
   - IsLoading 状态
   - AddCommand 命令
   - CancelCommand 命令
   - URL 验证逻辑
   - 自动获取标题功能
6. ✅ 创建 Converters 目录
7. ✅ 创建 InvertedBoolConverter.cs 转换器
8. ✅ 更新 MainPage.xaml 添加工具栏和布局
9. ✅ 更新 MainPage.xaml.cs 添加按钮事件处理
10. ✅ 更新 ServiceCollectionExtensions.cs 注册 ViewModel
11. ✅ 项目编译成功 (0 错误, 0 警告)

### File List

**新建文件:**
- `src/NetNewsWire.Windows/Views/Dialogs/AddFeedDialog.xaml` - 添加订阅对话框 XAML
- `src/NetNewsWire.Windows/Views/Dialogs/AddFeedDialog.xaml.cs` - 添加订阅对话框代码隐藏
- `src/NetNewsWire.Windows/ViewModels/AddFeedViewModel.cs` - 添加订阅 ViewModel
- `src/NetNewsWire.Windows/Converters/InvertedBoolConverter.cs` - 布尔值反转转换器

**修改文件:**
- `src/NetNewsWire.Windows/MainPage.xaml` - 添加工具栏和主布局
- `src/NetNewsWire.Windows/MainPage.xaml.cs` - 添加按钮事件处理
- `src/NetNewsWire.Windows/Helpers/ServiceCollectionExtensions.cs` - 注册 ViewModel

**功能统计:**
- AddFeedViewModel: 9 个属性, 2 个命令
- AddFeedDialog: 5 个输入控件, 2 个按钮
- InvertedBoolConverter: 1 个转换器
