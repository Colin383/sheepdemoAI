# sheepdemoAI

Unity 工程（Sheep Dash 等玩法原型）。

## 环境

- Unity（与 `ProjectSettings/ProjectVersion.txt` 中版本一致）

## 克隆后

在 Unity Hub 中打开本目录即可。

## 推送到 GitHub（仓库名 `sheepdemoAI`）

本目录已是独立 Git 仓库（`main` 分支已有首次提交）。在 GitHub 新建空仓库 **`sheepdemoAI`**（不要勾选 README/License，避免首次推送冲突），然后执行（将 `你的用户名` 换成你的 GitHub 用户名或组织名）：

```bash
cd SheepDemo
git remote add origin https://github.com/你的用户名/sheepdemoAI.git
git push -u origin main
```

若使用 SSH：

```bash
git remote add origin git@github.com:你的用户名/sheepdemoAI.git
git push -u origin main
```

说明：若本机还克隆了上层仓库 `sheep`，其中也包含 `SheepDemo` 目录，两套 Git 会并存；日常开发 `sheepdemoAI` 时以本目录下的仓库为准即可。
