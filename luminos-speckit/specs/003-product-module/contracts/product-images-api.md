# API Contract: /api/admin/products/{productId}/images

**Base URL**: `/api/admin/products/{productId}/images`
**Auth**: `[Authorize(Roles="Admin")]`
**Format**: multipart/form-data（上傳）；JSON（其他）

---

## GET /api/admin/products/{productId}/images

取得商品所有圖片（依 SortOrder 排序）。

**Response 200**
```json
[
  { "id": 1, "imagePath": "/uploads/products/abc.jpg", "sortOrder": 0 },
  { "id": 2, "imagePath": "/uploads/products/def.jpg", "sortOrder": 1 }
]
```

---

## POST /api/admin/products/{productId}/images

上傳新圖片（multipart/form-data）。

**Request**: `Content-Type: multipart/form-data`，欄位 `file`（JPG/PNG，≤2MB）

**Response 201** `{ "id": 3, "imagePath": "/uploads/products/ghi.jpg", "sortOrder": 2 }`
**Response 400** 格式錯誤或超過 2MB `{ "error": "圖片不得超過 2MB" }`
**Response 409** 已有 5 張圖 `{ "error": "最多上傳 5 張圖片" }`

---

## DELETE /api/admin/products/{productId}/images/{imageId}

刪除單張圖片。

**Response 204** 刪除成功
**Response 409** 只剩 1 張時拒絕刪除 `{ "error": "至少保留一張圖片" }`

---

## PUT /api/admin/products/{productId}/images/reorder

調整圖片排序。

**Request Body**
```json
[{ "id": 2, "sortOrder": 0 }, { "id": 1, "sortOrder": 1 }]
```

**Response 200** 排序更新成功
