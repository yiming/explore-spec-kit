# Data Model: 電商核心模組

**Date**: 2026-04-30 | **Feature**: 004-ecommerce

## New Entities

### ShoppingCart

| 欄位 | 類型 | 說明 |
|---|---|---|
| Id | int | 主鍵 |
| UserId | string | FK → AspNetUsers.Id，唯一（一人一車） |
| CreatedAt | DateTime | 建立時間 |
| Items | List\<CartItem\> | 導航屬性 |

### CartItem

| 欄位 | 類型 | 說明 |
|---|---|---|
| Id | int | 主鍵 |
| CartId | int | FK → ShoppingCart.Id |
| ProductId | int | FK → Product.Id |
| Quantity | int | 1–99，必填 |

**唯一性**：(CartId, ProductId) 組合唯一 → 同商品累加數量，不重複建行

### Order

| 欄位 | 類型 | 說明 |
|---|---|---|
| Id | int | 主鍵 |
| UserId | string | FK → AspNetUsers.Id |
| Status | OrderStatus (int) | 0=Pending, 1=Paid, 2=Shipped, 3=Done, 4=Cancelled |
| RecipientName | string(100) | 收件人姓名 |
| RecipientPhone | string(50) | 收件人電話 |
| ShippingAddress | string(500) | 收件地址 |
| TotalAmount | decimal(18,2) | 訂單總金額（結帳時計算快照） |
| CreatedAt | DateTime | 建立時間 |
| UpdatedAt | DateTime | 最後更新時間 |
| Items | List\<OrderItem\> | 導航屬性 |

### OrderItem

| 欄位 | 類型 | 說明 |
|---|---|---|
| Id | int | 主鍵 |
| OrderId | int | FK → Order.Id |
| ProductId | int | FK → Product.Id（保留，可查詢；顯示用快照） |
| ProductName | string(300) | **快照**：下單時的商品名稱 |
| UnitPrice | decimal(18,2) | **快照**：下單時的商品單價 |
| Quantity | int | 購買數量 |

## State Transitions（Order.Status）

```
Pending（待付款）
  ├→ Paid（已付款）
  └→ Cancelled（已取消）

Paid（已付款）
  ├→ Shipped（已出貨）
  └→ Cancelled（已取消）

Shipped（已出貨）
  └→ Done（完成）

Done、Cancelled → 終態，不允許任何轉換
```

## Migration

名稱：`Stage4_EcommerceSchema`
新增：ShoppingCarts、CartItems、Orders、OrderItems 四張資料表
FK：CartItem → Product（Restrict）；Order → IdentityUser（Restrict）；OrderItem → Order（Cascade）
Index：ShoppingCart.UserId（唯一）；Order.UserId + Status（複合，查詢效能）
