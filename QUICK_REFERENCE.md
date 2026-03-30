# RAGFlow CLI 快速参考卡片

## 可执行文件名称

| 平台 | 可执行文件 |
|------|-----------|
| **Windows** | `RagFlowCli.exe` |
| **Linux** | `RagFlowCli` |
| **macOS** | `RagFlowCli` |

## 快速搜索（简化命令）⭐

```bash
# 列出可用数据集
RagFlowCli search --list

# 快速搜索（不指定数据集时显示提示）
RagFlowCli search "问题"

# 指定数据集搜索
RagFlowCli search "问题" --dataset-ids "id1,id2" --top-k 5 --highlight
```

## 常用命令

### 数据集
```bash
RagFlowCli dataset list
RagFlowCli dataset create --name "名称"
RagFlowCli dataset update --dataset-id "id" --name "新名称"
RagFlowCli dataset delete --ids "id1,id2"
```

### 文档
```bash
RagFlowCli document upload --dataset-id "id" --files "file1.pdf"
RagFlowCli document list --dataset-id "id"
RagFlowCli document parse --dataset-id "id" --document-ids "id1"
RagFlowCli document delete --dataset-id "id" --ids "id1"
```

### Chunk
```bash
RagFlowCli chunk add --dataset-id "id" --document-id "id" --content "内容"
RagFlowCli chunk list --dataset-id "id" --document-id "id"
RagFlowCli chunk delete --dataset-id "id" --document-id "id" --chunk-ids "id1"
```

### 检索（完整版）
```bash
RagFlowCli retrieval search --question "问题" --dataset-ids "id1" --top-k 10
```

### 聊天助手
```bash
RagFlowCli chat create --name "助手" --dataset-ids "id1"
RagFlowCli chat complete --chat-id "id" --message "你好"
RagFlowCli chat delete --ids "id1"
```

## 配置方式

### 1. 环境变量（推荐）
```bash
# Windows PowerShell
$env:RAGFLOW_BASE_URL="https://ragflow.getac.com"
$env:RAGFLOW_API_KEY="your-api-key"

# Linux/macOS
export RAGFLOW_BASE_URL="https://ragflow.getac.com"
export RAGFLOW_API_KEY="your-api-key"
```

### 2. 命令行参数
```bash
RagFlowCli dataset list --api-key "your-key" --base-url "https://..."
```

## 获取帮助

```bash
# 查看所有命令
RagFlowCli --help

# 查看特定命令帮助
RagFlowCli search --help
RagFlowCli dataset --help
RagFlowCli retrieval search --help
```

## 命令别名（可选）

### Windows PowerShell
添加到 `$PROFILE`:
```powershell
Set-Alias ragflow "C:\path\to\RagFlowCli.exe"
```

### Linux/macOS
添加到 `~/.bashrc` 或 `~/.zshrc`:
```bash
alias ragflow='/path/to/RagFlowCli'
```

使用别名后：
```bash
ragflow search "问题"
ragflow dataset list
```

## 注意事项

1. **数据集 ID 必需**: `dataset_ids` 参数是必需的，因为不同数据集可能使用不同的 embedding 模型
2. **使用 `--list` 查看可用数据集**: 不指定数据集时使用 `RagFlowCli search --list`
3. **多个数据集 ID 用逗号分隔**: `--dataset-ids "id1,id2,id3"`
4. **简化命令 vs 完整命令**: 
   - `RagFlowCli search` - 简化版，日常使用
   - `RagFlowCli retrieval search` - 完整版，高级功能
