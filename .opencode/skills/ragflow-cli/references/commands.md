# RagFlow CLI 命令参考

本文档包含所有 RagFlow CLI 命令的详细说明。仅在需要时加载。

**版本**: v2.3.0

---

## 🆕 v2.3.0 新增功能

### 表格化输出
所有 list 命令支持 `--format` 参数：
```bash
ragflow dataset list --format table   # 表格格式（默认）
ragflow dataset list --format json    # JSON 格式
```

### 命令别名
```bash
s = search
c = chat complete
a = agent complete
dl = dataset list
dc = dataset create
docl = document list
```

### 交互式功能
- `--interactive` - 交互式选择
- `config wizard` - 配置向导
- `chat complete --interactive` - 多轮对话

### 进度条显示
- `upload --progress` - 上传进度
- `parse --progress` - 解析进度
- `delete --progress` - 删除进度

---

## 数据集管理命令

### `ragflow dataset list` / `ragflow dl`
列出所有数据集。

**参数**:
- `--format` (可选): 输出格式 `table` (默认) 或 `json`
- `--interactive` (可选): 交互式选择数据集
- `--page` (可选): 页码，默认：1
- `--page-size` (可选): 每页数量，默认：30

**示例**:
```bash
ragflow dataset list
ragflow dl --format table
ragflow dl --interactive
```

**输出示例 (表格格式)**:
```
┌─────────────────────┬────────────┬─────────┐
│ 名称                │ ID         │ 头像    │
├─────────────────────┼────────────┼─────────┤
│ 生活小助手知识库    │ 8797d32... │ N/A     │
│ IT 技术支持         │ a1b2c3d... │ N/A     │
└─────────────────────┴────────────┴─────────┘

共 2 个数据集
```

---

### `ragflow dataset create`
创建新数据集。

**参数**:
- `--name` (必需): 数据集名称
- `--description` (可选): 数据集描述
- `--permission` (可选): 权限设置 (private/public)，默认：private

**示例**:
```bash
ragflow dataset create --name "产品文档" --description "2026 产品知识库" --permission private
```

**返回格式**:
```
✅ 数据集创建成功！
ID: abc123def456
名称：产品文档
```

---

### `ragflow dataset update`
更新数据集信息。

**参数**:
- `--dataset-id` (必需): 数据集 ID
- `--name` (可选): 新名称
- `--description` (可选): 新描述
- `--permission` (可选): 新权限设置

**示例**:
```bash
ragflow dataset update --dataset-id "abc123" --name "新名称"
```

---

### `ragflow dataset delete`
删除数据集。

**参数**:
- `--dataset-ids` (必需): 数据集 ID 列表（逗号分隔）

**示例**:
```bash
ragflow dataset delete --dataset-ids "id1,id2,id3"
```

**警告**: 删除操作不可逆，会同时删除所有关联文档和知识块。

---

### `ragflow dataset kg get`
获取知识图谱信息。

**参数**:
- `--dataset-id` (必需): 数据集 ID

**示例**:
```bash
ragflow dataset kg get --dataset-id "abc123"
```

---

### `ragflow dataset kg delete`
删除知识图谱。

**参数**:
- `--dataset-id` (必需): 数据集 ID

**示例**:
```bash
ragflow dataset kg delete --dataset-id "abc123"
```

---

## 文档管理命令

### `ragflow document list`
列出数据集中的所有文档。

**参数**:
- `--dataset-id` (必需): 数据集 ID

**示例**:
```bash
ragflow document list --dataset-id "abc123"
```

**返回格式**:
```
文档列表 (数据集：abc123):
  [1] 产品手册.pdf (ID: doc1, 状态：已解析)
  [2] FAQ.docx (ID: doc2, 状态：解析中)
```

---

### `ragflow document upload`
上传文档到数据集。

**参数**:
- `--dataset-id` (必需): 数据集 ID
- `--files` (必需): 文件路径列表（空格分隔）
- `--parser-config` (可选): 解析配置 JSON 字符串

**示例**:
```bash
ragflow document upload --dataset-id "abc123" --files "./手册.pdf" "./FAQ.docx"
```

**支持格式**: PDF, DOCX, TXT, MD, XLSX, PPTX

---

### `ragflow document delete`
删除文档。

**参数**:
- `--dataset-id` (必需): 数据集 ID
- `--document-ids` (必需): 文档 ID 列表（逗号分隔）

**示例**:
```bash
ragflow document delete --dataset-id "abc123" --document-ids "doc1,doc2"
```

---

### `ragflow document parse`
触发文档解析。

**参数**:
- `--dataset-id` (必需): 数据集 ID
- `--document-ids` (必需): 文档 ID 列表（逗号分隔）

**示例**:
```bash
ragflow document parse --dataset-id "abc123" --document-ids "doc1,doc2"
```

**说明**: 上传后自动解析，此命令用于重新解析或解析失败后重试。

---

## Chunk 管理命令

### `ragflow chunk list`
列出文档的所有知识块。

**参数**:
- `--dataset-id` (必需): 数据集 ID
- `--document-id` (必需): 文档 ID

