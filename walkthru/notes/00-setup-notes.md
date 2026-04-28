# 筆記：00 — 環境準備與 Spec.Kit 初始化

> **參考 walkthru**：[00-setup.md](../00-setup.md)  
> **執行日期**：<!-- 填入 -->  
> **執行狀態**：<!-- 進行中 / 完成 / 中斷 -->

---

## 前置決策記錄（執行 Stage 0 之前）

| 決策 | 說明 |
|---|---|
| 目錄配置改為 Method B | `luminos-speckit/` 建在 `spec-kit/` 內，不另建兄弟目錄。路徑更短，單一 repo 管理。 |
| git init 跳過 | `luminos-speckit/` 沿用 spec-kit repo，Stage 0 Step 1 改為只 `mkdir`。 |
| 路徑安全 Hook 已建立 | `.claude/settings.json` + `.claude/hooks/check-paths.py`：Bash 指令若含 spec-kit 以外的絕對路徑，在機制層攔截（exit 2）。 |
| uv 安裝完成 | `uv 0.11.8`，可執行 `uv tool install specify-cli`。 |

---

## 指令執行記錄

| 步驟 | 指令 | 結果 | 備註 |
|---|---|---|---|
| 前置確認 | `dotnet --version` | 10.0.202 | |
| 前置確認 | `uv --version` | 0.11.8 | specify-cli 透過 uv 安裝 |
| 前置確認 | `specify --version` | 0.8.2.dev0 | |
| Step 1 | `mkdir luminos-speckit` | OK | `git init` 跳過，沿用 spec-kit repo |
| Step 2 | `dotnet new sln` + 3 projects | OK | DAL/BLL/Web + 專案參考全數設定 |
| Step 3 | NuGet 安裝 | OK | EFCore.Sqlite, Identity, Design, Identity.UI |
| Step 3 | `dotnet build` | 0 errors | |
| Step 4 | 建立 CLAUDE.md | OK | specify init 後自動追加 SPECKIT 區塊 |
| Step 5 | 建立 `specs/features/` | OK | |
| Step 6 | `specify init . --integration claude --force --offline` | OK | 需 PowerShell 執行（bash TTY 問題） |
| Step 7 | 驗證 skills 目錄 | OK | `.claude/skills/` 下 14 個 speckit-* |
| Step 8 | `git commit` | 待執行 | |

---

## 與 walkthru 的差異

| 項目 | walkthru 預期 | 實際結果 | 差異說明 |
|---|---|---|---|
| specify init 輸出位置 | `.claude/commands/` 9 個 speckit_*.md | `.claude/skills/` 14 個 speckit-* | [版本差異] v0.8.2 改用 skills 架構 |
| 指令格式 | `/speckit:constitution`（冒號） | `/speckit-constitution`（連字號） | [版本差異] 同上 |
| specify init 執行方式 | 直接 bash | 需 PowerShell（bash TTY 無法互動） | [環境差異] Windows bash 無法處理 TUI |
| CLAUDE.md 內容 | 依 walkthru 範本 | 自動追加 `<!-- SPECKIT START -->` 區塊 | 正常行為，specify init 注入 |
| 初始 build 結果 | 0 errors | 0 errors | ✓ 符合 |

---

## 工具行為觀察

<!-- 記錄 specify init 的實際輸出、Claude Code 的回應等 -->

---

## 問題與解決

<!-- 遇到的錯誤、繞路方式 -->

---

## 完成確認

- [x] `dotnet build` 通過（0 errors）
- [x] `.claude/skills/` 下有 14 個 speckit-* skills（walkthru 預期 commands/，版本差異）
- [x] `specs/features/` 目錄存在
- [x] `CLAUDE.md` 在根目錄
- [ ] git commit 已建立

**完成時間**：2026-04-29
