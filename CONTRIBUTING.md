# 贡献指南

感谢您有兴趣为 RAGFlowCli 做出贡献！

## 🚀 快速开始

### 开发环境设置

1. **克隆仓库**
   ```bash
   git clone https://github.com/yourusername/RagFlowCli.git
   cd RagFlowCli
   ```

2. **安装 .NET SDK**
   - 需要 .NET 10.0 SDK 或更高版本
   - 下载地址：https://dotnet.microsoft.com/download

3. **还原依赖**
   ```bash
   dotnet restore
   ```

4. **构建项目**
   ```bash
   dotnet build
   ```

5. **运行测试**
   ```bash
   dotnet test
   ```

## 📝 如何贡献

### 报告 Bug

如果您发现了 bug，请创建一个 [Issue](https://github.com/yourusername/RagFlowCli/issues)，包含：

- 清晰的标题和描述
- 复现步骤
- 预期行为和实际行为
- 环境信息（操作系统、.NET 版本等）
- 相关日志或截图

### 提出新功能

欢迎提出新功能建议！请创建一个 Issue，描述：

- 功能描述
- 使用场景
- 可能的实现方式

### 提交代码

1. **Fork 仓库**
   ```bash
   git clone https://github.com/your-username/RagFlowCli.git
   ```

2. **创建分支**
   ```bash
   git checkout -b feature/your-feature-name
   ```

3. **编写代码**
   - 遵循现有代码风格
   - 添加单元测试
   - 更新相关文档

4. **提交更改**
   ```bash
   git add .
   git commit -m "feat: 添加新功能描述"
   ```

5. **推送分支**
   ```bash
   git push origin feature/your-feature-name
   ```

6. **创建 Pull Request**
   - 描述更改内容
   - 关联相关 Issue
   - 等待代码审查

## 🎯 代码规范

### 命名约定

- **类名**：PascalCase（如 `DatasetService`）
- **方法名**：PascalCase（如 `GetDatasetById`）
- **变量名**：camelCase（如 `datasetId`）
- **常量**：PascalCase 或全大写（如 `MaxRetryCount`）

### 代码风格

- 使用 2 空格缩进
- 使用 UTF-8 编码
- 添加必要的注释
- 保持方法简洁（< 50 行）

### 提交信息格式

遵循 [Conventional Commits](https://www.conventionalcommits.org/)：

```
<type>(<scope>): <description>

[optional body]

[optional footer]
```

**类型**：
- `feat`: 新功能
- `fix`: Bug 修复
- `docs`: 文档更新
- `style`: 代码格式调整
- `refactor`: 重构
- `test`: 测试相关
- `chore`: 构建/工具相关

**示例**：
```
feat(dataset): 添加数据集批量删除功能

- 支持通过逗号分隔的 ID 列表删除多个数据集
- 添加进度显示选项
- 更新相关测试

Closes #123
```

## 🧪 测试规范

### 单元测试

- 每个公共方法都应有对应测试
- 使用 xUnit 测试框架
- 测试方法命名：`MethodName_Scenario_ExpectedResult`

```csharp
[Fact]
public void CreateDataset_ValidName_ReturnsDataset()
{
    // Arrange
    var service = new DatasetService();
    var name = "测试数据集";
    
    // Act
    var result = service.CreateDataset(name);
    
    // Assert
    Assert.NotNull(result);
    Assert.Equal(name, result.Name);
}
```

### 运行测试

```bash
# 运行所有测试
dotnet test

# 运行特定测试
dotnet test --filter "FullyQualifiedName~CreateDataset"

# 生成覆盖率报告
dotnet test --collect:"XPlat Code Coverage"
```

## 📚 文档规范

- 更新 README.md 中的相关内容
- 新功能需添加使用示例
- API 变更需更新 CHANGELOG.md

## 🔍 代码审查

所有 PR 都需要至少一位维护者的审查。审查要点：

- 代码质量
- 测试覆盖率
- 文档完整性
- 向后兼容性

## 📜 许可证

提交代码即表示您同意您的贡献将根据 MIT 许可证进行许可。

## 💬 联系方式

- 创建 Issue：https://github.com/yourusername/RagFlowCli/issues
- 邮件：your.email@example.com

---

再次感谢您的贡献！🎉