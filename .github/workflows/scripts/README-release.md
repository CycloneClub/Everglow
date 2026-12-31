# Everglow 发布手册

两个发布工作流通过 GitHub Release 衔接。推送版本标签只会创建草稿。维护者发布正式版后，Steam 工作流读取该 Release 并更新现有工坊条目。任一步骤失败都不会删除已有 Release 或标签。

## 从版本标签到草稿

1. 在 `1.4.4` 上合入发布代码，确认 `Sources/Everglow/build.txt` 中的版本和依赖。限制该分支和 `v*` tag 的创建、移动和删除权限，对工作流及脚本启用受保护的代码审查。两个发布工作流必须在默认分支上可用。
2. 给已合入的提交推送一个新的 `vX.Y.Z` 标签。只接受小写 `v` 和三段数字，每段不能有多余前导零。比如 `v0.9.1` 要求 `build.txt` 和包内版本均为 `0.9.1`。普通分支推送和移动标签不会创建草稿。
3. 等待 **Draft tagged tmod release** 完成。它要求标签提交是 `1.4.4` 的祖先或当前提交，运行现有构建、单元测试、资源审计和服务器加载矩阵，只使用本次运行中经过测试的包。草稿包含 `Everglow.tmod`、`Everglow.tmod.sha256` 和 `release-manifest.json`。工作流为包和清单生成 GitHub 来源证明，需允许 OIDC 和 attestations 写入，创建草稿需 contents 写入。重新执行不会覆盖已有草稿。若上传附件中断，先核对已有草稿和日志，保留人工编辑的内容。
4. 工作流从标签对应提交的 `Sources/Everglow/changelog.txt` 中精确匹配版本。整行标题（如 `v0.9.1 - Yggdrasil Town (Preview)`）用作草稿标题，正文取到下一个版本标题之前，支持中英文 Markdown。缺少对应日志或正文为空时使用双语模板，同一版本重复出现时停止创建草稿。
5. 核对或编辑草稿，点击 **Publish release** 才会公开。编辑 GitHub 草稿不会改变 Steam 的更新日志。手动标记为预发布的 Release 不会上传 Steam。

## Steam 工坊内容

工作流从已核验的标签提交读取 `Sources/Everglow/` 下的三个文件。发布前请在该提交中确认内容。

| 工坊字段 | 来源 | 处理方式 |
| --- | --- | --- |
| 更新日志 | `changelog.txt` | 读取全文，保留历史版本和原有格式 |
| 默认英文描述 | `description_workshop.txt` | 直接采用原文，不自动添加版本摘要 |
| 工坊封面 | `icon_workshop.png` | 通过 `previewfile` 单独上传，不改变游戏内图标 |

日志和英文描述各自须少于 8000 个 UTF-8 字节，PNG 封面须小于 1 MiB。缺少文件或超限会停止发布，日志不会自动截断。中文描述 `description_workshop_zh-Hans.txt` 暂不上传。

## 离线打包

在仓库根目录使用 PowerShell 7.4 以上版本。提供现有 Workshop 条目根目录和一个全新的输出路径。下面的命令只操作本地文件。

```powershell
./.github/workflows/scripts/Test-CiChecks.ps1
./.github/workflows/scripts/New-WorkshopPackage.ps1 `
    -ModFile ./Everglow.tmod `
    -WorkshopDirectory ./CurrentWorkshop `
    -OutputDirectory ./Publish `
    -DryRun
```

