# RAGFlow CLI

基于 .NET 10 的 RAGFlow 命令行客户端工具。

## 功能特性

### 核心功能
- ✅ 数据集管理 (创建、列表、删除、更新、知识图谱)
- ✅ 文档管理 (上传、下载、列表、删除、解析、更新)
- ✅ Chunk 管理 (添加、列表、删除)
- ✅ 检索 (搜索 chunks)
- ✅ 聊天助手管理 (创建、列表、补全、删除、更新)
- ✅ 会话管理 (创建、列表、删除)
- ✅ Agent 补全 (OpenAI 兼容 API)
- ✅ 配置管理 (查看、设置、清除默认值)

### ✨ v2.3.0 新增用户体验功能
- 📊 **表格化输出** - `--format table` 美观的表格显示
- 🧠 **智能错误提示** - 详细的错误信息和解决方案建议
- ⚡ **命令别名** - `s`, `c`, `a`, `dl`, `dc`, `docl` 快捷命令
- 📈 **进度条显示** - `--progress` 实时显示上传/解析进度
- 💬 **交互式对话** - `--interactive` 多轮对话模式
- 🎯 **交互式选择** - `--interactive` 列表序号选择
- 🎪 **配置向导** - `config wizard` 引导式配置

### 🚀 v2.4.0 全新功能（2026-03-29 发布）

> **7 項進階功能**：提升開發效率與用戶體驗
> 
> | 功能 | 命令 | 說明 |
> |------|------|------|
> | 🔍 診斷工具 | `doctor` | 系統健康檢查 |
> | ⌨️ Shell 補全 | `completion` | Bash/Zsh/PowerShell 自動補全 |
> | 🌍 多環境 | `config env` | 開發/生產環境切換 |
> | 📚 使用示例 | `--examples` | 查看命令使用範例 |
> | ⚡ 性能追蹤 | `--profile` | API 調用耗時分析 |
> | 📝 日誌控制 | `--log-level` | 調試/資訊/警告/錯誤 |
> | 🎨 輸出主題 | `--theme` | 深色/淺色/極簡主題 |

## 安装

### 方式 1：从源码构建

```bash
# 还原依赖
dotnet restore

# 编译（依赖依赖框架）
dotnet build -c Release
```

生成的可执行文件：
- **Windows**: `bin/Release/net10.0/win-x64/RagFlowCli.exe` (~160 KB)
- **Linux/macOS**: `bin/Release/net10.0/linux-x64/RagFlowCli` (~80 KB)

> ⚠️ **需要**: 目标机器安装 .NET 10.0 运行时

### 方式 2：单一文件（依赖框架）

单一文件版本，但仍需要 .NET 运行时。

**PowerShell (Windows):**
```bash
./publish-single.ps1
```

**Bash (Linux/macOS):**
```bash
chmod +x publish-single.sh
./publish-single.sh
```

发布后的可执行文件：
- **Windows**: `publish/win-x64-single/RagFlowCli.exe` (~31 MB)
- **Linux**: `publish/linux-x64-single/RagFlowCli` (~28 MB)
- **macOS**: `publish/osx-x64-single/RagFlowCli` (~29 MB)

> ⚠️ **需要**: 目标机器安装 .NET 10.0 运行时

### 方式 3：自包含单一文件（推荐用于分发）⭐

完全独立的可执行文件，**无需安装 .NET 运行时**。

**PowerShell (Windows):**
```bash
./publish-self-contained.ps1
```

发布后的可执行文件：
- **Windows**: `publish/win-x64-self-contained/RagFlowCli.exe` (~101 MB)
- **Linux**: `publish/linux-x64-self-contained/RagFlowCli` (~100 MB)
- **macOS**: `publish/osx-x64-self-contained/RagFlowCli` (~97 MB)

> ✅ **无需**: 不需要安装 .NET 运行时，开箱即用！

---

### 📊 发布模式对比

| 模式 | 大小 | 需要 .NET | 适用场景 |
|------|------|-----------|----------|
| **依赖框架** | ~160 KB | ✅ | 开发环境 |
| **单一文件** | ~31 MB | ✅ | 内部部署 |
| **自包含** ⭐ | ~101 MB | ❌ | 对外分发 |

## 配置

### 环境变量

