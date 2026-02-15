# NetNewsWire Windows - 代码目录

本文档详细列出项目中的所有代码文件及其功能说明。

---

## 项目结构

```
e:\trae\TRAE\
├── src/
│   ├── NetNewsWire.Windows/              # 主应用程序项目
│   │   ├── Converters/                   # 值转换器
│   │   ├── Data/                         # 数据库上下文
│   │   ├── Helpers/                      # 辅助类
│   │   ├── Models/                       # 数据模型
│   │   │   ├── Entities/                 # 数据库实体
│   │   │   └── Parsing/                  # RSS解析模型
│   │   ├── Platform/                     # Windows平台特定代码
│   │   ├── Platforms/                    # MAUI平台配置
│   │   ├── Repositories/                 # 数据访问层
│   │   │   └── Interfaces/               # 仓储接口
│   │   ├── Services/                     # 业务服务层
│   │   │   └── Interfaces/               # 服务接口
│   │   ├── ViewModels/                   # 视图模型
│   │   ├── Views/                        # 视图页面
│   │   │   └── Dialogs/                  # 对话框
│   │   ├── Resources/                    # 应用资源
│   │   │   ├── AppIcon/                  # 应用图标
│   │   │   ├── Fonts/                    # 字体文件
│   │   │   ├── Images/                   # 图片资源
│   │   │   ├── Raw/                      # 原始资源
│   │   │   └── Splash/                   # 启动画面
│   │   ├── Properties/                   # 项目属性
│   │   ├── *.xaml                        # XAML页面
│   │   ├── *.xaml.cs                     # 代码后置
│   │   ├── *.cs                          # C#代码文件
│   │   └── appsettings.json              # 应用配置
│   └── NetNewsWire.Windows.Tests/        # 单元测试项目
│       ├── Integration/                  # 集成测试
│       └── Services/                     # 服务测试
├── FRAMEWORK.md                          # 框架文档
├── CODE_DIRECTORY.md                     # 代码目录 (本文档)
├── README.md                             # 项目说明
├── CHANGELOG.md                          # 变更日志
└── .gitignore                            # Git忽略规则
```

---

## 主项目文件 (NetNewsWire.Windows)

### 根目录文件

| 文件 | 说明 |
|------|------|
| `NetNewsWire.Windows.csproj` | 项目文件，定义依赖和构建设置 |
| `App.xaml` | 应用级资源定义 |
| `App.xaml.cs` | 应用启动类，处理生命周期事件 |
| `AppShell.xaml` | 应用外壳布局 |
| `AppShell.xaml.cs` | 外壳逻辑，导航配置 |
| `MainPage.xaml` | 主页面布局 |
| `MainPage.xaml.cs` | 主页面逻辑，三栏式阅读器 |
| `ArticleFullScreenPage.xaml` | 全屏阅读页面 |
| `ArticleFullScreenPage.xaml.cs` | 全屏阅读逻辑 |
| `MauiProgram.cs` | MAUI应用入口，依赖注入配置 |
| `appsettings.json` | 应用配置文件 |

---

### Converters/ 值转换器

| 文件 | 说明 |
|------|------|
| `GreaterThanZeroConverter.cs` | 大于零转换器，用于显示逻辑 |
| `HtmlToTextConverter.cs` | HTML转纯文本转换器 |
| `InvertedBoolConverter.cs` | 布尔值反转转换器 |
| `ReadStateColorConverter.cs` | 阅读状态颜色转换器 |
| `StepColorConverter.cs` | 步骤颜色转换器 |
| `StringToBoolConverter.cs` | 字符串转布尔转换器 |

---

### Data/ 数据库上下文

| 文件 | 说明 |
|------|------|
| `AppDbContext.cs` | EF Core数据库上下文，定义实体关系 |

---

### Helpers/ 辅助类

| 文件 | 说明 |
|------|------|
| `SerilogConfiguration.cs` | Serilog日志配置 |
| `ServiceCollectionExtensions.cs` | 依赖注入服务注册扩展 |

---

### Models/ 数据模型

#### Models/Entities/ 数据库实体

