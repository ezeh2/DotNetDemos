# DotNetDemos

A collection of .NET development experiments spanning 2016–2025, covering WPF, MVVM, XML security (XXE), Windows Shell automation, COM interoperability, task scheduling, Azure Pipelines, ASP.NET Core, .NET 8 and Angular.

## Explore the demos

Each project is independent. The two newest applications live on separate branches, so a checkout of `master` omits them.

| Project | What to explore |
| --- | --- |
| [WPF](./WPF) | Bind commands to a view model, load XML into a DataGrid and connect master and detail views. |
| [Quote client](./QuoteWindowsApplication) and [console server](./MelodyServerConsoleApp) | Follow XML requests between applications. The security examples cover external entities and external DTDs. |
| [ExplorerPathManager](./ExplorerPathManager) | Collect open Windows Explorer paths, save folder lists and inspect Shell objects through COM. |
| [SchedulerConsoleApp](./SchedulerConsoleApp) | See how tests verify that waiting actions execute in registration order. |
| [SpaStaticFilesAspNetDemo](./SpaStaticFilesAspNetDemo) | Compare four ASP.NET Core startup configurations for serving a single-page application. |
| [WPF File Explorer](https://github.com/ezeh2/DotNetDemos/tree/feature/wpf-file-explorer-v1/WpfFileExplorer) | Explore a .NET 8 two-pane file browser with navigation commands, a file system service and view model tests. |
| [Angular progress bar](https://github.com/ezeh2/DotNetDemos/tree/feat/angular-grayscale-progress-bar/angular-progress-bar-app) | Change a rectangle’s grayscale value with a slider ranging from 0 to 255. |

## Technical timeline

```mermaid
timeline
    title DotNetDemos 2016–2025
    2016 : WPF data binding and commands
         : WCF study materials
    2020 : XML security and Windows Shell automation
         : Task scheduling and .NET Core tests
    2021 : Azure Pipelines and PowerShell
    2022 : ASP.NET Core SPA hosting
    2025 : WPF on .NET 8 and Angular
```

### Selected commits

- [3 July 2016](https://github.com/ezeh2/DotNetDemos/commit/45a51a1) — The first WPF demos introduced the desktop examples. [ViewModel commands](https://github.com/ezeh2/DotNetDemos/commit/97a019c) followed the next day.
- [28 April 2020](https://github.com/ezeh2/DotNetDemos/commit/9381df9) — The XML experiments expanded to external DTDs.
- [4 June 2020](https://github.com/ezeh2/DotNetDemos/commit/66ba94f) — ExplorerPathManager used COM dispatch to inspect Windows Shell objects.
- [22 December 2020](https://github.com/ezeh2/DotNetDemos/commit/ccc79c6) — The scheduler moved to .NET Core 2.1 and gained a [dedicated test project](https://github.com/ezeh2/DotNetDemos/commit/2389743).
- [25 April 2021](https://github.com/ezeh2/DotNetDemos/commit/5843452) — The first Azure Pipelines configuration appeared. A [PowerShell script for Explorer navigation](https://github.com/ezeh2/DotNetDemos/commit/d28b256) followed on 27 December.
- [3 April 2022](https://github.com/ezeh2/DotNetDemos/commit/fce6b82) — The ASP.NET Core demo introduced four startup variants.
- [23 May 2025](https://github.com/ezeh2/DotNetDemos/commit/61ef2ad) — The WPF File Explorer branch began. The [Angular demo](https://github.com/ezeh2/DotNetDemos/commit/9d0fda6) followed on 24 May.

## Repository activity through 26 May 2025

The four branches shared 76 commits. Five more commits across the [application inventory](https://github.com/ezeh2/DotNetDemos/tree/list-apps), WPF File Explorer and Angular branches brought the total to **81 unique commits on 23 UTC dates**.

| Year | Commits | Active days | Lines added | Lines deleted | Estimated source lines at period end |
| --- | ---: | ---: | ---: | ---: | ---: |
| 2016 | 14 | 4 | 60,020 | 21,075 | 1,227 |
| 2020 | 50 | 12 | 8,770 | 2,949 | 3,069 |
| 2021 | 7 | 3 | 380 | 3 | 3,363 |
| 2022 | 5 | 1 | 415 | 51 | 3,579 |
| 2025 | 5 | 3 | 15,441 | 2 | 4,757 |

No commits were recorded in 2017–2019 or 2023–2024. The busiest day was 22 December 2020, with 11 commits focused on scheduling and tests.

Git additions and deletions include dependency files and build output. The Angular lockfile alone accounted for 13,832 added lines in 2025.

Source estimates include comments and blank lines in code, scripts, styles and markup. They exclude common build and package directories, designer files and `Annotations.cs`. The 2025 estimate combines 3,579 lines on [master at the time](https://github.com/ezeh2/DotNetDemos/tree/a2f18c1), 970 additional WPF lines and 208 additional Angular lines. No single branch contained all 4,757 lines.
