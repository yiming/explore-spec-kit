# API Contract: /api/orders（前台）

**Base URL**: `/api/orders`
**Auth**: `[Authorize]`（需登入）
**Format**: JSON

---

## POST /api/orders

建立訂單（含 Transaction：庫存驗證 → 扣減 → 建單 → 清車）。

**Request Body**
```json
{
  "recipientName": "王小明",
  "recipientPhone": "0912345678",
  "shippingAddress": "台北市信義區信義路五段 7 號"
}
```

**Response 201**
```json
{ "orderId": 42 }
```

**Response 400** — 購物車為空
**Response 409** — 庫存不足（指出商品名稱）
```json
{ "error": "商品「示範商品」庫存不足（剩餘 0 件，需要 2 件）" }
```

---

## GET /api/orders/{id}

取得自己的訂單詳情。

**Response 200**
```json
{
  "id": 42, "status": "Pending", "recipientName": "王小明",
  "recipientPhone": "0912345678", "shippingAddress": "...",
  "totalAmount": 598.00, "createdAt": "2026-04-30T10:00:00Z",
  "items": [
    { "productName": "示範商品", "unitPrice": 299.00, "quantity": 2, "subtotal": 598.00 }
  ]
}
```

**Response 403** — 此訂單不屬於當前使用者
**Response 404** — 訂單不存在
