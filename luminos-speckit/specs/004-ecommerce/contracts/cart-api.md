# API Contract: /api/cart

**Base URL**: `/api/cart`
**Auth**: `[Authorize]`（需登入，Consumer 或 Admin）
**Format**: JSON

---

## GET /api/cart

取得當前使用者的購物車。

**Response 200**
```json
{
  "id": 1,
  "items": [
    { "id": 1, "productId": 5, "productName": "示範商品", "unitPrice": 299.00,
      "quantity": 2, "subtotal": 598.00, "mainImage": "/uploads/products/abc.jpg" }
  ],
  "totalItems": 2,
  "totalAmount": 598.00
}
```

---

## POST /api/cart/items

加入商品（已存在則累加數量）。

**Request Body**
```json
{ "productId": 5, "quantity": 1 }
```

**Response 200** — 購物車更新後的完整資料（同 GET）
**Response 400** — 數量超過 99 或商品下架
**Response 401** — 未登入

---

## PUT /api/cart/items/{itemId}

更新 CartItem 數量。

**Request Body** `{ "quantity": 3 }`

**Response 200** — 購物車更新後資料
**Response 400** — 數量 < 1 或 > 99
**Response 404** — CartItem 不屬於當前使用者

---

## DELETE /api/cart/items/{itemId}

移除 CartItem。

**Response 204** — 移除成功
**Response 404** — CartItem 不屬於當前使用者
