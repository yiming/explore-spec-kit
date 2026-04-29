# Tasks: 內容管理模組（分類 + 文章）

**Input**: specs/002-content-module/plan.md, spec.md, data-model.md, contracts/, research.md
**Prerequisites**: plan.md ✅ spec.md ✅ data-model.md ✅ contracts/ ✅ research.md ✅

---

## Phase 1: Setup（套件安裝 + 資料庫基礎）

**Purpose**: 安裝 NuGet 套件、建立 Entity、更新 DbContext、執行 Migration

- [x] T001 安裝 NuGet：`dotnet add src/Luminos.BLL package Markdig` 與 `dotnet add src/Luminos.BLL package Slugify.Core`
- [x] T002 [P] 建立 `src/Luminos.DAL/Entities/Category.cs`（Id, Name, Slug, ParentId?, SortOrder, IsActive）
- [x] T003 [P] 建立 `src/Luminos.DAL/Entities/Article.cs`（Id, Title, Slug, Summary, Body, CoverImage, CategoryId, AuthorId, IsPublished, PublishedAt?, CreatedAt, UpdatedAt）
- [x] T004 更新 `src/Luminos.DAL/LuminosDbContext.cs`，加入 `DbSet<Category>` 與 `DbSet<Article>`，設定索引與 FK
- [x] T005 執行 `dotnet ef migrations add Stage2_ContentSchema` 並 `dotnet ef database update`

**Checkpoint**: `dotnet build` 0 errors；Categories / Articles 資料表建立完成

---

## Phase 2: Foundational（BLL Services — 阻塞所有 US）

**Purpose**: 實作業務邏輯層，所有後台 API 與前台 Controller 均依賴此 Phase

**⚠️ CRITICAL**: 所有 User Story 必須等待此 Phase 完成

- [x] T006 [P] 建立 `src/Luminos.BLL/Services/ICategoryService.cs`（GetTreeAsync, CreateAsync, UpdateAsync, DeleteAsync 介面）
- [x] T007 [P] 建立 `src/Luminos.BLL/Services/IArticleService.cs`（GetPagedAsync, GetBySlugAsync, CreateAsync, UpdateAsync, TogglePublishAsync 介面）
- [x] T008 實作 `src/Luminos.BLL/Services/CategoryService.cs`：含 `BuildTree()` 遞迴輔助方法、`DeleteAsync` 刪除前檢查 Article 參照
- [x] T009 實作 `src/Luminos.BLL/Services/ArticleService.cs`：含 Slug 自動產生（Slugify.Core + 中文拼音）、重複加後綴、`GetPagedAsync`（Skip/Take + 分類篩選含子分類）、`GetBySlugAsync`（含 IsPublished 過濾）、`TogglePublishAsync`（自動設 PublishedAt）、Markdig 轉換輔助
- [x] T010 在 `src/Luminos.Web/Program.cs` 注冊 `ICategoryService → CategoryService`、`IArticleService → ArticleService`，並設定 CORS policy 允許 `http://localhost:5173`
- [x] T011 初始化 Vue 3 CLI 專案：在 `src/Luminos.Admin/` 執行 `npm create vite@latest . -- --template vue`，並 `npm install element-plus axios marked vue-router`

**Checkpoint**: `dotnet build` 0 errors；`npm install` 完成

---

## Phase 3: User Story 1 — 管理員管理文章分類 (Priority: P1) 🎯

**Goal**: 管理員可在後台用樹狀介面建立、編輯、刪除分類

**Independent Test**: API `GET /api/admin/categories` 回傳樹狀 JSON；刪除有文章分類時回傳 409

- [x] T012 [US1] 建立 `src/Luminos.Web/Areas/Admin/Controllers/CategoriesApiController.cs`（繼承 AdminControllerBase，實作 GET 樹狀、POST、PUT、DELETE，錯誤回傳 409）
- [x] T013 [P] [US1] 建立 `src/Luminos.Admin/src/api/categories.js`（axios 封裝 GET/POST/PUT/DELETE）
- [x] T014 [US1] 建立 `src/Luminos.Admin/src/views/CategoryManage.vue`（Element Plus Tree 元件 + Drawer 表單，含新增/編輯/刪除操作）
- [x] T015 [US1] 設定 `src/Luminos.Admin/src/router/index.js`，加入 `/categories` 路由指向 CategoryManage.vue

**Checkpoint**: 後台分類 CRUD 完整；刪除保護正常

---

## Phase 4: User Story 2 — 管理員 CRUD 文章 (Priority: P1)

**Goal**: 管理員可建立、編輯文章（Markdown 編輯器 + 即時預覽），切換發布狀態

**Independent Test**: API `POST /api/admin/articles` 建立文章並自動產生 Slug；`PATCH /{id}/publish` 切換狀態正確

