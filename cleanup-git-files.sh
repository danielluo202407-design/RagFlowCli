#!/bin/bash
# 清理不應該上傳到 GitHub 的文件
# 使用：./cleanup-git-files.sh

echo "🧹 開始清理 Git 文件..."

files_to_delete=(
    "Program.cs.broken"
    "RagFlowCli.csproj.backup"
    "nul"
    "coverage-report.xml"
)

directories_to_delete=(
    ".ruff_cache"
    "bin"
    "obj"
    "publish"
    "TestResults"
    "RagFlowCli.Benchmarks/bin"
    "RagFlowCli.Benchmarks/obj"
    "RagFlowCli.Tests/bin"
    "RagFlowCli.Tests/obj"
    "RagFlowCli.IntegrationTests/bin"
    "RagFlowCli.IntegrationTests/obj"
)

# 刪除文件
echo -e "\n📄 檢查臨時文件..."
for file in "${files_to_delete[@]}"; do
    if [ -f "$file" ]; then
        rm -f "$file"
        echo "  ✓ 已刪除：$file"
    else
        echo "  - 不存在：$file"
    fi
done

# 刪除目錄
echo -e "\n📁 檢查編譯產物..."
for dir in "${directories_to_delete[@]}"; do
    if [ -d "$dir" ]; then
        rm -rf "$dir"
        echo "  ✓ 已刪除：$dir"
    else
        echo "  - 不存在：$dir"
    fi
done

# 清理 Git 緩存（可選）
echo -e "\n🗑️  從 Git 緩存中移除已刪除的文件..."
if git rev-parse --git-dir > /dev/null 2>&1; then
    git add -A
    echo "  ✓ Git 索引已更新"
else
    echo "  ⚠ 不在 Git 倉庫中，跳過"
fi

echo -e "\n✅ 清理完成！"
echo -e "\n📋 下一步操作:"
echo "  1. 檢查 git status 確認變更"
echo "  2. 提交 .gitignore 更新"
echo "  3. (可選) 執行 git rm --cached 移除已跟踪的文件"
