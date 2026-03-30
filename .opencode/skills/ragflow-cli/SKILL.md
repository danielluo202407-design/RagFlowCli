---
name: ragflow-cli
description: 通过 RagFlowCli.exe 命令行工具管理 RAGFlow 知识库。触发场景：用户需要通过 CLI 执行 RAGFlow 操作（创建数据集、上传文档、检索测试、聊天助手管理），或提到 "ragflow" + 具体命令时使用。支持 v2.4.0 所有新功能（Shell 补全、多环境配置、诊断工具、性能追踪等 15 项 UX 改进）。
compatibility: 需要 RagFlowCli.exe v2.4.0+ 已安装到系统 PATH，并配置 RAGFLOW_BASE_URL 和 RAGFLOW_API_KEY 环境变量或 config.json 配置文件。
---

# RagFlow CLI Skill

通过 `RagFlowCli.exe` 命令行工具执行 RAGFlow 知识库管理操作。

**当前版本**: v2.4.0 (2026-03-29 发布)

## 🎯 触发场景

当用户提到以下内容时使用此 skill：

- **明确 CLI 操作**: "用 RagFlowCli 创建数据集"、"通过命令行上传文档"
- **RAGFlow 管理**: "管理 RAGFlow 知识库"、"创建数据集"、"上传文档到 RAGFlow"
- **具体命令**: "ragflow dataset list"、"ragflow retrieval search"
- **新功能**: "诊断连接问题"、"切换环境配置"、"查看性能分析"

**不触发**: 用户询问 RAGFlow 理论概念、API 原理等非操作性问题。

---

## 📋 前置要求

### 1. 确认 CLI 已安装

使用前验证：
```bash
RagFlowCli --help
```

如果提示 "不是内部或外部命令"，引导用户运行安装脚本：
```powershell
.\.opencode\skills\ragflow-cli\install.ps1
```

### 2. 确认认证配置

**优先级**: 命令行参数 > 配置文件 > 环境变量

**方式 A: 配置文件** (推荐)
在当前工作目录或 `%APPDATA%\RagFlowCli\config.json` 创建：
```json
{
  "baseUrl": "https://ragflow.getac.com",
  "apiKey": "ragflow-YOUR_API_KEY_HERE",
  "defaultDatasetIds": ["dataset123"],
  "defaultTopK": 20,
  "defaultChatId": "chat456",
  "defaultAgentId": "agent789",
  "defaultModel": "qwen-plus"
}
```

**方式 B: 环境变量**
```powershell
$env:RAGFLOW_BASE_URL="https://ragflow.getac.com"
$env:RAGFLOW_API_KEY="ragflow-YOUR_API_KEY_HERE"
```

**方式 C: 使用配置向导**
```bash
RagFlowCli config wizard
```

### 3. 测试连接

```bash
RagFlowCli dataset list
```
成功返回数据集列表表示配置正确。

### 4. v2.4.0 新功能验证

```bash
# 验证诊断工具
RagFlowCli doctor

# 验证 Shell 补全
RagFlowCli completion bash

# 验证多环境配置
RagFlowCli config env list
```

---

## 🛠️ 工具调用方式

此 skill 通过 `bash` 工具执行 `RagFlowCli` 命令。

### 调用格式

```bash
RagFlowCli <command> [subcommand] [options]

# v2.3.0 支持命令别名
RagFlowCli s "问题"              # = search
RagFlowCli c "消息"              # = chat complete
RagFlowCli a "消息"              # = agent complete
RagFlowCli dl                    # = dataset list
RagFlowCli dc                    # = dataset create
RagFlowCli docl                  # = document list
```

### 核心命令速查

**数据集管理**:
```bash
ragflow dataset list                              # 列出所有数据集
ragflow dataset list --format table               # 表格格式输出
ragflow dataset list --interactive                # 交互式选择
ragflow dataset create --name "名称"              # 创建数据集
ragflow dataset delete --dataset-ids "id1,id2"   # 删除数据集
ragflow dataset update --dataset-id "id" --name "新名称"
ragflow dataset kg get --dataset-id "id"         # 获取知识图谱
```

**文档管理**:
```bash
ragflow document list --dataset-id "id"          # 列出文档
ragflow document list --format table             # 表格格式输出
ragflow document upload --dataset-id "id" --files "./file.pdf"
ragflow document upload --dataset-id "id" --interactive  # 交互式上传
ragflow document upload --dataset-id "id" --files "*.pdf" --progress  # 显示进度
ragflow document delete --dataset-id "id" --document-ids "doc1,doc2"
ragflow document parse --dataset-id "id" --document-ids "doc1,doc2" --progress
```

