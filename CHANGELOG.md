# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [2.4.0] - 2026-03-28

### Added
- HttpClient singleton pattern to avoid socket exhaustion
- Stream-based file upload for large files (using `StreamContent`)
- `IRagFlowService` interface for better testability
- Configuration caching with hot reload support
- Comprehensive unit tests for all modules
- GitHub Actions CI/CD workflow
- Shell auto-completion scripts (bash, zsh, PowerShell)

### Fixed
- CS8602: Null reference warnings in `TableFormatter.cs`
- CS8602: Null reference warnings in `RagFlowService.cs`
- CS8602: Null reference warnings in `Program.cs`
- CS8603: Possible null reference return in `TableFormatter.cs`
- Incorrect error context parameters in `WriteSmartError` calls

### Changed
- Refactored `Program.cs` into modular `Commands/` and `Handlers/` directories
- Split `ApiModels.cs` into separate model files by domain
- Unified `JsonSerializerOptions` configuration across the project
- Extracted common error handling logic into reusable methods

### Architecture
- Separated command definitions from handlers
- Added dependency injection support
- Improved code organization and maintainability

## [2.3.0] - 2026-03-28

### Added
- **Table Output**: `--format table` for beautiful tabular display
- **Smart Error Tips**: Detailed error messages with solution suggestions
- **Command Aliases**: Short aliases (`s`, `c`, `a`, `dl`, `dc`, `docl`)
- **Progress Bar**: `--progress` flag for upload/parse operations
- **Interactive Mode**: Multi-turn chat with `--interactive` flag
- **Configuration Wizard**: Guided setup with `config wizard`
- **Interactive Selection**: List items with `--interactive` for easy selection
- **Batch Operations**: Progress display for bulk delete operations

### Commands
- `s` - Shortcut for `retrieval search`
- `c` - Shortcut for `chat complete`
- `a` - Shortcut for `agent complete`
- `dl` - Shortcut for `dataset list`
- `dc` - Shortcut for `dataset create`
- `docl` - Shortcut for `document list`

### Files
- `Utilities/TableFormatter.cs` - Table formatting utility
- `Utilities/ErrorHelper.cs` - Smart error message helper

## [2.0.0] - 2026-03-27

### Added
- Complete RAGFlow API v1 coverage
- Dataset management (create, list, delete, update, knowledge graph)
- Document management (upload, download, list, delete, parse, update)
- Chunk management (add, list, delete, update)
- Retrieval operations (search with various filters)
- Chat assistant management (create, list, complete, delete, update)
- Session management (create, list, delete)
- Agent completion (OpenAI-compatible API)
- Configuration management (show, set, clear, wizard)

### Core Features
- Async/await pattern throughout
- Nullable reference types enabled
- Comprehensive error handling with `RagFlowException`
- Multiple configuration sources (file, environment variables, CLI args)
- Cross-platform support (Windows, Linux, macOS)

### Project Structure
- `Configuration/` - Configuration management
- `Models/` - Data models
- `Services/` - API service layer
- `Utilities/` - Helper utilities
- `RagFlowCli.Tests/` - Unit tests

## [1.0.0] - 2026-03-20

### Added
- Initial release
- Basic CLI framework using System.CommandLine
- HTTP client for RAGFlow API
- Configuration file support
- Environment variable support
- Basic dataset operations
- Basic document operations

---

## Version History

| Version | Date | Description |
|---------|------|-------------|
| 2.4.0 | 2026-03-28 | Architecture refactoring, bug fixes, unit tests |
| 2.3.0 | 2026-03-28 | UX improvements, interactive features |
| 2.0.0 | 2026-03-27 | Complete API coverage |
| 1.0.0 | 2026-03-20 | Initial release |

---

## Upgrade Guide

### From 2.3.0 to 2.4.0

No breaking changes. Simply replace the executable:

```bash
# Backup config
RagFlowCli config show > backup.txt

# Replace executable
# Windows: copy bin/Release/net10.0/win-x64/RagFlowCli.exe <install-dir>/
# Linux/macOS: cp bin/Release/net10.0/linux-x64/RagFlowCli <install-dir>/

# Verify
RagFlowCli --version
```

### From 1.x to 2.4.0

Recommend upgrading through 2.0.0 first for config compatibility.

---

## Future Plans

See [RELEASE_NOTES_v2.3.md](./RELEASE_NOTES_v2.3.md) for upcoming features.