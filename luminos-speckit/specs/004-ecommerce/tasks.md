# Tasks: 電商核心模組（購物車 + 訂單）

**Input**: specs/004-ecommerce/plan.md, spec.md, data-model.md, contracts/, research.md
**Prerequisites**: plan.md ✅ spec.md ✅ data-model.md ✅ contracts/ ✅ research.md ✅

---

## Phase 1: Setup（Entity + Migration）

**Purpose**: 建立四個 Entity、更新 DbContext、執行 Migration

- [x] T001 [P] 建立 `src/Luminos.DAL/Entities/ShoppingCart.cs`（Id, UserId, CreatedAt, Items 導航屬性）
- [x] T002 [P] 建立 `src/Luminos.DAL/Entities/CartItem.cs`（Id, CartId, ProductId, Quantity）
- [x] T003 [P] 建立 `src/Luminos.DAL/Entities/Order.cs`（Id, UserId, Status, RecipientName/Phone/Address, TotalAmount, CreatedAt, UpdatedAt, Items）和 `OrderStatus` enum（Pending/Paid/Shipped/Done/Cancelled）
- [x] T004 [P] 建立 `src/Luminos.DAL/Entities/OrderItem.cs`（Id, OrderId, ProductId, ProductName快照, UnitPrice快照, Quantity）
- [x] T005 更新 `src/Luminos.DAL/LuminosDbContext.cs`：加入 DbSet<ShoppingCart>, DbSet<CartItem>, DbSet<Order>, DbSet<OrderItem>；設定唯一索引（ShoppingCart.UserId）、複合唯一（CartId+ProductId）、FK 與 Cascade
- [x] T006 執行 `dotnet ef migrations add Stage4_EcommerceSchema` 並 `dotnet ef database update`

**Checkpoint**: `dotnet build` 0 errors；四張新資料表建立完成

---

## Phase 2: Foundational（BLL Services — 阻塞所有 US）

**Purpose**: CartService、OrderService — 所有 Controller 均依賴此 Phase

**⚠️ CRITICAL**: 所有 User Story 必須等待此 Phase 完成

- [x] T007 [P] 建立 `src/Luminos.BLL/Services/ICartService.cs`（GetOrCreateAsync, GetCartAsync, AddItemAsync, UpdateItemAsync, RemoveItemAsync, ClearAsync 介面）
- [x] T008 [P] 建立 `src/Luminos.BLL/Services/IOrderService.cs`（CreateOrderAsync, GetByIdAsync, GetUserOrdersAsync, UpdateStatusAsync 介面）和相關 DTO（CheckoutDto, OrderDto, OrderDetailDto, CartDto, CartItemDto）
- [x] T009 實作 `src/Luminos.BLL/Services/CartService.cs`：GetOrCreate（一人一車，冪等）、AddItem（同商品累加，上限 99）、UpdateItem、RemoveItem、Clear、GetCart（含 ProductName/MainImage/Price）
- [x] T010 實作 `src/Luminos.BLL/Services/OrderService.cs`：CreateOrderAsync（Transaction：驗 IsActive + Stock → 扣減 → 建 Order/OrderItem 快照 → Clear Cart）、UpdateStatusAsync（AllowedTransitions Dictionary 狀態機驗證）
- [x] T011 在 `src/Luminos.Web/Program.cs` 注冊 `ICartService → CartService`、`IOrderService → OrderService`
- [x] T012 建立 `src/Luminos.Web/wwwroot/js/` 目錄

**Checkpoint**: `dotnet build` 0 errors；Transaction 邏輯已實作

---

## Phase 3: User Story 1 — 消費者操作購物車 (Priority: P1) 🎯

**Goal**: 已登入消費者可加入/修改/移除購物車，Header icon 顯示件數，未登入時重導

**Independent Test**: API `POST /api/cart/items` 加入商品；同商品再加一次累加；Header icon 件數正確；未登入回傳 401

- [x] T013 [US1] 建立 `src/Luminos.Web/Controllers/CartApiController.cs`（`[Authorize]`，GET /api/cart、POST /api/cart/items、PUT /api/cart/items/{id}、DELETE /api/cart/items/{id}）
- [x] T014 [P] [US1] 建立 `src/Luminos.Web/wwwroot/js/cart-icon.js`（Vue 3 CDN `createApp`，掛載 `#cart-icon`，onMounted 呼叫 GET /api/cart 取 totalItems）
- [x] T015 [P] [US1] 建立 `src/Luminos.Web/wwwroot/js/product-detail.js`（Vue 3 CDN，掛載 `#product-detail-app`，「加入購物車」按鈕 + 數量選擇，未登入導向 /account/login?returnUrl=...）
- [x] T016 [US1] 更新 `src/Luminos.Web/Views/Shared/_Layout.cshtml`：引入 Vue 3 CDN script、加入 `<div id="cart-icon">` 在 Header、在 body 底部引入 `cart-icon.js`
- [x] T017 [US1] 更新 `src/Luminos.Web/Views/Product/Detail.cshtml`：加入 `<div id="product-detail-app">`，在 body 底部引入 `product-detail.js`

