# Implementation Plan: 商品管理模組

**Branch**: `003-product-module` | **Date**: 2026-04-30 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `specs/003-product-module/spec.md`

## Summary

建立 Luminos 商品管理模組。後台 Vue CLI 提供商品 CRUD（含 el-upload 多圖上傳、排序）與上下架控制；
後端 ImageService 處理圖片實體上傳至 `wwwroot/uploads/products/`（JPG/PNG，≤2MB）。
前台 MVC SSR 商品列表（分類篩選 + 排序 + 每頁 12 筆）與詳細頁（圖片輪播 Swiper.js + 庫存狀態）。
Stage 3 同時在 Category 加入 Type 欄位（Migration），使文章分類與商品分類明確區隔。

## Technical Context

**Language/Version**: C# / .NET 10；JavaScript / Node 22 + Vue 3
**Primary Dependencies**:
  - 後端：EF Core 10（現有）、System.IO（圖片存檔）
  - 前端：Element Plus el-upload、Swiper.js CDN（前台輪播）
**Storage**: SQLite（新增 Products / ProductImages 資料表；Category 加 Type 欄位）
**Testing**: 不在本 Stage 範圍
**Target Platform**: 開發環境 Kestrel；前台 MVC SSR；後台 Vue CLI SPA
**Performance Goals**: 圖片上傳 < 5 秒（單檔 ≤2MB）；前台商品列表首次載入 < 3 秒
**Constraints**: 商品圖片至少 1 張；Admin API 需 `[Authorize(Roles="Admin")]`；下架商品前台 100% 不可見
**Scale/Scope**: Demo 規模；商品量預估 < 500 筆

## Constitution Check

| 原則 | 狀態 | 驗證說明 |
|---|---|---|
| I. SSR 優先 | ✅ Pass | 前台商品列表與詳細頁均為 MVC SSR；Swiper.js CDN 不影響 SEO |
| II. 分層嚴謹 | ✅ Pass | ProductService / ImageService 在 BLL；API Controller 只呼叫 Service |
| III. 安全邊界 | ✅ Pass | Admin API 套用 AdminControllerBase `[Authorize(Roles="Admin")]` |
| IV. 單一 Identity | ✅ Pass | 無新增帳號系統 |
| V. 可重建性 | ✅ Pass | Migration `Stage3_ProductSchema` + `Stage3_AddCategoryType`；圖片重建需重新上傳（Demo 可接受） |

**Gate Result: PASS**

## Project Structure

### Documentation (this feature)

```text
specs/003-product-module/
├── plan.md
├── research.md
├── data-model.md
├── contracts/
│   ├── products-api.md
│   └── product-images-api.md
├── quickstart.md
└── tasks.md
```

### Source Code

```text
src/
├── Luminos.DAL/
│   ├── Entities/
│   │   ├── Product.cs           ← 新增
│   │   └── ProductImage.cs      ← 新增
│   └── LuminosDbContext.cs      ← 加入 DbSet<Product>, DbSet<ProductImage>
│
├── Luminos.BLL/
│   └── Services/
│       ├── IProductService.cs   ← 新增
│       ├── ProductService.cs    ← 新增（篩選/排序/分頁/軟刪除）
│       ├── IImageService.cs     ← 新增
│       └── ImageService.cs      ← 新增（上傳/刪除/排序，IWebHostEnvironment）
│
├── Luminos.Web/
│   ├── Controllers/
│   │   ├── ProductController.cs           ← 新增（前台）
│   │   └── Admin/
│   │       ├── ProductsApiController.cs   ← 新增（REST API）
│   │       └── ProductImagesApiController.cs ← 新增（圖片 API）
│   └── Views/
│       ├── Product/
│       │   ├── Index.cshtml               ← 新增（列表 + 篩選 sidebar + 排序）
│       │   └── Detail.cshtml              ← 新增（Swiper 輪播 + 庫存狀態）
│       └── Shared/
│           └── _ProductMeta.cshtml        ← 新增（SEO partial）
│
└── Luminos.Admin/src/
    ├── api/
    │   ├── products.js                    ← 新增
    │   └── productImages.js               ← 新增
    └── views/
        ├── ProductList.vue                ← 新增
        └── ProductEditor.vue              ← 新增（el-upload 多圖）
```

**Structure Decision**: 圖片上傳使用獨立 API Controller，與商品 CRUD 分開，方便前端分步操作（先建商品，再上傳圖片）。

## Complexity Tracking

> 無 Constitution 違規，此欄位空白。
