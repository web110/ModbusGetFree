# ModbusGetFree

[English](README.md) | [简体中文](README.zh-CN.md) | [Español](README.es.md) | [Français](README.fr.md) | [Русский](README.ru.md) | [Português](README.pt.md) | [Polski](README.pl.md) | [日本語](README.ja.md) | [Deutsch](README.de.md) | [한국어](README.ko.md)

使用 C# / Windows Forms 编写的 Windows Modbus RTU 桌面工具。 参考Modbus Poll。

设计：Jim NI。版权所有 © 2026 Jim NI。采用 [MIT 许可证](LICENSE)。

## 下载与使用

**如果只是想使用本软件，仅下载 [Release 文件夹](Release/) 的内容即可，无需下载源码和测试文件。** 最方便的方法是从 [GitHub 最新 Release](https://github.com/web110/ModbusGetFree/releases/latest) 下载 `ModbusGetFree-update.zip`，完整解压后运行 `ModbusGetFree.exe`。请将 `assets` 文件夹与程序放在同一目录。需要 Windows .NET Framework 4.5 或更高版本。

软件具有**自动升级功能**。在 **帮助 → 关于 ModbusGetFree** 中启用开关后，启动时检查新版，可选择立即升级、后台下载并于下次启动应用，或本次不升级。连接 GitHub 失败后，本次不重试，下次启动再尝试。

## 主界面截图

![ModbusGetFree 中文主界面](assets/screenshots/main-window-zh-CN.png)

截图为连接前的中文主界面。可通过 **Language** 切换界面语言。

## 界面语言

默认语言为 **英语**。通过 **Language** 可切换英语、简体中文、西班牙语、法语、俄语、葡萄牙语、波兰语、日语、德语、韩语。语言选择会自动保存，下次启动恢复；菜单快捷键及 Modbus 数据保持不变。

## 运行与构建

运行 `ModbusGetFree.exe` 即可启动。使用 PowerShell 执行 `./build.ps1`，通过 Windows .NET Framework 编译器构建。无需安装其他运行时包。可在 VS Code 中打开此文件夹，编辑 `src` 目录下的 C# 源文件。

## 功能

- 串口 RTU 连接、共享串口调度、独立数据窗口，以及无需硬件的演示从站。
- 支持 FC01/02/03/04 轮询，以及 FC05/06/15/16/17/22/23 操作窗口。
- 单次写入：选择线路功能码（05/15 或 06/16）、查看结果，并可选择在成功后关闭窗口。
- 批量写入：线圈勾选列表、寄存器值列表、28 种组合数据类型/字节序选项、类型化编辑，以及值列表的打开与保存。
- 功能码 05/06/15/16/17/22/23 手动发送会等待当前通信完整结束，期间暂停同一串口上所有窗口的新轮询请求，手动回复、错误或超时后恢复原轮询状态。调度定时器持续运行，到期轮询不会累计补发；广播写入无需等待回复。
- FC22：AND/OR 掩码，提供 32 个独立位控件。
- FC23：读写范围分别设置、类型化写入编辑，以及独立的读取结果。
- 独立显示格式、缩放、字体和颜色设置，以及图表、通信流量捕获和原始数据测试中心。
- 数据窗口可保存为 `.mpdoc` 或 `.mbp`，工作区保存为 `.mprtu`。MBP 保存保留原内部版本，另存为可选 v7、v9、v12 XML。MBP 当前支持 FC03/04、1～125 个寄存器，以及已验证的全部 28 种显示格式/字节序组合；不支持的设置会拒绝或明确提示。详见 [v1.11 发布说明](https://github.com/web110/ModbusGetFree/releases/tag/v1.11)。

应用程序内置“帮助主题”。本 README 是开发者文档，不会从应用程序的“帮助”菜单链接打开。

## 工作区与串口读写

- 普通启动进入空白工作区。新建或打开数据窗口后显示 Edit、Setup、Functions、Display 和 Window，关闭最后一个数据窗口后隐藏这些菜单。空白时仍可打开文件及设置连接。
- 自动轮询期间可用 F8 打开读写定义。F6 单次读写等待当前通信结束后发送。英文界面的串口收发超时分别显示 `Transmit timeout.` 和 `Response timeout.`。
- 串口 RTU 的 FC01–04 支持 Slave ID 0，客户端会等待设备回复。ID 0 写入按广播处理。MBP v7、v9、v12 可保存和打开含 ID 0 的读定义。
- 对标行为和验证范围见 [Setup 与地址 0](docs/requirements/REQ-20261204-setup-menu-fixes.md) 和 [空白工作区](docs/requirements/REQ-20261204-empty-workspace-menus.md)。

## 资源文件

原始 MBGF 四字母产品图标位于 `assets/branding`。`assets/icons/active` 中的工具栏 PNG 文件是可编辑的应用程序资源。本项目不包含提取的第三方图标、资源转储或比对文档。

## 测试

运行 `./test-ui-regression.ps1` 可执行界面和语言回归检查，涵盖 100 种语言切换组合、工具提示恢复、用户数据保持及语言设置保存。运行 `./test.ps1` 可执行含 RTU 协议测试的完整套件。测试使用独立的临时窗口和演示从站，不会向硬件写入数据。测试套件涵盖协议请求与验证、操作对话框、串口发现、显示格式、字体、图标和窗口行为。生成的可执行文件、日志和截图保存在按日期命名的 `tests/run` 子目录中，该目录已从 Git 中排除。`tests` 中的 `.cs` 文件是测试源代码，属于已发布项目的一部分。

## GitHub

“关于”对话框从 `github-repository.txt` 读取项目 URL。发布仓库后，请将此文件设置为对应的 HTTPS GitHub URL。请勿将凭据或用户项目文件放入此仓库。

## 自动升级

在 **Help → About ModbusGetFree（帮助 → 关于）** 中打开“允许自动升级”开关（默认关闭）。有新版本时可选择“立即升级”“后台升级”（下载后下次启动应用，选择仅本次有效）或“本次不升级”。详见[升级与发布说明](UPDATES.md)。

每次启动只检查一次 GitHub。连接失败或超时后，本次运行不重连、不重试，等下次启动再尝试，不影响串口通信。

## 数据接口

通过 **帮助 → 数据接口** 启用本机只读快照接口。`ai` 文件夹提供演示页、Python MCP 桥接脚本和[连接说明](ai/README.zh-CN.md)，请与程序放在同一目录。接口默认关闭，不增加设备轮询，不提供寄存器写入功能。

## v1.14 便携版

二进制 MBP 末尾的多寄存器格式超出读取范围且续位标记完整时，范围内剩余各字显示为 16 位十六进制。另存时会写入该显示格式。需要完整浮点值时，请先核对设备地址表再调整数量和格式。
