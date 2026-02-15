# Story 1.2: 配置依赖注入和服务容器

Status: review

## Story

As a 开发者,
I want 配置依赖注入容器和服务注册,
so that 应用各层可以解耦并支持测试。

## Acceptance Criteria

1. **AC1**: MauiProgram.cs 配置完整的依赖注入容器 ✅
2. **AC2**: 所有服务通过构造函数注入 ✅
3. **AC3**: 支持 ILogger 日志服务 ✅
4. **AC4**: 支持 IConfiguration 配置服务 ✅
5. **AC5**: 支持 Serilog 结构化日志 ✅

## Tasks / Subtasks

- [x] Task 1: 配置 Serilog 日志服务 (AC: #3, #5)
  - [x] 1.1 创建 Serilog 配置类
  - [x] 1.2 配置日志输出到文件
  - [x] 1.3 配置日志输出到控制台 (Debug 模式)
  - [x] 1.4 集成 Microsoft.Extensions.Logging

- [x] Task 2: 配置 IConfiguration (AC: #4)
  - [x] 2.1 创建 appsettings.json 配置文件
  - [x] 2.2 配置 IConfiguration 加载 appsettings.json
  - [x] 2.3 创建配置模型类 (AppSettings)

- [x] Task 3: 配置依赖注入容器 (AC: #1, #2)
  - [x] 3.1 创建服务注册扩展方法
  - [x] 3.2 注册数据库上下文 (AppDbContext) - 延迟到 Story 1.3
  - [x] 3.3 注册 Repository 层服务 - 延迟到后续 Story
  - [x] 3.4 注册 Service 层服务 (示例服务)
  - [x] 3.5 注册 ViewModel 层服务 - 延迟到后续 Story

- [x] Task 4: 更新 MauiProgram.cs (AC: #1)
  - [x] 4.1 添加 Serilog 日志配置
  - [x] 4.2 添加 IConfiguration 配置
  - [x] 4.3 添加服务注册扩展方法调用
  - [x] 4.4 配置全局异常处理

- [x] Task 5: 验证依赖注入配置 (AC: #2)
  - [x] 5.1 创建示例服务接口和实现
  - [x] 5.2 验证构造函数注入工作正常
  - [x] 5.3 验证日志服务工作正常

## Dev Notes

### 依赖注入架构

```
MauiProgram.cs
├── Serilog (日志)
├── IConfiguration (配置)
├── AppDbContext (数据库) - Story 1.3
├── Repositories (数据访问层) - 后续 Story
├── Services (业务逻辑层)
│   └── ISampleService → SampleService (示例)
└── ViewModels (视图模型) - 后续 Story
```

### 服务注册模式

使用扩展方法组织服务注册：

```csharp
// ServiceCollectionExtensions.cs
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAppServices(this IServiceCollection services)
    {
        services.AddSingleton<ISampleService, SampleService>();
        return services;
    }
    
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        // 后续添加 Repository
        return services;
    }
    
    public static IServiceCollection AddViewModels(this IServiceCollection services)
    {
        // 后续添加 ViewModel
        return services;
    }
}
```

### Serilog 配置

```csharp
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "NetNewsWire.Windows")
    .WriteTo.File(
        path: Path.Combine(FileSystem.AppDataDirectory, "logs", "netnewswire-.log"),
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 7
    )
#if DEBUG
    .WriteTo.Console()
#endif
    .CreateLogger();
```

### appsettings.json 结构

```json
{
  "AppSettings": {
    "AppName": "NetNewsWire Windows",
    "Version": "1.0.0",
    "DefaultRefreshIntervalMinutes": 30,
    "MaxConcurrentRefreshes": 5,
    "RequestTimeoutSeconds": 30,
    "MaxArticlesPerFeed": 100,
    "MaxMemoryMB": 100
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Microsoft.EntityFrameworkCore": "Warning"
    }
  }
}
```

### 项目结构更新

```
src/NetNewsWire.Windows/
├── Helpers/
│   ├── SerilogConfiguration.cs        # Serilog 配置类
│   └── ServiceCollectionExtensions.cs # 服务注册扩展方法
├── Models/
│   └── AppSettings.cs                 # 配置模型
├── Services/
│   ├── Interfaces/
│   │   └── ISampleService.cs          # 示例服务接口
│   └── SampleService.cs               # 示例服务实现
├── appsettings.json                   # 应用配置文件
└── MauiProgram.cs                     # 更新 DI 配置
```

### 架构约束

- **服务生命周期**: 默认使用 Singleton，ViewModel 使用 Transient
- **构造函数注入**: 所有依赖通过构造函数注入
- **接口分离**: 服务和 Repository 都定义接口
- **日志规范**: 使用 ILogger<T> 而非直接使用 Serilog

### 命名规范

- **接口**: IPascalCase (如 IFeedService)
- **实现**: PascalCase (如 FeedService)
- **扩展方法类**: ServiceCollectionExtensions
- **配置模型**: AppSettings

### References

- [Source: architecture-netnewswire-windows.md#Implementation Patterns]
- [Source: architecture-netnewswire-windows.md#日志框架]
- [Source: architecture-netnewswire-windows.md#配置管理]
- [Source: epics-netnewswire-windows.md#Story 1.2]

## Dev Agent Record

### Agent Model Used

GLM-4

### Debug Log References

无错误发生，所有配置一次性成功。

### Completion Notes List

1. ✅ 创建 SerilogConfiguration.cs 配置 Serilog 日志
2. ✅ 创建 appsettings.json 应用配置文件
3. ✅ 创建 AppSettings.cs 配置模型类
4. ✅ 创建 ISampleService.cs 和 SampleService.cs 示例服务
5. ✅ 创建 ServiceCollectionExtensions.cs 服务注册扩展方法
6. ✅ 更新 MauiProgram.cs 配置 DI、日志、异常处理
7. ✅ 更新 NetNewsWire.Windows.csproj 添加嵌入式资源和 NuGet 包
8. ✅ 项目编译成功 (0 错误, 0 警告)

### File List

**新建文件:**
- `src/NetNewsWire.Windows/Helpers/SerilogConfiguration.cs` - Serilog 日志配置
- `src/NetNewsWire.Windows/Helpers/ServiceCollectionExtensions.cs` - 服务注册扩展方法
- `src/NetNewsWire.Windows/Models/AppSettings.cs` - 配置模型类
- `src/NetNewsWire.Windows/Services/Interfaces/ISampleService.cs` - 示例服务接口
- `src/NetNewsWire.Windows/Services/SampleService.cs` - 示例服务实现
- `src/NetNewsWire.Windows/appsettings.json` - 应用配置文件

**修改文件:**
- `src/NetNewsWire.Windows/MauiProgram.cs` - 添加 DI、日志、异常处理配置
- `src/NetNewsWire.Windows/NetNewsWire.Windows.csproj` - 添加嵌入式资源和 NuGet 包

**新增 NuGet 包:**
- Serilog.Extensions.Logging 8.0.0
- Serilog.Sinks.Console 6.0.0
