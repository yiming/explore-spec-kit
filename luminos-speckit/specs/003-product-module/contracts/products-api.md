# API Contract: /api/admin/products

**Base URL**: `/api/admin/products`
**Auth**: `[Authorize(Roles="Admin")]`
**Format**: JSON

---

## GET /api/admin/products?page=1&pageSize=20

取得後台商品列表（含下架）。

**Response 200**
```json
{
  "items": [
    { "id": 1, "name": "示範商品", "slug": "demo-product", "price": 299.00,
      "stock": 10, "categoryId": 3, "isActive": true,
      "mainImage": "/uploads/products/abc.jpg", "createdAt": "2026-04-30T10:00:00Z" }
  ],
  "totalCount": 5, "page": 1, "pageSize": 20, "totalPages": 1
}
```

---

## POST /api/admin/products

建立商品（圖片另行上傳）。

**Request Body**
```json
{ "name": "商品名稱", "slug": "", "description": "詳細描述", "price": 299.00, "stock": 10, "categoryId": 3 }
```
`slug` 留空時自動產生（Slugify）

**Response 201** `{ "id": 1 }`
**Response 409** Slug 重複

---

## PUT /api/admin/products/{id}

更新商品基本資料。

**Response 200** / **404** / **409**

---

## PATCH /api/admin/products/{id}/toggle

切換上下架狀態。

**Response 200** `{ "id": 1, "isActive": false }`

---

## DELETE /api/admin/products/{id}

刪除商品（軟刪除：IsActive=false）。

**Response 204** / **404**
