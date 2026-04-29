# API Contract: /api/admin/orders

**Base URL**: `/api/admin/orders`
**Auth**: `[Authorize(Roles="Admin")]`
**Format**: JSON

---

## GET /api/admin/orders?status=&page=1&pageSize=20

取得訂單列表（可依狀態篩選）。

**Query Params**: `status`（可選：Pending/Paid/Shipped/Done/Cancelled）

**Response 200**
```json
{
  "items": [
    { "id": 42, "userId": "xxx", "status": "Pending", "recipientName": "王小明",
      "totalAmount": 598.00, "createdAt": "2026-04-30T10:00:00Z" }
  ],
  "totalCount": 5, "page": 1, "pageSize": 20, "totalPages": 1
}
```

---

## PUT /api/admin/orders/{id}/status

更新訂單狀態（須符合狀態機允許轉換）。

**Request Body** `{ "status": "Paid" }`

**Response 200** — 狀態更新成功 `{ "id": 42, "status": "Paid" }`
**Response 400** — 非法狀態轉換
```json
{ "error": "訂單狀態 Shipped 不允許轉換為 Cancelled" }
```
**Response 404** — 訂單不存在
