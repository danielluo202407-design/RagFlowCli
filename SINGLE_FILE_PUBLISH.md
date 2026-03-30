# RAGFlow CLI 单一文件发布指南

## 📦 什么是单一文件发布？

单一文件发布（Single-File Publish）将应用程序及其所有依赖项打包成一个独立的可执行文件。

### 优点
- ✅ **无需安装 .NET 运行时** - 直接运行
- ✅ **部署简单** - 只需复制一个文件
- ✅ **版本隔离** - 不受系统 .NET 版本影响
- ✅ **便于分发** - 适合 CI/CD 和容器化部署

### 缺点
- ⚠️ **文件体积较大** - 约 30MB（包含 .NET 运行时）
- ⚠️ **启动稍慢** - 首次运行需要解压

---

## 🚀 快速发布

### Windows (PowerShell)

```bash
# 执行发布脚本
./publish-single.ps1
```

### Linux/macOS (Bash)

```bash
# 添加执行权限
chmod +x publish-single.sh

# 执行发布脚本
./publish-single.sh
```

---

## 📁 发布位置

发布后的文件位于 `publish/` 目录：

```
publish/
├── win-x64-single/
│   └── RagFlowCli.exe          (~30.8 MB)
├── linux-x64-single/
│   └── RagFlowCli              (~28 MB)
└── osx-x64-single/
    └── RagFlowCli              (~29 MB)
```

---

## 🎯 使用方法

### Windows

```bash
# 直接运行
./publish/win-x64-single/RagFlowCli.exe --help

# 添加到 PATH（可选）
setx PATH "%PATH%;C:\path\to\RagFlowCli"
```

### Linux/macOS

```bash
# 添加执行权限
chmod +x ./publish/linux-x64-single/RagFlowCli

# 直接运行
./publish/linux-x64-single/RagFlowCli --help

# 添加到 PATH（可选）
export PATH="$PATH:/path/to/RagFlowCli"
```

---

## ⚙️ 发布配置说明

### 项目文件配置

在 `RagFlowCli.csproj` 中：

```xml
<PropertyGroup>
  <!-- 启用单一文件发布 -->
  <PublishSingleFile>true</PublishSingleFile>
  
  <!-- 不包含 .NET 运行时（需要目标机器安装） -->
  <SelfContained>false</SelfContained>
  
  <!-- 不裁剪未使用的代码（保持完整功能） -->
  <PublishTrimmed>false</PublishTrimmed>
  
  <!-- 包含原生库的提取支持 -->
  <IncludeNativeLibrariesForSelfExtract>true</IncludeNativeLibrariesForSelfExtract>
</PropertyGroup>
```

### 配置选项说明

| 选项 | 值 | 说明 |
|------|-----|------|
| `PublishSingleFile` | `true` | 启用单一文件打包 |
| `SelfContained` | `false` | 不包含完整运行时（需要目标机器有 .NET） |
| `PublishTrimmed` | `false` | 不裁剪代码（避免意外删除反射使用的类型） |
| `IncludeNativeLibrariesForSelfExtract` | `true` | 支持原生库的临时提取 |

---

## 📊 文件大小对比

| 发布类型 | Windows | Linux | macOS |
|----------|---------|-------|-------|
| **单一文件** | ~30.8 MB | ~28 MB | ~29 MB |
| **依赖框架** | ~160 KB | ~80 KB | ~88 KB |
| **自包含** | ~70 MB | ~65 MB | ~68 MB |

> 💡 **建议**: 
> - 开发环境使用 **依赖框架** 模式（体积小，编译快）
> - 生产环境使用 **单一文件** 模式（部署简单）

---

## 🔧 自定义发布

### 发布到指定目录

```bash
dotnet publish -c Release -r win-x64 -o ./my-output /p:PublishSingleFile=true
```

### 自包含发布（包含完整 .NET 运行时）

```bash
dotnet publish -c Release -r win-x64 -o ./self-contained \
  /p:PublishSingleFile=true \
  /p:SelfContained=true
```

### 裁剪未使用代码（减小体积）

```bash
dotnet publish -c Release -r win-x64 -o ./trimmed \
  /p:PublishSingleFile=true \
  /p:PublishTrimmed=true
```

> ⚠️ **注意**: 裁剪可能导致反射相关的功能失效，本项目建议使用 `PublishTrimmed=false`

---

## 🐛 常见问题

### Q: 为什么文件这么大？
A: 单一文件发布包含了 .NET 运行时和所有依赖库。这是正常现象。

### Q: 可以进一步减小体积吗？
A: 可以尝试：
1. 使用 `PublishTrimmed=true`（但可能影响反射功能）
2. 使用 `SelfContained=false`（需要目标机器安装 .NET）

### Q: 运行时是否需要 .NET 环境？
A: 使用 `SelfContained=false` 时**需要**目标机器安装 .NET 10.0 运行时。
   使用 `SelfContained=true` 时**不需要**。

### Q: 为什么启动时会有临时文件？
A: 单一文件发布会在首次运行时解压原生库到临时目录。这是正常行为。

### Q: 如何清理临时文件？
A: 临时文件会在应用退出后自动清理。如果需要手动清理：
- Windows: `%TEMP%\.net\RagFlowCli\`
- Linux: `/tmp/.net/RagFlowCli/`
- macOS: `/tmp/.net/RagFlowCli/`

---

## 📈 性能对比

| 场景 | 依赖框架 | 单一文件 | 自包含 |
|------|----------|----------|--------|
| **首次启动** | ~200ms | ~500ms | ~500ms |
| **后续启动** | ~100ms | ~200ms | ~200ms |
| **磁盘占用** | ~200MB* | ~31MB | ~70MB |
| **部署复杂度** | 中 | 低 | 低 |

> *包含共享的 .NET 运行时

---

## 🎯 最佳实践

### 1. 开发环境
```bash
# 使用依赖框架模式（快速编译）
dotnet build -c Release
```

### 2. 生产部署
```bash
# 使用单一文件模式（简化部署）
./publish-single.ps1  # Windows
./publish-single.sh   # Linux/macOS
```

### 3. CI/CD 集成
```yaml
# GitHub Actions 示例
- name: Publish Single File
  run: |
    dotnet publish -c Release -r win-x64 \
      -o ./publish/win-x64-single \
      /p:PublishSingleFile=true \
      /p:SelfContained=false
```

### 4. Docker 容器
```dockerfile
# 多阶段构建示例
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -r linux-x64 \
    -o /app /p:PublishSingleFile=true

FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
COPY --from=build /app/RagFlowCli .
ENTRYPOINT ["./RagFlowCli"]
```

---

## 📚 相关资源

- [.NET 单一文件发布官方文档](https://learn.microsoft.com/zh-cn/dotnet/core/deploying/single-file)
- [.NET 发布配置参考](https://learn.microsoft.com/zh-cn/dotnet/core/tools/dotnet-publish)
- [RAGFlow CLI 项目文档](./README.md)

---

**最后更新**: 2026-03-30  
**版本**: 2.4.0
