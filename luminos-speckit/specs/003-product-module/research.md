# Research: 商品管理模組

**Date**: 2026-04-30 | **Feature**: 003-product-module

## Decision 1：圖片上傳策略

**Decision**: `IWebHostEnvironment` + `IFormFile`，儲存至 `wwwroot/uploads/products/{guid}.{ext}`

**Rationale**: 最簡單的本機儲存方案，不需要額外套件。`IWebHostEnvironment.WebRootPath` 提供絕對路徑，`Guid.NewGuid()` 確保檔名唯一，防止覆蓋。

**Alternatives considered**:
- Azure Blob / S3：Demo 環境過重，排除
- 存 Base64 到 DB：效能差，不適合圖片

**檔案命名**：`{Guid}.{ext}` → 例：`3f8a2b1c-1234-5678-abcd-ef1234567890.jpg`

**圖片回傳路徑**：`/uploads/products/{filename}`（前端直接作為 `<img src>` 使用）

## Decision 2：Category.Type 加入方式

**Decision**: 新增 Migration `Stage3_AddCategoryType`，在 Category 資料表加 `Type` 欄位（`varchar(20)`，預設 `"Article"`）

**Rationale**: 最小侵入性修改，不破壞 Stage 2 現有資料。現有分類（Article 類型）自動取得預設值，商品分類在建立時指定 `Type="Product"`。

**Alternatives considered**:
- 另建 ProductCategory 資料表：過度工程，Category 已有所需欄位結構
- 不區分（共用）：文章和商品篩選邏輯會互相干擾，排除

## Decision 3：圖片輪播（前台）

**Decision**: Swiper.js 12.x CDN 引入，不安裝 npm 套件

**Rationale**: 前台是 MVC SSR 頁面，Swiper CDN 最輕量，僅在 Detail.cshtml 引入，不污染整個專案。

**初始化方式**：
```js
const swiper = new Swiper('.swiper', {
  loop: true,
  navigation: { nextEl: '.swiper-button-next', prevEl: '.swiper-button-prev' },
  pagination: { el: '.swiper-pagination' }
});
```

## Decision 4：前台排序實作

**Decision**: URL 參數 `?sort=price_asc|price_desc`（預設 `createdAt_desc`），Controller 直接 switch 排序

**Rationale**: 無狀態設計，URL 可分享、可書籤。不使用 session 或 cookie 記憶排序偏好（Demo 範圍不需要）。

## Decision 5：商品刪除保護（Stage 3）

**Decision**: Stage 3 暫以 `IsActive=false` 實作軟刪除，Stage 4 建立訂單後再加關聯檢查

**Rationale**: Stage 3 沒有訂單資料表，無法做真正的關聯檢查。先建立 soft-delete 的 UI 和 API，Stage 4 在 DeleteAsync 加入 `_db.OrderItems.Any(oi => oi.ProductId == id)` 檢查。
