# REQ-20261224-csv-display

- 编号及名称：REQ-20261224-csv-display
- 提出日期：2026-12-24
- 状态：已验证待验收
- 背景与目标：CSV逐地址输出原始字，需和 Excel 日志一致
- 使用场景：ReadEC.mbp 开启 Log...
- 功能范围：实时 CSV
- 不包含的内容：一次性导出和通信报文日志
- 输入、输出与界面行为：前三行工程、参数和别名，其后时间加显示值
- 兼容性和异常处理要求：UTF8 BOM，转义逗号和引号，分组变化停止
- 验收标准（可观察、可验证）：六个字三项浮点，一次一行，无续字列
- 待确认问题与暂定假设：按 Modbus Poll 9.2.2.1343 已观察 Excel 布局，未单独对标 CSV 文件
- 用户确认记录：2026-12-24 用户要求 Log... 同样修改
- 实现方案及涉及模块：DataWindow.Logging 与 ExcelLog 共享轮询定义和分组规则
- 验证计划：显示回归、ReadEC 文件回读、全套测试及打包
- 需求变更记录（日期、原因、影响、确认结果）：暂无
- 最终修改内容：按 GroupStarts 写 DisplayGroup，复用轮询说明。旧版逐字脚本需调整
- 验证结果与证据：test.ps1 18组通过，tests/run/Csv122/Probe.exe 加载 ReadEC.mbp 模拟两行，Python csv 回读四列和带逗号引号别名通过。make-update-package.ps1 和 verify-release.ps1 -Tag v1.22 通过
- 未验证事项及已知限制：待联机
- 交付位置：Release/RTUDesk.exe 和 Release/RTUDesk-update.zip，未发布
基线 main eccd92d，保留既有 v1.19 至 v1.21 源码、测试、说明、需求、EXE 和旧审查报告。

