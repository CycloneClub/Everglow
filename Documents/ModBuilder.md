# ModBuilder 的来源和维护

普通贡献者只需克隆或拉取 Everglow，打开根目录的 `Everglow.sln`。三个工具项目都在 Build Tools 文件夹下，源码是普通 Git 文件，无需初始化子模块。构建与验证命令见 [Fork 的构建说明](../Tools/ModBuilder/docs/Everglow.md)。

## 仓库边界

- [Solaestas 的原仓库](https://github.com/Solaestas/Solaestas.tModLoader.ModBuilder) 保留为上游。首次导入以 `1f33b85c6c780f36ce699b3298fdfcb0acaa602e` 为基础。MIT 许可见 [LICENSE.txt](../Tools/ModBuilder/LICENSE.txt)。上游附带的第三方库沿用各自许可。
- [CycloneClub/ModBuilder](https://github.com/CycloneClub/ModBuilder) 的 `build/everglow` 分支维护工具调整，包括源码项目引用、着色器进程、1.4.4 和 1.4.5 显示名以及可选的工坊源码目录。
- Everglow 通过 Git Subtree 在 `Tools/ModBuilder/` 保留整个工具仓库和合并历史。上游的独立解决方案和示例不参与 Everglow 的编译。MSBuild 入口、跨项目资源收集、版本处理和成品校验均由 Fork 提供。Everglow 只声明项目、模块、资源范围与项目引用。
- 入口沿用上游的 [props](../Tools/ModBuilder/ModBuilder/build/Solaestas.tModLoader.ModBuilder.props) 和 [targets](../Tools/ModBuilder/ModBuilder/build/Solaestas.tModLoader.ModBuilder.targets)。同步时一并核对 `Sources/Directory.Build.props`、`.github/workflows/Directory.Build.props` 与 `Sources/Directory.Build.targets` 中的导入路径。

## 维护 Fork

在独立的 ModBuilder 克隆中执行。确认 `origin` 指向组织 Fork。只有首次配置才需要增加 `upstream`。合并前先检视上游变更，在工作区干净时操作。

```powershell
git remote -v
git remote add upstream https://github.com/Solaestas/Solaestas.tModLoader.ModBuilder.git
git switch build/everglow
git pull --ff-only origin build/everglow
git fetch upstream master
git log --oneline HEAD..upstream/master
git merge upstream/master
```

解决冲突后检查 1.4.4 的单名、1.4.5 的多语言字段、资源路径和工具项目输出。先从本地工具仓库在临时 Everglow 分支试合并和构建。通过后再将已经审查的提交推到 Fork。

```powershell
git push origin build/everglow
```

## 同步到 Everglow

维护者在干净的 Everglow 分支中先获取并审查目标提交。复用已存在的子树，不使用 `--squash`。直接按已审查的提交合并可以避免测试期间远程分支移动。

```powershell
git fetch https://github.com/CycloneClub/ModBuilder.git build/everglow
$revision = git rev-parse FETCH_HEAD
git log --oneline HEAD..$revision
git subtree merge --prefix=Tools/ModBuilder $revision
git merge-base --is-ancestor $revision HEAD
git diff --exit-code "$revision^{tree}" HEAD:Tools/ModBuilder
```

若有差异，检查是否有人在 Everglow 内直接改动了子树。构建工具修复先提交到 Fork，再同步到 Everglow。合并后按 [Fork 的构建说明](../Tools/ModBuilder/docs/Everglow.md) 执行 Release 构建、单元测试和成品校验。合并到长期分支时保留合并提交，压缩合并会丢失作为第二父提交引入的工具历史。

## 核对首次导入

Everglow 的第一父提交历史中，首次引入分两步完成。第一步原样导入 Solaestas 的完整仓库，仅新增 `Tools/ModBuilder/`，保留原始编码、示例、许可和上游历史。第二步合并 CycloneClub 的适配，统一文件编码，接入构建入口并移除旧的 Everglow.Tasks。两次合并各自的第二父提交分别指向上游和 Fork。

在首次适配提交上运行以下命令。第一条差异列出工具侧的全部改动，后两条应当没有输出。

```powershell
$upstream = '1f33b85c6c780f36ce699b3298fdfcb0acaa602e'
$fork = '96624d7ea754d4f30d17f88b9462dde56eb11745'
git diff --stat $upstream $fork
git diff --exit-code "$upstream^{tree}" 'HEAD^1:Tools/ModBuilder'
git diff --exit-code "$fork^{tree}" 'HEAD:Tools/ModBuilder'
```
