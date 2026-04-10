# sheepdemoAI

Unity 工程（Sheep Dash 等玩法原型）。

## 环境

- Unity（与 `ProjectSettings/ProjectVersion.txt` 中版本一致）

## 克隆后

在 Unity Hub 中打开本目录即可。

## 推送到 GitHub（仓库名 `sheepdemoAI`）

本目录已是独立 Git 仓库（`main` 已有提交）。**不想折腾 git 命令时**：在 `SheepDemo` 目录打开 PowerShell，按顺序执行：

1. 打开 <https://github.com/settings/tokens> → **Generate new token (classic)** → 勾选 **repo** → 生成后**复制整串 token**（只显示一次）。
2. 执行（引号里粘贴你的 token）：

```powershell
cd e:\sheep\sheep\SheepDemo
$env:GITHUB_TOKEN = "这里粘贴token"
.\push-to-github.ps1
```

脚本会自动创建仓库 `sheepdemoAI`（若已存在则只推送）并推送 `main`。

---

手动方式：新建空仓库后 `git remote add origin` / `git push -u origin main`（勿勾选在线 README，避免冲突）。

说明：若本机还有上层仓库 `sheep` 也包含 `SheepDemo`，两套 Git 会并存；维护 `sheepdemoAI` 时以本目录仓库为准。
