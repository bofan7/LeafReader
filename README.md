# 叶读 LeafReader

Windows 上的轻量阅读器，支持 PDF、EPUB 和 TXT。

![日间主题](preview/day.png)

## 功能

- 连续、单页、双页三种布局，记住阅读进度和书签
- 日间、暖纸、夜间主题，可自定义背景色和文字色（PDF 同样适用）
- 缩放 25%–400%：Ctrl+滚轮、Ctrl+加减号、状态栏滑块，Ctrl+0 恢复自动
- 全屏阅读：F11 进入，Esc 退出
- TXT / EPUB 正文可选中复制（Ctrl+C 或右键菜单）
- TXT / EPUB 全文搜索：Ctrl+F 打开，Enter / F3 下一个，Shift+Enter / Shift+F3 上一个，Esc 关闭
- TXT 自动识别 UTF-8 / GBK 编码和章节标题

## 构建

只需要 Windows 10/11 自带的 .NET Framework 4.x，不需要安装 Visual Studio 或 .NET SDK：

```powershell
.\build.ps1          # 生成 LeafReader.exe
.\tests\check.ps1    # 运行自动化测试
```

## 字体

宋体模式使用 Georgia + 思源宋体（Noto Serif SC），黑体模式使用 Segoe UI + 微软雅黑。
没有安装 Noto Serif SC 时中文会退回 SimSun，建议从 Google Fonts 免费安装。
