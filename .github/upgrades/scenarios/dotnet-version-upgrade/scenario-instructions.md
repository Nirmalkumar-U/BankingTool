# .NET 8 Dependency Compatibility Audit

## Preferences
- **Flow Mode**: Automatic
- **Target Framework**: net8.0
- **Commit Strategy**: After Each Task
- **Package Scope**: Update only necessary NuGet/npm/esproj dependencies for .NET 8 compatibility
- **Preview Policy**: Stable versions only
- **Validation**: Restore and build the applicable solution projects; run tests for affected projects
- **Reporting**: Document build warnings and unresolved SQL project tooling issues separately

## Source Control
- **Source Branch**: nirmal/feature/cosmos-db
- **Working Branch**: nirmal/feature/cosmos-db
- **Commit Strategy**: After Each Task
- **Branch Sync**: Disabled

## Upgrade Options
| Option | Selected | Why |
|--------|----------|-----|
| Target Framework | net8.0 | The existing compatibility audit and user request specify .NET 8. |
| Package Policy | Update only necessary dependencies | Avoid broad or unrelated package changes. |
| Preview Policy | Stable versions only | Keep dependency updates production-safe. |
| Validation | Restore, build, and test affected projects | Verify dependency compatibility and preserve behavior. |
| Flow Mode | Automatic | Continue through plan and execution without stage approvals. |
