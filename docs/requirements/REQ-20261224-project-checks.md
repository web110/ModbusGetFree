# REQ-20261224-project-checks

- 编号及名称：REQ-20261224-project-checks 项目检查与发布验证
- 提出日期：2026-12-24
- 状态：待验收
- 背景与目标：v1.14 记录未遵循模板，本地与远端提交不一致。让交付前检查可以重复执行。
- 使用场景：建立需求、提交前检查、推送及拉取请求检查、打包后核验。
- 功能范围：新增三个 PowerShell 脚本及一个 Windows GitHub Actions 工作流。
- 不包含的内容：不修改客户端，不替换旧版文档，不安装本机钩子或改仓库权限，不自动发布。
- 输入、输出与界面行为：输入简短名称或 Git 基线，输出标准文件或检查结果，失败返回非零。
- 兼容性和异常处理要求：Windows PowerShell 5.1，UTF-8。禁止覆盖已有需求。Git 错误直接报告，不改用远端写入。
- 验收标准（可观察、可验证）：生成文件包含模板全部字段；重复创建、残缺记录和错误包应失败；真实 v1.14 包通过；工作流检查变更及测试。
- 待确认问题与暂定假设：按开发工具变更处理，不递增客户端版本。分支保护需单独配置。
- 用户确认记录：2026-12-24 用户确认增加建议的四个文件并提交推送，GitHub 问题不得绕过。
- 实现方案及涉及模块：new-requirement.ps1 从模板生成，check-project.ps1 按差异检查，verify-release.ps1 比对版本和内容，.github/workflows/project-check.yml 在 Windows 上运行。
- 验证计划：在隔离目录验证生成、错误拒绝、版本与 ZIP 校验；检查工作流语法和 Git 基线。
- 需求变更记录（日期、原因、影响、确认结果）：无。
- 最终修改内容：从模板生成 19 项字段；本地检查暂存区，CI 比对基线和检出提交；检查版本、便携文件、ZIP 清单和逐文件 SHA-256；工作流运行三个测试脚本并重新打包。AGENTS.md 补充命令和检查清单。
- 验证结果与证据：PowerShell 7.7 隔离测试通过生成、重复保护、缺字段、缺需求、错误标签和夹带 preferences.xml 拒绝测试。verify-release.ps1 -Tag v1.14 校验原包通过。工作流 YAML 解析通过。tests/run/ci-check-1798087776189/tests/run/20261224-125206/verification.txt 记录 RTU 165 项 Exit 0。tests/run/mgf-check-1798087776189 中单独运行 test-updates.ps1 95 项、test-ui-regression.ps1 11 组及重新打包验证通过。
- 未验证事项及已知限制：原沙箱会话无法写 .git/FETCH_HEAD 和 .git/index.lock，HTTPS_PROXY 127.0.0.1:7806 连接超时。本地 main 为 0ec64e3，未提交、推送或在 GitHub 运行。Windows PowerShell 5.1 启动脚本时授权失败，仅验证了 pwsh。临时长路径下更新测试失败，改用项目内隔离目录通过，长路径根因未确认。
- 交付位置：项目根目录及 .github/workflows/。
完整运行 check-project.ps1 -Base <基线> -RunTests 时，test.ps1 在 RTU 报告已生成后持续等待，已中止。单独测试结果不代表整条 CI 流程通过。

2026-12-24 续办：用户授权提交并推送 GitHub。原沙箱写入及网络限制在本地会话未复现。已从 0ec64e3 快进至 596a1006ca9416d4386e24488ba792eee0d47d08，远端已含 v1.14，另有个人偏好、旧审查报告及换行差异，均排除。仅提交协作约定、检查工具、工作流和本记录。pwsh -File ./verify-release.ps1 -Tag v1.14 通过，ZIP SHA-256 为 32A7D65B18768C0E276E1ADF72744F579FB0E6631AF8A6B0FF67842B6409A775。完整 CI 及用户验收待验证。
git diff --cached --check 和 pwsh -File ./check-project.ps1 通过（6 个文件、1 项需求）。git push origin main 成功，git fetch origin main 后 git rev-parse HEAD origin/main 与 git ls-remote origin refs/heads/main 均为 75389e88d11e7be122f05f6dc4669ae0afa4ed33。推送后仅剩两处偏好文件和旧报告，本条为本地补记。未发布正式 Release。
