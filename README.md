# NetNewsWire Windows

[![Version](https://img.shields.io/badge/version-V0.100-blue.svg)](https://github.com/Sea2049/RSS-win/releases/tag/V0.100)
[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4.svg)](https://dotnet.microsoft.com/)
[![MAUI](https://img.shields.io/badge/MAUI-8.0-512BD4.svg)](https://dotnet.microsoft.com/apps/maui)
[![Platform](https://img.shields.io/badge/platform-Windows-0078D4.svg)](https://www.microsoft.com/windows)

一款基于 .NET MAUI 开发的 Windows 平台 RSS 阅读器，具有智能记忆系统、语义搜索和 AI 辅助功能。

![NetNewsWire Windows](Resources/Splash/splash.svg)

---

## 功能特性

### 核心功能

- 📰 **RSS/Atom 订阅管理** - 支持添加、编辑、删除订阅源
- 📂 **文件夹分组** - 将订阅源组织到文件夹中
- 📖 **文章阅读** - 支持离线阅读，保存阅读进度
- ⭐ **收藏功能** - 收藏重要文章
- 🔍 **全文搜索** - 快速搜索文章标题和内容
- 🌙 **深色模式** - 支持浅色/深色主题切换

### 智能功能

- 🧠 **智能记忆系统** - 基于 MemSearch 的向量嵌入和语义搜索
- 🤖 **AI 摘要** - 自动生成文章摘要
- 🏷️ **智能标签** - 自动提取文章关键词
- 💡 **相似文章推荐** - 基于语义相似度推荐相关文章

### 系统功能

- 🔄 **自动刷新** - 后台定时刷新订阅源
- 🔔 **通知提醒** - 新文章推送通知
- 💾 **数据导入/导出** - 支持 OPML 格式
- 🌐 **翻译功能** - 集成翻译服务
- 📤 **分享功能** - 分享文章到系统
- ⌨️ **快捷键支持** - 丰富的键盘快捷键

---

## 技术栈

| 技术 | 版本 | 用途 |
|------|------|------|
| .NET MAUI | 8.0 | 跨平台 UI 框架 |
| Windows App SDK | 10.0.19041.0 | Windows 原生应用 |
| Entity Framework Core | 8.0 | ORM 和数据访问 |
| SQLite | 8.0 | 本地数据库 |
| Serilog | 4.2.0 | 结构化日志 |
| CommunityToolkit.Mvvm | 8.3.0 | MVVM 框架 |
| Polly | 8.5.0 | 弹性 HTTP 请求 |

---

## 系统要求

- **操作系统**: Windows 10 版本 1809 (Build 17763) 或更高版本
- **运行时**: .NET 8.0 Desktop Runtime
- **架构**: x64

---

## 安装说明

### 方法一：直接运行

1. 下载最新版本的发布包
2. 解压到任意目录
3. 运行 `NetNewsWire.Windows.exe`

### 方法二：从源码构建

```bash
# 克隆仓库
git clone https://github.com/Sea2049/RSS-win.git
cd RSS-win

# 还原依赖
dotnet restore src/NetNewsWire.Windows/NetNewsWire.Windows.csproj

# 构建项目
dotnet build src/NetNewsWire.Windows/NetNewsWire.Windows.csproj -c Release

# 运行应用
dotnet run --project src/NetNewsWire.Windows/NetNewsWire.Windows.csproj
```

---

## 使用指南

### 首次启动

1. 启动应用后，会显示欢迎页面
2. 可以选择导入 OPML 文件或添加示例订阅源
3. 完成设置后进入主界面

### 添加订阅源

1. 点击左侧工具栏的 "+" 按钮
2. 输入 RSS 订阅地址
3. 选择所属文件夹（可选）
4. 点击确认添加

### 阅读文章

1. 在左侧订阅列表选择订阅源
2. 在中间文章列表选择文章
3. 在右侧阅读区域查看内容
4. 支持全屏阅读模式

### 智能搜索

1. 点击顶部搜索框
2. 输入关键词进行全文搜索
3. 或切换到"智能搜索"标签使用语义搜索

---

## 项目结构

```
src/
├── NetNewsWire.Windows/          # 主应用程序
│   ├── Converters/               # 值转换器
│   ├── Data/                     # 数据库上下文
│   ├── Helpers/                  # 辅助类
│   ├── Models/                   # 数据模型
│   ├── Platform/                 # Windows 平台代码
│   ├── Repositories/             # 数据访问层
│   ├── Services/                 # 业务服务层
│   ├── ViewModels/               # 视图模型
│   ├── Views/                    # 视图页面
│   └── Resources/                # 应用资源
└── NetNewsWire.Windows.Tests/    # 单元测试
```

---

## 文档

- [FRAMEWORK.md](FRAMEWORK.md) - 框架架构文档
- [CODE_DIRECTORY.md](CODE_DIRECTORY.md) - 代码目录说明
- [CHANGELOG.md](CHANGELOG.md) - 变更日志

---

## 开发计划

### V0.100 (当前版本)
- ✅ 基础 RSS 订阅功能
- ✅ 文章阅读和收藏
- ✅ 文件夹管理
- ✅ 全文搜索
- ✅ 深色模式

### 未来版本
- 🔄 跨设备同步
- 🔄 更多 AI 功能
- 🔄 插件系统
- 🔄 移动端支持

---

## 贡献指南

欢迎提交 Issue 和 Pull Request！

1. Fork 本仓库
2. 创建功能分支 (`git checkout -b feature/AmazingFeature`)
3. 提交更改 (`git commit -m 'Add some AmazingFeature'`)
4. 推送到分支 (`git push origin feature/AmazingFeature`)
5. 打开 Pull Request

---

## 许可证

本项目采用 MIT 许可证 - 详见 [LICENSE](LICENSE) 文件

---

## 致谢

- [NetNewsWire](https://github.com/Ranchero-Software/NetNewsWire) - macOS/iOS 版本的 NetNewsWire 提供的灵感
- [.NET MAUI](https://dotnet.microsoft.com/apps/maui) - 跨平台 UI 框架
- [Community Toolkit](https://github.com/CommunityToolkit/dotnet) - MVVM 和社区组件

---

## 联系方式

- GitHub: [Sea2049/RSS-win](https://github.com/Sea2049/RSS-win)
- Issues: [提交问题](https://github.com/Sea2049/RSS-win/issues)

---

<p align="center">Made with ❤️ using .NET MAUI</p>
