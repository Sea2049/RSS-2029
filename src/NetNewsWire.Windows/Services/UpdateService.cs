using System.Net.Http;
using System.Reflection;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using NetNewsWire.Windows.Models.Parsing;
using NetNewsWire.Windows.Services.Interfaces;

namespace NetNewsWire.Windows.Services;

/// <summary>
/// 应用更新服务实现
/// 基于 GitHub Releases 实现自动检查和安装更新功能
/// </summary>
public class UpdateService : IUpdateService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<UpdateService> _logger;
    private DateTime? _lastCheckTime;

    /// <summary>
    /// GitHub 仓库 API 地址
    /// 格式：https://api.github.com/repos/{owner}/{repo}/releases/latest
    /// </summary>
    private const string GitHubRepoApiUrl = "https://api.github.com/repos/Ranchero-Software/NetNewsWire/releases/latest";

    /// <summary>
    /// 是否启用自动检查更新
    /// </summary>
    public bool AutoCheckEnabled { get; set; } = true;

    /// <summary>
    /// 上次检查更新时间
    /// </summary>
    public DateTime? LastCheckTime => _lastCheckTime;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="httpClient">HTTP 客户端</param>
    /// <param name="logger">日志记录器</param>
    public UpdateService(
        HttpClient httpClient,
        ILogger<UpdateService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    /// <summary>
    /// 检查更新
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>更新检查结果</returns>
    public async Task<Result<UpdateInfo?>> CheckForUpdateAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("检查应用更新");
            _lastCheckTime = DateTime.UtcNow;

            var currentVersion = GetCurrentVersion();
            _logger.LogInformation("当前版本: {Version}", currentVersion);

            // 尝试从 GitHub API 获取最新版本信息
            var latestRelease = await GetLatestReleaseAsync(cancellationToken);
            
            if (latestRelease == null)
            {
                _logger.LogWarning("无法获取最新版本信息");
                return Result<UpdateInfo?>.Success(null);
            }

            // 解析版本号
            if (!Version.TryParse(latestRelease.TagName?.TrimStart('v'), out var latestVersion))
            {
                _logger.LogWarning("无法解析版本号: {TagName}", latestRelease.TagName);
                return Result<UpdateInfo?>.Success(null);
            }

            _logger.LogInformation("最新版本: {Version}", latestVersion);

            // 比较版本
            if (latestVersion <= currentVersion)
            {
                _logger.LogInformation("已是最新版本");
                return Result<UpdateInfo?>.Success(null);
            }

            // 查找下载链接（优先选择 .msix 或 .zip 文件）
            var asset = latestRelease.Assets?.FirstOrDefault(a => 
                a.Name?.EndsWith(".msix", StringComparison.OrdinalIgnoreCase) == true ||
                a.Name?.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) == true);

            if (asset == null)
            {
                _logger.LogWarning("未找到可用的更新包");
                return Result<UpdateInfo?>.Success(null);
            }

            var updateInfo = new UpdateInfo
            {
                Version = latestVersion,
                DownloadUrl = asset.BrowserDownloadUrl ?? string.Empty,
                ReleaseNotes = latestRelease.Body,
                ReleaseDate = asset.CreatedAt,
                FileSize = asset.Size,
                IsMandatory = false
            };

            _logger.LogInformation("发现新版本: {Version}", latestVersion);
            return Result<UpdateInfo?>.Success(updateInfo);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "网络请求失败，无法检查更新");
            return Result<UpdateInfo?>.Failure($"网络请求失败: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "检查更新失败");
            return Result<UpdateInfo?>.Failure($"检查更新失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 从 GitHub API 获取最新发布版本
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>GitHub 发布信息</returns>
    private async Task<GitHubRelease?> GetLatestReleaseAsync(CancellationToken cancellationToken)
    {
        try
        {
            // 添加 GitHub API 所需的 User-Agent 头
            using var request = new HttpRequestMessage(HttpMethod.Get, GitHubRepoApiUrl);
            request.Headers.UserAgent.ParseAdd("NetNewsWire-Windows/1.0");
            request.Headers.Accept.ParseAdd("application/vnd.github.v3+json");

            using var response = await _httpClient.SendAsync(request, cancellationToken);
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("GitHub API 请求失败: {StatusCode}", response.StatusCode);
                return null;
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var release = JsonSerializer.Deserialize<GitHubRelease>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return release;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取 GitHub 发布信息失败");
            return null;
        }
    }

    /// <summary>
    /// 下载更新包
    /// </summary>
    /// <param name="updateInfo">更新信息</param>
    /// <param name="progress">进度回调</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>下载结果</returns>
    public async Task<Result<string>> DownloadUpdateAsync(UpdateInfo updateInfo, IProgress<int>? progress = null, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("下载更新包: {Version}", updateInfo.Version);

            // 确定下载目录
            var downloadDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "NetNewsWire",
                "Updates");
            
            if (!Directory.Exists(downloadDir))
            {
                Directory.CreateDirectory(downloadDir);
            }

            // 确定文件名
            var fileName = Path.GetFileName(new Uri(updateInfo.DownloadUrl).LocalPath);
            if (string.IsNullOrEmpty(fileName))
            {
                fileName = $"netnewswire-{updateInfo.Version}.zip";
            }

            var downloadPath = Path.Combine(downloadDir, fileName);

            // 如果文件已存在且大小匹配，直接返回
            if (File.Exists(downloadPath))
            {
                var fileInfo = new FileInfo(downloadPath);
                if (fileInfo.Length == updateInfo.FileSize)
                {
                    _logger.LogInformation("更新包已存在: {Path}", downloadPath);
                    return Result<string>.Success(downloadPath);
                }
            }

            // 下载文件
            using var response = await _httpClient.GetAsync(updateInfo.DownloadUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            response.EnsureSuccessStatusCode();

            var totalBytes = response.Content.Headers.ContentLength ?? updateInfo.FileSize;
            var downloadedBytes = 0L;

            await using var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken);
            await using var fileStream = File.Create(downloadPath);

            var buffer = new byte[8192];
            int bytesRead;

            while ((bytesRead = await contentStream.ReadAsync(buffer, cancellationToken)) > 0)
            {
                await fileStream.WriteAsync(buffer.AsMemory(0, bytesRead), cancellationToken);
                downloadedBytes += bytesRead;

                if (totalBytes > 0)
                {
                    var progressPercent = (int)((downloadedBytes * 100) / totalBytes);
                    progress?.Report(progressPercent);
                }
            }

            _logger.LogInformation("更新包下载完成: {Path}", downloadPath);
            return Result<string>.Success(downloadPath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "下载更新包失败");
            return Result<string>.Failure($"下载失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 安装更新
    /// </summary>
    /// <param name="updateFilePath">更新文件路径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>安装结果</returns>
    public async Task<Result<bool>> InstallUpdateAsync(string updateFilePath, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("安装更新: {Path}", updateFilePath);

            if (!File.Exists(updateFilePath))
            {
                return Result<bool>.Failure("更新文件不存在");
            }

            // 根据文件类型选择安装方式
            if (updateFilePath.EndsWith(".msix", StringComparison.OrdinalIgnoreCase))
            {
                // 使用 Windows 应用安装程序
                var processStartInfo = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = $"-Command \"Add-AppxPackage -Path '{updateFilePath}'\"",
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = System.Diagnostics.Process.Start(processStartInfo);
                if (process != null)
                {
                    await process.WaitForExitAsync(cancellationToken);
                    
                    if (process.ExitCode == 0)
                    {
                        _logger.LogInformation("更新安装成功");
                        return Result<bool>.Success(true);
                    }
                    else
                    {
                        _logger.LogWarning("更新安装失败，退出码: {ExitCode}", process.ExitCode);
                        return Result<bool>.Failure($"安装失败，退出码: {process.ExitCode}");
                    }
                }
            }
            else if (updateFilePath.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
            {
                // 解压 ZIP 文件并运行安装程序
                var extractDir = Path.Combine(Path.GetDirectoryName(updateFilePath)!, "extracted");
                
                if (Directory.Exists(extractDir))
                {
                    Directory.Delete(extractDir, true);
                }
                
                System.IO.Compression.ZipFile.ExtractToDirectory(updateFilePath, extractDir);

                // 查找安装程序
                var installer = Directory.GetFiles(extractDir, "*.exe", SearchOption.TopDirectoryOnly)
                    .FirstOrDefault(f => f.Contains("setup", StringComparison.OrdinalIgnoreCase) || 
                                         f.Contains("install", StringComparison.OrdinalIgnoreCase));

                if (installer != null)
                {
                    var processStartInfo = new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = installer,
                        UseShellExecute = true
                    };

                    System.Diagnostics.Process.Start(processStartInfo);
                    return Result<bool>.Success(true);
                }
                else
                {
                    return Result<bool>.Failure("未找到安装程序");
                }
            }

            return Result<bool>.Failure("不支持的更新包格式");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "安装更新失败");
            return Result<bool>.Failure($"安装失败: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// 获取当前版本
    /// </summary>
    /// <returns>当前版本号</returns>
    public Version GetCurrentVersion()
    {
        var assembly = Assembly.GetExecutingAssembly();
        var assemblyName = assembly.GetName();
        return assemblyName.Version ?? new Version(1, 0, 0, 0);
    }
}

/// <summary>
/// GitHub 发布信息模型
/// </summary>
internal class GitHubRelease
{
    /// <summary>
    /// 标签名称（版本号）
    /// </summary>
    public string? TagName { get; set; }

    /// <summary>
    /// 发布名称
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 发布说明
    /// </summary>
    public string? Body { get; set; }

    /// <summary>
    /// 是否为预发布
    /// </summary>
    public bool Prerelease { get; set; }

    /// <summary>
    /// 发布时间
    /// </summary>
    public DateTime PublishedAt { get; set; }

    /// <summary>
    /// 资产列表
    /// </summary>
    public List<GitHubAsset>? Assets { get; set; }
}

/// <summary>
/// GitHub 资产模型
/// </summary>
internal class GitHubAsset
{
    /// <summary>
    /// 文件名
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 下载链接
    /// </summary>
    public string? BrowserDownloadUrl { get; set; }

    /// <summary>
    /// 文件大小
    /// </summary>
    public long Size { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
