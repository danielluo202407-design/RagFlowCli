# RagFlow CLI 故障排查

本文档提供常见问题和解决方案。

---

## 安装问题

### 问题 1: "RagFlowCli 不是内部或外部命令"

**症状**: 运行任何命令都提示此错误

**原因**: 
- PATH 环境变量未配置
- 当前终端会话未刷新 PATH

**解决方案**:

**方案 A: 使用安装脚本（推荐）**
```powershell
.\.opencode\skills\ragflow-cli\install.ps1
```

**方案 B: 手动配置**
```powershell
# 1. 创建安装目录
mkdir C:\Tools\RagFlow

# 2. 复制可执行文件
Copy-Item "publish\win-x64\RagFlowCli.exe" -Destination "C:\Tools\RagFlow\"

# 3. 添加到 PATH
$userPath = [Environment]::GetEnvironmentVariable("Path", "User")
[Environment]::SetEnvironmentVariable("Path", "$userPath;C:\Tools\RagFlow", "User")

# 4. 刷新当前会话
$env:Path = [System.Environment]::GetEnvironmentVariable("Path","Machine") + ";" + [System.Environment]::GetEnvironmentVariable("Path","User")
```

**方案 C: 重启终端**
关闭并重新打开 PowerShell 或终端窗口。

**验证**:
```bash
RagFlowCli --help
```

---

### 问题 2: 安装脚本报错 "UnauthorizedAccessException"

**症状**: 运行 install.ps1 时报"拒绝访问"错误

**原因**: 
- 没有管理员权限
- 目标目录无法写入

**解决方案**:

**方案 A: 以管理员身份运行**
1. 右键点击 PowerShell
2. 选择"以管理员身份运行"
3. 再次运行安装脚本

**方案 B: 更改安装目录**
编辑 install.ps1，将 `$InstallDir` 改为有权限的目录：
```powershell
$InstallDir = "$env:USERPROFILE\Tools\RagFlow"
```

---

### 问题 3: "未找到 RagFlowCli.exe"

**症状**: 安装脚本提示找不到源文件

**原因**: 
- 项目未发布
- 发布路径不正确

**解决方案**:
```bash
# 先发布项目
cd E:\Daniel\DanielProjects\RagFlowCli
dotnet publish -c Release -r win-x64 --self-contained

# 确认文件存在
ls publish\win-x64\RagFlowCli.exe

# 再次运行安装脚本
.\.opencode\skills\ragflow-cli\install.ps1
```

---

## 认证问题

### 问题 4: "API Key 未提供"

**症状**: 运行命令提示缺少 API Key

**原因**: 
- 未设置环境变量
- 未创建配置文件

**解决方案**:

**方案 A: 使用配置文件（推荐）**
在当前目录或 `~/.ragflow/` 创建 `config.json`:
```json
{
  "baseUrl": "https://ragflow.getac.com",
  "apiKey": "ragflow-YOUR_API_KEY_HERE"
}
```

**方案 B: 设置环境变量**
```powershell
$env:RAGFLOW_BASE_URL="https://ragflow.getac.com"
$env:RAGFLOW_API_KEY="ragflow-YOUR_API_KEY_HERE"
```

**验证**:
```bash
RagFlowCli dataset list
```

---

### 问题 5: "401 Unauthorized"

**症状**: 所有 API 请求返回 401 错误

**原因**: 
- API Key 不正确
- API Key 已过期
- API Key 格式错误

**解决方案**:

1. **检查 API Key 格式**
   ```bash
   # 正确格式应该是: ragflow-xxxxxxxxx
   echo $env:RAGFLOW_API_KEY
   ```

2. **确认 API Key 有效**
   - 登录 RAGFlow Web 界面
   - 在设置中重新生成 API Key
   - 更新配置

3. **检查配置文件格式**
   ```json
   {
     "baseUrl": "https://ragflow.getac.com",
     "apiKey": "ragflow-correct-key-here"
   }
   ```

---

### 问题 6: 配置文件未生效

**症状**: 创建了 config.json 但仍然提示缺少认证

**原因**: 
- 配置文件位置不正确
- JSON 格式错误
- 配置文件名称错误

**解决方案**:

1. **确认配置文件位置**
   ```bash
   # 当前工作目录
   ls config.json
   
   # 或用户目录
   ls ~/.ragflow/config.json
   ```

