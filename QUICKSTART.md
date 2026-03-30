# RAGFlow CLI 快速开始指南

## 立即使用

### 1. 设置环境变量

**Windows PowerShell:**
```powershell
$env:RAGFLOW_BASE_URL="https://your-ragflow-server.com"
$env:RAGFLOW_API_KEY="ragflow-your-api-key-here"
```

**Linux/macOS:**
```bash
export RAGFLOW_BASE_URL="https://your-ragflow-server.com"
export RAGFLOW_API_KEY="ragflow-your-api-key-here"
```

### 2. 测试连接

```bash
# 使用 dotnet CLI
dotnet run -- dataset list

# 或使用发布的可执行文件（Windows）
RagFlowCli.exe dataset list

# 或使用发布的可执行文件（Linux/macOS）
./RagFlowCli dataset list
```

### 3. 创建第一个数据集

```bash
dotnet run -- dataset create --name "我的知识库" --description "测试数据集"
```

## 快速搜索（简化命令）⭐

```bash
# 列出可用数据集
RagFlowCli search --list

# 快速搜索（自动显示可用数据集）
RagFlowCli search "电脑蓝屏怎么办"

# 指定数据集搜索
RagFlowCli search "电脑蓝屏怎么办" --dataset-ids "8797d320977c11f0b272ba2319c75f42" --top-k 5 --highlight
```

## 完整命令参考

### 数据集 (dataset)

```bash
# 查看帮助
dotnet run -- dataset --help

# 创建数据集
dotnet run -- dataset create --name "名称" --description "描述"

# 列出所有数据集
dotnet run -- dataset list

# 更新数据集
dotnet run -- dataset update --dataset-id "<id>" --name "新名称"

# 删除数据集
dotnet run -- dataset delete --ids "<id1>,<id2>"

# 知识图谱
dotnet run -- dataset kg get --dataset-id "<id>"
dotnet run -- dataset kg delete --dataset-id "<id>"
```

### 文档 (document)

```bash
# 上传文档
dotnet run -- document upload --dataset-id "<id>" --files "file1.pdf,file2.txt"

# 列出文档
dotnet run -- document list --dataset-id "<id>"

# 删除文档
dotnet run -- document delete --dataset-id "<id>" --ids "<id1>,<id2>"

# 解析文档
dotnet run -- document parse --dataset-id "<id>" --document-ids "<id1>,<id2>"
```

### Chunk (chunk)

```bash
# 添加 chunk
dotnet run -- chunk add --dataset-id "<id>" --document-id "<id>" --content "内容"

# 列出 chunks
dotnet run -- chunk list --dataset-id "<id>" --document-id "<id>"

# 删除 chunks
dotnet run -- chunk delete --dataset-id "<id>" --document-id "<id>" --chunk-ids "<id1>,<id2>"
```

### 检索 (retrieval)

```bash
# 搜索（完整版）
dotnet run -- retrieval search --question "你的问题" --dataset-ids "<id1>,<id2>"

# 高级选项
dotnet run -- retrieval search --question "你的问题" --dataset-ids "<id>" --top-k 10 --highlight
```

### 聊天助手 (chat)

```bash
# 创建聊天助手
dotnet run -- chat create --name "助手" --dataset-ids "<id1>,<id2>"

# 聊天补全
dotnet run -- chat complete --chat-id "<id>" --message "你好"

# 删除聊天助手
dotnet run -- chat delete --ids "<id1>,<id2>"
```

## 常见问题

### Q: 提示 "API Key is required"
A: 确保已设置环境变量 `RAGFLOW_API_KEY` 或使用 `--api-key` 参数

### Q: 提示 JSON 解析错误
A: 可能是 API 返回了 HTML 错误页面，检查:
- API Key 是否正确
- Base URL 是否正确
- 网络连接是否正常

### Q: 如何查看所有可用命令？
A: 运行 `dotnet run -- --help` 或 `RagFlowCli --help`

## 发布为独立可执行文件

```bash
# Windows
dotnet publish -c Release -r win-x64 --self-contained

# Linux
dotnet publish -c Release -r linux-x64 --self-contained

# macOS
dotnet publish -c Release -r osx-x64 --self-contained
```

发布后可执行文件位于：
- **Windows**: `publish/win-x64/RagFlowCli.exe`
- **Linux**: `publish/linux-x64/RagFlowCli`
- **macOS**: `publish/osx-x64/RagFlowCli`