**Chunk 管理**:
```bash
ragflow chunk list --dataset-id "id" --document-id "doc"
ragflow chunk add --dataset-id "id" --document-id "doc" --content "内容"
ragflow chunk delete --dataset-id "id" --document-id "doc" --chunk-ids "chunk1"
```

**检索**:
```bash
ragflow retrieval search --question "问题" --dataset-ids "id" --top-k 10
ragflow s "问题" --dataset-ids "id" --top-k 10 --highlight  # 快捷命令
```

**聊天助手**:
```bash
ragflow chat list                                # 列出聊天助手
ragflow chat list --format table                 # 表格格式输出
ragflow chat create --name "助手" --dataset-ids "id"
ragflow chat complete --chat-id "id" --message "你好"
ragflow chat complete --chat-id "id" --interactive  # 多轮对话
ragflow chat delete --chat-ids "id1,id2"
```

**Agent 补全**:
```bash
ragflow agent complete --agent-id "id" --message "你好"
ragflow a "消息" --agent-id "id"                 # 快捷命令
```

**配置管理**:
```bash
ragflow config show                              # 显示配置
ragflow config set --dataset-ids "id1,id2"       # 设置默认值
ragflow config set --chat-id "id"
ragflow config set --agent-id "id" --model "qwen-plus"
ragflow config clear --all                       # 清除配置
ragflow config wizard                            # 配置向导
```

**诊断工具** (v2.4.0 新增):
```bash
ragflow doctor                                 # 系统健康检查
ragflow doctor --verbose                       # 详细诊断报告
ragflow doctor --check connection              # 仅检查连接
```

**Shell 补全** (v2.4.0 新增):
```bash
ragflow completion bash                        # 生成 Bash 补全脚本
ragflow completion zsh                         # 生成 Zsh 补全脚本
ragflow completion powershell                  # 生成 PowerShell 补全脚本
```

**多环境配置** (v2.4.0 新增):
```bash
ragflow config env list                        # 列出所有环境
ragflow config env use --name dev              # 切换到开发环境
ragflow config env export --environment dev --file dev.json
ragflow config env import --name prod --file prod.json
```

**使用示例** (v2.4.0 新增):
```bash
ragflow dataset create --examples              # 查看使用示例
ragflow search --examples
```

**性能追踪** (v2.4.0 新增):
```bash
ragflow s "问题" --profile                     # 显示 API 调用耗时
```

详细命令参考：[commands.md](./references/commands.md)

---

## 📖 使用示例

### 示例 1: 完整知识库创建流程

```bash
# 1. 创建数据集
RagFlowCli dataset create --name "产品文档" --description "2026 产品知识库"

# 2. 上传文档（带进度条）
RagFlowCli document upload --dataset-id "dataset123" --files "./手册.pdf" "./FAQ.docx" --progress

# 3. 解析文档（通常自动解析，此命令用于重试）
RagFlowCli document parse --dataset-id "dataset123" --document-ids "doc1,doc2" --progress

# 4. 测试检索（表格输出）
RagFlowCli retrieval search --question "如何安装产品" --dataset-ids "dataset123" --top-k 5 --highlight

# 5. 创建聊天助手
RagFlowCli chat create --name "产品助手" --dataset-ids "dataset123" --model "qwen-plus"
```

### 示例 2: 使用配置向导快速配置

```bash
# 启动配置向导
RagFlowCli config wizard

# 按提示输入：
# 1. API Key
# 2. Base URL
# 3. 默认数据集 IDs
# 4. 默认 Top-K
# 5. 默认 Chat/Agent ID

# 之后可以快速搜索
RagFlowCli s "如何安装"
# 自动使用配置的默认数据集
```

### 示例 3: 交互式多轮对话

```bash
# 进入多轮对话模式
RagFlowCli chat complete --chat-id "chat123" --interactive

# 对话示例：
你：你好
助手：你好！有什么可以帮你？

你：电脑蓝屏怎么办
助手：电脑蓝屏可能是以下原因...

你：如何检查驱动程序
助手：检查驱动程序的步骤如下...

你：quit
# 退出对话
```

### 示例 4: 交互式数据集选择

