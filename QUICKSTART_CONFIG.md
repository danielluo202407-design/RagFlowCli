# RAGFlow CLI 快速入门 - 配置默认参数

**版本**: v2.1.0  
**阅读时间**: 3 分钟

---

## 🚀 30 秒快速开始

### 第一步：设置默认数据集

```bash
# 1. 查看可用的数据集
RagFlowCli search --list

# 输出示例：
Available datasets:
----------------------------------------------------------------------
  生活小助手知识库             ID: 8797d320977c11f0b272ba2319c75f42
  IT 技术支持                   ID: a1b2c3d4e5f6

# 2. 设置默认数据集
RagFlowCli config set --dataset-ids "8797d320977c11f0b272ba2319c75f42"
```

### 第二步：设置默认返回数量（可选）

```bash
# 设置默认返回 20 条结果
RagFlowCli config set --top-k 20
```

### 第三步：享受快速搜索

```bash
# 无需再输入 --dataset-ids 和 --top-k
RagFlowCli search "电脑蓝屏怎么办"

# 自动使用配置的默认值！
```

---

## 💡 完整工作流程

### 首次使用流程

```bash
# 1. 列出数据集
RagFlowCli search --list

# 2. 设置默认参数
RagFlowCli config set --dataset-ids "id1,id2" --top-k 15

# 3. 查看配置
RagFlowCli config show

# 4. 开始搜索
RagFlowCli search "我的问题"
```

### 日常使用

```bash
# 直接使用，自动应用默认配置
RagFlowCli search "今天吃什么"

# 需要临时修改参数
RagFlowCli search "特殊问题" --dataset-ids "other-id" --top-k 5

# 下次搜索仍然使用默认配置
RagFlowCli search "常规问题"
# 使用配置的 "id1,id2" 和 top-k=15
```

---

## 📋 常用命令速查

### 配置管理

```bash
# 查看配置
RagFlowCli config show

# 设置默认数据集
RagFlowCli config set --dataset-ids "id1,id2"

# 设置默认 top-k
RagFlowCli config set --top-k 20

# 同时设置
RagFlowCli config set --dataset-ids "id1,id2" --top-k 15

# 清除配置
RagFlowCli config clear --all
```

### 搜索命令

```bash
# 简单搜索（使用默认配置）
RagFlowCli search "问题"

# 临时覆盖配置
RagFlowCli search "问题" --dataset-ids "other-id" --top-k 5

# 只覆盖 top-k
RagFlowCli search "问题" --top-k 30

# 启用高亮
RagFlowCli search "问题" --highlight
```

---

## 🎯 参数优先级

```
命令行参数 > 配置文件 > 硬编码默认值
```

### 示例

```bash
# 假设配置了：--dataset-ids "default-id" --top-k 10

# 1. 完全使用配置
RagFlowCli search "问题"
# 使用 "default-id" 和 top-k=10

# 2. 部分覆盖
RagFlowCli search "问题" --top-k 20
# 使用 "default-id" 和 top-k=20

# 3. 完全覆盖
RagFlowCli search "问题" --dataset-ids "temp-id" --top-k 5
# 使用 "temp-id" 和 top-k=5
```

---

## ❓ 常见问题

### Q1: 配置文件保存在哪里？

**Windows**:
```
C:\Users\你的用户名\AppData\Roaming\RagFlowCli\config.json
```

**Linux**:
```
/home/你的用户名/.config/RagFlowCli/config.json
```

**macOS**:
```
/Users/你的用户名/.config/RagFlowCli/config.json
```

### Q2: 如何备份配置？

直接复制配置文件即可：

```bash
# Windows
copy %APPDATA%\RagFlowCli\config.json D:\backup\

# Linux/macOS
cp ~/.config/RagFlowCli/config.json ~/backup/
```

### Q3: 如何分享配置给团队成员？

```bash
# 1. 导出配置内容
RagFlowCli config show

# 2. 复制输出中的 Default Dataset IDs 和 Default Top-K

# 3. 团队成员执行
RagFlowCli config set --dataset-ids "复制的 id" --top-k 复制的数字
```

### Q4: 环境变量和配置文件冲突怎么办？

**环境变量优先级更高**：

```bash
# 即使配置文件中设置了 dataset-ids
# 环境变量会覆盖配置文件
export RAGFLOW_API_KEY="env-key"
```

### Q5: 如何删除配置文件？

```bash
# 方法 1: 使用命令
RagFlowCli config clear --all

# 方法 2: 手动删除
# Windows
del %APPDATA%\RagFlowCli\config.json

# Linux/macOS
rm ~/.config/RagFlowCli/config.json
```

---

## 🎨 高级技巧

### 技巧 1: 快速切换项目

创建 PowerShell 脚本：

```powershell
# switch-project.ps1
param(
    [Parameter(Mandatory=$true)]
    [string]$ProjectName
)

switch ($ProjectName) {
    "A" {
        RagFlowCli config set --dataset-ids "project-a-id" --top-k 10
        Write-Host "Switched to Project A"
    }
    "B" {
        RagFlowCli config set --dataset-ids "project-b-id" --top-k 20
        Write-Host "Switched to Project B"
    }
}
```

使用：
```powershell
.\switch-project.ps1 A
.\switch-project.ps1 B
```

### 技巧 2: 多数据集搜索

```bash
# 设置多个默认数据集
RagFlowCli config set --dataset-ids "id1,id2,id3" --top-k 15

# 搜索会在所有默认数据集中查找
RagFlowCli search "跨数据集搜索"
```

### 技巧 3: 临时使用其他数据集

```bash
# 已配置默认数据集为 "default-id"

# 临时搜索其他数据集（不影响配置）
RagFlowCli search "临时问题" --dataset-ids "temp-id"

# 下次搜索仍然使用默认配置
RagFlowCli search "常规问题"
# 使用 "default-id"
```

---

## 📚 更多资源

- **完整文档**: [CONFIG_USAGE.md](CONFIG_USAGE.md)
- **命令参考**: [COMMAND_REFERENCE.md](COMMAND_REFERENCE.md)
- **发布说明**: [RELEASE_NOTES_v2.1.md](RELEASE_NOTES_v2.1.md)

---

**开始使用吧!** 🚀

只需一条命令，让搜索变得更简单：
```bash
RagFlowCli config set --dataset-ids "你的数据集 ID"
```
