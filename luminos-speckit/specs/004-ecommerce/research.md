# Research: 電商核心模組

**Date**: 2026-04-30 | **Feature**: 004-ecommerce

## Decision 1：購物車儲存策略

**Decision**: 資料庫持久化（ShoppingCart + CartItem），一個使用者一個 Cart（GetOrCreate 模式）

**Rationale**: Session/Cookie 在使用者跨裝置或清 Cookie 後遺失，Demo 要展示真實電商行為。資料庫方案同時解決「登入後保留購物車」的問題，且 EF Core 已就緒，成本低。

**Alternatives considered**:
- Session 存 JSON：多裝置問題；Server 重啟遺失；不符合「購物車需登入」的需求情境
- Cookie 存 JSON：安全性差，大小有限

## Decision 2：Transaction 設計

**Decision**: `Database.BeginTransactionAsync()` → 庫存驗證 → 批次扣減 → 建立 Order/OrderItem → 清空 Cart → `CommitAsync()`

**Rationale**: EF Core 的 `SaveChanges` 本身在單次呼叫時是 Transaction，但此流程跨多個 SaveChanges 步驟（驗證後才扣減），必須手動開 Transaction。任何步驟失敗自動 Rollback，保證原子性。

**並發問題**: Demo 規模不處理 Race Condition（兩人同時搶最後一件商品）；生產環境應加 Row-Level Lock 或 Optimistic Concurrency。

## Decision 3：Vue 3 CDN 嵌入方式

**Decision**: 在 MVC Layout 的 `<head>` 引入 Vue 3 CDN，各頁面的 Vue 應用掛載到特定 `id`

**Rationale**:
- `cart-icon.js` → 掛載到 `<div id="cart-icon">` in `_Layout.cshtml`（全域，Header）
- `product-detail.js` → 掛載到 `<div id="product-detail-app">` in `Product/Detail.cshtml`
- `checkout.js` → 掛載到 `<div id="checkout-app">` in `Checkout/Index.cshtml`

每個 CDN script 是獨立的 `createApp()`，互不干擾。

**API 通訊**: 使用 `fetch()` 呼叫 `/api/cart/*`，以 `X-Requested-With: XMLHttpRequest` header 或 `Accept: application/json` 讓 ASP.NET Core 回傳 JSON 而非重導至登入頁。

## Decision 4：OrderStatus 實作

**Decision**: C# `enum OrderStatus { Pending = 0, Paid, Shipped, Done, Cancelled }` 存為 int，用 Dictionary 定義合法轉換

```csharp
static readonly Dictionary<OrderStatus, OrderStatus[]> AllowedTransitions = new()
{
    [Pending]   = [Paid, Cancelled],
    [Paid]      = [Shipped, Cancelled],
    [Shipped]   = [Done],
    [Done]      = [],
    [Cancelled] = []
};
```

**Rationale**: Dictionary 方式比 switch/if 更易擴展，且轉換規則集中一處，容易審閱。

## Decision 5：商品快照

**Decision**: OrderItem 存入 `ProductName`（string）和 `UnitPrice`（decimal）於建立時，不以 FK 即時查詢

**Rationale**: 電商標準做法，防止商品改名/改價後影響已有訂單的顯示。OrderItem.ProductId 保留為 FK（可用於關聯查詢），但快照欄位為顯示主依據。

## Decision 6：取消後庫存不恢復

**Decision**: Demo 簡化，取消訂單只更改 Status，不執行庫存加回

**Rationale**: 庫存恢復需要防止超賣邊界情況（例：已發出商品但又恢復庫存），屬於複雜業務邏輯，超出 Demo 範圍。管理員手動調整庫存作為替代方案。
