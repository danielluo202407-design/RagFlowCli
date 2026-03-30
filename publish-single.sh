#!/bin/bash
# RAGFlow CLI 单一文件发布脚本
# 用法：./publish-single.sh

set -e

echo "🚀 开始发布 RAGFlow CLI 单一文件版本..."
echo ""

# 设置配置
configuration="Release"
output_base="publish"

# 创建发布目录
mkdir -p "$output_base"

# 发布函数
publish_single_file() {
    local runtime_identifier=$1
    local output_dir=$2
    
    echo "📦 发布 $runtime_identifier 版本..."
    
    local output_path="$output_base/$output_dir"
    
    dotnet publish \
        -c "$configuration" \
        -r "$runtime_identifier" \
        -o "$output_path" \
        --property:PublishSingleFile=true \
        --property:SelfContained=false \
        --property:PublishTrimmed=false \
        --verbosity:quiet
    
    if [ $? -eq 0 ]; then
        echo "✅ $runtime_identifier 发布成功！"
        
        # 显示文件大小
        local exe_name="RagFlowCli"
        local exe_path="$output_path/$exe_name"
        if [ -f "$exe_path" ]; then
            local size=$(du -h "$exe_path" | cut -f1)
            echo "   文件大小：$size"
        fi
    else
        echo "❌ $runtime_identifier 发布失败！"
        exit 1
    fi
}

# 发布所有平台
publish_single_file "win-x64" "win-x64-single"
publish_single_file "linux-x64" "linux-x64-single"
publish_single_file "osx-x64" "osx-x64-single"

echo ""
echo "🎉 所有平台发布完成！"
echo ""
echo "发布位置:"
echo "  Windows: publish/win-x64-single/RagFlowCli.exe"
echo "  Linux:   publish/linux-x64-single/RagFlowCli"
echo "  macOS:   publish/osx-x64-single/RagFlowCli"
echo ""