```bash
# Windows PowerShell
$env:RAGFLOW_BASE_URL="https://your-ragflow-server.com"
$env:RAGFLOW_API_KEY="ragflow-your-api-key-here"

# Linux/macOS
export RAGFLOW_BASE_URL="https://your-ragflow-server.com"
export RAGFLOW_API_KEY="ragflow-your-api-key-here"
```

### 命令行参数

```bash
# Windows
RagFlowCli.exe dataset list --api-key your-api-key --base-url https://ragflow.getac.com

# Linux/macOS
./RagFlowCli dataset list --api-key your-api-key --base-url https://ragflow.getac.com
```

## 使用示例

### 🚀 快捷命令（命令别名）

```bash
# 搜索
RagFlowCli s "电脑蓝屏怎么办" --dataset-ids "id"

# Chat 对话
RagFlowCli c "你好" --chat-id "chat-id"

# Agent 补全
RagFlowCli a "分析数据" --agent-id "agent-id"

# 列出数据集
RagFlowCli dl

# 创建数据集
RagFlowCli dc --name "新数据集"

# 列出文档
RagFlowCli docl --dataset-id "id"
```

### 快速搜索（简化命令）

```bash
# 列出可用数据集
RagFlowCli search --list

# 搜索（不指定数据集时会提示可用数据集）
RagFlowCli search "电脑蓝屏怎么办"

# 指定数据集搜索
RagFlowCli search "电脑蓝屏怎么办" --dataset-ids "8797d320977c11f0b272ba2319c75f42" --top-k 5 --highlight
```

### 数据集管理

```bash
# 创建数据集
RagFlowCli dataset create --name "我的数据集" --description "测试数据集"

# 列出所有数据集
RagFlowCli dataset list

# 更新数据集
RagFlowCli dataset update --dataset-id <id> --name "新名称"

# 删除数据集
RagFlowCli dataset delete --ids "<id1>,<id2>"

# 获取知识图谱
RagFlowCli dataset kg get --dataset-id <id>

# 删除知识图谱
RagFlowCli dataset kg delete --dataset-id <id>
```

### 文档管理

```bash
# 上传文档（带进度条）
RagFlowCli document upload --dataset-id <id> --files "./file1.pdf" "./file2.txt" --progress

# 上传文档（交互式）
RagFlowCli document upload --dataset-id <id> --interactive
# 提示：请输入文件路径（多个文件用逗号分隔）：

# 列出文档（表格格式）
RagFlowCli document list --dataset-id <id> --format table

# 删除文档
RagFlowCli document delete --dataset-id <id> --ids "<id1>,<id2>"

# 解析文档（带进度条）
RagFlowCli document parse --dataset-id <id> --document-ids "<id1>,<id2>" --progress

# 更新文档
RagFlowCli document update --dataset-id <id> --document-id <id> --name "新名称"
```

### Chunk 管理

```bash
# 添加 chunk
RagFlowCli chunk add --dataset-id <id> --document-id <id> --content "Chunk 内容" --keywords "关键词 1,关键词 2"

# 列出 chunks
RagFlowCli chunk list --dataset-id <id> --document-id <id>

# 删除 chunks
RagFlowCli chunk delete --dataset-id <id> --document-id <id> --chunk-ids "<id1>,<id2>"
```

### 检索（完整版）

```bash
# 搜索（使用完整命令）
RagFlowCli retrieval search --question "你的问题" --dataset-ids "<id1>,<id2>" --highlight

# 高级选项
RagFlowCli retrieval search --question "你的问题" --dataset-ids "<id>" --top-k 10 --similarity-threshold 0.5
```

### 聊天助手

```bash
# 列出所有聊天助手（表格格式）
RagFlowCli chat list --format table

# 列出聊天助手（带分页）
RagFlowCli chat list --page 1 --page-size 20

# 按名称或 ID 过滤
RagFlowCli chat list --name "助手名称"
RagFlowCli chat list --id "chat-id"

# 排序
RagFlowCli chat list --orderby "create_time" --desc

# 创建聊天助手
RagFlowCli chat create --name "助手" --dataset-ids "<id1>,<id2>" --model "qwen-plus"

# 聊天补全
RagFlowCli chat complete --chat-id <id> --message "你好" --stream

# 聊天补全（交互式多轮对话）
RagFlowCli chat complete --chat-id <id> --interactive
# 进入多轮对话模式
# 你：你好
# 助手：你好！有什么可以帮你？
# 你：电脑蓝屏怎么办
# 助手：...
# 输入 quit/exit 退出，clear 清除上下文

# 更新聊天助手
RagFlowCli chat update --chat-id <id> --name "新名称" --model "qwen-plus"

# 删除聊天助手
RagFlowCli chat delete --ids "<id1>,<id2>"

# 会话管理
RagFlowCli chat session create --chat-id <id>
RagFlowCli chat session list --chat-id <id>
RagFlowCli chat session delete --chat-id <id> --ids "<session-id1>,<session-id2>"
```