| 文件 | 说明 |
|------|------|
| `BaseEntity.cs` | 实体基类，包含Id和时间戳 |
| `Feed.cs` | 订阅源实体 |
| `Article.cs` | 文章实体，支持向量嵌入 |
| `Folder.cs` | 文件夹实体 |
| `Memory.cs` | 记忆实体，用于智能搜索 |

#### Models/Parsing/ RSS解析模型

| 文件 | 说明 |
|------|------|
| `ParsedFeed.cs` | 解析后的订阅源数据 |
| `ParsedArticle.cs` | 解析后的文章数据 |
| `Result.cs` | 操作结果封装 |

#### Models/ 根目录

| 文件 | 说明 |
|------|------|
| `AppSettings.cs` | 应用设置模型 |

---

### Platform/ Windows平台特定代码

| 文件 | 说明 |
|------|------|
| `WindowsStartupService.cs` | Windows启动服务 |
| `WindowsTrayService.cs` | Windows系统托盘服务 |

---

### Platforms/ MAUI平台配置

| 文件 | 说明 |
|------|------|
| `Windows/App.xaml` | Windows平台应用定义 |
| `Windows/App.xaml.cs` | Windows平台应用逻辑 |

---

### Repositories/ 数据访问层

#### Repositories/Interfaces/ 仓储接口

| 文件 | 说明 |
|------|------|
| `IFeedRepository.cs` | 订阅源仓储接口 |
| `IArticleRepository.cs` | 文章仓储接口 |
| `IFolderRepository.cs` | 文件夹仓储接口 |
| `IMemoryRepository.cs` | 记忆仓储接口 |

#### Repositories/ 实现

| 文件 | 说明 |
|------|------|
| `FeedRepository.cs` | 订阅源数据访问 |
| `ArticleRepository.cs` | 文章数据访问 |
| `FolderRepository.cs` | 文件夹数据访问 |
| `MemoryRepository.cs` | 记忆数据访问 |

---

### Services/ 业务服务层

#### Services/Interfaces/ 服务接口

| 文件 | 说明 |
|------|------|
| `IArticleService.cs` | 文章服务接口 |
| `IBackgroundRefreshService.cs` | 后台刷新服务接口 |
| `IDataManagementService.cs` | 数据管理服务接口 |
| `IFeedService.cs` | 订阅源服务接口 |
| `IFilterService.cs` | 筛选服务接口 |
| `IFirstLaunchService.cs` | 首次启动服务接口 |
| `IFolderService.cs` | 文件夹服务接口 |
| `IImageCacheService.cs` | 图片缓存服务接口 |
| `IMemSearchClient.cs` | MemSearch客户端接口 |
| `IMemoryService.cs` | 记忆服务接口 |
| `INotificationService.cs` | 通知服务接口 |
| `IRssParser.cs` | RSS解析器接口 |
| `ISampleService.cs` | 示例服务接口 |
| `ISearchService.cs` | 搜索服务接口 |
| `ISettingsService.cs` | 设置服务接口 |
| `IShareService.cs` | 分享服务接口 |
| `IShortcutService.cs` | 快捷键服务接口 |
| `IThemeService.cs` | 主题服务接口 |
| `ITranslationService.cs` | 翻译服务接口 |
| `ITrayService.cs` | 托盘服务接口 |
| `IUpdateService.cs` | 更新服务接口 |

#### Services/ 实现

| 文件 | 说明 |
|------|------|
| `ArticleService.cs` | 文章业务逻辑 |
| `BackgroundRefreshService.cs` | 后台自动刷新 |
| `DataManagementService.cs` | 数据导入导出 |
| `FeedService.cs` | 订阅源业务逻辑 |
| `FilterService.cs` | 文章筛选 |
| `FirstLaunchService.cs` | 首次启动引导 |
| `FolderService.cs` | 文件夹业务逻辑 |
| `ImageCacheService.cs` | 图片缓存管理 |
| `MemSearchClient.cs` | MemSearch API客户端 |
| `MemoryService.cs` | 智能记忆系统 |
| `NotificationService.cs` | 系统通知 |
| `RssParser.cs` | RSS/Atom解析器 |
| `SampleService.cs` | 示例数据 |
| `SearchService.cs` | 本地搜索 |
| `SettingsService.cs` | 应用设置 |
| `ShareService.cs` | 内容分享 |
| `ShortcutService.cs` | 快捷键管理 |
| `ThemeService.cs` | 主题切换 |
| `TranslationService.cs` | 翻译功能 |
| `TrayService.cs` | 系统托盘 |
| `UpdateService.cs` | 自动更新 |

