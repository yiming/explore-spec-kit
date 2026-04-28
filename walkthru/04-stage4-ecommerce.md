# 04 — Stage 4：電商模組（購物車 + 訂單）

> **目標**：完成購物車（前台 Vue 3 CDN 嵌入 MVC）、訂單成立流程、後台訂單管理（Vue 3 CLI）。  
> **預計時間**：4–5 小時  
> **完成訊號**：消費者可完整走完「加入購物車 → 結帳 → 訂單建立」；管理員可在後台查看並更新訂單狀態

---

## 4-A　指定功能規格

```
/speckit:specify

功能名稱：電商核心模組（購物車 + 訂單）
說明：消費者在前台以 Vue 3 CDN 操作購物車（加入、修改數量、移除）；
     結帳時建立訂單並扣減庫存（BLL Transaction）。
     管理員在後台 Vue CLI 介面查看訂單列表，並更新訂單狀態。
```

### Claude Code 提問（摘要）

```
Q1：購物車資料存在資料庫還是 Session / Cookie？
Q2：結帳流程需要填寫收件資訊嗎（地址、電話）？
Q3：訂單狀態流程為何（哪些狀態、哪些轉換允許）？
Q4：庫存不足時的行為：整筆拒絕，還是只扣到庫存上限？
Q5：訂單建立後是否需要發送確認 Email？
```

### 開發者回答

```
A1：購物車存在資料庫（ShoppingCart + CartItem），需登入才能使用購物車。
A2：需要填寫姓名、電話、地址（字串欄位，不做地址驗證）。
A3：狀態流程：Pending（待付款）→ Paid（已付款）→ Shipped（已出貨）→ Done（完成）
    允許取消：Pending / Paid → Cancelled。Shipped、Done 不可取消。
A4：庫存不足時整筆拒絕，回傳明確錯誤訊息指出哪個商品庫存不足。
A5：Demo 不寄 Email（Stage 5 視情況加入）。
```

### 產出：`specs/features/04-ecommerce.md`（摘要）

```markdown
# 電商核心模組規格

## Entities
- ShoppingCart: Id, UserId(IdentityUser), CreatedAt
- CartItem: Id, CartId, ProductId, Quantity
- Order: Id, UserId, Status(enum), RecipientName, RecipientPhone,
         ShippingAddress, TotalAmount, CreatedAt, UpdatedAt
- OrderItem: Id, OrderId, ProductId, ProductName(快照), UnitPrice(快照), Quantity

## 購物車 API（需登入）
- GET  /api/cart            → 取得目前購物車
- POST /api/cart/items      → 加入商品（若已存在則 +Quantity）
- PUT  /api/cart/items/{id} → 更新數量
- DEL  /api/cart/items/{id} → 移除項目

## 結帳 API（需登入）
- POST /api/orders          → 建立訂單（Transaction：庫存扣減 + Cart 清空）

## 訂單 API（前台，需登入）
- GET /api/orders/{id}      → 查看自己的訂單

## 後台訂單 API（需 Admin Role）
- GET  /api/admin/orders           → 列表（含篩選狀態、分頁）
- PUT  /api/admin/orders/{id}/status → 更新狀態

## Acceptance Criteria
- [ ] 消費者未登入點「加入購物車」→ 重導至登入頁（登入後返回商品頁）
- [ ] 購物車正確累加同一商品的數量（不重複建立 CartItem）
- [ ] 結帳時庫存不足 → 整筆拒絕，Cart 不清空，顯示哪個商品不足
- [ ] 訂單建立後：Stock 扣減、Cart 清空，在 Transaction 中完成
- [ ] OrderItem 記錄下單當時的 ProductName 與 UnitPrice（快照）
- [ ] 後台可篩選訂單狀態，並更新到允許的下一狀態
- [ ] Shipped / Done 狀態的訂單無法被取消
```

---

## 4-B　釐清歧義

```
/speckit:clarify
```

**確認事項**：
- 購物車數量上限：單一商品最多 99 件
- 前台購物車以 Vue 3 CDN 嵌入 MVC Layout，顯示於 Header 的購物車 icon（顯示總件數）
- 結帳頁（/checkout）是 MVC 頁面（SSR），Vue 負責購物車摘要顯示與收件表單互動
- 訂單列表（前台）位於 /account/orders，MVC 渲染（SSR）

---

## 4-C　技術規劃

```
/speckit:plan
```

```
DAL：新增 ShoppingCart, CartItem, Order, OrderItem Entity
     Migration：Stage4_EcommerceSchema

BLL：
  - CartService：GetOrCreateAsync, AddItemAsync, UpdateItemAsync, RemoveItemAsync, ClearAsync
  - OrderService（含 Transaction）：CreateOrderAsync（扣庫存 + 清購物車）,
                                    GetByIdAsync, UpdateStatusAsync

Web — 前台：
  - CartController（API）：GET/POST/PUT/DELETE /api/cart/*
  - OrderController（API）：POST /api/orders, GET /api/orders/{id}
  - CheckoutController（MVC）：Index（結帳頁）, Confirm（POST 建立訂單後跳轉）
  - AccountOrdersController（MVC）：Index（訂單列表）

Web — 前台 Vue CDN：
  - cart-icon.js：Header 購物車 icon，顯示件數
  - product-detail.js：商品詳細頁「加入購物車」按鈕
  - checkout.js：結帳頁購物車摘要 + 表單互動

Web — 後台 Vue CLI：
  - OrderList.vue（Table + 狀態篩選 + 狀態更新）
  - /api/admin/orders Controller
```

