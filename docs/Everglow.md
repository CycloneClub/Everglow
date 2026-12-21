# 在 Everglow 中构建 ModBuilder

克隆或拉取 Everglow 后，直接打开根目录的 Everglow.sln，Build Tools 文件夹包含三个工具项目。无需另行检出工具仓库。以下命令从仓库根目录运行。使用 Windows、对应分支的 .NET SDK、本机 tModLoader 与 XNA 4.0 运行时。让上级目录的 `tModLoader.targets` 指向匹配的 `tMLMod.targets`。ShaderBuilder 还需要 .NET Framework 4.7.2 引用程序集和可运行 x86 进程的环境。

## 日常构建

```powershell
dotnet build /p:Configuration=Release
dotnet test --configuration Release --no-build --no-restore
```

构建后将模组部署到 tML 的 Mods 目录、更新该目录的 `enabled.json`。要隔离试验包，请使用绝对路径指定 `ModOutputDirectory`。

```powershell
$local = Join-Path $PWD 'out/local'
dotnet build -c Release "-p:ModOutputDirectory=$local"
pwsh -NoProfile -File ./Tools/ModBuilder/Tests/Test-ModPackage.ps1 -ModFile "$local/Everglow.tmod" -CheckBuilder
```

需要从本机 tML 界面发布工坊介绍时，在构建命令上添加 `-p:IncludeModSource=true`。此选项将当前 `Sources/Everglow` 的绝对路径记录到包内的 `Info.modSource`，供 tML 读取图标、更新日志和工坊文本。默认关闭。此开关不会上传模组。校验这样的成品时给脚本添加 `-ExpectModSource`。

1.4.4 使用单一 `displayName`。1.4.5 将默认名写入 `displayName.en-US`，并为支持的语言写入各自的名称。目标游戏版本来自 tModLoader 程序集版本字符串中加号前的部分。验证 1.4.5 包时，给校验脚本追加 `-TargetVersion 1.4.5`。

## 构建入口

本地和 CI 的 `Directory.Build.props` 均导入 `Tools/ModBuilder/ModBuilder/build/Solaestas.tModLoader.ModBuilder.props`，`Sources/Directory.Build.targets` 导入同目录的 `Solaestas.tModLoader.ModBuilder.targets`。这两个文件是唯一的构建入口。CI 在安装 tML 前使用 .NET 8 还原依赖，实际构建的框架由对应的 `tMLMod.targets` 决定。

- MSBuild 先编译工具项目，再从输出目录加载任务。ModGenerator 作为分析器生成 ModAsset。ShaderBuilder 以 x86 进程运行，使用随附的 XNA 引用程序集。工具程序集不会进入模组包。
- 主项目设置 `EnableModBuilder=true`，在需要收集资源的项目引用上设置 `PackModResources="true"`。各项目通过 `GetModResources` 返回文件路径和带 `PathPrefix` 的逻辑路径，`CollectModResources` 在打包前收集这些资源。
- `GenerateConfig` 根据 tML 的构建用途选择默认部署目录，也可通过 `ModOutputDirectory` 指定目录。打包、启用模组和 CI 都使用 `Sources/Everglow/obj/BuildConfig.json` 记录的目录。

## 成品校验

`Test-ModPackage.ps1` 检查包结构、工具依赖、文本、显示名、模块清单和资源。`-CheckBuilder` 用两种游戏版本的标识检查 Release 版工具的序列化结果。在独立的工具仓库运行时，传入 `-SourcesDirectory` 指向对应的 Everglow 源码目录。

用 `-BaselineFile` 指定已有的基准包，可对比资源清单和解压长度。程序集、调试符号和 Info 允许构建差异。XNA 调试信息包含绝对路径，请在同一路径使用相同的源码和 tML 版本构建两个包。