**Checkpoint**: 購物車操作完整；Header icon 件數正確；未登入重導正常

---

## Phase 4: User Story 2 — 消費者結帳與建立訂單 (Priority: P1)

**Goal**: 消費者填寫收件資訊，系統 Transaction 建立訂單；庫存不足整筆拒絕

**Independent Test**: 正常結帳後訂單建立、庫存扣減、購物車清空，跳轉 /account/orders/{id}；庫存不足整筆拒絕

- [x] T018 [US2] 建立 `src/Luminos.Web/Controllers/OrderApiController.cs`（`[Authorize]`，POST /api/orders 建立訂單、GET /api/orders/{id} 查詢自己訂單，他人訂單回傳 403）
- [x] T019 [US2] 建立 `src/Luminos.Web/Controllers/CheckoutController.cs`（MVC，GET /checkout 顯示結帳頁，購物車空時重導至 /products）
- [x] T020 [P] [US2] 建立 `src/Luminos.Web/wwwroot/js/checkout.js`（Vue 3 CDN，掛載 `#checkout-app`，顯示購物車摘要、收件表單，送出呼叫 POST /api/orders，成功後 redirect /account/orders/{id}）
- [x] T021 [US2] 建立 `src/Luminos.Web/Views/Checkout/Index.cshtml`（MVC SSR 結帳頁 + 掛載 `#checkout-app`，底部引入 `checkout.js`）

**Checkpoint**: 完整結帳流程可運作；Transaction 原子性正常

---

## Phase 5: User Story 3 — 消費者查看訂單歷史 (Priority: P2)

**Goal**: 消費者在 /account/orders 查看自己的訂單列表與詳情，他人訂單不可見

**Independent Test**: /account/orders 只顯示當前使用者訂單；直接訪問他人訂單 URL 回傳 403

- [x] T022 [US3] 建立 `src/Luminos.Web/Controllers/AccountOrdersController.cs`（MVC，`[Authorize]`，GET /account/orders 列表、GET /account/orders/{id} 詳情，他人訂單 403）
- [x] T023 [P] [US3] 建立 `src/Luminos.Web/Views/AccountOrders/Index.cshtml`（訂單列表：編號、狀態、金額、日期，Tailwind）
- [x] T024 [US3] 建立 `src/Luminos.Web/Views/AccountOrders/Detail.cshtml`（訂單詳情：快照 ProductName/UnitPrice、收件資訊、狀態）

**Checkpoint**: 消費者訂單列表與詳情可瀏覽；資料隔離正常

---

## Phase 6: User Story 4 — 管理員管理訂單 (Priority: P2)

**Goal**: 管理員後台查看全部訂單、依狀態篩選、更新訂單狀態（狀態機驗證）

**Independent Test**: 後台訂單列表依狀態篩選正確；Pending→Paid 允許；Shipped→Cancelled 被拒

- [x] T025 [US4] 建立 `src/Luminos.Web/Areas/Admin/Controllers/AdminOrdersApiController.cs`（繼承 AdminControllerBase，GET /api/admin/orders（含狀態篩選+分頁）、PUT /api/admin/orders/{id}/status（狀態機驗證））
- [x] T026 [P] [US4] 建立 `src/Luminos.Admin/src/api/orders.js`（axios 封裝 GET 列表、PUT 狀態）
- [x] T027 [US4] 建立 `src/Luminos.Admin/src/views/OrderList.vue`（Element Plus Table，含狀態 Tag、狀態篩選 Select、更新狀態下拉）
- [x] T028 [US4] 更新 `src/Luminos.Admin/src/router/index.js`，加入 `/orders` 路由指向 OrderList.vue

**Checkpoint**: 管理員訂單管理完整；狀態機非法轉換被拒

---

## Phase 7: Polish & 整合

- [x] T029 確認 `dotnet build` 全解方案 0 errors、0 warnings
- [x] T030 執行 `npm run build`（`src/Luminos.Admin/`）更新 wwwroot/admin

---

## Dependencies & Execution Order

- **Phase 1**: 無依賴，立即開始
- **Phase 2**: 依賴 Phase 1
- **Phase 3, 4**: 依賴 Phase 2，可並行
- **Phase 5, 6**: 依賴 Phase 2，可與 Phase 3/4 並行
- **Phase 7**: 依賴所有 Phase 完成

### Parallel Opportunities

```bash
# Phase 2 完成後，可同時進行：
Group A: T013-T017 (US1 購物車)
Group B: T018-T021 (US2 結帳)  ← 依賴 T013（CartApi）
Group C: T022-T024 (US3 訂單歷史)
Group D: T025-T028 (US4 後台訂單)
```

---

## Notes

- `[P]` = 不同檔案、無依賴，可並行
- `[US#]` = 對應 spec.md User Story 編號
- Phase 4 (US2) 的 T019 依賴 T013（CartApiController）提供購物車資料
- Vue CDN 腳本在 wwwroot/js/，各頁面按需引入，不需要 npm build
- Vue CDN 與 Vue CLI 並存：前台用 CDN，後台用 CLI（Luminos.Admin）
