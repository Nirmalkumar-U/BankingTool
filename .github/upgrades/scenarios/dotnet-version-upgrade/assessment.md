# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v8.0.

## Table of Contents

- [Executive Summary](#executive-Summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
  - [Binding Redirect Configuration](#binding-redirect-configuration)
- [Aggregate NuGet packages details](#aggregate-nuget-packages-details)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Projects Relationship Graph](#projects-relationship-graph)
- [Project Details](#project-details)

  - [FinFlow.Api\FinFlow.Api.csproj](#finflowapifinflowapicsproj)
  - [FinFlow.Data\FinFlow.Data.sqlproj](#finflowdatafinflowdatasqlproj)
  - [FinFlow.Repository\FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)
  - [FinFlow.Service\FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)
  - [FinFlow.Test\FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)
  - [FinPilot.Api\FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)
  - [FinPilot.Client\FinPilot.Client.esproj](#finpilotclientfinpilotclientesproj)
  - [FinPilot.Library\FinPilot.Library.csproj](#finpilotlibraryfinpilotlibrarycsproj)
  - [FinPilot.Migration\FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj)
  - [FinPilot.Server\FinPilot.Server.csproj](#finpilotserverfinpilotservercsproj)


## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 10 | 2 require upgrade |
| Total NuGet Packages | 191 | All compatible |
| Total Code Files | 386 |  |
| Total Code Files with Incidents | 2 |  |
| Total Lines of Code | 21923 |  |
| Total Number of Issues | 2 |  |
| Estimated LOC to modify | 0+ | at least 0.0% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Package Issues | API Issues | Binding Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| [FinFlow.Api\FinFlow.Api.csproj](#finflowapifinflowapicsproj) | net8.0 | ✅ None | 0 | 0 | 0 |  | AspNetCore, Sdk Style = True |
| [FinFlow.Data\FinFlow.Data.sqlproj](#finflowdatafinflowdatasqlproj) | net472 | 🟢 Low | 0 | 0 | 0 |  | ClassicClassLibrary, Sdk Style = False |
| [FinFlow.Repository\FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj) | net8.0 | ✅ None | 0 | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [FinFlow.Service\FinFlow.Service.csproj](#finflowservicefinflowservicecsproj) | net8.0 | ✅ None | 0 | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [FinFlow.Test\FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | net8.0 | ✅ None | 0 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |
| [FinPilot.Api\FinPilot.Api.csproj](#finpilotapifinpilotapicsproj) | net8.0 | ✅ None | 0 | 0 | 0 |  | AspNetCore, Sdk Style = True |
| [FinPilot.Client\FinPilot.Client.esproj](#finpilotclientfinpilotclientesproj) | net6.0 | 🟢 Low | 0 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |
| [FinPilot.Library\FinPilot.Library.csproj](#finpilotlibraryfinpilotlibrarycsproj) | net8.0 | ✅ None | 0 | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [FinPilot.Migration\FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | net8.0 | ✅ None | 0 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |
| [FinPilot.Server\FinPilot.Server.csproj](#finpilotserverfinpilotservercsproj) | net8.0 | ✅ None | 0 | 0 | 0 |  | AspNetCore, Sdk Style = True |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 191 | 100.0% |
| ⚠️ Incompatible | 0 | 0.0% |
| 🔄 Upgrade Recommended | 0 | 0.0% |
| ***Total NuGet Packages*** | ***191*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

## Aggregate NuGet packages details

| Package | Current Version | Suggested Version | Projects | Description |
| :--- | :---: | :---: | :--- | :--- |
| Autofac | 8.1.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Autofac.Extensions.DependencyInjection | 10.0.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Azure.Core | 1.38.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Azure.Core | 1.44.1 |  | [FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Azure.Identity | 1.11.4 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| BouncyCastle.Cryptography | 2.5.1 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Castle.Core | 5.1.1 |  | [FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| coverlet.collector | 6.0.0 |  | [FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| FluentValidation | 11.11.0 |  | [FinPilot.Api.csproj](#finpilotapifinpilotapicsproj) | ✅Compatible |
| FluentValidation.DependencyInjectionExtensions | 11.11.0 |  | [FinPilot.Api.csproj](#finpilotapifinpilotapicsproj) | ✅Compatible |
| GitInfo | 3.5.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj) | ✅Compatible |
| LazyCache | 2.4.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| LazyCache.AspNetCore | 2.4.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| MailKit | 4.13.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Microsoft.AspNetCore.Authentication.JwtBearer | 8.0.11 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Microsoft.AspNetCore.Http.Abstractions | 2.2.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Library.csproj](#finpilotlibraryfinpilotlibrarycsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.AspNetCore.Http.Features | 2.2.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Library.csproj](#finpilotlibraryfinpilotlibrarycsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.AspNetCore.SpaProxy | 8.0.34 |  | [FinPilot.Server.csproj](#finpilotserverfinpilotservercsproj) | ✅Compatible |
| Microsoft.Azure.Cosmos | 3.64.0 |  | [FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.Bcl.AsyncInterfaces | 1.1.1 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Microsoft.Bcl.AsyncInterfaces | 6.0.0 |  | [FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.Bcl.HashCode | 1.1.0 |  | [FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.CodeCoverage | 17.8.0 |  | [FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Microsoft.CSharp | 4.5.0 |  | [FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.CSharp | 4.7.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj) | ✅Compatible |
| Microsoft.Data.SqlClient | 5.1.6 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.Data.SqlClient.SNI.runtime | 5.1.1 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore | 8.0.11 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore.Abstractions | 8.0.11 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore.Analyzers | 8.0.11 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore.Relational | 8.0.11 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore.Relational | 8.0.4 |  | [FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore.Relational.Design | 1.1.6 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore.SqlServer | 8.0.11 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore.SqlServer | 8.0.4 |  | [FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj) | ✅Compatible |
| Microsoft.EntityFrameworkCore.SqlServer.Design | 1.1.6 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Microsoft.Extensions.ApiDescription.Server | 6.0.5 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Server.csproj](#finpilotserverfinpilotservercsproj) | ✅Compatible |
| Microsoft.Extensions.Caching.Abstractions | 8.0.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Microsoft.Extensions.Caching.Memory | 8.0.1 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Microsoft.Extensions.Configuration | 8.0.0 |  | [FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.Extensions.Configuration.Abstractions | 11.0.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Library.csproj](#finpilotlibraryfinpilotlibrarycsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.Extensions.Configuration.EnvironmentVariables | 8.0.0 |  | [FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.Extensions.Configuration.FileExtensions | 8.0.1 |  | [FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.Extensions.Configuration.Json | 8.0.1 |  | [FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.Extensions.DependencyInjection | 11.0.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Library.csproj](#finpilotlibraryfinpilotlibrarycsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.Extensions.DependencyInjection.Abstractions | 11.0.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Library.csproj](#finpilotlibraryfinpilotlibrarycsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.Extensions.FileProviders.Abstractions | 8.0.0 |  | [FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.Extensions.FileProviders.Physical | 8.0.0 |  | [FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.Extensions.FileSystemGlobbing | 8.0.0 |  | [FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.Extensions.Http | 11.0.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Library.csproj](#finpilotlibraryfinpilotlibrarycsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.Extensions.Logging | 11.0.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Library.csproj](#finpilotlibraryfinpilotlibrarycsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.Extensions.Logging.Abstractions | 11.0.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Library.csproj](#finpilotlibraryfinpilotlibrarycsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.Extensions.Options | 11.0.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Library.csproj](#finpilotlibraryfinpilotlibrarycsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.Extensions.Primitives | 11.0.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Library.csproj](#finpilotlibraryfinpilotlibrarycsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.Identity.Client | 4.61.3 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.Identity.Client.Extensions.Msal | 4.61.3 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.IdentityModel.Abstractions | 6.35.0 |  | [FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.IdentityModel.Abstractions | 8.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Microsoft.IdentityModel.JsonWebTokens | 6.35.0 |  | [FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.IdentityModel.JsonWebTokens | 8.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Microsoft.IdentityModel.Logging | 6.35.0 |  | [FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.IdentityModel.Logging | 8.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Microsoft.IdentityModel.Protocols | 6.35.0 |  | [FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.IdentityModel.Protocols | 7.1.2 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Microsoft.IdentityModel.Protocols.OpenIdConnect | 6.35.0 |  | [FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.IdentityModel.Protocols.OpenIdConnect | 7.1.2 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Microsoft.IdentityModel.Tokens | 6.35.0 |  | [FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.IdentityModel.Tokens | 8.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Microsoft.NET.Test.Sdk | 17.8.0 |  | [FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Microsoft.NETCore.Platforms | 1.1.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.NETCore.Targets | 1.1.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.OpenApi | 1.6.14 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Server.csproj](#finpilotserverfinpilotservercsproj) | ✅Compatible |
| Microsoft.SqlServer.Server | 1.0.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| Microsoft.TestPlatform.ObjectModel | 17.8.0 |  | [FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Microsoft.TestPlatform.TestHost | 17.8.0 |  | [FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Microsoft.Win32.Primitives | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Microsoft.Win32.SystemEvents | 6.0.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| MimeKit | 4.13.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Moq | 4.20.72 |  | [FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| NETStandard.Library | 1.6.1 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Newtonsoft.Json | 13.0.1 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Library.csproj](#finpilotlibraryfinpilotlibrarycsproj) | ✅Compatible |
| Newtonsoft.Json | 13.0.4 |  | [FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| NuGet.Frameworks | 6.5.0 |  | [FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| NUnit | 4.3.2 |  | [FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| NUnit.Analyzers | 3.9.0 |  | [FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| NUnit3TestAdapter | 4.5.0 |  | [FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| runtime.debian.8-x64.runtime.native.System.Security.Cryptography.OpenSsl | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| runtime.fedora.23-x64.runtime.native.System.Security.Cryptography.OpenSsl | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| runtime.fedora.24-x64.runtime.native.System.Security.Cryptography.OpenSsl | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| runtime.native.System | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| runtime.native.System.IO.Compression | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| runtime.native.System.Net.Http | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| runtime.native.System.Security.Cryptography.Apple | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| runtime.native.System.Security.Cryptography.OpenSsl | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| runtime.opensuse.13.2-x64.runtime.native.System.Security.Cryptography.OpenSsl | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| runtime.opensuse.42.1-x64.runtime.native.System.Security.Cryptography.OpenSsl | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| runtime.osx.10.10-x64.runtime.native.System.Security.Cryptography.Apple | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| runtime.osx.10.10-x64.runtime.native.System.Security.Cryptography.OpenSsl | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| runtime.rhel.7-x64.runtime.native.System.Security.Cryptography.OpenSsl | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| runtime.ubuntu.14.04-x64.runtime.native.System.Security.Cryptography.OpenSsl | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| runtime.ubuntu.16.04-x64.runtime.native.System.Security.Cryptography.OpenSsl | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| runtime.ubuntu.16.10-x64.runtime.native.System.Security.Cryptography.OpenSsl | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| Swashbuckle.AspNetCore | 6.6.2 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Server.csproj](#finpilotserverfinpilotservercsproj) | ✅Compatible |
| Swashbuckle.AspNetCore.Swagger | 6.6.2 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Server.csproj](#finpilotserverfinpilotservercsproj) | ✅Compatible |
| Swashbuckle.AspNetCore.SwaggerGen | 6.6.2 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Server.csproj](#finpilotserverfinpilotservercsproj) | ✅Compatible |
| Swashbuckle.AspNetCore.SwaggerUI | 6.6.2 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Server.csproj](#finpilotserverfinpilotservercsproj) | ✅Compatible |
| System.AppContext | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Buffers | 4.6.1 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Library.csproj](#finpilotlibraryfinpilotlibrarycsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.ClientModel | 1.0.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.ClientModel | 1.1.0 |  | [FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.Collections | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Collections.Concurrent | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Collections.Immutable | 1.7.0 |  | [FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.ComponentModel.Annotations | 5.0.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Library.csproj](#finpilotlibraryfinpilotlibrarycsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.Configuration.ConfigurationManager | 6.0.0 |  | [FinPilot.Api.csproj](#finpilotapifinpilotapicsproj) | ✅Compatible |
| System.Configuration.ConfigurationManager | 6.0.1 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.Console | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Diagnostics.Debug | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Diagnostics.DiagnosticSource | 11.0.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Library.csproj](#finpilotlibraryfinpilotlibrarycsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.Diagnostics.EventLog | 6.0.0 |  | [FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Diagnostics.Tools | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Diagnostics.Tracing | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Drawing.Common | 6.0.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.Formats.Asn1 | 5.0.0 |  | [FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.Formats.Asn1 | 8.0.1 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Globalization | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Globalization.Calendars | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Globalization.Extensions | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.IdentityModel.Tokens.Jwt | 6.35.0 |  | [FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.IdentityModel.Tokens.Jwt | 8.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.IO | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.IO.Compression | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.IO.Compression.ZipFile | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.IO.FileSystem | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.IO.FileSystem.Primitives | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Linq | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Linq.Expressions | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Memory | 4.6.3 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Library.csproj](#finpilotlibraryfinpilotlibrarycsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.Memory.Data | 1.0.2 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Memory.Data | 6.0.0 |  | [FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.Net.Http | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Net.Primitives | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Net.Sockets | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Numerics.Vectors | 4.5.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.ObjectModel | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Reflection | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Reflection.Emit | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Reflection.Emit.ILGeneration | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Reflection.Emit.Lightweight | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Reflection.Extensions | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Reflection.Metadata | 1.6.0 |  | [FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Reflection.Primitives | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Reflection.TypeExtensions | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Resources.ResourceManager | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Runtime | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.Runtime.Caching | 6.0.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.Runtime.CompilerServices.Unsafe | 6.1.2 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Library.csproj](#finpilotlibraryfinpilotlibrarycsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.Runtime.Extensions | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Runtime.Handles | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Runtime.InteropServices | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Runtime.InteropServices.RuntimeInformation | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Runtime.Numerics | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Security.AccessControl | 6.0.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.Security.Cryptography.Algorithms | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Security.Cryptography.Cng | 5.0.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.Security.Cryptography.Csp | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Security.Cryptography.Encoding | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Security.Cryptography.OpenSsl | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Security.Cryptography.Pkcs | 8.0.1 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Security.Cryptography.Primitives | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Security.Cryptography.ProtectedData | 6.0.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.Security.Cryptography.X509Certificates | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Security.Permissions | 6.0.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.Security.Principal.Windows | 5.0.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.Text.Encoding | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.Text.Encoding.CodePages | 6.0.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.Text.Encoding.Extensions | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Text.Encodings.Web | 4.5.0 |  | [FinPilot.Library.csproj](#finpilotlibraryfinpilotlibrarycsproj) | ✅Compatible |
| System.Text.Encodings.Web | 6.0.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.Text.Json | 4.7.2 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Text.Json | 6.0.10 |  | [FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.Text.RegularExpressions | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Threading | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Threading.Tasks | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Threading.Tasks.Extensions | 4.5.4 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.Threading.Timer | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.ValueTuple | 4.5.0 |  | [FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.Windows.Extensions | 6.0.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Repository.csproj](#finflowrepositoryfinflowrepositorycsproj)<br/>[FinFlow.Service.csproj](#finflowservicefinflowservicecsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj)<br/>[FinPilot.Api.csproj](#finpilotapifinpilotapicsproj)<br/>[FinPilot.Migration.csproj](#finpilotmigrationfinpilotmigrationcsproj) | ✅Compatible |
| System.Xml.ReaderWriter | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| System.Xml.XDocument | 4.3.0 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj)<br/>[FinFlow.Test.csproj](#finflowtestfinflowtestcsproj) | ✅Compatible |
| ThisAssembly.Constants | 2.0.6 |  | [FinFlow.Api.csproj](#finflowapifinflowapicsproj) | ✅Compatible |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |

## Projects Relationship Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>📦&nbsp;FinPilot.Server.csproj</b><br/><small>net8.0</small>"]
    P2["<b>📦&nbsp;FinPilot.Client.esproj</b><br/><small>net6.0</small>"]
    P3["<b>⚙️&nbsp;FinFlow.Data.sqlproj</b><br/><small>net472</small>"]
    P4["<b>📦&nbsp;FinFlow.Api.csproj</b><br/><small>net8.0</small>"]
    P5["<b>📦&nbsp;FinFlow.Service.csproj</b><br/><small>net8.0</small>"]
    P6["<b>📦&nbsp;FinFlow.Repository.csproj</b><br/><small>net8.0</small>"]
    P7["<b>📦&nbsp;FinFlow.Test.csproj</b><br/><small>net8.0</small>"]
    P8["<b>📦&nbsp;FinPilot.Library.csproj</b><br/><small>net8.0</small>"]
    P9["<b>📦&nbsp;FinPilot.Api.csproj</b><br/><small>net8.0</small>"]
    P10["<b>📦&nbsp;FinPilot.Migration.csproj</b><br/><small>net8.0</small>"]
    P1 --> P2
    P4 --> P6
    P4 --> P5
    P4 --> P8
    P5 --> P6
    P5 --> P8
    P6 --> P8
    P7 --> P6
    P7 --> P5
    P7 --> P8
    P7 --> P4
    P9 --> P8
    P10 --> P8
    click P1 "#finpilotserverfinpilotservercsproj"
    click P2 "#finpilotclientfinpilotclientesproj"
    click P3 "#finflowdatafinflowdatasqlproj"
    click P4 "#finflowapifinflowapicsproj"
    click P5 "#finflowservicefinflowservicecsproj"
    click P6 "#finflowrepositoryfinflowrepositorycsproj"
    click P7 "#finflowtestfinflowtestcsproj"
    click P8 "#finpilotlibraryfinpilotlibrarycsproj"
    click P9 "#finpilotapifinpilotapicsproj"
    click P10 "#finpilotmigrationfinpilotmigrationcsproj"

```

## Project Details

<a id="finflowapifinflowapicsproj"></a>
### FinFlow.Api\FinFlow.Api.csproj

#### Project Info

- **Current Target Framework:** net8.0✅
- **SDK-style**: True
- **Project Kind:** AspNetCore
- **Dependencies**: 3
- **Dependants**: 1
- **Number of Files**: 24
- **Lines of Code**: 2498
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (1)"]
        P7["<b>📦&nbsp;FinFlow.Test.csproj</b><br/><small>net8.0</small>"]
        click P7 "#finflowtestfinflowtestcsproj"
    end
    subgraph current["FinFlow.Api.csproj"]
        MAIN["<b>📦&nbsp;FinFlow.Api.csproj</b><br/><small>net8.0</small>"]
        click MAIN "#finflowapifinflowapicsproj"
    end
    subgraph downstream["Dependencies (3"]
        P6["<b>📦&nbsp;FinFlow.Repository.csproj</b><br/><small>net8.0</small>"]
        P5["<b>📦&nbsp;FinFlow.Service.csproj</b><br/><small>net8.0</small>"]
        P8["<b>📦&nbsp;FinPilot.Library.csproj</b><br/><small>net8.0</small>"]
        click P6 "#finflowrepositoryfinflowrepositorycsproj"
        click P5 "#finflowservicefinflowservicecsproj"
        click P8 "#finpilotlibraryfinpilotlibrarycsproj"
    end
    P7 --> MAIN
    MAIN --> P6
    MAIN --> P5
    MAIN --> P8

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

<a id="finflowdatafinflowdatasqlproj"></a>
### FinFlow.Data\FinFlow.Data.sqlproj

#### Project Info

- **Current Target Framework:** net472
- **Proposed Target Framework:** net8.0
- **SDK-style**: False
- **Project Kind:** ClassicClassLibrary
- **Dependencies**: 0
- **Dependants**: 0
- **Number of Files**: 0
- **Number of Files with Incidents**: 1
- **Lines of Code**: 0
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["FinFlow.Data.sqlproj"]
        MAIN["<b>⚙️&nbsp;FinFlow.Data.sqlproj</b><br/><small>net472</small>"]
        click MAIN "#finflowdatafinflowdatasqlproj"
    end

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

<a id="finflowrepositoryfinflowrepositorycsproj"></a>
### FinFlow.Repository\FinFlow.Repository.csproj

#### Project Info

- **Current Target Framework:** net8.0✅
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 1
- **Dependants**: 3
- **Number of Files**: 66
- **Lines of Code**: 4620
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (3)"]
        P4["<b>📦&nbsp;FinFlow.Api.csproj</b><br/><small>net8.0</small>"]
        P5["<b>📦&nbsp;FinFlow.Service.csproj</b><br/><small>net8.0</small>"]
        P7["<b>📦&nbsp;FinFlow.Test.csproj</b><br/><small>net8.0</small>"]
        click P4 "#finflowapifinflowapicsproj"
        click P5 "#finflowservicefinflowservicecsproj"
        click P7 "#finflowtestfinflowtestcsproj"
    end
    subgraph current["FinFlow.Repository.csproj"]
        MAIN["<b>📦&nbsp;FinFlow.Repository.csproj</b><br/><small>net8.0</small>"]
        click MAIN "#finflowrepositoryfinflowrepositorycsproj"
    end
    subgraph downstream["Dependencies (1"]
        P8["<b>📦&nbsp;FinPilot.Library.csproj</b><br/><small>net8.0</small>"]
        click P8 "#finpilotlibraryfinpilotlibrarycsproj"
    end
    P4 --> MAIN
    P5 --> MAIN
    P7 --> MAIN
    MAIN --> P8

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

<a id="finflowservicefinflowservicecsproj"></a>
### FinFlow.Service\FinFlow.Service.csproj

#### Project Info

- **Current Target Framework:** net8.0✅
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 2
- **Dependants**: 2
- **Number of Files**: 32
- **Lines of Code**: 4965
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (2)"]
        P4["<b>📦&nbsp;FinFlow.Api.csproj</b><br/><small>net8.0</small>"]
        P7["<b>📦&nbsp;FinFlow.Test.csproj</b><br/><small>net8.0</small>"]
        click P4 "#finflowapifinflowapicsproj"
        click P7 "#finflowtestfinflowtestcsproj"
    end
    subgraph current["FinFlow.Service.csproj"]
        MAIN["<b>📦&nbsp;FinFlow.Service.csproj</b><br/><small>net8.0</small>"]
        click MAIN "#finflowservicefinflowservicecsproj"
    end
    subgraph downstream["Dependencies (2"]
        P6["<b>📦&nbsp;FinFlow.Repository.csproj</b><br/><small>net8.0</small>"]
        P8["<b>📦&nbsp;FinPilot.Library.csproj</b><br/><small>net8.0</small>"]
        click P6 "#finflowrepositoryfinflowrepositorycsproj"
        click P8 "#finpilotlibraryfinpilotlibrarycsproj"
    end
    P4 --> MAIN
    P7 --> MAIN
    MAIN --> P6
    MAIN --> P8

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

<a id="finflowtestfinflowtestcsproj"></a>
### FinFlow.Test\FinFlow.Test.csproj

#### Project Info

- **Current Target Framework:** net8.0✅
- **SDK-style**: True
- **Project Kind:** DotNetCoreApp
- **Dependencies**: 4
- **Dependants**: 0
- **Number of Files**: 4
- **Lines of Code**: 45
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["FinFlow.Test.csproj"]
        MAIN["<b>📦&nbsp;FinFlow.Test.csproj</b><br/><small>net8.0</small>"]
        click MAIN "#finflowtestfinflowtestcsproj"
    end
    subgraph downstream["Dependencies (4"]
        P6["<b>📦&nbsp;FinFlow.Repository.csproj</b><br/><small>net8.0</small>"]
        P5["<b>📦&nbsp;FinFlow.Service.csproj</b><br/><small>net8.0</small>"]
        P8["<b>📦&nbsp;FinPilot.Library.csproj</b><br/><small>net8.0</small>"]
        P4["<b>📦&nbsp;FinFlow.Api.csproj</b><br/><small>net8.0</small>"]
        click P6 "#finflowrepositoryfinflowrepositorycsproj"
        click P5 "#finflowservicefinflowservicecsproj"
        click P8 "#finpilotlibraryfinpilotlibrarycsproj"
        click P4 "#finflowapifinflowapicsproj"
    end
    MAIN --> P6
    MAIN --> P5
    MAIN --> P8
    MAIN --> P4

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

<a id="finpilotapifinpilotapicsproj"></a>
### FinPilot.Api\FinPilot.Api.csproj

#### Project Info

- **Current Target Framework:** net8.0✅
- **SDK-style**: True
- **Project Kind:** AspNetCore
- **Dependencies**: 1
- **Dependants**: 0
- **Number of Files**: 102
- **Lines of Code**: 5047
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["FinPilot.Api.csproj"]
        MAIN["<b>📦&nbsp;FinPilot.Api.csproj</b><br/><small>net8.0</small>"]
        click MAIN "#finpilotapifinpilotapicsproj"
    end
    subgraph downstream["Dependencies (1"]
        P8["<b>📦&nbsp;FinPilot.Library.csproj</b><br/><small>net8.0</small>"]
        click P8 "#finpilotlibraryfinpilotlibrarycsproj"
    end
    MAIN --> P8

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

<a id="finpilotclientfinpilotclientesproj"></a>
### FinPilot.Client\FinPilot.Client.esproj

#### Project Info

- **Current Target Framework:** net6.0
- **Proposed Target Framework:** net8.0
- **SDK-style**: True
- **Project Kind:** DotNetCoreApp
- **Dependencies**: 0
- **Dependants**: 1
- **Number of Files**: 0
- **Number of Files with Incidents**: 1
- **Lines of Code**: 0
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (1)"]
        P1["<b>📦&nbsp;FinPilot.Server.csproj</b><br/><small>net8.0</small>"]
        click P1 "#finpilotserverfinpilotservercsproj"
    end
    subgraph current["FinPilot.Client.esproj"]
        MAIN["<b>📦&nbsp;FinPilot.Client.esproj</b><br/><small>net6.0</small>"]
        click MAIN "#finpilotclientfinpilotclientesproj"
    end
    P1 --> MAIN

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

<a id="finpilotlibraryfinpilotlibrarycsproj"></a>
### FinPilot.Library\FinPilot.Library.csproj

#### Project Info

- **Current Target Framework:** net8.0✅
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 0
- **Dependants**: 6
- **Number of Files**: 158
- **Lines of Code**: 4240
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (6)"]
        P4["<b>📦&nbsp;FinFlow.Api.csproj</b><br/><small>net8.0</small>"]
        P5["<b>📦&nbsp;FinFlow.Service.csproj</b><br/><small>net8.0</small>"]
        P6["<b>📦&nbsp;FinFlow.Repository.csproj</b><br/><small>net8.0</small>"]
        P7["<b>📦&nbsp;FinFlow.Test.csproj</b><br/><small>net8.0</small>"]
        P9["<b>📦&nbsp;FinPilot.Api.csproj</b><br/><small>net8.0</small>"]
        P10["<b>📦&nbsp;FinPilot.Migration.csproj</b><br/><small>net8.0</small>"]
        click P4 "#finflowapifinflowapicsproj"
        click P5 "#finflowservicefinflowservicecsproj"
        click P6 "#finflowrepositoryfinflowrepositorycsproj"
        click P7 "#finflowtestfinflowtestcsproj"
        click P9 "#finpilotapifinpilotapicsproj"
        click P10 "#finpilotmigrationfinpilotmigrationcsproj"
    end
    subgraph current["FinPilot.Library.csproj"]
        MAIN["<b>📦&nbsp;FinPilot.Library.csproj</b><br/><small>net8.0</small>"]
        click MAIN "#finpilotlibraryfinpilotlibrarycsproj"
    end
    P4 --> MAIN
    P5 --> MAIN
    P6 --> MAIN
    P7 --> MAIN
    P9 --> MAIN
    P10 --> MAIN

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

<a id="finpilotmigrationfinpilotmigrationcsproj"></a>
### FinPilot.Migration\FinPilot.Migration.csproj

#### Project Info

- **Current Target Framework:** net8.0✅
- **SDK-style**: True
- **Project Kind:** DotNetCoreApp
- **Dependencies**: 1
- **Dependants**: 0
- **Number of Files**: 1
- **Lines of Code**: 283
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["FinPilot.Migration.csproj"]
        MAIN["<b>📦&nbsp;FinPilot.Migration.csproj</b><br/><small>net8.0</small>"]
        click MAIN "#finpilotmigrationfinpilotmigrationcsproj"
    end
    subgraph downstream["Dependencies (1"]
        P8["<b>📦&nbsp;FinPilot.Library.csproj</b><br/><small>net8.0</small>"]
        click P8 "#finpilotlibraryfinpilotlibrarycsproj"
    end
    MAIN --> P8

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

<a id="finpilotserverfinpilotservercsproj"></a>
### FinPilot.Server\FinPilot.Server.csproj

#### Project Info

- **Current Target Framework:** net8.0✅
- **SDK-style**: True
- **Project Kind:** AspNetCore
- **Dependencies**: 1
- **Dependants**: 0
- **Number of Files**: 7
- **Lines of Code**: 225
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["FinPilot.Server.csproj"]
        MAIN["<b>📦&nbsp;FinPilot.Server.csproj</b><br/><small>net8.0</small>"]
        click MAIN "#finpilotserverfinpilotservercsproj"
    end
    subgraph downstream["Dependencies (1"]
        P2["<b>📦&nbsp;FinPilot.Client.esproj</b><br/><small>net6.0</small>"]
        click P2 "#finpilotclientfinpilotclientesproj"
    end
    MAIN --> P2

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 0 |  |
| ***Total APIs Analyzed*** | ***0*** |  |

