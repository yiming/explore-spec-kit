# 00 — 環境準備與 Spec.Kit 初始化

> **目標**：建立 Luminos 方案骨架、安裝必要套件、寫好 CLAUDE.md，並執行 `specify init` 產生 Spec.Kit 的 Slash Command 集。  
> **預計時間**：20–30 分鐘  
> **完成訊號**：`/speckit:constitution` 指令可在 Claude Code 中被識別

---

## 前置確認

在 Cursor 終端機執行下列指令，確認工具版本：

```bash
dotnet --version       # 需要 10.x
git --version
uv --version
claude --version       # Claude Code CLI
```

安裝 Spec.Kit CLI（若尚未安裝）：

```bash
uv tool install specify-cli --from git+https://github.com/github/spec-kit.git
specify --version      # 確認安裝成功
```

---

## Step 1 — 建立專案目錄

```bash
mkdir luminos-speckit
```

> `git init` 與 `git branch -M main` 跳過——`luminos-speckit/` 建在 spec-kit repo 內，
> 直接沿用已存在的 git repo，不另建獨立 repo。

---

## Step 2 — 建立 .NET 方案與三層專案

```bash
dotnet new sln -n Luminos

dotnet new classlib -n Luminos.DAL -o src/Luminos.DAL
dotnet new classlib -n Luminos.BLL -o src/Luminos.BLL
dotnet new mvc      -n Luminos.Web -o src/Luminos.Web

dotnet sln add src/Luminos.DAL src/Luminos.BLL src/Luminos.Web

# 加入專案間參考（Web → BLL → DAL）
dotnet add src/Luminos.BLL reference src/Luminos.DAL
dotnet add src/Luminos.Web reference src/Luminos.BLL
dotnet add src/Luminos.Web reference src/Luminos.DAL
```

---

## Step 3 — 安裝 NuGet 套件

```bash
# DAL：EF Core + SQLite + Identity
dotnet add src/Luminos.DAL package Microsoft.EntityFrameworkCore.Sqlite
dotnet add src/Luminos.DAL package Microsoft.AspNetCore.Identity.EntityFrameworkCore

# Web：Migration 工具 + Razor
dotnet add src/Luminos.Web package Microsoft.EntityFrameworkCore.Design
dotnet add src/Luminos.Web package Microsoft.AspNetCore.Identity.UI

# 確認可以 build
dotnet build
```

---

## Step 4 — 建立 CLAUDE.md

在專案根目錄建立 `CLAUDE.md`：

```markdown
# CLAUDE.md — Luminos 光明數位（Spec.Kit 路徑）

## 專案簡介
企業官網 + 電商網站，以 Spec.Kit 工作流程驅動開發。
技術棧：ASP.NET Core 10 / EFCore / SQLite / Vue 3

## 方案結構
- **Luminos.DAL**：Entity 定義、DbContext、Migration（不含業務邏輯）
- **Luminos.BLL**：Service、Repository、DTO（業務邏輯層）
- **Luminos.Web**：MVC Controllers + Views、Web API Controllers

## 前端原則
- 前台（消費者）：ASP.NET Core MVC（SSR，保持 SEO）
  - 電商互動（購物車、結帳）：Vue 3 CDN 嵌入 MVC 頁面
  - 樣式：Tailwind CSS + Daisy UI
- 後台（管理員）：獨立 Vue 3 CLI 專案（Element Plus），路由掛載於 /admin

## Identity 規則
- 前後台共用 AspNetUsers
- Consumer Role：一般消費者（前台）
- Admin Role：管理員（後台），需手動指派
- 後台 API 一律套用 `[Authorize(Roles = "Admin")]`

## Spec.Kit 規格位置
- 功能規格：`specs/features/`（每個功能一份 .md）
- 專案憲法：`specs/CONSTITUTION.md`

## 開發守則
- 實作任何功能前，先確認 `specs/features/` 中對應規格存在
- 規格有歧義時，先列出問題請確認，不自行假設
- Migration 命名：`Stage{n}_{Description}`（例：Stage1_InitialSchema）
- Controller 不直接使用 DbContext，一律透過 BLL Service
- 每個 Stage 完成後執行 git commit
```

---

## Step 5 — 建立規格目錄

```bash
mkdir -p specs/features
```

---

## Step 6 — 執行 Spec.Kit 初始化

```bash
specify init
```

**預期輸出**：

```
✓ Detected Claude Code
✓ Created .claude/commands/speckit_constitution.md
✓ Created .claude/commands/speckit_specify.md
✓ Created .claude/commands/speckit_clarify.md
✓ Created .claude/commands/speckit_plan.md
✓ Created .claude/commands/speckit_tasks.md
✓ Created .claude/commands/speckit_implement.md
✓ Created .claude/commands/speckit_analyze.md
✓ Created .claude/commands/speckit_checklist.md
✓ Created .claude/commands/speckit_taskstoissues.md
✓ Created .claude/skills/spec-driven-development/SKILL.md

Spec.Kit initialized. Start with /speckit:constitution
```

初始化後的目錄結構：

```
luminos-speckit/
├── .claude/
│   ├── commands/
│   │   ├── speckit_constitution.md
│   │   ├── speckit_specify.md
│   │   ├── speckit_clarify.md
│   │   ├── speckit_plan.md
│   │   ├── speckit_tasks.md
│   │   ├── speckit_implement.md
│   │   ├── speckit_analyze.md
│   │   ├── speckit_checklist.md
│   │   └── speckit_taskstoissues.md
│   └── skills/
│       └── spec-driven-development/
│           └── SKILL.md
├── specs/
│   └── features/      ← 功能規格將存放於此
├── src/
│   ├── Luminos.DAL/
│   ├── Luminos.BLL/
│   └── Luminos.Web/
├── CLAUDE.md
└── Luminos.sln
```

---

## Step 7 — 驗證指令可用性

在 Cursor 中開啟 Claude Code（`claude` 指令或 Ctrl+Shift+P → Claude Code），輸入：

```
/speckit:constitution
```

若 Claude Code 回應「請描述您的專案...」或類似的引導問題，表示初始化成功。

---

## Step 8 — 初始 Commit

```bash
git add .
git commit -m "chore: initialize project skeleton with Spec.Kit"
```

---

## 完成檢查

- [x] `dotnet build` 通過（0 errors）
- [x] `.claude/commands/` 下有 9 個 speckit_*.md 檔案
- [x] `specs/features/` 目錄存在
- [x] `CLAUDE.md` 在根目錄
- [x] Git commit 已建立

**下一步** → [01-stage1-foundation.md](01-stage1-foundation.md)
