# NetNewsWire Windows 诊断脚本
# 用于分析应用程序崩溃问题

Write-Host "=== NetNewsWire Windows 诊断报告 ===" -ForegroundColor Cyan
Write-Host ""

# 1. 检查 .NET SDK 版本
Write-Host "1. .NET SDK 版本:" -ForegroundColor Yellow
dotnet --version
Write-Host ""

# 2. 检查 MAUI 工作负载
Write-Host "2. MAUI 工作负载:" -ForegroundColor Yellow
dotnet workload list
Write-Host ""

# 3. 检查 Windows App Runtime
Write-Host "3. 已安装的 Windows App Runtime:" -ForegroundColor Yellow
Get-AppxPackage *WindowsAppRuntime* | Select-Object Name, Version | Format-Table -AutoSize
Write-Host ""

# 4. 检查崩溃转储
Write-Host "4. 崩溃转储文件:" -ForegroundColor Yellow
$crashDumps = Get-ChildItem "$env:LOCALAPPDATA\CrashDumps" -Filter "NetNewsWire*.dmp" -ErrorAction SilentlyContinue
if ($crashDumps) {
    $crashDumps | Select-Object Name, LastWriteTime, Length | Format-Table -AutoSize
    Write-Host "找到 $($crashDumps.Count) 个崩溃转储文件" -ForegroundColor Red
} else {
    Write-Host "未找到崩溃转储文件" -ForegroundColor Green
}
Write-Host ""

# 5. 检查最近的应用程序错误事件
Write-Host "5. 最近的应用程序错误事件:" -ForegroundColor Yellow
$events = Get-WinEvent -LogName Application -MaxEvents 50 -ErrorAction SilentlyContinue | 
    Where-Object { $_.Message -match "NetNewsWire" }
if ($events) {
    $events | Select-Object TimeCreated, Message | Format-List
} else {
    Write-Host "未找到相关错误事件"
}
Write-Host ""

# 6. 检查应用程序文件
Write-Host "6. 应用程序文件检查:" -ForegroundColor Yellow
$exePath = "E:\trae\TRAE\src\NetNewsWire.Windows\bin\Release\net8.0-windows10.0.19041.0\win-x64\NetNewsWire.Windows.exe"
if (Test-Path $exePath) {
    $fileInfo = Get-Item $exePath
    Write-Host "可执行文件: $exePath"
    Write-Host "大小: $($fileInfo.Length / 1MB) MB"
    Write-Host "最后修改: $($fileInfo.LastWriteTime)"
    
    # 检查关键 DLL
    $dllPath = Split-Path $exePath
    $criticalDlls = @(
        "Microsoft.WinUI.dll",
        "Microsoft.Maui.dll",
        "Microsoft.WindowsAppRuntime.Bootstrap.dll"
    )
    
    Write-Host ""
    Write-Host "关键 DLL 文件:" -ForegroundColor Yellow
    foreach ($dll in $criticalDlls) {
        $dllFullPath = Join-Path $dllPath $dll
        if (Test-Path $dllFullPath) {
            $dllInfo = Get-Item $dllFullPath
            Write-Host "  [OK] $dll - $($dllInfo.Length / 1KB) KB" -ForegroundColor Green
        } else {
            Write-Host "  [缺失] $dll" -ForegroundColor Red
        }
    }
} else {
    Write-Host "可执行文件不存在: $exePath" -ForegroundColor Red
}
Write-Host ""

# 7. 建议
Write-Host "=== 诊断建议 ===" -ForegroundColor Cyan
Write-Host ""
Write-Host "如果应用程序崩溃，请尝试以下步骤:" -ForegroundColor Yellow
Write-Host "1. 使用 Visual Studio 打开项目并运行（可以获取详细调试信息）"
Write-Host "2. 检查 Windows App SDK 版本是否与项目兼容"
Write-Host "3. 清理并重新构建项目: dotnet clean && dotnet build"
Write-Host "4. 检查 XAML 文件是否有语法错误"
Write-Host ""
