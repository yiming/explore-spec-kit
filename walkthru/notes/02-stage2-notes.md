# 筆記：02 — Stage 2 內容模組（Spec.Kit）

> **參考 walkthru**：[02-stage2-content.md](../02-stage2-content.md)
> **執行日期**：2026-04-29
> **執行狀態**：完成（含 bug 記錄）

---

## 前置決策記錄

| 決策 | 說明 |
|---|---|
| Vue 專案未使用 TypeScript | 正式專案應用 TypeScript，本 Demo 以 JS 為主（練習目的，可接受）。[walkthru 未預期] |
| App.vue 未修正（已知 bug） | Vite scaffold 預設 App.vue 引用 HelloWorld，router-view 未掛載，Vue 路由完全失效 |

---

## 指令執行記錄

| 步驟 | 指令 | 結果 | 備註 |
|---|---|---|---|
| 2-A | `/speckit-specify`（content） | OK | 規格存於 `specs/002-content-module/spec.md` |
| 2-B | `/speckit-clarify` | OK | 3 個歧義（Slug 規則、分頁邊界、後台 Tree UI）|
| 2-C | `/speckit-plan` | OK | 含 contracts/、quickstart.md、research.md |
| 2-D | `/speckit-tasks` | OK | 30 個任務（walkthru 預期 13 個）|
| 2-E | `/speckit-implement` | OK | 0 errors, 0 warnings；App.vue bug 未修 |
| 2-F | `/speckit-checklist` | OK | `checklists/content.md`（27 項 SEO + API 品質）|
| 2-G | `git commit` | OK | commit da6b5fa，147 files |

---

## 2-A：Specify

**Claude 未提問**（所有答案隨 arguments 提供），walkthru 預期 Claude 問 5 題。

**規格結構差異**：

| 項目 | walkthru 預期 | 實際產出 |
|---|---|---|
| 儲存路徑 | `specs/features/02-content.md` | `specs/002-content-module/spec.md` |
| Category.Type 欄位 | walkthru 有（用於區分 Article/Product 分類）| **未實作**，本 Stage 的分類只供文章用，Type 欄位省略 |
| Slug 自動產生規則 | 中文轉拼音 kebab-case | ✅ 一致（Slugify.Core） |

---

## 2-B：Clarify

**Claude 列出 3 個歧義**（walkthru 預期也是 3 個）：

| 歧義 | walkthru 有？ | 決定 |
|---|---|---|
| Slug 中文處理規則 | ✅（C1） | 中文轉拼音 + kebab-case |
| 分頁超出邊界行為 | ❌（walkthru 未列） | [walkthru 未預期] → 302 redirect 至最後一頁 |
| 後台分類 UI 呈現方式 | ✅（C3 Tree 元件） | Element Plus Tree |

**被跳過的 walkthru 歧義**：
- C2（分類刪除保護）→ 已在 spec 中明確記載，clarify 未再提
- C3（後台分類 Tree）→ ✅ 有問，與 walkthru 一致

---

## 2-C/D：Plan + Tasks

**任務數**：30 個（walkthru 預期 13 個），差異原因同 Stage 1——新版模板按 User Story 分 Phase，顆粒度更細。

**計畫 vs 實作 的路徑差異**：
- plan.md 寫 `Controllers/Admin/`，實際用 `Areas/Admin/Controllers/`（ASP.NET Core Areas 正確結構）
- [走法不同] 原因：Areas 是框架標準，計畫描述邏輯路徑，不是物理路徑

---

## 2-E：Implement

**關鍵程式碼觀察**：

| 項目 | 狀態 |
|---|---|
| CategoryService.GetTreeAsync 遞迴建樹 | ✅ 正確（`BuildTree` 遞迴輔助） |
| ArticleController.Detail 未發布 → 404 | ✅ 正確（`publishedOnly: true` → null → NotFound） |
| `_ArticleMeta.cshtml` 六個 SEO meta | ✅ 完整（含 canonical 絕對路徑）|
| Markdig 安裝並使用 | ✅（`MarkdownPipelineBuilder().UseAdvancedExtensions()`）|
| `og:image` fallback | ✅（空時用 `/images/default-og.jpg`，待建立） |

**發現的問題**：

| 問題 | 嚴重度 | 說明 |
|---|---|---|
| `App.vue` 未更新 | 🔴 高（Vue 路由失效） | Vite 預設模板仍引用 HelloWorld，`router-view` 未掛載，所有 Vue 頁面無法顯示 |
| `Class1.cs` 殘留 | 🟡 低（不影響運作） | DAL / BLL 各一個 `dotnet new classlib` 的預設空檔 |
| `HelloWorld.vue` 殘留 | 🟡 低 | Vite scaffold 預設元件，App.vue 修正後即無引用 |
| Vue 未用 TypeScript | 🟡 低（Demo 可接受） | 正式專案應改用 `--template vue-ts` |

---

## 2-F：Checklist

**驗收結果（程式碼邏輯層確認）**：

| AC 項目 | 通過？ | 說明 |
|---|---|---|
| Migration Stage2_ContentSchema 成功 | ✅ | `dotnet ef database update` Done |
| CategoryService 分類樹狀結構 | ✅ | 遞迴 BuildTree，含子分類 |
| 文章 Slug 自動產生，唯一驗證 | ✅ | Slugify.Core + 重複加後綴邏輯 |
| 前台已發布文章列表，每頁 10 篇 | ✅ | PageSize=10，302 redirect 超出邊界 |
| 詳細頁 og:title / canonical 等 6 個 meta | ✅ | _ArticleMeta.cshtml partial |
| 草稿文章前台不出現 | ✅ | publishedOnly: true 過濾 |
| Vue Admin 分類管理（Tree UI）| 🔴 路由失效 | App.vue bug 導致 router-view 未掛載 |
| Vue Admin 文章管理（列表 + 編輯器）| 🔴 路由失效 | 同上 |

---

## 未修正項目（待下次處理）

- [ ] 修正 `src/Luminos.Admin/src/App.vue`（掛載 router-view）
- [ ] 刪除 `Class1.cs`（DAL / BLL）
- [ ] 刪除 `HelloWorld.vue`

---

## 完成確認

- [x] Migration Stage2_ContentSchema 成功
- [x] CategoryService / ArticleService 邏輯完整
- [x] 前台 MVC SSR 文章列表 + 詳細頁 + SEO meta 完整
- [x] git commit 已建立（da6b5fa）
- [ ] Vue Admin 路由正常運作（App.vue bug 待修）

**完成時間**：2026-04-29
