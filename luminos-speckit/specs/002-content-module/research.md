# Research: 內容管理模組

**Date**: 2026-04-29 | **Feature**: 002-content-module

## Decision 1：Markdown 渲染套件

**Decision**: `Markdig`（.NET NuGet 套件）

**Rationale**: Markdig 是 .NET 生態系最成熟的 CommonMark 實作，支援擴充（表格、程式碼高亮），API 簡潔：`Markdown.ToHtml(body)`。比自行 Regex 處理更安全（防 XSS via MarkdownPipeline）。

**Alternatives considered**:
- `Westwind.AspNetCore.Markdown`：功能多但過重，本案只需純轉換。
- 自行 Regex：維護成本高，邊角案例多。

## Decision 2：Slug 產生（中文拼音轉換）

**Decision**: `Slugify.Core` NuGet 套件（支援中文→拼音）

**Rationale**: Slugify.Core 內建多語言音譯表，包含繁體中文→拼音，一行完成：`new SlugHelper().GenerateSlug(title)`。輸出符合 URL 安全的 kebab-case。

**Alternatives considered**:
- `PinYin4Net`：只做拼音，還需自己接 kebab-case 轉換，兩個套件。
- 手動 Dictionary：無法涵蓋所有字元，維護困難。

**Slug 唯一性策略**：
- 自動產生時（從標題）：若已存在則加 `-2`、`-3` 後綴，直到唯一。
- 手動覆寫時：直接回傳錯誤「Slug 已存在」，不自動修改。

## Decision 3：Vue 3 CLI 後台技術選型

**Decision**: Vite + Vue 3 Composition API + Element Plus + axios

**Rationale**: Vite 啟動快（dev server HMR < 300ms），Element Plus 提供開箱即用的 Tree、Table、Form、Drawer 元件，完全符合後台 CRUD 需求。axios 為 HTTP 請求標準選擇。

**Markdown 即時預覽**：前端用 `marked.js`（CDN 或 npm），即時將 textarea 的 Markdown 轉為 HTML 顯示在 preview 區。

**Build 產物整合**：`vite.config.js` 設定 `build.outDir` 為 `../Luminos.Web/wwwroot/admin`，`npm run build` 後靜態檔自動放入 MVC 的 wwwroot。

## Decision 4：Admin REST API 設計

**Decision**: 標準 RESTful JSON API，掛在 `[Area("Admin")]` + `[Authorize(Roles="Admin")]` 下

**Rationale**: 與 Stage 1 的 AdminControllerBase 一致，沿用相同授權機制。Response 統一用 `ActionResult<T>` 回傳 JSON，錯誤用 HTTP Status Code（400/404/409）。

**CORS 設定**：Vue CLI dev server 跑在不同 port，需在 Program.cs 設定 `CORS policy` 允許 `localhost:5173`（Vite 預設 port）。

## Decision 5：前台分頁實作

**Decision**: `PagedList` 手動實作（不引入額外套件）

**Rationale**: 分頁邏輯簡單（LINQ Skip/Take），不需要第三方套件。Model 傳遞 `TotalPages`、`CurrentPage` 給 View，View 渲染分頁導覽。

**邊界處理**：`?page=N` 超出範圍時，Controller 302 Redirect 至最後一頁。