2. **验证 JSON 格式**
   ```json
   {
     "baseUrl": "https://ragflow.getac.com",
     "apiKey": "ragflow-key"
   }
   ```
   确保没有语法错误（逗号、引号、括号）

3. **确认文件名**
   - 必须是 `config.json`（不是 config.json.txt）
   - 区分大小写

---

## 连接问题

### 问题 7: "连接超时"

**症状**: 命令长时间无响应后超时

**原因**: 
- 网络连接问题
- BASE_URL 不正确
- 服务器不可达

**解决方案**:

1. **检查网络连接**
   ```bash
   # 测试能否访问服务器
   curl -I https://ragflow.getac.com
   ```

2. **确认 BASE_URL 正确**
   ```bash
   # 检查配置
   cat config.json
   # 或
   echo $env:RAGFLOW_BASE_URL
   ```

3. **检查服务器状态**
   - 联系服务器管理员
   - 尝试访问 RAGFlow Web 界面

4. **使用正确的协议**
   ```json
   {
     "baseUrl": "https://ragflow.getac.com"
   }
   ```
   注意是 `https://` 不是 `http://`

---

### 问题 8: "SSL 证书错误"

**症状**: 提示 SSL/TLS 相关错误

**原因**: 
- 服务器使用自签名证书
- 本地证书存储问题

**解决方案**:

**方案 A: 添加证书例外（仅测试环境）**
```powershell
# 临时禁用证书验证（不推荐生产环境）
[ServicePointManager]::ServerCertificateValidationCallback = {$true}
```

**方案 B: 导入证书**
1. 从服务器获取证书
2. 导入到Windows 证书存储
3. 重试

**方案 C: 使用 HTTP（不推荐）**
```json
{
  "baseUrl": "http://ragflow.internal"
}
```

---

## API 错误

### 问题 9: "404 Not Found"

**症状**: API 返回 404 错误

**原因**: 
- dataset-id/document-id 不正确
- API 路径错误
- 资源已被删除

**解决方案**:

1. **确认 ID 正确**
   ```bash
   # 先列出所有数据集确认 ID
   ragflow dataset list
   
   # 列出文档确认文档 ID
   ragflow document list --dataset-id "abc123"
   ```

2. **检查 ID 格式**
   - ID 通常是十六进制字符串
   - 不应该包含空格或特殊字符

3. **确认资源存在**
   - 可能已被其他用户删除
   - 重新创建资源

---

### 问题 10: "500 Internal Server Error"

**症状**: API 返回 500 错误

**原因**: 
- 服务器内部错误
- 请求参数导致服务器异常

**解决方案**:

1. **稍后重试**
   ```bash
   # 可能是临时问题
   ragflow dataset list
   ```

2. **检查请求参数**
   - 确认参数格式正确
   - 移除特殊字符

3. **查看服务器日志**
   - 联系服务器管理员
   - 提供详细的错误信息和时间戳

4. **简化请求**
   ```bash
   # 从简单命令开始测试
   ragflow dataset list
   ragflow document list --dataset-id "simple-id"
   ```

---

### 问题 11: "JSON 解析失败"

**症状**: 提示 JSON 解析错误

**原因**: 
- API 返回了非 JSON 响应
- 服务器返回 HTML 错误页面
- 响应格式异常

**解决方案**:

1. **检查服务器状态**
   - 服务器可能返回了错误页面
   - 访问 Web 界面确认

2. **查看详细响应**
   ```bash
   # 添加调试模式（如果支持）
   ragflow dataset list --verbose
   ```

3. **重试请求**
   - 可能是临时网络问题
   - 等待后重试

---

## 文档处理问题

### 问题 12: 文档上传失败

**症状**: 文档上传返回错误

**原因**: 
- 文件格式不支持
- 文件过大
- 文件损坏

**解决方案**:

1. **确认文件格式**
   - 支持格式：PDF, DOCX, TXT, MD, XLSX, PPTX
   - 不支持格式：EXE, ZIP, 视频文件等

2. **检查文件大小**
   - 确认未超过服务器限制
   - 考虑拆分大文件

3. **验证文件完整性**
   ```bash
   # 尝试打开文件确认无损坏
   ```

---

### 问题 13: 文档解析失败

**症状**: 文档上传成功但解析失败

**原因**: 
- 文档格式复杂
- 文档包含特殊内容
- 解析器异常

**解决方案**:

