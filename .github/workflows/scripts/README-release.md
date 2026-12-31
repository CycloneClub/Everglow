# Everglow 发布手册

两个发布工作流通过 GitHub Release 衔接。推送版本标签只会创建草稿。维护者发布正式版后，Steam 工作流读取该 Release 并更新现有工坊条目。任一步骤失败都不会删除已有 Release 或标签。

## 默认分支与迁移

普通构建自动运行于默认分支的推送和以默认分支为目标的 PR，其他分支的自动任务会跳过。手动构建仍可选择分支。分支构建与默认分支比较，标签发布在验证提交归属后复用同一套构建和测试。

工作流从 GitHub 事件读取默认分支，无需额外配置变量。创建草稿和上传前会向 GitHub 复核当前默认分支。若等待期间切换了分支，旧任务会停止。请在新默认分支上重新发起操作，避免重跑保留旧事件的任务。

迁移时先确认新分支包含这套工作流和脚本，再切换 GitHub 默认分支。同步调整分支保护和两个 Steam Environment 的部署分支限制，移除存档分支的部署权限。存档分支以及旧标签内的历史工作流不会随默认分支设置自动改写。

## 从版本标签到草稿

1. 在 GitHub 默认分支上合入发布代码，确认 `Sources/Everglow/build.txt` 中的版本和依赖。限制该分支和 `v*` tag 的创建、移动和删除权限，对工作流及脚本启用受保护的代码审查。两个发布工作流必须在默认分支上可用。
2. 给已合入的提交推送一个新的 `vX.Y.Z` 标签。只接受小写 `v` 和三段数字，每段不能有多余前导零。比如 `v0.9.1` 要求 `build.txt` 和包内版本均为 `0.9.1`。普通分支推送和移动标签不会创建草稿。
3. 等待 **Draft tagged tmod release** 完成。它要求标签提交是默认分支的祖先或当前提交，运行现有构建、单元测试、资源审计和服务器加载矩阵，只使用本次运行中经过测试的包。草稿包含 `Everglow.tmod`、`Everglow.tmod.sha256` 和 `release-manifest.json`。工作流为包和清单生成 GitHub 来源证明，需允许 OIDC 和 attestations 写入，创建草稿需 contents 写入。重新执行不会覆盖已有草稿。若上传附件中断，先核对已有草稿和日志，保留人工编辑的内容。
4. 工作流从标签对应提交的 `Sources/Everglow/changelog.txt` 中精确匹配版本。整行标题（如 `v0.9.1 - Yggdrasil Town (Preview)`）用作草稿标题，正文取到下一个版本标题之前，支持中英文 Markdown。缺少对应日志或正文为空时使用双语模板，同一版本重复出现时停止创建草稿。
5. 核对或编辑草稿，点击 **Publish release** 才会公开。编辑 GitHub 草稿不会改变 Steam 的更新日志。手动标记为预发布的 Release 不会上传 Steam。

## 工坊发布 Action