### Agent 补全

```bash
# Agent 补全（OpenAI 兼容 API）
RagFlowCli agent complete --agent-id <id> --message "你好" --model "qwen-plus"

# 流式输出
RagFlowCli agent complete --agent-id <id> --message "你好" --stream
```

### 配置管理

```bash
# 显示当前配置
RagFlowCli config show

# 设置默认值
RagFlowCli config set --dataset-ids "id1,id2" --top-k 20
RagFlowCli config set --chat-id "chat-id"
RagFlowCli config set --agent-id "agent-id" --model "qwen-plus"

# 清除默认值
RagFlowCli config clear --dataset-ids
RagFlowCli config clear --chat-id
RagFlowCli config clear --all

# 配置向导（引导式配置）
RagFlowCli config wizard
```

### 🆕 v2.4.0 新功能详解

#### 1. 诊断工具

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

#### 2. Shell 自动补全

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

#### 3. 多环境配置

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

#### 4. 使用示例系统

```bash
# 查看命令示例
RagFlowCli dataset create --examples
RagFlowCli search --examples
RagFlowCli config wizard --examples
```

#### 5. 性能追踪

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

#### 6. 日志级别控制

```bash
# 设置日志级别
RagFlowCli config set --log-level debug  # 详细输出
RagFlowCli config set --log-level info   # 标准输出
RagFlowCli config set --log-level warn   # 仅警告
RagFlowCli config set --log-level error  # 仅错误
```

#### 7. 输出主题支持

```bash
# 设置主题
RagFlowCli config set --theme dark      # 暗色主题
RagFlowCli config set --theme light     # 亮色主题
RagFlowCli config set --theme minimal   # 极简主题（无颜色）
```

### 输出格式

```bash
# 表格格式（默认）
RagFlowCli dataset list --format table

# JSON 格式
RagFlowCli dataset list --format json

# 支持的命令：dataset list, document list, chat list, chat session list
```

### 智能错误提示

当发生错误时，CLI 会提供详细的错误信息和解决方案建议：

```
❌ 错误：Chat ID is required (代码：1001)

💡 解决方案:
   • 使用命令行参数：--chat-id "your-chat-id"
   • 或者设置默认值：RagFlowCli config set --chat-id <id>
   • 使用 list 命令查看可用资源

📖 使用 RagFlowCli --help 查看更多帮助
```

### 进度条显示

```bash
# 上传文件时显示进度条
RagFlowCli document upload --dataset-id "id" --files *.pdf --progress

# 解析文档时显示进度条
RagFlowCli document parse --dataset-id "id" --document-ids "id1,id2" --progress
```

### 交互式功能

```bash
# 交互式文件上传
RagFlowCli document upload --dataset-id "id" --interactive

# 交互式多轮对话
RagFlowCli chat complete --chat-id "id" --interactive

# 交互式数据集选择
RagFlowCli dataset list --interactive

# 配置向导
RagFlowCli config wizard
```

## 内置快捷命令

System.CommandLine 已支持命令别名，无需手动设置：

```bash
# 搜索相关
RagFlowCli s "问题"           # = search
RagFlowCli s --list           # 列出数据集

# Chat 相关
RagFlowCli c "消息"           # = chat complete
RagFlowCli c --interactive    # 进入多轮对话模式

# Agent 相关
RagFlowCli a "消息"           # = agent complete

# Dataset 相关
RagFlowCli dl                 # = dataset list
RagFlowCli dc                 # = dataset create

# Document 相关
RagFlowCli docl               # = document list
```

### 自定义别名（可选）

如果需要更短的别名，可以设置 Shell 别名：

## API 参考

完整 API 文档请参阅 `api-analysis.md`

## 开发

```bash
# 还原依赖
dotnet restore

# 编译
dotnet build

# 运行（使用 dotnet CLI）
dotnet run -- dataset list
```

## 项目结构

```
RagFlowCli/
├── Configuration/       # 配置管理
├── Models/             # 数据模型
├── Services/           # API 服务
└── Program.cs          # CLI 入口
```