---

## 4-D　拆解任務

```
/speckit:tasks
```

```markdown
- [ ] T01：建立 ShoppingCart, CartItem, Order, OrderItem Entity；更新 DbContext
- [ ] T02：Stage4_EcommerceSchema Migration
- [ ] T03：實作 CartService（含「加入已存在商品則累加數量」邏輯）
- [ ] T04：實作 OrderService.CreateOrderAsync（Transaction：庫存驗證 → 扣減 → 建單 → 清車）
- [ ] T05：實作 OrderService.UpdateStatusAsync（含狀態轉換驗證）
- [ ] T06：/api/cart/* Controller（需 [Authorize]）
- [ ] T07：/api/orders Controller（建立 + 查詢自己的訂單）
- [ ] T08：CheckoutController MVC（Index + Confirm）
- [ ] T09：Checkout/Index.cshtml（含 checkout.js Vue CDN 掛載）
- [ ] T10：cart-icon.js（Vue CDN，掛載到 _Layout Header）
- [ ] T11：product-detail.js（Vue CDN，「加入購物車」按鈕 + 數量選擇）
- [ ] T12：/account/orders MVC 頁面（訂單歷史列表）
- [ ] T13：/api/admin/orders Controller（列表 + 狀態更新）
- [ ] T14：後台 OrderList.vue（含狀態 Tag + 下拉更新）
```

---

## 4-E　實作（關鍵片段）

```
/speckit:implement
```

### T04：OrderService.CreateOrderAsync（Transaction）

```csharp
// src/Luminos.BLL/Services/OrderService.cs（摘要）
public async Task<ServiceResult<int>> CreateOrderAsync(string userId, CheckoutDto dto)
{
    await using var tx = await _db.Database.BeginTransactionAsync();
    try
    {
        var cart = await _cartService.GetOrCreateAsync(userId);
        if (!cart.Items.Any())
            return ServiceResult<int>.Fail("購物車是空的");

        // 庫存驗證
        foreach (var item in cart.Items)
        {
            var product = await _db.Products.FindAsync(item.ProductId);
            if (product == null || product.Stock < item.Quantity)
                return ServiceResult<int>.Fail($"商品「{product?.Name ?? "未知"}」庫存不足");
        }

        // 建立訂單
        var order = new Order
        {
            UserId = userId,
            Status = OrderStatus.Pending,
            RecipientName = dto.RecipientName,
            RecipientPhone = dto.RecipientPhone,
            ShippingAddress = dto.ShippingAddress,
            TotalAmount = cart.Items.Sum(i => i.Product.Price * i.Quantity),
            Items = cart.Items.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                ProductName = i.Product.Name,   // 快照
                UnitPrice = i.Product.Price,     // 快照
                Quantity = i.Quantity
            }).ToList()
        };
        _db.Orders.Add(order);

        // 扣庫存
        foreach (var item in cart.Items)
        {
            var product = await _db.Products.FindAsync(item.ProductId);
            product!.Stock -= item.Quantity;
        }

        // 清購物車
        _db.CartItems.RemoveRange(cart.Items);
        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return ServiceResult<int>.Ok(order.Id);
    }
    catch
    {
        await tx.RollbackAsync();
        throw;
    }
}
```

### T05：狀態轉換驗證

```csharp
private static readonly Dictionary<OrderStatus, OrderStatus[]> AllowedTransitions = new()
{
    [OrderStatus.Pending]   = [OrderStatus.Paid, OrderStatus.Cancelled],
    [OrderStatus.Paid]      = [OrderStatus.Shipped, OrderStatus.Cancelled],
    [OrderStatus.Shipped]   = [OrderStatus.Done],
    [OrderStatus.Done]      = [],
    [OrderStatus.Cancelled] = []
};
```

### T10：cart-icon.js（Vue CDN 掛載到 Header）

```javascript
// wwwroot/js/cart-icon.js
const { createApp, ref, onMounted } = Vue;
createApp({
    setup() {
        const count = ref(0);
        onMounted(async () => {
            const res = await fetch('/api/cart');
            if (res.ok) {
                const data = await res.json();
                count.value = data.totalItems;
            }
        });
        return { count };
    },
    template: `
        <a href="/checkout" class="indicator">
            <span v-if="count > 0" class="badge badge-primary badge-sm indicator-item">{{ count }}</span>
            <svg><!-- cart icon --></svg>
        </a>
    `
}).mount('#cart-icon');
```

---

## 4-F　驗收確認

```
/speckit:checklist
```

```
✅ 未登入點「加入購物車」→ 重導至 /account/login?returnUrl=...
✅ 同商品加入兩次 → CartItem.Quantity 累加，不建立新行
✅ 結帳庫存不足 → 整筆拒絕，Cart 未清空，錯誤訊息指出商品名稱
✅ 訂單建立成功 → Stock 扣減、Cart 清空、訂單 ID 返回
✅ OrderItem 的 ProductName / UnitPrice 為下單當時快照（事後改商品不影響）
✅ 後台訂單狀態更新：Pending→Paid 允許；Shipped→Cancelled 被拒絕（400）
✅ Header 購物車 icon 顯示正確件數
```

---

## 4-G　提交 Stage 4

```bash
git add .
git commit -m "feat: Stage4 - Ecommerce (cart Vue CDN, order checkout, admin order management)"
```

**下一步** → [05-stage5-finale.md](05-stage5-finale.md)
