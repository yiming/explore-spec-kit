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
| 前置確認 | `dotnet --version` | <!-- 版本號 --> | |
| 前置確認 | `specify --version` | <!-- 版本號 --> | |
| Step 1 | `mkdir luminos-speckit` | <!-- OK/失敗 --> | `git init` 跳過，沿用 spec-kit repo |
| Step 2 | `dotnet new sln` + 3 projects | <!-- OK/失敗 --> | |
| Step 3 | NuGet 安裝 | <!-- OK/失敗 --> | |
| Step 4 | 建立 CLAUDE.md | <!-- OK/失敗 --> | |
| Step 5 | 建立 `specs/features/` | <!-- OK/失敗 --> | |
| Step 6 | `specify init` | <!-- OK/失敗 --> | |
| Step 7 | 驗證 `/speckit:constitution` | <!-- OK/失敗 --> | |
| Step 8 | `git commit` | <!-- OK/失敗 --> | |

---

## 與 walkthru 的差異

| 項目 | walkthru 預期 | 實際結果 | 差異說明 |
|---|---|---|---|
| specify init 輸出的檔案數 | 9 個 speckit_*.md + 1 SKILL.md | <!-- 實際 --> | |
| CLAUDE.md 內容 | 依 walkthru 範本 | <!-- 有無修改 --> | |
| 初始 build 結果 | 0 errors | <!-- 實際 --> | |

---

## 工具行為觀察

<!-- 記錄 specify init 的實際輸出、Claude Code 的回應等 -->

---

## 問題與解決

<!-- 遇到的錯誤、繞路方式 -->

---

## 完成確認

- [ ] `dotnet build` 通過（0 errors）
- [ ] `.claude/commands/` 下有 9 個 speckit_*.md
- [ ] `specs/features/` 目錄存在
- [ ] `CLAUDE.md` 在根目錄
- [ ] git commit 已建立

**完成時間**：<!-- 填入 -->
