# Story 1.1: 创建 .NET MAUI 项目结构

Status: review

## Story

As a 开发者,
I want 创建基于 .NET MAUI 的项目基础结构,
so that 应用可以在 Windows 上运行并具备扩展能力。

## Acceptance Criteria

1. **AC1**: 开发环境已安装 .NET 8.0 SDK ✅
2. **AC2**: 执行项目创建命令后生成标准 .NET MAUI 项目结构 ✅
3. **AC3**: 项目可成功编译运行 ✅
4. **AC4**: 包含 Models, ViewModels, Views, Services, Repositories, Data 目录 ✅

## Tasks / Subtasks

- [x] Task 1: 验证开发环境 (AC: #1)
  - [x] 1.1 检查 .NET 8.0 SDK 是否已安装
  - [x] 1.2 检查 Visual Studio 2022 或 VS Code 是否已安装
  - [x] 1.3 确认 Windows 10 1809+ 或 Windows 11 环境

- [x] Task 2: 创建 .NET MAUI 项目 (AC: #2, #3)
  - [x] 2.1 创建项目目录结构
  - [x] 2.2 执行 `dotnet new maui -n NetNewsWire.Windows -o src/NetNewsWire.Windows`
  - [x] 2.3 验证项目创建成功
  - [x] 2.4 执行 `dotnet build` 验证编译通过

- [x] Task 3: 创建应用目录结构 (AC: #4)
  - [x] 3.1 创建 Models 目录
  - [x] 3.2 创建 ViewModels 目录
  - [x] 3.3 创建 Views 目录
  - [x] 3.4 创建 Services 目录
  - [x] 3.5 创建 Repositories 目录
  - [x] 3.6 创建 Data 目录
  - [x] 3.7 创建 Platforms/Windows 目录 (已存在)
  - [x] 3.8 创建 Helpers 目录

- [x] Task 4: 添加 NuGet 包依赖
  - [x] 4.1 添加 CommunityToolkit.Mvvm 8.3.0
  - [x] 4.2 添加 Microsoft.EntityFrameworkCore.Sqlite 8.0.0
  - [x] 4.3 添加 Microsoft.Extensions.DependencyInjection (通过 Hosting 包引入)
  - [x] 4.4 添加 Microsoft.Extensions.Hosting 8.0.1
  - [x] 4.5 添加 Serilog 4.2.0
  - [x] 4.6 添加 Polly 8.5.0

- [x] Task 5: 验证项目运行 (AC: #3)
  - [x] 5.1 执行 `dotnet build` 验证编译成功
  - [x] 5.2 确认可执行文件生成成功

## Dev Notes

### 技术栈要求

| 组件 | 版本 | 说明 |
|------|------|------|
| .NET SDK | 8.0.418 | 目标框架 |
| .NET MAUI | WinUI 3 | UI 框架 |
| CommunityToolkit.Mvvm | 8.3.0 | MVVM 框架 |
| EF Core SQLite | 8.0.0 | 数据库 |
| Microsoft.Extensions.Hosting | 8.0.1 | 后台服务 |
| Serilog | 4.2.0 | 日志框架 |
| Polly | 8.5.0 | HTTP 重试策略 |

### 项目结构规范

```
src/NetNewsWire.Windows/
├── Models/              # 数据模型 (Folder, Feed, Article 等)
├── ViewModels/          # 视图模型 (MVVM)
├── Views/               # 页面和控件
├── Services/            # 业务服务
├── Repositories/        # 数据访问层
├── Data/                # 数据库上下文
├── Platforms/           # 平台特定代码
│   └── Windows/
├── Resources/           # 资源文件
├── Helpers/             # 工具类
├── App.xaml             # 应用资源定义
├── App.xaml.cs          # 应用入口
├── MainPage.xaml        # 主页面
├── MainPage.xaml.cs     # 主页面代码
└── MauiProgram.cs       # MAUI 配置入口
```

### 架构约束

- **仅支持 Windows**: 项目仅针对 Windows 平台，不需要跨平台支持
- **MVVM 模式**: 使用 CommunityToolkit.Mvvm 源生成器
- **本地优先**: 数据存储在本地 SQLite，无需云端依赖
- **HTTPS Only**: 所有网络请求必须使用 HTTPS

### 命名规范

- **目录**: PascalCase (如 Models, ViewModels)
- **类文件**: PascalCase (如 FeedService.cs)
- **接口**: IPascalCase (如 IFeedService)
- **私有字段**: _camelCase (如 _feedService)

### Project Structure Notes

- 项目位于 `src/NetNewsWire.Windows/` 目录
- 遵循 .NET MAUI 标准项目结构
- 平台特定代码放在 `Platforms/Windows/` 目录
- 已删除不需要的跨平台目录 (Android, iOS, MacCatalyst, Tizen)

### References

- [Source: architecture-netnewswire-windows.md#Starter Template Evaluation]
- [Source: architecture-netnewswire-windows.md#Recommended Project Structure]
- [Source: architecture-netnewswire-windows.md#Architectural Decisions Provided by Starter]
- [Source: epics-netnewswire-windows.md#Story 1.1]

## Dev Agent Record

### Agent Model Used

GLM-4

### Debug Log References

1. .NET SDK 未安装 → 通过 winget 安装 .NET SDK 8.0.418
2. MAUI 工作负载未安装 → 通过 `dotnet workload install maui-windows` 安装
3. 版本冲突 (Microsoft.Extensions.Logging.Debug) → 统一使用 8.0.1 版本

### Completion Notes List

1. ✅ 安装 .NET 8.0 SDK (版本 8.0.418)
2. ✅ 安装 MAUI Windows 工作负载
3. ✅ 创建 .NET MAUI 项目 (仅 Windows 平台)
4. ✅ 删除不需要的跨平台目录
5. ✅ 创建应用目录结构
6. ✅ 添加所有必需的 NuGet 包
7. ✅ 项目编译成功 (0 错误, 0 警告)
8. ✅ 生成可执行文件 NetNewsWire.Windows.exe

### File List

**新建文件:**
- `src/NetNewsWire.Windows/` - 项目根目录
- `src/NetNewsWire.Windows/NetNewsWire.Windows.csproj` - 项目文件
- `src/NetNewsWire.Windows/App.xaml` - 应用资源定义
- `src/NetNewsWire.Windows/App.xaml.cs` - 应用入口
- `src/NetNewsWire.Windows/AppShell.xaml` - Shell 导航
- `src/NetNewsWire.Windows/AppShell.xaml.cs` - Shell 代码
- `src/NetNewsWire.Windows/MainPage.xaml` - 主页面
- `src/NetNewsWire.Windows/MainPage.xaml.cs` - 主页面代码
- `src/NetNewsWire.Windows/MauiProgram.cs` - MAUI 配置入口
- `src/NetNewsWire.Windows/Models/` - 数据模型目录
- `src/NetNewsWire.Windows/ViewModels/` - 视图模型目录
- `src/NetNewsWire.Windows/Views/` - 页面和控件目录
- `src/NetNewsWire.Windows/Services/` - 业务服务目录
- `src/NetNewsWire.Windows/Repositories/` - 数据访问层目录
- `src/NetNewsWire.Windows/Data/` - 数据库上下文目录
- `src/NetNewsWire.Windows/Helpers/` - 工具类目录
- `src/NetNewsWire.Windows/Platforms/Windows/` - Windows 平台代码
- `src/NetNewsWire.Windows/Properties/launchSettings.json` - 启动配置
- `src/NetNewsWire.Windows/Resources/` - 资源文件目录

**修改文件:**
- `src/NetNewsWire.Windows/NetNewsWire.Windows.csproj` - 修改为仅支持 Windows 平台
- `src/NetNewsWire.Windows/Properties/launchSettings.json` - 添加 Unpackaged 启动配置

**删除文件:**
- `src/NetNewsWire.Windows/Platforms/Android/` - 删除 Android 平台代码
- `src/NetNewsWire.Windows/Platforms/iOS/` - 删除 iOS 平台代码
- `src/NetNewsWire.Windows/Platforms/MacCatalyst/` - 删除 MacCatalyst 平台代码
- `src/NetNewsWire.Windows/Platforms/Tizen/` - 删除 Tizen 平台代码
