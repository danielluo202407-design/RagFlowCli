# RAGFlow CLI 完整使用指南

## 快速开始

### 1. 安装

从 [Releases](https://github.com/your-org/ragflow-cli/releases) 下载对应平台的可执行文件：

- **Windows**: `RagFlowCli.exe`
- **Linux**: `RagFlowCli`
- **macOS**: `RagFlowCli`

### 2. 配置

#### 方法一：环境变量 (推荐)

```powershell
# Windows PowerShell
$env:RAGFLOW_BASE_URL="https://ragflow.getac.com"
$env:RAGFLOW_API_KEY="your-api-key"

# Linux/macOS
export RAGFLOW_BASE_URL="https://ragflow.getac.com"
export RAGFLOW_API_KEY="your-api-key"
```

#### 方法二：命令行参数

```bash
RagFlowCli dataset list --api-key your-api-key --base-url https://ragflow.getac.com
```

#### 方法三：配置文件

复制 `config.example.json` 为 `config.json`:

```json
{
  "baseUrl": "https://ragflow.getac.com",
  "apiKey": "your-api-key"
}
```

### 3. 验证安装

```bash
RagFlowCli dataset list
```

## 命令参考

### 数据集管理 (`dataset`)

```bash
# 创建数据集
RagFlowCli dataset create --name "我的数据集" --description "描述"

# 列出数据集
RagFlowCli dataset list --page 1 --page-size 30

# 更新数据集
RagFlowCli dataset update --dataset-id <id> --name "新名称"

# 删除数据集
RagFlowCli dataset delete --ids "<id1>,<id2>"

# 获取知识图谱
RagFlowCli dataset kg get --dataset-id <id>

# 删除知识图谱
RagFlowCli dataset kg delete --dataset-id <id>
```

### 文档管理 (`document`)

```bash
# 上传文档
RagFlowCli document upload --dataset-id <id> --files "./file1.pdf" "./file2.txt"

# 列出文档
RagFlowCli document list --dataset-id <id> --page 1

# 删除文档
RagFlowCli document delete --dataset-id <id> --ids "<id1>,<id2>"

# 解析文档
RagFlowCli document parse --dataset-id <id> --document-ids "<id1>,<id2>"
```

### Chunk 管理 (`chunk`)

```bash
# 添加 chunk
RagFlowCli chunk add --dataset-id <id> --document-id <id> --content "内容" --keywords "关键词 1,关键词 2"

# 列出 chunks
RagFlowCli chunk list --dataset-id <id> --document-id <id>

# 删除 chunks
RagFlowCli chunk delete --dataset-id <id> --document-id <id> --chunk-ids "<id1>,<id2>"
```

### 检索 (`retrieval`)

```bash
# 搜索（简化命令 - 推荐）
RagFlowCli search "你的问题" --dataset-ids "<id1>,<id2>" --highlight

# 列出可用数据集
RagFlowCli search --list

# 搜索（完整版）
RagFlowCli retrieval search --question "你的问题" --dataset-ids "<id1>,<id2>" --highlight

# 高级选项
RagFlowCli retrieval search --question "你的问题" --dataset-ids "<id>" --top-k 10 --similarity-threshold 0.5
```

### 聊天助手 (`chat`)

```bash
# 创建聊天助手
RagFlowCli chat create --name "助手" --dataset-ids "<id1>,<id2>" --model "qwen-plus"

# 聊天补全
RagFlowCli chat complete --chat-id <id> --message "你好" --stream

# 删除聊天助手
RagFlowCli chat delete --ids "<id1>,<id2>"
```

## 故障排查

### 问题：找不到命令

**解决**: 确保可执行文件在 PATH 中，或使用完整路径运行。

### 问题：API Key 错误

**解决**: 
1. 检查环境变量是否设置正确
2. 确认 API Key 格式正确
3. 联系管理员确认权限

### 问题：连接超时

**解决**:
1. 检查网络连接
2. 确认服务器地址正确
3. 检查防火墙设置

### 问题：JSON 解析错误

**解决**:
1. 更新到最新版本
2. 清除缓存重试
3. 检查服务器返回格式

## 高级用法

### 批量操作

```bash
# 批量删除数据集
RagFlowCli dataset delete --ids "id1,id2,id3"

# 批量解析文档
RagFlowCli document parse --dataset-id <id> --document-ids "id1,id2,id3"
```

### 脚本自动化

```bash
#!/bin/bash
# 自动化备份脚本

DATASET_ID="your-dataset-id"
BACKUP_DIR="./backup"

# 列出所有文档
RagFlowCli document list --dataset-id $DATASET_ID > $BACKUP_DIR/documents.json

# 下载每个文档
for doc_id in $(cat $BACKUP_DIR/documents.json | jq -r '.[].id'); do
  RagFlowCli document download --dataset-id $DATASET_ID --document-id $doc_id
done
```

## 获取帮助

```bash
# 查看帮助
RagFlowCli --help

# 查看特定命令帮助
RagFlowCli dataset --help
RagFlowCli dataset list --help
```
