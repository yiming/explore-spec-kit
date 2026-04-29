# Implementation Plan: 內容管理模組（分類 + 文章）

**Branch**: `002-content-module` | **Date**: 2026-04-29 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `specs/002-content-module/spec.md`

## Summary

建立 Luminos 內容管理模組，涵蓋後台分類 CRUD（Vue 3 CLI + Element Plus Tree）、
文章 CRUD（Markdown 編輯器 + 即時預覽），以及前台 MVC SSR 文章列表與詳細頁（含完整 SEO meta）。
後台透過 REST API（`/api/admin/categories`、`/api/admin/articles`）與前端溝通；
前台以 ASP.NET Core MVC 渲染，保持 SEO 首要原則。

## Technical Context

**Language/Version**: C# / .NET 10（後端）；JavaScript / Node 22 + Vue 3（前端 CLI）
**Primary Dependencies**:
  - 後端：EF Core 10、Markdig（Markdown→HTML）、Slugify（Slug 產生含中文拼音）
  - 前端：Vue 3 + Vite、Element Plus、marked.js（Markdown 即時預覽）
**Storage**: SQLite（沿用 Stage 1，新增 Category / Article 資料表）
**Testing**: 不在本 Stage 範圍
**Target Platform**: 開發環境 Kestrel；前台 MVC SSR；後台 Vue CLI SPA
**Project Type**: 三層 Web Application + 獨立 Vue CLI 前端專案（Luminos.Admin）
**Performance Goals**: 前台列表頁首次載入 < 3 秒；文章詳細頁含 SEO meta 完整
**Constraints**: Admin API 需 `[Authorize(Roles="Admin")]`；草稿文章前台 100% 不可見
**Scale/Scope**: Demo 規模；文章量預估 < 1000 篇

## Constitution Check

| 原則 | 狀態 | 驗證說明 |
|---|---|---|
| I. SSR 優先 | ✅ Pass | 前台列表與詳細頁均為 MVC SSR；後台 SPA 不影響前台 SEO |
| II. 分層嚴謹 | ✅ Pass | CategoryService / ArticleService 在 BLL；API Controller 只呼叫 Service |
| III. 安全邊界 | ✅ Pass | Admin API 套用 `[Authorize(Roles="Admin")]`；前台無需認證 |
| IV. 單一 Identity | ✅ Pass | 文章 AuthorId 參照 AspNetUsers，不另建帳號系統 |
| V. 可重建性 | ✅ Pass | Migration `Stage2_ContentSchema`；Seed Data 無變動 |

**Gate Result: PASS**

## Project Structure

### Documentation (this feature)

```text
specs/002-content-module/
├── plan.md
├── research.md
├── data-model.md
├── contracts/
│   ├── categories-api.md
│   └── articles-api.md
├── quickstart.md
└── tasks.md
```

### Source Code

```text
src/
├── Luminos.DAL/
│   ├── Entities/
│   │   ├── Category.cs          ← 新增
│   │   └── Article.cs           ← 新增
│   └── LuminosDbContext.cs      ← 加入 DbSet
│
├── Luminos.BLL/
│   └── Services/
│       ├── ICategoryService.cs  ← 新增
│       ├── CategoryService.cs   ← 新增
│       ├── IArticleService.cs   ← 新增
│       └── ArticleService.cs    ← 新增
│
├── Luminos.Web/
│   ├── Controllers/
│   │   ├── ArticleController.cs           ← 新增（前台）
│   │   └── Admin/
│   │       ├── CategoriesApiController.cs ← 新增（REST API）
│   │       └── ArticlesApiController.cs   ← 新增（REST API）
│   └── Views/
│       ├── Article/
│       │   ├── Index.cshtml               ← 新增
│       │   └── Detail.cshtml              ← 新增
│       └── Shared/
│           └── _ArticleMeta.cshtml        ← 新增（SEO partial）
│
└── Luminos.Admin/               ← 新增（Vue 3 CLI 獨立專案）
    ├── src/
    │   ├── main.js
    │   ├── router/index.js
    │   ├── api/
    │   │   ├── categories.js
    │   │   └── articles.js
    │   └── views/
    │       ├── CategoryManage.vue
    │       ├── ArticleList.vue
    │       └── ArticleEditor.vue
    ├── package.json
    └── vite.config.js
```

**Structure Decision**: 後台採獨立 Vue CLI 專案（`src/Luminos.Admin/`），Build 產物部署至 `src/Luminos.Web/wwwroot/admin/`。

## Complexity Tracking

| 違規項目 | 原因 | 替代方案不可行原因 |
|---|---|---|
| 第 4 個專案（Luminos.Admin）| Vue CLI SPA 後台為 Demo 明確需求 | MVC Razor 不符合展示 Vue CLI 工作流程目標 |