**示例**:
```bash
ragflow chunk list --dataset-id "abc123" --document-id "doc1"
```

**返回格式**:
```
知识块列表 (文档：doc1):
  [1] Chunk ID: chunk1, 相似度：85%, 内容："第一段内容..."
  [2] Chunk ID: chunk2, 相似度：72%, 内容："第二段内容..."
```

---

### `ragflow chunk add`
添加知识块。

**参数**:
- `--dataset-id` (必需): 数据集 ID
- `--document-id` (必需): 文档 ID
- `--content` (必需): 知识块内容
- `--keywords` (可选): 关键词（逗号分隔）

**示例**:
```bash
ragflow chunk add --dataset-id "abc123" --document-id "doc1" --content "知识块内容" --keywords "AI,机器学习"
```

---

### `ragflow chunk delete`
删除知识块。

**参数**:
- `--dataset-id` (必需): 数据集 ID
- `--document-id` (必需): 文档 ID
- `--chunk-ids` (必需): Chunk ID 列表（逗号分隔）

**示例**:
```bash
ragflow chunk delete --dataset-id "abc123" --document-id "doc1" --chunk-ids "chunk1,chunk2"
```

---

## 检索命令

### `ragflow retrieval search`
执行语义检索搜索。

**参数**:
- `--question` (必需): 搜索问题
- `--dataset-ids` (必需): 数据集 ID 列表（逗号分隔）
- `--top-k` (可选): 返回结果数量，默认：30
- `--similarity-threshold` (可选): 相似度阈值，默认：0.2
- `--vector-similarity-weight` (可选): 向量相似度权重，默认：0.3
- `--highlight` (可选): 高亮匹配内容，默认：false

**示例**:
```bash
ragflow retrieval search --question "电脑蓝屏怎么办" --dataset-ids "abc123" --top-k 10 --highlight
```

**返回格式**:
```
检索结果 (问题：电脑蓝屏怎么办):
  [1] 相似度：49.47%, 来源：IT 手册.pdf
      内容："电脑蓝屏可能是驱动程序问题..."
  
  [2] 相似度：38.21%, 来源：FAQ.docx
      内容："蓝屏解决方法：1. 重启 2. 检查驱动..."
```

**参数建议**:
- `top-k`: 5-10 用于快速浏览，30-50 用于全面检索
- `similarity-threshold`: 0.2 默认，0.4-0.5 用于高精度
- `vector-similarity-weight`: 0.3 默认，0.5 用于平衡关键词和向量

---

## 聊天助手命令

### `ragflow chat list`
列出所有聊天助手。

**参数**: 无

**示例**:
```bash
ragflow chat list
```

---

### `ragflow chat create`
创建聊天助手。

**参数**:
- `--name` (必需): 助手名称
- `--dataset-ids` (必需): 关联的数据集 ID 列表
- `--model` (可选): 使用的模型，默认：qwen-plus
- `--prompt` (可选): 系统提示词

**示例**:
```bash
ragflow chat create --name "IT 助手" --dataset-ids "abc123" --model "qwen-plus" --prompt "你是一个专业的 IT 支持助手"
```

**可用模型**: qwen-plus, qwen-turbo, gpt-3.5-turbo, gpt-4

---

### `ragflow chat complete`
发送聊天消息。

**参数**:
- `--chat-id` (必需): 聊天助手 ID
- `--message` (必需): 用户消息
- `--stream` (可选): 流式输出，默认：false

**示例**:
```bash
ragflow chat complete --chat-id "chat123" --message "你好" --stream
```

---

### `ragflow chat delete`
删除聊天助手。

**参数**:
- `--chat-ids` (必需): 聊天助手 ID 列表（逗号分隔）

**示例**:
```bash
ragflow chat delete --chat-ids "chat1,chat2"
```

---

## 通用参数

以下参数可用于所有命令：

| 参数 | 说明 | 默认值 |
|------|------|--------|
| `--base-url` | API 基础 URL | 环境变量或配置 |
| `--api-key` | API 密钥 | 环境变量或配置 |
| `--help` | 显示帮助信息 | - |

---

## 错误代码

| 错误 | 原因 | 解决方案 |
|------|------|----------|
| `'RagFlowCli' 不是内部或外部命令` | PATH 未配置 | 重新配置环境变量，重启终端 |
| `API Key 未提供` | 缺少认证 | 设置 `RAGFLOW_API_KEY` 环境变量 |
| `连接超时` | 网络问题 | 检查网络连接，确认 BASE_URL 正确 |
| `401 Unauthorized` | API Key 无效 | 检查 API Key 是否正确 |
| `404 Not Found` | 资源不存在 | 确认 dataset-id/document-id 正确 |
| `500 Internal Server Error` | 服务器错误 | 检查服务器日志，稍后重试 |
| `JSON 解析失败` | API 响应异常 | 检查服务器状态，稍后重试 |

---

## 相关文档

- [使用示例](./examples.md)
- [故障排查](./troubleshooting.md)
- [回到主文档](../SKILL.md)
