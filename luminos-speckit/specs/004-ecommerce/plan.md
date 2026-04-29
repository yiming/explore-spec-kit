# Implementation Plan: 電商核心模組（購物車 + 訂單）

**Branch**: `004-ecommerce` | **Date**: 2026-04-30 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `specs/004-ecommerce/spec.md`

## Summary

建立 Luminos 電商核心：購物車以資料庫持久化（ShoppingCart + CartItem），前台透過 Vue 3 CDN
嵌入 MVC Layout 操作購物車（Header icon 件數、商品頁加入、結帳頁摘要）。
結帳時 BLL Transaction 確保庫存驗證 → 扣減 → 建立訂單 → 清空購物車的原子性。
Order / OrderItem 記錄商品快照（名稱、單價），不受事後商品變更影響。
後台 Vue CLI 提供訂單管理（列表篩選 + 狀態機更新）。

## Technical Context

**Language/Version**: C# / .NET 10；JavaScript / Vue 3 CDN（前台）；Vue 3 CLI（後台）
**Primary Dependencies**:
  - 後端：EF Core 10（Transaction）、現有 Identity
  - 前台：Vue 3 CDN（`<script src="https://unpkg.com/vue@3">` 嵌入 MVC）、fetch API
  - 後台：現有 Vue CLI（Luminos.Admin）+ Element Plus
**Storage**: SQLite（新增 ShoppingCarts / CartItems / Orders / OrderItems）
**Testing**: 不在本 Stage 範圍
**Target Platform**: 開發環境 Kestrel；前台 MVC SSR + Vue CDN 互動；後台 Vue CLI SPA
**Performance Goals**: 結帳 Transaction 完成 < 3 秒；購物車 API 回應 < 500ms
**Constraints**: 購物車需登入；庫存不足整筆拒絕；取消不恢復庫存（Demo）
**Scale/Scope**: Demo 規模；訂單量預估 < 10,000 筆

## Constitution Check

| 原則 | 狀態 | 驗證說明 |
|---|---|---|
| I. SSR 優先 | ✅ Pass | 結帳頁、訂單列表均為 MVC SSR；Vue CDN 只負責互動，不替換 SSR |
| II. 分層嚴謹 | ✅ Pass | CartService / OrderService 在 BLL；Controller 只呼叫 Service |
| III. 安全邊界 | ✅ Pass | 購物車 API 需 `[Authorize]`；Admin 訂單 API 需 `[Authorize(Roles="Admin")]` |
| IV. 單一 Identity | ✅ Pass | ShoppingCart.UserId / Order.UserId 均參照 AspNetUsers |
| V. 可重建性 | ✅ Pass | Migration `Stage4_EcommerceSchema`；CartService.GetOrCreateAsync 確保冪等 |

**Gate Result: PASS**

## Project Structure

### Documentation (this feature)

```text
specs/004-ecommerce/
├── plan.md
├── research.md
├── data-model.md
├── contracts/
│   ├── cart-api.md
│   ├── order-api.md
│   └── admin-orders-api.md
├── quickstart.md
└── tasks.md
```

### Source Code

```text
src/
├── Luminos.DAL/
│   └── Entities/
│       ├── ShoppingCart.cs    ← 新增
│       ├── CartItem.cs        ← 新增
│       ├── Order.cs           ← 新增（含 OrderStatus enum）
│       └── OrderItem.cs       ← 新增
│
├── Luminos.BLL/
│   └── Services/
│       ├── ICartService.cs    ← 新增
│       ├── CartService.cs     ← 新增（GetOrCreate, AddItem, UpdateItem, RemoveItem, Clear）
│       ├── IOrderService.cs   ← 新增
│       └── OrderService.cs    ← 新增（CreateOrder Transaction, UpdateStatus 狀態機）
│
├── Luminos.Web/
│   ├── Controllers/
│   │   ├── CartApiController.cs          ← 新增（/api/cart/*，需 [Authorize]）
│   │   ├── OrderApiController.cs         ← 新增（/api/orders，需 [Authorize]）
│   │   ├── CheckoutController.cs         ← 新增（MVC，/checkout）
│   │   ├── AccountOrdersController.cs    ← 新增（MVC，/account/orders）
│   │   └── Admin/
│   │       └── AdminOrdersApiController.cs ← 新增（/api/admin/orders）
│   ├── Views/
│   │   ├── Checkout/
│   │   │   └── Index.cshtml              ← 新增（結帳頁 + Vue CDN）
│   │   └── AccountOrders/
│   │       ├── Index.cshtml              ← 新增（訂單列表）
│   │       └── Detail.cshtml            ← 新增（訂單詳情）
│   └── wwwroot/js/
│       ├── cart-icon.js                  ← 新增（Vue CDN，Header 購物車 icon）
│       ├── product-detail.js             ← 新增（Vue CDN，加入購物車按鈕）
│       └── checkout.js                  ← 新增（Vue CDN，結帳頁互動）
│
└── Luminos.Admin/src/
    ├── api/
    │   └── orders.js                    ← 新增
    └── views/
        └── OrderList.vue                ← 新增
```

**Structure Decision**: Vue CDN 腳本放 `wwwroot/js/`，各頁面按需引入（不需要 npm build）。後台 OrderList.vue 加入現有 Vue CLI 專案。

## Complexity Tracking

> 無 Constitution 違規，此欄位空白。