```bash
# 列出数据集并交互式选择
RagFlowCli dataset list --interactive

# 输出：
可用的数据集:
[1] 生活小助手知识库 (ID: 8797d32...)
[2] IT 技术支持 (ID: a1b2c3d...)
[3] 产品文档库 (ID: x9y8z7w...)

输入序号选择数据集（或输入 quit 退出）：1

✅ 已选择：生活小助手知识库
📋 数据集 ID: 8797d320977c11f0b272ba2319c75f42
```

### 示例 5: 清理旧数据集

```bash
# 先列出所有数据集（表格格式）
RagFlowCli dataset list --format table

# 删除指定的旧数据集
RagFlowCli dataset delete --dataset-ids "old1,old2,old3" --progress
```

### 示例 6: 更新文档

```bash
# 1. 查看现有文档
RagFlowCli document list --dataset-id "dataset123" --format table

# 2. 删除旧文档
RagFlowCli document delete --dataset-id "dataset123" --document-ids "doc_old"

# 3. 上传新文档（交互式）
RagFlowCli document upload --dataset-id "dataset123" --interactive
# 提示：请输入文件路径（多个文件用逗号分隔）：./新版本文档.pdf
```

---

## 🔍 错误处理

### 智能错误提示 (v2.3.0 新增)

v2.3.0 提供智能错误提示，包含详细解决方案：

```
❌ 错误：Chat ID is required (代码：1001)

💡 解决方案:
   • 使用命令行参数：--chat-id "your-chat-id"
   • 或者设置默认值：RagFlowCli config set --chat-id <id>
   • 使用 list 命令查看可用资源

📖 使用 RagFlowCli --help 查看更多帮助
```

### 常见错误及解决方案

| 错误 | 原因 | 解决方案 |
|------|------|----------|
| `'RagFlowCli' 不是内部或外部命令` | PATH 未配置 | 运行 `install.ps1`，重启终端 |
| `API Key 未提供` | 缺少认证 | 运行 `config wizard` 或设置环境变量 |
| `连接超时` | 网络问题 | 检查网络，确认 BASE_URL 正确 |
| `401 Unauthorized` | API Key 无效 | 检查 API Key 是否正确 |
| `404 Not Found` | 资源不存在 | 确认 dataset-id/document-id 正确 |
| `500 Internal Server Error` | 服务器错误 | 检查服务器日志，稍后重试 |

### 重试策略

网络相关错误建议重试：
```bash
# 简单重试（最多 3 次）
for ($i = 0; $i -lt 3; $i++) {
    ragflow dataset list
    if ($LASTEXITCODE -eq 0) { break }
    Start-Sleep -Seconds 2
}
```

---

## 🎨 最佳实践

### 1. 使用配置向导快速上手
```bash
# 第一次使用时运行配置向导
RagFlowCli config wizard

# 之后可以使用快捷命令
RagFlowCli s "问题"
RagFlowCli c "消息"
```

### 2. 使用表格化输出便于浏览
```bash
# 表格格式（默认）
RagFlowCli dataset list
RagFlowCli document list --dataset-id "id"

# JSON 格式（用于脚本处理）
RagFlowCli dataset list --format json
```

### 3. 批量操作
使用逗号分隔 ID 进行批量操作：
```bash
RagFlowCli dataset delete --dataset-ids "id1,id2,id3,id4,id5"
```

### 4. 检索优化
- `top-k`: 5-10 用于快速浏览，30-50 用于全面检索
- `similarity-threshold`: 0.2 默认，0.4-0.5 用于高精度
- 使用 `--highlight` 查看匹配片段
- 使用 `--format table` 快速浏览结果

### 5. 配置文件管理
建议创建全局配置文件 `%APPDATA%\RagFlowCli\config.json`：
```json
{
  "baseUrl": "https://ragflow.getac.com",
  "apiKey": "ragflow-YOUR_API_KEY",
  "defaultDatasetIds": ["dataset123"],
  "defaultTopK": 30,
  "defaultChatId": "chat456",
  "defaultAgentId": "agent789",
  "defaultModel": "qwen-plus"
}
```

### 6. 安全操作
- 删除操作前先用 `list` 命令确认
- 重要数据集先导出备份再删除
- 使用 `--help` 查看命令详细说明
- 使用 `--progress` 查看长时间操作的进度

### 7. 交互式功能
- 使用 `--interactive` 进行交互式文件选择
- 使用 `chat complete --interactive` 进行多轮对话
- 使用 `dataset list --interactive` 快速选择数据集

---

