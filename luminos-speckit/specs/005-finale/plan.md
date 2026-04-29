# Implementation Plan: 整合收尾（首頁 + 搜尋 + 收尾）

**Branch**: `005-finale` | **Date**: 2026-04-30 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `specs/005-finale/spec.md`

## Summary

最終整合 Stage：建立前台首頁（Hero + 最新文章 3 篇 + 上架商品 6 個）、全站搜尋（LIKE 查詢，文章+商品同頁顯示）、通用分頁 Partial（Tailwind，不依賴套件）、robots.txt，以及補齊 Admin Dashboard 統計卡片。完成後執行 `/speckit-analyze` 跨規格一致性審查，並以 `v1.0.0-demo` tag 標記 Demo 完成。

## Technical Context

**Language/Version**: C# / .NET 10
**Primary Dependencies**: 現有 BLL Services（ArticleService, ProductService, OrderService）
**Storage**: SQLite（現有，唯讀查詢）
**Testing**: 不在本 Stage 範圍
**Target Platform**: 前台 MVC SSR；後台 Vue CLI（Admin Dashboard 更新）
**Performance Goals**: 首頁載入 < 3 秒；搜尋結果 < 2 秒
**Constraints**: LIKE 查詢（Demo）；分頁不依賴第三方套件
**Scale/Scope**: Demo 完成，不需擴展性設計

## Constitution Check

| 原則 | 狀態 | 驗證說明 |
|---|---|---|
| I. SSR 優先 | ✅ Pass | 首頁、搜尋頁均為 MVC SSR |
| II. 分層嚴謹 | ✅ Pass | SearchService 在 BLL，Controller 只呼叫 Service |
| III. 安全邊界 | ✅ Pass | 搜尋使用參數化查詢防 SQL Injection；Admin Dashboard 需 Admin Role |
| IV. 單一 Identity | ✅ Pass | 無新增帳號系統 |
| V. 可重建性 | ✅ Pass | 無新 Migration，現有 DB 結構 |

**Gate Result: PASS**

## Project Structure

### Source Code

```text
src/
├── Luminos.BLL/
│   └── Services/
│       ├── ISearchService.cs    ← 新增
│       └── SearchService.cs     ← 新增（LIKE 查詢文章 + 商品）
│
├── Luminos.Web/
│   ├── Controllers/
│   │   ├── HomeController.cs    ← 更新（加入首頁邏輯）
│   │   └── SearchController.cs  ← 新增
│   └── Views/
│       ├── Home/
│       │   └── Index.cshtml     ← 更新（Hero + 文章 + 商品）
│       ├── Search/
│       │   └── Index.cshtml     ← 新增
│       └── Shared/
│           └── _Pagination.cshtml ← 新增（通用分頁 Partial）
│
└── wwwroot/
    └── robots.txt               ← 新增
```

## Complexity Tracking

> 無 Constitution 違規，此欄位空白。