---

### ViewModels/ 视图模型

| 文件 | 说明 |
|------|------|
| `AddFeedViewModel.cs` | 添加订阅源对话框VM |
| `AddFolderViewModel.cs` | 添加文件夹对话框VM |
| `EditFeedViewModel.cs` | 编辑订阅源对话框VM |
| `SearchViewModel.cs` | 搜索页面VM |
| `SettingsViewModel.cs` | 设置页面VM |
| `SmartSearchViewModel.cs` | 智能搜索页面VM |
| `WelcomeViewModel.cs` | 欢迎页面VM |

---

### Views/ 视图页面

#### Views/ 根目录

| 文件 | 说明 |
|------|------|
| `SearchPage.xaml` | 搜索页面 |
| `SearchPage.xaml.cs` | 搜索页面逻辑 |
| `SettingsPage.xaml` | 设置页面 |
| `SettingsPage.xaml.cs` | 设置页面逻辑 |
| `SmartSearchPage.xaml` | 智能搜索页面 |
| `SmartSearchPage.xaml.cs` | 智能搜索逻辑 |
| `WelcomePage.xaml` | 欢迎页面 |
| `WelcomePage.xaml.cs` | 欢迎页面逻辑 |
| `ShortcutsPage.xaml` | 快捷键页面 |
| `ShortcutsPage.xaml.cs` | 快捷键页面逻辑 |

#### Views/Dialogs/ 对话框

| 文件 | 说明 |
|------|------|
| `AddFeedDialog.xaml` | 添加订阅源对话框 |
| `AddFeedDialog.xaml.cs` | 添加订阅源逻辑 |
| `AddFolderDialog.xaml` | 添加文件夹对话框 |
| `AddFolderDialog.xaml.cs` | 添加文件夹逻辑 |
| `EditFeedDialog.xaml` | 编辑订阅源对话框 |
| `EditFeedDialog.xaml.cs` | 编辑订阅源逻辑 |

---

### Resources/ 应用资源

#### Resources/AppIcon/ 应用图标
- `appicon.svg` - 应用图标
- `appiconfg.svg` - 图标前景

#### Resources/Fonts/ 字体
- `OpenSans-Regular.ttf` - 常规字体
- `OpenSans-Semibold.ttf` - 半粗字体

#### Resources/Images/ 图片
- `dotnet_bot.png` - .NET机器人图标
- 其他应用图片资源

#### Resources/Raw/ 原始资源
- 原始数据文件

#### Resources/Splash/ 启动画面
- `splash.svg` - 启动画面

---

### Properties/ 项目属性

| 文件 | 说明 |
|------|------|
| `launchSettings.json` | 调试启动配置 |

---

## 测试项目文件 (NetNewsWire.Windows.Tests)

### 项目文件

| 文件 | 说明 |
|------|------|
| `NetNewsWire.Windows.Tests.csproj` | 测试项目文件 |

### Integration/ 集成测试

| 文件 | 说明 |
|------|------|
| `IntegrationTests.cs` | 集成测试 |

### Services/ 服务测试

| 文件 | 说明 |
|------|------|
| `FeedServiceTests.cs` | FeedService单元测试 |

---

## 文档文件

| 文件 | 说明 |
|------|------|
| `FRAMEWORK.md` | 框架架构文档 |
| `CODE_DIRECTORY.md` | 代码目录文档 |
| `README.md` | 项目说明文档 |
| `CHANGELOG.md` | 变更日志 |
| `.gitignore` | Git忽略规则 |

---

## 文件统计

| 类别 | 数量 |
|------|------|
| C# 代码文件 (.cs) | ~80+ |
| XAML 文件 (.xaml) | ~15+ |
| 配置文件 | ~5 |
| 文档文件 | ~4 |

---

## 更新记录

| 日期 | 版本 | 更新内容 |
|------|------|----------|
| 2026-02-15 | V0.100 | 初始版本，创建代码目录文档 |