- [x] T016 [US2] 建立 `src/Luminos.Web/Areas/Admin/Controllers/ArticlesApiController.cs`（繼承 AdminControllerBase，實作 GET 列表分頁、GET 單篇、POST、PUT、PATCH publish、DELETE）
- [x] T017 [P] [US2] 建立 `src/Luminos.Admin/src/api/articles.js`（axios 封裝所有端點）
- [x] T018 [US2] 建立 `src/Luminos.Admin/src/views/ArticleList.vue`（Element Plus Table，含標題、分類、狀態 Tag、PublishedAt、操作按鈕）
- [x] T019 [US2] 建立 `src/Luminos.Admin/src/views/ArticleEditor.vue`（左右分欄：左為 Markdown textarea，右為 marked.js 即時預覽；表單含標題、Slug、摘要、分類下拉、封面圖 URL）
- [x] T020 [US2] 更新 `src/Luminos.Admin/src/router/index.js`，加入 `/articles`、`/articles/new`、`/articles/:id/edit` 路由

**Checkpoint**: 文章完整 CRUD；Markdown 即時預覽正常；Slug 自動產生含中文拼音

---

## Phase 5: User Story 3 — 消費者瀏覽前台文章列表 (Priority: P2)

**Goal**: 前台 MVC SSR 顯示已發布文章列表，支援分類篩選與分頁

**Independent Test**: `/articles` 顯示已發布文章、`?page=2` 正確分頁、`?category=news` 篩選、草稿不出現

- [x] T021 [US3] 建立 `src/Luminos.Web/Controllers/ArticleController.cs` 的 `Index` action（讀取 `page` / `category` 參數，呼叫 `ArticleService.GetPagedAsync`，超出範圍 302 redirect 至最後一頁）
- [x] T022 [US3] 建立 `src/Luminos.Web/Views/Article/Index.cshtml`（文章卡片列表 + 分頁導覽元件，Tailwind + Daisy UI 樣式）

**Checkpoint**: 前台文章列表功能完整；分頁與篩選正確

---

## Phase 6: User Story 4 — 消費者瀏覽文章詳細頁（SEO） (Priority: P2)

**Goal**: 前台文章詳細頁 Markdown→HTML 渲染，`<head>` 含完整 SEO meta

**Independent Test**: 文章頁原始碼含 og:title、og:description、og:image、canonical；草稿回傳 404

- [x] T023 [US4] 在 `src/Luminos.Web/Controllers/ArticleController.cs` 加入 `Detail(string slug)` action（取 slug，未發布或不存在回傳 404，呼叫 Markdig 轉換 Body）
- [x] T024 [US4] 建立 `src/Luminos.Web/Views/Shared/_ArticleMeta.cshtml` partial（注入 title、description、og:title、og:description、og:image、canonical 六個 meta 標籤）
- [x] T025 [US4] 建立 `src/Luminos.Web/Views/Article/Detail.cshtml`（使用 `@Html.Raw(Model.BodyHtml)` 渲染 HTML，引入 `_ArticleMeta` partial）

**Checkpoint**: 詳細頁 SEO meta 完整；草稿 404 保護正常

---

## Phase 7: Polish & 整合

- [x] T026 設定 `src/Luminos.Admin/vite.config.js`：`build.outDir` 指向 `../../Luminos.Web/wwwroot/admin`，`server.proxy` 設定 `/api` 代理到 .NET server
- [x] T027 建立 `src/Luminos.Admin/src/main.js`（掛載 Vue App、引入 Element Plus、設定 router）
- [x] T028 執行 `npm run build`（在 `src/Luminos.Admin/`），確認 wwwroot/admin 產出靜態檔案
- [x] T029 確認 `dotnet build` 全解方案 0 errors、0 warnings
- [x] T030 執行 quickstart.md 完整驗收流程

---

## Dependencies & Execution Order

- **Phase 1**: 無依賴，立即開始
- **Phase 2**: 依賴 Phase 1（需要 Entity 和 DbContext）
- **Phase 3, 4**: 依賴 Phase 2，可並行
- **Phase 5, 6**: 依賴 Phase 2，可與 Phase 3/4 並行
- **Phase 7**: 依賴所有 Phase 完成

### Parallel Opportunities

```bash
# Phase 2 完成後，可同時進行：
Task Group A: T012-T015 (US1 分類 API + Vue)
Task Group B: T016-T020 (US2 文章 API + Vue)
Task Group C: T021-T022 (US3 前台列表)
Task Group D: T023-T025 (US4 前台詳細頁)
```

---

## Notes

- `[P]` = 不同檔案、無依賴，可並行
- `[US#]` = 對應 spec.md User Story 編號
- 不含測試任務（spec 未要求 TDD）
- Phase 1 Checkpoint 後才能安全執行 Phase 2
