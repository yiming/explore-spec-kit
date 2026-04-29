# Tasks: 整合收尾（首頁 + 搜尋 + 收尾）

**Input**: specs/005-finale/plan.md, spec.md
**Prerequisites**: plan.md ✅ spec.md ✅

---

## Phase 1: Foundational（BLL + 通用元件）

- [x] T001 [P] 建立 `src/Luminos.BLL/Services/ISearchService.cs`（SearchAsync(q) 介面）和 `SearchResultDto`（articles + products）
- [x] T002 [P] 實作 `src/Luminos.BLL/Services/SearchService.cs`（Article Title/Summary LIKE + Product Name/Description LIKE，只返回已發布/上架，參數化查詢）
- [x] T003 [P] 建立 `src/Luminos.Web/Views/Shared/_Pagination.cshtml`（通用分頁 Partial，接受 currentPage、totalPages、routeName、routeValues 參數）
- [x] T004 在 `src/Luminos.Web/Program.cs` 注冊 `ISearchService → SearchService`

**Checkpoint**: `dotnet build` 0 errors

---

## Phase 2: User Story 1 — 前台首頁 (Priority: P1) 🎯

**Goal**: 首頁顯示最新 3 篇文章 + 最新 6 個商品，Hero 品牌標語

- [x] T005 [US1] 更新 `src/Luminos.Web/Controllers/HomeController.cs`：Index action 注入 ArticleService + ProductService，查最新 3 篇已發布文章 + 最新 6 個上架商品
- [x] T006 [US1] 更新 `src/Luminos.Web/Views/Home/Index.cshtml`：Hero 靜態品牌標語 + 文章卡片區塊（3 篇）+ 商品卡片區塊（6 個）

**Checkpoint**: 首頁顯示正確數量，草稿/下架不出現

---

## Phase 3: User Story 2 — 全站搜尋 (Priority: P1)

**Goal**: 搜尋頁同時顯示符合關鍵字的文章（上）和商品（下）

- [x] T007 [US2] 建立 `src/Luminos.Web/Controllers/SearchController.cs`（GET /search?q=，空字串重導至首頁，呼叫 SearchService）
- [x] T008 [US2] 建立 `src/Luminos.Web/Views/Search/Index.cshtml`（文章結果區塊 + 商品結果區塊 + 無結果提示）

**Checkpoint**: 搜尋返回正確結果，空搜尋重導，無結果有提示

---

## Phase 4: User Story 3 — 通用分頁整合 (Priority: P2)

**Goal**: Article/Index.cshtml 和 Product/Index.cshtml 改用 _Pagination partial

- [x] T009 [US3] 更新 `src/Luminos.Web/Views/Article/Index.cshtml`：移除內嵌分頁 HTML，改引用 `_Pagination` partial
- [x] T010 [US3] 更新 `src/Luminos.Web/Views/Product/Index.cshtml`：同上

**Checkpoint**: 文章列表和商品列表的分頁外觀一致

---

## Phase 5: User Story 4 — Admin Dashboard + 靜態資源 (Priority: P2)

- [x] T011 [US4] 更新 `src/Luminos.Web/Areas/Admin/Controllers/DashboardController.cs`：注入 DbContext（透過新 DashboardService 或直接查詢），取訂單總數、商品總數、上架商品數
- [x] T012 [US4] 更新 `src/Luminos.Web/Views/Admin/Dashboard/Index.cshtml`：顯示三張統計卡片
- [x] T013 建立 `src/Luminos.Web/wwwroot/robots.txt`（User-agent: \*、Disallow: /admin）

---

## Phase 6: SEO + Polish

- [x] T014 更新 `src/Luminos.Web/Views/Home/Index.cshtml`：補齊首頁 `<head>` og:image（取第一個上架商品主圖，無則省略）
- [x] T015 確認 `dotnet build` 全解方案 0 errors、0 warnings

---

## Notes

- T003 (_Pagination) 在 T009/T010 之前需完成
- T011 DashboardController 可透過注入現有 Service（ProductService.GetPagedAsync 計數）避免直接用 DbContext