两个工作流的 `setup`、准备和上传步骤统一使用 [CycloneClub/tmodloader-workshop-publish@v1](https://github.com/CycloneClub/tmodloader-workshop-publish/tree/v1)。该主版本标签会跟随通过离线测试的稳定 1.x 版本，跨主版本升级需要人工审核并同步修改四处引用。草稿和来源验证通过 `setup` 提供的 PowerShell 模块读取包内元数据。Everglow 负责 Release 来源证明、哈希、目标条目、环境和分支策略。

`@v1` 是可移动引用。Action 仓库的标签写入者能改变接触 Steam 凭据的代码。请限制标签写权限并审查发布变更，详见 [Action 版本与权限说明](https://github.com/CycloneClub/tmodloader-workshop-publish#versioning-and-release-permissions)。如需锁定代码，可将四处引用同步改为已审查的完整提交 SHA。Everglow 的版本标签和包来源证明仍由本仓库校验。

Steam 工作流从标签提交的 `Sources/Everglow/` 读取完整 `changelog.txt`、英文 `description_workshop.txt` 和 `icon_workshop.png`，与通过验证的模组一起交给 Action。中文描述保持原样。工坊目录结构、版本限制、离线打包和回执诊断见 [Action 手册](https://github.com/CycloneClub/tmodloader-workshop-publish#content-and-version-checks)。

通用 Action 支持单次调用和可选工坊文件。Everglow 分两步调用，通过 `with` 显式传入模组、描述、更新日志和图标的独立路径，以及已批准的内部名、版本和 SHA256。准备步骤不接收 Steam Secret。只有需要更新且关闭演练时才再次检查发布来源并向上传步骤传递凭据。仅存档准备步骤返回的 `report.json`。

## GitHub 与 Steam 配置

**启用 Publish Steam Workshop 后，公开符合标签规则的正式版会自动触发生产上传。** 暂停时在 Actions → Publish Steam Workshop → 右上角菜单选择 **Disable workflow**，恢复时选择 **Enable workflow**。另行检查并取消不再需要的排队中、待审批或运行中的任务。停用 Steam 工作流不影响 GitHub 草稿的生成。

发布事件需要 Actions 写权限来调度默认分支上的工作流。实际部署仅在该分支的 dispatch 上运行，使用只读的 Actions、attestations 和 contents 权限。每个环境串行执行。在 Settings → Environments 中配置对应环境，仅允许当前默认分支部署，禁止标签、PR 和其他分支。建议配置必需审核人并禁止自行审批。环境审核在作业开始前发生，包含该环境的在线演练。正式环境只需下表中的两个 ID 和两个 Secret，演练也需显式配置目标 ID。

| 环境内的配置 | steam-testing | steam-production |
| --- | --- | --- |
| Variable `STEAM_APP_ID` | `1281930` | `1281930` |
| Variable `STEAM_WORKSHOP_ID` | 独立测试条目的数字 ID | `2906178094` |
| Variable `STEAM_TEST_MOD` | 独立测试模组内部名，不能为 Everglow | 不需要 |
| Variable `STEAM_TEST_SHA256` | 经人工核对的测试包 SHA256 | 不需要 |
| Secret `STEAM_USERNAME` | 测试发布账号 | 正式发布账号 |
| Secret `STEAM_CONFIG_VDF` | 该账号 SteamCMD config.vdf 的 Base64 | 正式账号对应的 Base64 |

按 [Action 登录说明](https://github.com/CycloneClub/tmodloader-workshop-publish#inputs) 准备独立 SteamCMD 会话，只将用户名和单行 Base64 配置写入对应环境的 Secret。会话过期后在本地重新登录并更新 Secret。

### 独立测试条目和生产验收

1. 经授权后另行创建测试模组和测试条目，选择可匿名下载、公开接口可读取的测试可见性。内部名、条目 ID 均须与正式版不同。先通过 tML 原生发布建立旧版本及元数据。
2. 准备匹配稳定版数字版本的独立测试包，由审核人将其 SHA256 固定到测试环境。在发布前将 `<测试内部名>.tmod` 作为额外附件加入已签名的稳定版草稿。请注意此测试附件随 Release 公开。建议在独立演练仓库进行，在发布测试 Release 前禁用 Steam 工作流，发布后再启用并手动选择测试环境。正常 Everglow 三个附件仍须通过来源验证，测试包需要额外核对名称、版本和独立哈希，生产流程永远不选取测试附件。
3. 在 Actions → Publish Steam Workshop → Run workflow 选择当前默认分支和 `steam-testing`，指定已发布稳定版 tag，先保留 `dry_run`。线上演练会读取 Steam 公共信息、匿名下载当前文件、生成差异报告，不需要上传凭据。核对报告后，取消勾选 `dry_run` 再执行即可上传到所选测试条目。
4. 在运行摘要中查看 SteamCMD 的提交结果。若需要确认玩家体验，可在审核通过后手动打开 tML Mod Browser 测试安装和加载。

## Steam 提交结果与重试

- 成功只表示 SteamCMD 确认提交。若提交失败，在上传步骤查看退出码和可识别的错误原因。
- 上传后不再下载或查询工坊，不检查更新日志，不轮询审核状态。提交成功时，[Steam 审核](https://help.steampowered.com/en/wizard/HelpWithUGCSubmission/)可能尚未完成，玩家仍可能下载到旧版。
- 如提交结果不明，先在 Steam 核实状态。审核期间不要重复提交。确需重试时，从 Actions 手动选择同一 tag、正确环境和当前默认分支运行，默认仅演练。Steam 失败不影响 GitHub Release。