## 📦 技能结构

```
ragflow-cli/
├── SKILL.md                       # 本文件（核心文档）
├── install.ps1                    # Windows 安装脚本
├── config.example.json            # 配置文件示例
└── references/
    ├── commands.md                # 详细命令参考（按需加载）
    ├── examples.md                # 使用示例（按需加载）
    └── troubleshooting.md         # 故障排查（按需加载）
```

---

## 🚀 快速开始

### 步骤 1: 安装 CLI
运行安装脚本（自动配置 PATH）：
```powershell
.\.opencode\skills\ragflow-cli\install.ps1
```

### 步骤 2: 配置认证
使用配置向导（推荐）：
```bash
RagFlowCli config wizard
```

或创建配置文件或设置环境变量（见前置要求）

### 步骤 3: 验证安装
```bash
RagFlowCli --help
RagFlowCli dataset list
```

### 步骤 4: 开始使用
现在可以在 Agent 对话中使用 RAGFlow 命令！

尝试新功能：
```bash
# 快捷命令
RagFlowCli s "问题"

# 表格输出
RagFlowCli dl --format table

# 交互式对话
RagFlowCli c --chat-id "id" --interactive

# 配置向导
RagFlowCli config wizard
```

---

## 🔗 相关资源

- [详细命令参考](./references/commands.md)
- [配置文件示例](./config.example.json)
- [主项目文档](../../README.md)
- [UX 改进实施报告](../../UX_IMPROVEMENTS.md)
- [v2.3.0 发布说明](../../RELEASE_NOTES_v2.3.md)

---

## 🆕 v2.3.0 新增功能

### 表格化输出
```bash
RagFlowCli dataset list --format table
```

### 智能错误提示
自动提供详细的错误解决方案

### 命令别名
```bash
s = search
c = chat complete
a = agent complete
dl = dataset list
dc = dataset create
docl = document list
```

### 进度条显示
```bash
RagFlowCli document upload --dataset-id "id" --files "*.pdf" --progress
```

### 交互式功能
- `--interactive` 交互式文件选择
- `chat complete --interactive` 多轮对话
- `dataset list --interactive` 序号选择
- `config wizard` 引导式配置

---

**版本**: 2.4.0  
**最后更新**: 2026-03-29  
**许可证**: MIT

---

## 🆕 v2.4.0 新增功能 (2026-03-29 发布)

### 100% 完成的 UX 改进

v2.4.0 完成了 15 项全面的 UX 改进，包括：

#### 1. 诊断工具 `doctor` 🔍
```bash
# 系统健康检查
RagFlowCli doctor

# 详细诊断报告
RagFlowCli doctor --verbose

# 单项检查
RagFlowCli doctor --check connection  # 仅检查连接
RagFlowCli doctor --check config      # 仅检查配置
RagFlowCli doctor --check auth        # 仅检查认证
```

**输出示例**:
```
🔍 RAGFlow CLI 诊断工具
============================================================
✓ 配置文件加载... ✅
✓ API 连接检查... ✅ (120ms)
✓ API 认证检查... ✅
✓ 网络延迟检查... ✅ 120ms (优秀)
✓ 缓存目录检查... ⚠️  缓存目录不存在（建议创建）
============================================================
✅ 所有检查通过！系统运行正常。
```

#### 2. Shell 自动补全 ⌨️
```bash
# Bash
source <(RagFlowCli completion bash)
echo 'source <(RagFlowCli completion bash)' >> ~/.bashrc

# Zsh
source <(RagFlowCli completion zsh)
echo 'source <(RagFlowCli completion zsh)' >> ~/.zshrc

# PowerShell
RagFlowCli completion powershell | Out-String | Invoke-Expression
Add-Content $PROFILE "RagFlowCli completion powershell | Out-String | Invoke-Expression"
```

#### 3. 多环境配置 🌍
```bash
# 列出所有环境
RagFlowCli config env list

# 切换到开发环境
RagFlowCli config env use --name dev

# 导出环境配置
RagFlowCli config env export --environment dev --file dev-config.json

# 导入环境配置
RagFlowCli config env import --name prod --file prod-config.json
```

**使用场景**:
- **开发环境**: dev - 使用测试 RAGFlow 实例
- **生产环境**: prod - 使用生产 RAGFlow 实例
- **测试环境**: test - 使用测试数据集

#### 4. 使用示例系统 📚
```bash
# 查看命令示例
RagFlowCli dataset create --examples
RagFlowCli search --examples
RagFlowCli config wizard --examples
```

