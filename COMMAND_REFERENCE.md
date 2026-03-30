# RAGFlow CLI 完整命令参考

**版本**: v2.0.0  
**更新日期**: 2026-03-28  
**API 覆盖率**: 100% (30/30)

---

## 📖 快速导航

- [数据集管理](#数据集管理)
- [文档管理](#文档管理)
- [Chunk 管理](#chunk-管理)
- [检索](#检索)
- [聊天助手](#聊天助手)
- [Agent 操作](#agent-操作)
- [配置管理](#配置管理)
- [快速搜索](#快速搜索)

---

## 数据集管理

```bash
# 创建数据集
RagFlowCli dataset create --name "名称" --description "描述" --embedding-model "模型" --permission "me" --chunk-method "naive"

# 列出数据集
RagFlowCli dataset list --page 1 --page-size 30 --name "关键词" --orderby "create_time"

# 更新数据集
RagFlowCli dataset update --dataset-id <id> --name "新名称" --description "新描述"

# 删除数据集
RagFlowCli dataset delete --ids "<id1>,<id2>"

# 获取知识图谱
RagFlowCli dataset kg get --dataset-id <id>

# 删除知识图谱
RagFlowCli dataset kg delete --dataset-id <id>
```

---

## 文档管理

```bash
# 上传文档
RagFlowCli document upload --dataset-id <id> --files "./file1.pdf" "./file2.txt"

# 列出文档
RagFlowCli document list --dataset-id <id> --page 1 --keywords "关键词" --suffix "pdf,docx"

# 更新文档
RagFlowCli document update --dataset-id <id> --document-id <id> --name "新名称" --chunk-method "naive"

# 删除文档
RagFlowCli document delete --dataset-id <id> --ids "<id1>,<id2>"

# 解析文档
RagFlowCli document parse --dataset-id <id> --document-ids "<id1>,<id2>"
```

---

## Chunk 管理

```bash
# 添加 chunk
RagFlowCli chunk add --dataset-id <id> --document-id <id> --content "内容" --keywords "关键词 1,关键词 2" --questions "问题 1,问题 2"

# 列出 chunks
RagFlowCli chunk list --dataset-id <id> --document-id <id> --page 1 --page-size 30 --keywords "关键词"

# 更新 chunk
RagFlowCli chunk update --dataset-id <id> --document-id <id> --chunk-id <id> --content "新内容" --keywords "新关键词"

# 删除 chunks
RagFlowCli chunk delete --dataset-id <id> --document-id <id> --chunk-ids "<id1>,<id2>"
```

---

## 检索

```bash
# 快速搜索（简化命令）
RagFlowCli search "你的问题" --dataset-ids "<id1>,<id2>" --top-k 10 --highlight

# 列出可用数据集
RagFlowCli search --list

# 完整检索（高级选项）
RagFlowCli retrieval search --question "问题" --dataset-ids "<id>" --document-ids "<doc-id>" --top-k 10 --similarity-threshold 0.5 --keyword --highlight
```

---

## 聊天助手

```bash
# 创建聊天助手
RagFlowCli chat create --name "助手名称" --dataset-ids "<id1>,<id2>" --model "qwen-plus" --temperature 0.5

# 列出聊天助手
RagFlowCli chat list --page 1 --page-size 30 --name "名称" --orderby "create_time" --desc

# 更新聊天助手
RagFlowCli chat update --chat-id <id> --name "新名称" --dataset-ids "<新 id 列表>" --model "qwen-max"

# 聊天补全
RagFlowCli chat complete --chat-id <id> --message "你好" --stream

# 删除聊天助手
RagFlowCli chat delete --ids "<id1>,<id2>"

# 会话管理
RagFlowCli chat session create --chat-id <id>
RagFlowCli chat session list --chat-id <id> --page 1 --page-size 30
RagFlowCli chat session delete --chat-id <id> --ids "<session-id1>,<session-id2>"
```

---

## Agent 操作

```bash
# Agent 补全
RagFlowCli agent complete --agent-id <id> --message "你好" --model "qwen-plus"

# 流式输出
RagFlowCli agent complete --agent-id <id> --message "你好" --stream
```

---

## 配置管理

```bash
# 显示当前配置
RagFlowCli config show
```

---

## 快速搜索

```bash
# 列出可用数据集
RagFlowCli search --list

# 简单搜索（不指定数据集会提示）
RagFlowCli search "电脑蓝屏怎么办"

# 指定数据集搜索
RagFlowCli search "电脑蓝屏怎么办" --dataset-ids "<id>" --top-k 10 --highlight
```

---

## 环境变量配置

### Windows PowerShell
```powershell
$env:RAGFLOW_BASE_URL="https://ragflow.getac.com"
$env:RAGFLOW_API_KEY="ragflow-your-api-key"
```

### Linux/macOS
```bash
export RAGFLOW_BASE_URL="https://ragflow.getac.com"
export RAGFLOW_API_KEY="ragflow-your-api-key"
```

---

## 命令别名（可选）

### Windows PowerShell
```powershell
Set-Alias ragflow "E:\Daniel\DanielProjects\RagFlowCli\publish\win-x64\RagFlowCli.exe"
```

### Linux/macOS
```bash
alias ragflow='/path/to/RagFlowCli'
```

使用别名后：
```bash
ragflow search "问题" --dataset-ids "id"
ragflow dataset list
ragflow chat complete --chat-id "id" --message "你好"
```

---

## 输出格式

所有命令支持两种输出格式：

1. **人类可读格式** - 默认输出，适合直接阅读
2. **JSON 格式** - 适合程序化处理

示例：
```bash
# 人类可读格式
RagFlowCli chat list

# JSON 格式（通过管道处理）
RagFlowCli chat list | jq '.'
```

---

## 错误处理

错误信息会显示错误代码和详细描述：

```
❌ Error: Dataset not found (Code: 1001)
```

常见错误代码：
- `1001` - 资源不存在
- `1002` - 权限不足
- `1003` - 参数错误
- `401` - 认证失败
- `403` - 禁止访问
- `404` - 资源未找到
- `500` - 服务器内部错误

---

## 最佳实践

### 1. 使用环境变量
避免每次都输入 API Key 和 Base URL：
```bash
export RAGFLOW_BASE_URL="https://ragflow.getac.com"
export RAGFLOW_API_KEY="ragflow-your-api-key"
```

### 2. 使用简化命令
日常搜索使用 `search` 命令更快捷：
```bash
RagFlowCli search "问题" --dataset-ids "id"
```

### 3. 批量操作
使用逗号分隔 ID 进行批量操作：
```bash
RagFlowCli dataset delete --ids "id1,id2,id3"
```

### 4. 管道处理
结合 `jq` 等工具处理 JSON 输出：
```bash
RagFlowCli dataset list | jq '.[].name'
```

---

## 获取帮助

任何命令都可以使用 `--help` 查看详细帮助：

```bash
RagFlowCli --help
RagFlowCli dataset --help
RagFlowCli dataset create --help
```

---

**完整文档**: 请参阅 `README.md` 和 `USAGE.md`  
**API 文档**: 请参阅 `API_IMPLEMENTATION_REPORT.md`  
**技术支持**: 查看 `RELEASE_NOTES_v2.md`