1. **重新解析**
   ```bash
   ragflow document parse --dataset-id "abc123" --document-ids "doc123"
   ```

2. **检查文档内容**
   - 移除特殊格式
   - 简化文档结构

3. **转换格式**
   - 转为 PDF 后重新上传
   - 使用标准格式

---

### 问题 14: 解析进度卡住

**症状**: 文档一直显示"解析中"

**原因**: 
- 文档过大
- 解析器阻塞
- 服务器资源不足

**解决方案**:

1. **等待**
   - 大文档可能需要较长时间
   - 等待 10-15 分钟

2. **检查状态**
   ```bash
   ragflow document list --dataset-id "abc123"
   ```

3. **重新解析**
   ```bash
   ragflow document parse --dataset-id "abc123" --document-ids "doc123"
   ```

4. **联系管理员**
   - 服务器可能需要重启
   - 检查服务器资源使用情况

---

## 检索问题

### 问题 15: 检索结果为空

**症状**: 检索返回 0 个结果

**原因**: 
- 数据集无文档
- 相似度阈值过高
- 问题表述不匹配

**解决方案**:

1. **确认数据集有文档**
   ```bash
   ragflow document list --dataset-id "abc123"
   ```

2. **降低相似度阈值**
   ```bash
   ragflow retrieval search --question "问题" --dataset-ids "abc123" --similarity-threshold 0.05
   ```

3. **更改问题表述**
   - 使用不同关键词
   - 简化问题

4. **增加返回数量**
   ```bash
   ragflow retrieval search --question "问题" --dataset-ids "abc123" --top-k 50
   ```

---

### 问题 16: 检索结果不相关

**症状**: 返回结果但与问题不相关

**原因**: 
- 文档内容质量问题
- 检索参数不当
- 向量模型问题

**解决方案**:

1. **调整参数**
   ```bash
   # 提高相似度阈值
   ragflow retrieval search --question "问题" --dataset-ids "abc123" --similarity-threshold 0.4
   
   # 调整向量权重
   ragflow retrieval search --question "问题" --dataset-ids "abc123" --vector-similarity-weight 0.5
   ```

2. **检查文档质量**
   - 文档内容是否清晰
   - 是否有足够的上下文

3. **添加关键词**
   - 在问题中使用更具体的术语
   - 使用文档中的关键词

---

## 聊天助手问题

### 问题 17: 创建聊天助手失败

**症状**: `chat create` 返回错误

**原因**: 
- 数据集不存在
- 模型名称错误
- 权限不足

**解决方案**:

1. **确认数据集存在**
   ```bash
   ragflow dataset list
   ```

2. **检查模型名称**
   - 可用模型：qwen-plus, qwen-turbo, gpt-3.5-turbo, gpt-4
   - 确认拼写正确

3. **简化参数**
   ```bash
   # 只用必需参数
   ragflow chat create --name "助手" --dataset-ids "abc123"
   ```

---

### 问题 18: 聊天响应异常

**症状**: 聊天返回奇怪内容或错误

**原因**: 
- 数据集内容质量问题
- 模型配置问题
- 提示词不当

**解决方案**:

1. **检查数据集内容**
   - 确认文档内容正确
   - 移除冲突信息

2. **调整提示词**
   - 更清晰的指令
   - 添加角色定义

3. **更换模型**
   ```bash
   ragflow chat create --name "助手" --dataset-ids "abc123" --model "gpt-4"
   ```

---

## 获取帮助

### 使用帮助命令

```bash
# 主帮助
RagFlowCli --help

# 命令帮助
RagFlowCli dataset --help
RagFlowCli document --help
RagFlowCli retrieval --help

# 子命令帮助
RagFlowCli dataset list --help
RagFlowCli retrieval search --help
```

### 查看详细日志

```bash
# 如果支持 verbose 模式
RagFlowCli dataset list --verbose
```

### 联系支持

如果以上方案都无法解决问题：

1. **记录错误信息**
   - 完整错误消息
   - 执行的命令
   - 时间和频率

2. **收集环境信息**
   - 操作系统版本
   - .NET 版本：`dotnet --version`
   - RagFlowCli 版本

3. **联系管理员**
   - 提供以上信息
   - 说明已尝试的解决方案

---

## 相关文档

- [命令参考](./commands.md) - 所有命令的详细说明
- [使用示例](./examples.md) - 实际场景示例
- [返回主文档](../SKILL.md)
