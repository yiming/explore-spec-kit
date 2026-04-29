# Data Model: 商品管理模組

**Date**: 2026-04-30 | **Feature**: 003-product-module

## 現有 Entity 修改

### Category（修改）

新增欄位：

| 欄位 | 類型 | 說明 |
|---|---|---|
| **Type** | string(20) | "Article" 或 "Product"，預設 "Article" |

現有 Stage 2 分類自動套用預設值 "Article"，商品分類建立時指定 Type="Product"。

---

## 新增 Entities

### Product

| 欄位 | 類型 | 說明 |
|---|---|---|
| Id | int | 主鍵（自動遞增） |
| Name | string(300) | 商品名稱，必填 |
| Slug | string(400) | URL 識別碼，唯一，必填 |
| Description | string(text) | 商品描述，必填 |
| Price | decimal(18,2) | 售價，必填，≥ 0 |
| Stock | int | 庫存數量，必填，≥ 0 |
| CategoryId | int | FK → Category.Id（Type="Product"），必填 |
| IsActive | bool | 上架狀態，預設 true |
| CreatedAt | DateTime | 建立時間，自動設定 |
| UpdatedAt | DateTime | 最後更新時間，自動設定 |

### ProductImage

| 欄位 | 類型 | 說明 |
|---|---|---|
| Id | int | 主鍵（自動遞增） |
| ProductId | int | FK → Product.Id |
| ImagePath | string(500) | 圖片路徑（相對 URL，例：`/uploads/products/xxx.jpg`） |
| SortOrder | int | 排序，0 = 主圖（IsMain 邏輯由 SortOrder=0 決定） |

## 業務規則

- Product.Slug 在商品系統中唯一（不與 Article.Slug 共用唯一性空間）
- 每個商品 MUST 至少有 1 張 ProductImage；最多 5 張
- SortOrder=0 的 ProductImage 為主圖，顯示於列表縮圖
- IsActive=false 的商品前台不可見（列表不顯示、詳細頁 404）
- Stock=0 時商品仍可上架，但前台顯示「已售完」並禁用購物車按鈕

## State Transitions（Product）

```
上架（IsActive=true）
    ↓ 管理員下架
下架（IsActive=false）← 或軟刪除觸發
    ↓ 管理員上架
上架（IsActive=true）
```

## Migrations

1. `Stage3_AddCategoryType` — Category 資料表加 Type 欄位（預設 "Article"）
2. `Stage3_ProductSchema` — 新增 Products、ProductImages 資料表
