#!/usr/bin/env pwsh
# 清理不應該上傳到 GitHub 的文件
# 使用：./cleanup-git-files.ps1

Write-Host "🧹 開始清理 Git 文件..." -ForegroundColor Cyan

$filesToDelete = @(
    "Program.cs.broken",
    "RagFlowCli.csproj.backup",
    "nul",
    "coverage-report.xml"
)

$directoriesToDelete = @(
    ".ruff_cache",
    "bin",
    "obj",
    "publish",
    "TestResults",
    "RagFlowCli.Benchmarks/bin",
    "RagFlowCli.Benchmarks/obj",
    "RagFlowCli.Tests/bin",
    "RagFlowCli.Tests/obj",
    "RagFlowCli.IntegrationTests/bin",
    "RagFlowCli.IntegrationTests/obj"
)

# 刪除文件
Write-Host "`n📄 檢查臨時文件..." -ForegroundColor Yellow
foreach ($file in $filesToDelete) {
    if (Test-Path $file) {
        Remove-Item $file -Force -Verbose
        Write-Host "  ✓ 已刪除：$file" -ForegroundColor Green
    } else {
        Write-Host "  - 不存在：$file" -ForegroundColor Gray
    }
}

# 刪除目錄
Write-Host "`n📁 檢查編譯產物..." -ForegroundColor Yellow
foreach ($dir in $directoriesToDelete) {
    if (Test-Path $dir) {
        Remove-Item $dir -Recurse -Force -Verbose
        Write-Host "  ✓ 已刪除：$dir" -ForegroundColor Green
    } else {
        Write-Host "  - 不存在：$dir" -ForegroundColor Gray
    }
}

# 清理 Git 緩存（可選）
Write-Host "`n🗑️  從 Git 緩存中移除已刪除的文件..." -ForegroundColor Yellow
$gitDir = git rev-parse --git-dir 2>$null
if ($gitDir) {
    git add -A
    Write-Host "  ✓ Git 索引已更新" -ForegroundColor Green
} else {
    Write-Host "  ⚠ 不在 Git 倉庫中，跳過" -ForegroundColor Gray
}

Write-Host "`n✅ 清理完成！" -ForegroundColor Green
Write-Host "`n📋 下一步操作:" -ForegroundColor Cyan
Write-Host "  1. 檢查 git status 確認變更"
Write-Host "  2. 提交 .gitignore 更新"
Write-Host "  3. (可選) 執行 git rm --cached 移除已跟踪的文件"
