# RagFlow CLI 安装脚本
# 用途：将 RagFlowCli.exe 添加到系统 PATH
# 
# 使用方法:
#   .\.opencode\skills\ragflow-cli\install.ps1
#
# 或从任何位置运行:
#   powershell -ExecutionPolicy Bypass -File "E:\Daniel\DanielProjects\RagFlowCli\.opencode\skills\ragflow-cli\install.ps1"

Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "RagFlow CLI 安装工具" -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""

# 配置变量 - 从脚本位置自动推导
$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$ProjectRoot = Resolve-Path "$ScriptDir\..\..\.."
$PublishDir = "$ProjectRoot\publish\win-x64"
$InstallDir = "C:\Tools\RagFlow"
$ExeName = "RagFlowCli.exe"
$SourcePath = Join-Path $PublishDir $ExeName

Write-Host "项目根目录：$ProjectRoot" -ForegroundColor Yellow
Write-Host "源文件：$SourcePath" -ForegroundColor Yellow
Write-Host "安装目录：$InstallDir" -ForegroundColor Yellow
Write-Host ""

# 步骤 1: 检查源文件是否存在
Write-Host "[1/5] 检查源文件..." -ForegroundColor Cyan
if (-not (Test-Path $SourcePath)) {
    Write-Host "错误：未找到 RagFlowCli.exe" -ForegroundColor Red
    Write-Host "请先运行：dotnet publish -c Release -r win-x64 --self-contained" -ForegroundColor Yellow
    Read-Host "按 Enter 退出"
    exit 1
}
Write-Host "✓ 源文件存在" -ForegroundColor Green
Write-Host ""

# 步骤 2: 创建安装目录
Write-Host "[2/5] 创建安装目录..." -ForegroundColor Cyan
try {
    if (-not (Test-Path $InstallDir)) {
        New-Item -ItemType Directory -Path $InstallDir -Force | Out-Null
        Write-Host "✓ 已创建目录：$InstallDir" -ForegroundColor Green
    } else {
        Write-Host "✓ 目录已存在：$InstallDir" -ForegroundColor Green
    }
} catch {
    Write-Host "错误：无法创建目录 - $_" -ForegroundColor Red
    Write-Host "提示：请以管理员身份运行此脚本" -ForegroundColor Yellow
    Read-Host "按 Enter 退出"
    exit 1
}
Write-Host ""

# 步骤 3: 复制可执行文件
Write-Host "[3/5] 复制可执行文件..." -ForegroundColor Cyan
try {
    Copy-Item -Path $SourcePath -Destination (Join-Path $InstallDir $ExeName) -Force
    Write-Host "✓ 文件已复制" -ForegroundColor Green
} catch {
    Write-Host "错误：无法复制文件 - $_" -ForegroundColor Red
    Read-Host "按 Enter 退出"
    exit 1
}
Write-Host ""

# 步骤 4: 添加到 PATH 环境变量
Write-Host "[4/5] 添加到 PATH 环境变量..." -ForegroundColor Cyan
try {
    # 检查是否已在 PATH 中
    $userPath = [Environment]::GetEnvironmentVariable("Path", "User")
    $machinePath = [Environment]::GetEnvironmentVariable("Path", "Machine")
    
    if ($userPath -like "*$InstallDir*" -or $machinePath -like "*$InstallDir*") {
        Write-Host "✓ 目录已在 PATH 中" -ForegroundColor Green
    } else {
        # 添加到用户 PATH
        $newPath = "$userPath;$InstallDir"
        [Environment]::SetEnvironmentVariable("Path", $newPath, "User")
        Write-Host "✓ 已添加到用户 PATH" -ForegroundColor Green
        Write-Host "  新 PATH: $InstallDir" -ForegroundColor Gray
    }
} catch {
    Write-Host "错误：无法修改 PATH - $_" -ForegroundColor Red
    Write-Host "提示：请以管理员身份运行此脚本" -ForegroundColor Yellow
    Read-Host "按 Enter 退出"
    exit 1
}
Write-Host ""

# 步骤 5: 验证安装
Write-Host "[5/5] 验证安装..." -ForegroundColor Cyan
Write-Host "注意：当前 PowerShell 会话需要刷新 PATH 才能使用" -ForegroundColor Yellow
Write-Host ""

# 刷新当前会话的 PATH
$env:Path = [System.Environment]::GetEnvironmentVariable("Path","Machine") + ";" + [System.Environment]::GetEnvironmentVariable("Path","User")

Write-Host "尝试运行：RagFlowCli --help" -ForegroundColor Cyan
try {
    $result = & "$InstallDir\$ExeName" --help 2>&1
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✓ 安装成功！RagFlow CLI 已就绪" -ForegroundColor Green
        Write-Host ""
        Write-Host "=====================================" -ForegroundColor Green
        Write-Host "安装完成！" -ForegroundColor Green
        Write-Host "=====================================" -ForegroundColor Green
        Write-Host ""
        Write-Host "下一步:" -ForegroundColor Cyan
        Write-Host "1. 配置 API Key (二选一):" -ForegroundColor White
        Write-Host "   - 环境变量：`$env:RAGFLOW_API_KEY='your-api-key'" -ForegroundColor Gray
        Write-Host "   - 配置文件：创建 config.json 文件" -ForegroundColor Gray
        Write-Host ""
        Write-Host "2. 测试命令:" -ForegroundColor White
        Write-Host "   RagFlowCli dataset list" -ForegroundColor Gray
        Write-Host ""
        Write-Host "3. 查看帮助:" -ForegroundColor White
        Write-Host "   RagFlowCli --help" -ForegroundColor Gray
        Write-Host ""
    } else {
        Write-Host "⚠ 验证失败，但文件已安装" -ForegroundColor Yellow
        Write-Host "  请尝试手动运行：$InstallDir\$ExeName --help" -ForegroundColor Gray
    }
} catch {
    Write-Host "⚠ 验证时出错：$_" -ForegroundColor Yellow
    Write-Host "  请检查安装是否成功" -ForegroundColor Gray
}

Write-Host ""
Read-Host "按 Enter 退出"
