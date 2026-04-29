# API Contract: /api/admin/categories

**Base URL**: `/api/admin/categories`
**Auth**: `[Authorize(Roles="Admin")]` on all endpoints
**Format**: JSON

---

## GET /api/admin/categories

回傳所有分類的樹狀結構。

**Response 200**
```json
[
  {
    "id": 1,
    "name": "新聞",
    "slug": "news",
    "parentId": null,
    "sortOrder": 0,
    "isActive": true,
    "children": [
      { "id": 3, "name": "國際", "slug": "international", "parentId": 1, "sortOrder": 0, "isActive": true, "children": [] }
    ]
  }
]
```

---

## POST /api/admin/categories

建立新分類。

**Request Body**
```json
{ "name": "科技", "slug": "tech", "parentId": null, "sortOrder": 0 }
```

**Response 201** — 建立成功，回傳新分類物件
**Response 409** — Slug 已存在
```json
{ "error": "Slug 'tech' 已存在" }
```

---

## PUT /api/admin/categories/{id}

更新分類。

**Request Body**（同 POST）

**Response 200** — 更新成功
**Response 404** — 分類不存在

---

## DELETE /api/admin/categories/{id}

刪除分類（空分類才能刪除）。

**Response 204** — 刪除成功
**Response 404** — 分類不存在
**Response 409** — 分類下有文章，禁止刪除
```json
{ "error": "此分類下有 3 篇文章，無法刪除" }
```
