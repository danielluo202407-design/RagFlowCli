# RAGFlow CLI 自包含单一文件发布脚本
# 用法：./publish-self-contained.ps1

$ErrorActionPreference = "Stop"

Write-Host "🚀 开始发布 RAGFlow CLI 自包含单一文件版本..." -ForegroundColor Green
Write-Host ""
Write-Host "⚠️  注意：自包含版本包含完整 .NET 运行时，无需目标机器安装 .NET" -ForegroundColor Yellow
Write-Host "📦 文件大小：约 100MB/平台" -ForegroundColor Yellow
Write-Host ""

# 设置配置
$configuration = "Release"
$version = "2.4.0"

# 创建发布目录
$outputBase = "publish"
if (!(Test-Path $outputBase)) {
    New-Item -ItemType Directory -Path $outputBase | Out-Null
}

# 发布函数
function Publish-SelfContained {
    param(
        [string]$RuntimeIdentifier,
        [string]$OutputDir
    )
    
    Write-Host "📦 发布 $RuntimeIdentifier 自包含版本..." -ForegroundColor Cyan
    
    $outputPath = Join-Path $outputBase $OutputDir
    
    dotnet publish `
        -c $configuration `
        -r $RuntimeIdentifier `
        -o $outputPath `
        --property:PublishSingleFile=true `
        --property:SelfContained=true `
        --property:PublishTrimmed=false `
        --verbosity:quiet
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ $RuntimeIdentifier 发布成功！" -ForegroundColor Green
        
        # 显示文件大小
        $exeName = if ($RuntimeIdentifier -eq "win-x64") { "RagFlowCli.exe" } else { "RagFlowCli" }
        $exePath = Join-Path $outputPath $exeName
        if (Test-Path $exePath) {
            $size = (Get-Item $exePath).Length / 1MB
            Write-Host "   文件大小：$([math]::Round($size, 2)) MB" -ForegroundColor Gray
        }
    } else {
        Write-Host "❌ $RuntimeIdentifier 发布失败！" -ForegroundColor Red
        throw "发布失败"
    }
}

# 发布所有平台
Publish-SelfContained -RuntimeIdentifier "win-x64" -OutputDir "win-x64-self-contained"
Publish-SelfContained -RuntimeIdentifier "linux-x64" -OutputDir "linux-x64-self-contained"
Publish-SelfContained -RuntimeIdentifier "osx-x64" -OutputDir "osx-x64-self-contained"

Write-Host ""
Write-Host "🎉 所有平台发布完成！" -ForegroundColor Green
Write-Host ""
Write-Host "发布位置:" -ForegroundColor Yellow
Write-Host "  Windows: publish/win-x64-self-contained/RagFlowCli.exe (~100 MB)"
Write-Host "  Linux:   publish/linux-x64-self-contained/RagFlowCli (~100 MB)"
Write-Host "  macOS:   publish/osx-x64-self-contained/RagFlowCli (~97 MB)"
Write-Host ""
Write-Host "✨ 特点：无需安装 .NET 运行时，直接运行！" -ForegroundColor Green