**输出示例**:
```
📚 dataset create 使用示例:

# 创建基本数据集
RagFlowCli dataset create --name "我的知识库"

# 创建带描述的数据集
RagFlowCli dataset create --name "IT 技术支持" --description "公司 IT 问题解答知识库" --chunk-method "naive"

# 使用环境变量快速创建
export RAGFLOW_API_KEY="your-key"
RagFlowCli dataset create --name "快速测试"
```

#### 5. 性能追踪 ⚡
```bash
# 显示 API 调用耗时
RagFlowCli s "电脑蓝屏怎么办" --profile
```

**输出示例**:
```
[搜索结果...]

📊 性能分析:
  • API 连接：50ms
  • 检索：800ms
  • 重排序：300ms
  • 格式化：50ms
  • 总计：1.2s
```

#### 6. 日志级别控制 📝
```bash
# 设置日志级别
RagFlowCli config set --log-level debug  # 详细输出
RagFlowCli config set --log-level info   # 标准输出
RagFlowCli config set --log-level warn   # 仅警告
RagFlowCli config set --log-level error  # 仅错误
```

#### 7. 输出主题支持 🎨
```bash
# 设置主题
RagFlowCli config set --theme dark      # 暗色主题
RagFlowCli config set --theme light     # 亮色主题
RagFlowCli config set --theme minimal   # 极简主题（无颜色）
```

#### 8. 技术债务清理 🧹
- ✅ 修复 6 处空 catch 块（添加异常日志）
- ✅ HttpClient 单例管理（避免 socket 耗尽）
- ✅ 配置验证增强（URL 格式、Dataset IDs、Top-K）

#### 9. 改进的错误处理
所有错误现在都有：
- 明确的错误代码
- 详细的解决方案建议
- 相关命令提示

#### 10. 增强的日志服务
- 统一的 `ILoggingService` 接口
- 支持 Debug/Info/Warn/Error 级别
- 可选的日志文件输出

---

## 📊 完整功能对比

| 功能类别 | v2.3.0 | v2.4.0 | 状态 |
|---------|--------|--------|------|
| **基础功能** | ✅ | ✅ | 完全支持 |
| **表格输出** | ✅ | ✅ | 完全支持 |
| **智能错误提示** | ✅ | ✅ | 完全支持 |
| **命令别名** | ✅ | ✅ | 完全支持 |
| **进度条** | ✅ | ✅ | 完全支持 |
| **交互式功能** | ✅ | ✅ | 完全支持 |
| **配置向导** | ✅ | ✅ | 完全支持 |
| **诊断工具** | ❌ | ✅ | ✨ 新增 |
| **Shell 补全** | ❌ | ✅ | ✨ 新增 |
| **多环境** | ❌ | ✅ | ✨ 新增 |
| **使用示例** | ❌ | ✅ | ✨ 新增 |
| **性能追踪** | ❌ | ✅ | ✨ 新增 |
| **日志级别** | ❌ | ✅ | ✨ 新增 |
| **输出主题** | ❌ | ✅ | ✨ 新增 |

---

## 🎯 最佳实践更新

### 1. 第一次使用 v2.4.0

```bash
# 1. 安装 CLI
.\.opencode\skills\ragflow-cli\install.ps1

# 2. 验证安装
RagFlowCli --help

# 3. 运行诊断
RagFlowCli doctor

# 4. 配置环境
RagFlowCli config wizard

# 5. 设置 Shell 补全
RagFlowCli completion bash | source
```

### 2. 多环境工作流

```bash
# 开发环境
RagFlowCli config env use --name dev
RagFlowCli dataset list

# 测试环境
RagFlowCli config env use --name test
RagFlowCli dataset list

# 生产环境
RagFlowCli config env use --name prod
RagFlowCli dataset list
```

### 3. 使用示例学习

```bash
# 查看所有支持示例的命令
RagFlowCli dataset create --examples
RagFlowCli search --examples
RagFlowCli config wizard --examples
```

### 4. 性能分析

```bash
# 分析搜索性能
RagFlowCli s "问题" --profile

# 如果延迟过高（>500ms）
RagFlowCli doctor --check connection
```

### 5. 调试模式

```bash
# 启用详细日志
RagFlowCli config set --log-level debug

# 执行命令查看详细输出
RagFlowCli s "问题"

# 完成后关闭
RagFlowCli config set --log-level info
```
