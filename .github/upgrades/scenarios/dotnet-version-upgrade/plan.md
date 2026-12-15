# .NET Version Upgrade Plan

## Overview

**Target**: Keep applicable projects in the `FinPilot.sln` solution compatible with .NET 8.
**Scope**: Solution-wide NuGet and JavaScript dependency audit for .NET 8 compatibility, focused source changes only where incompatible packages or frameworks are found.

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Target Framework | net8.0 | The existing compatibility audit and user request specify .NET 8. |
| Package Policy | Update only necessary dependencies | Avoid broad or unrelated package changes. |
| Preview Policy | Stable versions only | Keep dependency updates production-safe. |
| Validation | Restore, build, and test affected projects | Verify dependency compatibility and preserve behavior. |
| Flow Mode | Automatic | Continue through plan and execution without stage approvals. |

## Tasks

### 01-net8-dependency-alignment

Audit direct and resolved NuGet dependencies across all projects and align incompatible or .NET 10-only package resolutions, especially Microsoft.Extensions packages, to stable .NET 8-compatible versions. Preserve existing application functionality and avoid unrelated package updates.

**Done when**: The dependency inventory contains no known incompatible or unsupported .NET 10-only package resolutions in .NET 8 projects, and package manifests reflect only necessary changes.

---

### 02-client-framework-validation

Validate the Angular/JavaScript project and inspect whether its package versions require changes for compatibility with the existing .NET 8 host project. Make only necessary dependency updates that preserve the Angular application build and behavior.

**Done when**: The client dependencies restore and build successfully with the applicable .NET 8 solution projects, or no update is required and this is documented.

---

### 03-solution-validation

Restore and build the applicable solution projects, run tests for affected projects, and separately document warnings or unresolved SQL project tooling issues.

**Done when**: Applicable projects restore and build successfully, affected tests pass, and unresolved tooling or warnings are recorded separately with no silent failures.
