<p align="center"><img src="mac/AppIcon.png" width="128" alt="WRead"></p>

<h1 align="center">WRead</h1>

<p align="center">
  安静、好看的 PDF / EPUB / TXT 阅读器 · A calm, good-looking reader for PDF, EPUB and TXT<br>
  Windows · macOS
</p>

<p align="center">
  <a href="#中文">中文</a> ·
  <a href="#english">English</a> ·
  <a href="https://github.com/bofan7/WRead/releases/latest">下载 Download</a>
</p>

![WRead](docs/images/windows-day.png)

| 搜索 · Search | 护眼提醒 · Eye-rest reminder |
|---|---|
| ![搜索](docs/images/windows-search.png) | ![护眼提醒](docs/images/windows-rest.png) |
| **夜间主题 · Night theme** | **English interface** |
| ![夜间](docs/images/windows-night.png) | ![English](docs/images/windows-english.png) |

<p align="center"><b>macOS</b></p>

| 阅读 · Reading | 护眼提醒 · Eye-rest reminder | English · 夜间 Night |
|---|---|---|
| ![macOS](docs/images/macos-reading.png) | ![macOS 护眼提醒](docs/images/macos-rest.png) | ![macOS English](docs/images/macos-english.png) |

---

## 中文

### 下载

| 系统 | 下载 | 说明 |
|---|---|---|
| Windows 10 / 11 | [WRead.exe](https://github.com/bofan7/WRead/raw/main/WRead.exe) | 下载后双击即可，无需安装。也在仓库根目录里，clone 或下载 ZIP 后直接运行 `WRead.exe`。 |
| macOS（Apple 芯片 M1–M4） | [WRead-macOS-arm64.dmg](https://github.com/bofan7/WRead/releases/latest/download/WRead-macOS-arm64.dmg) | macOS 12 或更新版本 |
| macOS（Intel 芯片） | [WRead-macOS-x64.dmg](https://github.com/bofan7/WRead/releases/latest/download/WRead-macOS-x64.dmg) | macOS 12 或更新版本 |

不知道 Mac 是哪种芯片：点左上角苹果菜单 →“关于本机”，“芯片”一栏写着 Apple M 系列就选 arm64，写着 Intel 就选 x64。

**macOS 第一次打开**：WRead 没有经过 Apple 公证，第一次打开会被系统拦下。

1. 打开 `.dmg`，把 WRead 拖进“应用程序”。
2. 在“应用程序”里右键点 WRead，选“打开”，再点“打开”。
3. 如果还是打不开：打开“系统设置 → 隐私与安全性”，往下找到 WRead，点“仍要打开”。

之后就可以像普通应用一样打开了。

### 功能

- **三种格式**：PDF、EPUB、TXT。TXT 自动识别 UTF-8 / GBK 编码和章节标题，支持“第一章”“第十二回”“卷三”“序章”“番外”“Chapter 1”等几十种写法。
- **多标签**：每本书一个标签，像 IDE 一样在顶部切换；关闭程序后下次打开会恢复。
- **目录与书签**：左侧显示章节目录（PDF 显示页码），可以给任意一页加书签。
- **全文搜索**：TXT / EPUB 全文搜索，所有结果高亮，逐个跳转。
- **三种布局**：连续滚动、单页、双页；缩放 25%–400%，或自动适合页宽、整页。
- **阅读主题**：日间、暖纸、夜间，可自定义背景色和文字色，PDF 也会跟着变色。
- **字体**：宋体、黑体、楷体，可调字号和行距。macOS 自带的楷体（Kaiti SC）需要先在“字体册”里下载，没下载时用宋体代替。
- **复制文字**：选中正文复制，Windows 版可以跨页拖动选择。
- **今日阅读时间**：只在打开了书、窗口在前台时计时，每天凌晨 2 点重新计算，可关闭。
- **护眼提醒**：每连续阅读 30 分钟，提醒你看向远处 20 秒，带倒计时，可关闭。
- **中文 / English**：右上角的 `EN` / `中` 按钮切换界面语言，默认中文。
- **记住进度**：每本书记住读到的位置。

### 怎么用

- **打开书**：点右上角“打开文件”（可多选），或者把文件拖进窗口。Windows 上还可以在资源管理器里复制文件，回到 WRead 按 Ctrl+V；macOS 上可以在访达里右键 →“打开方式”→ WRead。
- **翻页**：滚动鼠标或触控板；底部工具栏可以翻页、输入页码、缩放和加书签。
- **目录**：点左侧章节跳转；切到“书签”查看加过书签的页。
- **搜索**：按 Ctrl+F（macOS 为 ⌘F），输入要找的词，Enter 下一个，Shift+Enter 上一个。
- **阅读设置**：点右上角“阅读设置”，调整主题、布局、字体、字号、行距，以及计时和护眼提醒的开关。

#### 快捷键

| 操作 | Windows | macOS |
|---|---|---|
| 打开文件 | Ctrl+O | ⌘O |
| 切换标签 | Ctrl+Tab / Ctrl+Shift+Tab | ⌃Tab / ⌃⇧Tab |
| 关闭标签 | Ctrl+W、鼠标中键 | ⌘W、鼠标中键 |
| 搜索 | Ctrl+F，F3 / Shift+F3 | ⌘F，⌘G / ⌘⇧G |
| 加书签 | Ctrl+D | ⌘D |
| 上一页 / 下一页 | ← / →，PageUp / PageDown | ← / → |
| 缩放 | Ctrl+滚轮、Ctrl+加减号，Ctrl+0 自动 | ⌘+ / ⌘−，⌘0 自动 |
| 全屏 | F11，Esc 退出 | ⌃⌘F，Esc 退出 |

### 隐私

WRead 不联网，不收集任何数据。阅读进度和设置只保存在本机：Windows 在 `%LocalAppData%\WRead\reader.xml`，macOS 在 `~/Library/Application Support/WRead/reader.xml`。

### 从源码构建

- **Windows**：只需要 Windows 10/11 自带的 .NET Framework 4.x，不需要 Visual Studio 或 .NET SDK。
  ```powershell
  .\build.ps1                          # 生成 WRead.exe
  .\tests\check.ps1                    # 运行自动化测试
  powershell -STA -File tests\screenshots.ps1   # 重新生成 README 截图
  ```
- **macOS**：需要 .NET 8 SDK。macOS 版在 `mac/`，界面用 Avalonia，PDF 用 PDFium；读书、章节识别、计时和界面文字和 Windows 版共用 `src/` 里的代码。
  ```bash
  dotnet publish mac/WRead.Mac.csproj -c Release -r osx-arm64 --self-contained true -o publish
  bash mac/package.sh osx-arm64 publish          # 生成 dist/WRead.app 和 dmg
  dist/WRead.app/Contents/MacOS/WRead --self-test selftest   # 自检并保存截图
  ```
- 每次推送，GitHub Actions 都会在 Apple 芯片和 Intel 两种 Mac 上构建并自检；推送 `v*` 标签时自动发布 Release。

### 许可证

[MIT](LICENSE)：可以自由使用、修改和分发，包括商用，只需保留版权声明。

---

## English

### Download

| System | Download | Notes |
|---|---|---|
| Windows 10 / 11 | [WRead.exe](https://github.com/bofan7/WRead/raw/main/WRead.exe) | Download and double-click; nothing to install. It is also in the repository root, so after a clone or ZIP download just run `WRead.exe`. |
| macOS (Apple silicon, M1–M4) | [WRead-macOS-arm64.dmg](https://github.com/bofan7/WRead/releases/latest/download/WRead-macOS-arm64.dmg) | macOS 12 or later |
| macOS (Intel) | [WRead-macOS-x64.dmg](https://github.com/bofan7/WRead/releases/latest/download/WRead-macOS-x64.dmg) | macOS 12 or later |

Not sure which Mac you have? Open the Apple menu → About This Mac. If "Chip" says Apple M-something, take arm64; if it says Intel, take x64.

**First launch on macOS**: WRead is not notarised by Apple, so macOS blocks it the first time.

1. Open the `.dmg` and drag WRead to Applications.
2. In Applications, right-click WRead, choose Open, then Open again.
3. If it is still blocked, open System Settings → Privacy & Security, scroll down to WRead and click Open Anyway.

After that it opens like any other app.

### Features

- **Three formats**: PDF, EPUB and TXT. TXT files are read as UTF-8 or GBK automatically, and chapter headings are found in dozens of styles, from 第一章 and 卷三 to Chapter 1 and Prologue.
- **Tabs**: one tab per book, switched along the top like an IDE, and reopened next time.
- **Contents and bookmarks**: chapters on the left (page numbers for PDF), and a bookmark on any page.
- **Search**: full-text search in TXT and EPUB, with every match highlighted.
- **Three layouts**: continuous scrolling, single page, two-page spread; zoom from 25% to 400%, or fit width or the whole page.
- **Themes**: day, sepia and night, with your own paper and text colours. PDF pages are recoloured too.
- **Fonts**: serif (Song), sans (Hei) and Kai, with adjustable size and line spacing. On macOS, Kaiti SC has to be downloaded in Font Book first; until then Song is used.
- **Copy text**: select and copy; on Windows a selection can run across pages.
- **Reading time today**: counted only while a book is open and the window is in front, starting again at 2:00 each day. It can be turned off.
- **Eye-rest reminder**: after 30 minutes of reading, a reminder to look into the distance for 20 seconds, with a countdown. It can be turned off.
- **中文 / English**: the `EN` / `中` button at the top right switches the interface language. Chinese is the default.
- **Reading position**: each book remembers where you were.

### How to use

- **Open books**: click Open at the top right (you can pick several), or drop files on the window. On Windows you can also copy files in Explorer and press Ctrl+V in WRead; on macOS, right-click a file in Finder → Open With → WRead.
- **Turn pages**: scroll with the mouse or trackpad; the toolbar at the bottom turns pages, takes a page number, zooms and adds bookmarks.
- **Contents**: click a chapter on the left to jump to it; switch to Bookmarks to see your bookmarked pages.
- **Search**: press Ctrl+F (⌘F on macOS), type a word, then Enter for the next match and Shift+Enter for the previous one.
- **Settings**: click Settings at the top right for theme, layout, font, text size and line spacing, and to turn reading time and the eye-rest reminder on or off.

#### Keyboard shortcuts

| Action | Windows | macOS |
|---|---|---|
| Open files | Ctrl+O | ⌘O |
| Switch tabs | Ctrl+Tab / Ctrl+Shift+Tab | ⌃Tab / ⌃⇧Tab |
| Close tab | Ctrl+W, middle click | ⌘W, middle click |
| Search | Ctrl+F, F3 / Shift+F3 | ⌘F, ⌘G / ⌘⇧G |
| Bookmark | Ctrl+D | ⌘D |
| Previous / next page | ← / →, Page Up / Page Down | ← / → |
| Zoom | Ctrl+wheel, Ctrl+plus/minus, Ctrl+0 for automatic | ⌘+ / ⌘−, ⌘0 for automatic |
| Full screen | F11, Esc to leave | ⌃⌘F, Esc to leave |

### Privacy

WRead never goes online and collects nothing. Reading positions and settings stay on your computer: `%LocalAppData%\WRead\reader.xml` on Windows, `~/Library/Application Support/WRead/reader.xml` on macOS.

### Building from source

- **Windows**: only the .NET Framework 4.x that comes with Windows 10/11; no Visual Studio or .NET SDK.
  ```powershell
  .\build.ps1                          # builds WRead.exe
  .\tests\check.ps1                    # runs the automated tests
  powershell -STA -File tests\screenshots.ps1   # redraws the README screenshots
  ```
- **macOS**: the .NET 8 SDK. The macOS app is in `mac/`, with an Avalonia interface and PDFium for PDF pages; book reading, chapter detection, the timer and the interface text are shared with the Windows app in `src/`.
  ```bash
  dotnet publish mac/WRead.Mac.csproj -c Release -r osx-arm64 --self-contained true -o publish
  bash mac/package.sh osx-arm64 publish          # builds dist/WRead.app and the dmg
  dist/WRead.app/Contents/MacOS/WRead --self-test selftest   # checks the app and saves screenshots
  ```
- On every push, GitHub Actions builds and self-tests the app on both Apple silicon and Intel Macs; pushing a `v*` tag publishes a release.

### License

[MIT](LICENSE): free to use, change and share, including commercially, as long as the copyright notice is kept.