- 本地演练默认读取工作区 `Sources/Everglow/` 中的三个工坊文件，也可用 `-SourceDirectory` 指定包含这些文件的目录。禁止将演练目录手动上传。
- 输入需含 `workshop.json` 和至少一个 `年.月/内部名.tmod`。脚本校验条目 ID、格式、包内名称、版本、文件长度、内部校验值和 Info 依赖列表。遇到链接、额外文件、旧式根目录包或未知布局时中止，先人工核实，避免删掉兼容内容。
- 输出的 `Workshop/` 保留原始清单和其他版本，只更新包头指定的 tML Major.Minor。新版本必须高于较早和同一 tML 上的版本，且不得高于更新 tML 的版本。同目录同 SHA256 视为已上传，同版本不同文件会拒绝。查看 `report.json` 的目标路径、旧新版本、哈希和所有保留文件。可在 `publish.vdf` 中核对更新日志、英文描述和封面路径。
- 版本比较参考 [CalculateVersionsData](https://github.com/tModLoader/tModLoader/blob/34c42cdbe34c8f7c4eff72d318710768acd31928/patches/tModLoader/Terraria/Social/Steam/WorkshopSocialModule.TML.cs#L222-L255)。[官方示例](https://github.com/tModLoader/tModLoader/blob/34c42cdbe34c8f7c4eff72d318710768acd31928/.github/workflows/build.yml#L647-L665) 提醒 SteamCMD 会跳过原生发布检查。VDF 不设置标题、标签、可见性、依赖、其他语言或 tML 键值元数据。发布前根据下载的 `.tmod` 检查版本。若旧条目已有版本摘要且显示同一 tML 分支已发布相同或更高版本，也会阻止重复上传或降级。新描述不再提供版本摘要，因此需在游戏内确认 Mod Browser 能识别更新。

## GitHub 与 Steam 配置

**启用 Publish Steam Workshop 后，公开符合标签规则的正式版会自动触发生产上传。** 暂停时在 Actions → Publish Steam Workshop → 右上角菜单选择 **Disable workflow**，恢复时选择 **Enable workflow**。另行检查并取消不再需要的排队中、待审批或运行中的任务。停用 Steam 工作流不影响 GitHub 草稿的生成。

发布事件需要 Actions 写权限来调度 `1.4.4` 上的工作流。实际部署仅在该分支的 dispatch 上运行，使用只读的 Actions、attestations 和 contents 权限。每个环境串行执行。在 Settings → Environments 中配置对应环境，仅允许 `1.4.4` 分支部署，禁止标签、PR 和其他分支。建议配置必需审核人并禁止自行审批。环境审核在作业开始前发生，包含该环境的在线演练。正式环境只需下表中的两个 ID 和两个 Secret，演练也需显式配置目标 ID。

| 环境内的配置 | steam-testing | steam-production |
| --- | --- | --- |
| Variable `STEAM_APP_ID` | `1281930` | `1281930` |
| Variable `STEAM_WORKSHOP_ID` | 独立测试条目的数字 ID | `2906178094` |
| Variable `STEAM_TEST_MOD` | 独立测试模组内部名，不能为 Everglow | 不需要 |
| Variable `STEAM_TEST_SHA256` | 经人工核对的测试包 SHA256 | 不需要 |
| Secret `STEAM_USERNAME` | 测试发布账号 | 正式发布账号 |
| Secret `STEAM_CONFIG_VDF` | 该账号 SteamCMD config.vdf 的 Base64 | 正式账号对应的 Base64 |

按 [Valve 的 CI 登录说明](https://partner.steamgames.com/doc/sdk/uploading) 由账号持有人在隔离目录完成 Steam Guard 登录并确认无需密码可再次使用 SteamCMD。仅将对应配置以单行 Base64 写入目标环境的 Secret，不提交文件、密码或二次验证种子，不将明文或编码内容贴到日志。使用仅具有目标条目更新权限的账号，先确认协作者实际权限。会话失效时在本地重新登录并更换 Secret。发布工作流只在允许写入时把这两项传给 Upload 步骤，认证目录独立于下载和上传目录，结束时移除配置。不要保存客户端目录或原始日志。

### 独立测试条目和生产验收

1. 经授权后另行创建测试模组和测试条目，选择可匿名下载、公开接口可读取的测试可见性。内部名、条目 ID 均须与正式版不同。先通过 tML 原生发布建立旧版本及元数据。
2. 准备匹配稳定版数字版本的独立测试包，由审核人将其 SHA256 固定到测试环境。在发布前将 `<测试内部名>.tmod` 作为额外附件加入已签名的稳定版草稿。请注意此测试附件随 Release 公开。建议在独立演练仓库进行，在发布测试 Release 前禁用 Steam 工作流，发布后再启用并手动选择测试环境。正常 Everglow 三个附件仍须通过来源验证，测试包需要额外核对名称、版本和独立哈希，生产流程永远不选取测试附件。
3. 在 Actions → Publish Steam Workshop → Run workflow 选择 `1.4.4` 和 `steam-testing`，指定已发布稳定版 tag，先保留 `dry_run`。线上演练会读取 Steam 公共信息、匿名下载当前文件、生成差异报告，不需要上传凭据。核对报告后，取消勾选 `dry_run` 再执行即可上传到所选测试条目。
4. 在运行摘要中查看 SteamCMD 的提交结果。若需要确认玩家体验，可在审核通过后手动打开 tML Mod Browser 测试安装和加载。

## Steam 提交结果与重试

- 上传前匿名下载一次现有工坊目录，用于保留 `workshop.json` 和其他 tML 版本，并防止版本回退。相同文件会跳过上传。`report.json` 是打包报告。
- 实际上传仅以 SteamCMD 的进程退出码和返回信息判定。退出码须为 0，并明确返回匹配的条目 ID 和发布成功信息，或确认提交成功。错误提示、其他条目 ID、缺少成功回执都会导致任务失败。
- SteamCMD 报错会标明下载或上传阶段、App ID、条目 ID、退出码和可识别的原因。即便已有成功提示，标准输出或错误输出中的明确失败、任一回执中的错误条目 ID 都会阻止任务通过。原因不明时仅报告已知信息，不打印原始日志、登录参数或凭据。
- 上传后不再下载或查询工坊，不检查更新日志，不轮询审核状态。提交成功时，[Steam 审核](https://help.steampowered.com/en/wizard/HelpWithUGCSubmission/)可能尚未完成，玩家仍可能下载到旧版。
- 如提交结果不明，先在 Steam 核实状态。审核期间不要重复提交。确需重试时，从 Actions 手动选择同一 tag、正确环境和 `1.4.4` 运行，默认仅演练。Steam 失败不影响 GitHub Release。
