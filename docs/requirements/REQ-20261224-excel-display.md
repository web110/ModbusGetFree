# REQ-20261224-excel-display

- 编号及名称：REQ-20261224-excel-display
- 提出日期：2026-12-24
- 状态：已验证，待用户验收
- 背景与目标：Excel Log 直接输出原始字，需与表格一致
- 使用场景：从站4功能03读取浮点数并开启Excel日志
- 功能范围：仅Excel实时日志
- 不包含的内容：CSV、通信、已有工作簿
- 输入、输出与界面行为：保留地址及前三列，按当前显示写值
- 兼容性和异常处理要求：保留原异常处理，长数字保留文本
- 验收标准（可观察、可验证）：浮点显示精度一致，续字为--，无拆分原值
- 待确认问题与暂定假设：沿用地址布局，续字与界面一致
- 用户确认记录：2026-12-24 用户截图及明确要求记录显示值
- 实现方案及涉及模块：ExcelLog 复用 DisplayGroup，数值按不变区域解析
- 验证计划：DisplayFixTests、test.ps1、打包校验
- 需求变更记录（日期、原因、影响、确认结果）：暂无
- 最终修改内容：ExcelLog.DisplayCell 复用界面精度，增加 DisplayFixTests 回归
- 验证结果与证据：test.ps1 全18组通过，tests/run/Excel120/Probe.exe 独立Excel COM回读 0.560168、1785.18、0.560168 均为Double，续列均为--。make-update-package.ps1 和 verify-release.ps1 -Tag v1.20 通过
- 未验证事项及已知限制：未连接设备，未覆盖所有显示格式，未发布
- 交付位置：Release/RTUDesk.exe 和 Release/RTUDesk-update.zip
基线 main eccd92d，保留既有两个 EXE、AppBrand、UpdateService、test 和 UI 脚本、ProductTests、AboutIcon、1.19 说明与需求及旧审查报告。

## 2026-12-24 续办 v1.21
用户确认按 ReadEC.mbp 实际输出调整。基线 eccd92d，保留以上改动和 v1.20 源码、测试及说明。Modbus Poll 9.2.2.1343 工作簿2 实测三行表头，六个寄存器仅有三个数值列。替代原先续字占列的假设。ExcelLog 使用 GroupStarts 映射别名及显示值，A 列时间，第四行开始。标题默认文档名，空别名留空。仅调整输出，不改采集与设置。验收用实际 MBP 和模拟数据回读 Excel，运行全套测试及打包检查。
v1.21 已实现待验收。src/ExcelLog.cs 按分组写列，时间显示到毫秒，轮询定义或分组改变时停止防止错列。test.ps1 18 组通过。tests/run/Excel121/Probe.exe 加载 Beef_TM1031_STM8/ReadEC.mbp，三个 Float32，Excel COM 两行回读 B:D 为 0.55872、1789.79、0.55872，E 空。make-update-package.ps1、verify-release.ps1 -Tag v1.21 通过。交付 Release/RTUDesk.exe 和 Release/RTUDesk-update.zip。未实测 RTUDesk 设备轮询、其他格式的 Excel 对标及参考时间精度，未发布。
