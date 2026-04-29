# API Contract: /api/admin/articles

**Base URL**: `/api/admin/articles`
**Auth**: `[Authorize(Roles="Admin")]` on all endpoints
**Format**: JSON

---

## GET /api/admin/articles?page=1&pageSize=20

取得後台文章列表（含草稿）。

**Response 200**
```json
{
  "items": [
    {
      "id": 1, "title": "第一篇文章", "slug": "first-article",
      "categoryId": 1, "isPublished": true,
      "publishedAt": "2026-04-29T10:00:00Z",
      "createdAt": "2026-04-29T09:00:00Z"
    }
  ],
  "totalCount": 42,
  "page": 1,
  "pageSize": 20,
  "totalPages": 3
}
```

---

## GET /api/admin/articles/{id}

取得單篇文章（含 Markdown 內文）。

**Response 200**
```json
{
  "id": 1, "title": "第一篇文章", "slug": "first-article",
  "summary": "文章摘要", "body": "## Markdown 內文\n...",
  "coverImage": "https://example.com/cover.jpg",
  "categoryId": 1, "isPublished": true,
  "publishedAt": "2026-04-29T10:00:00Z"
}
```

**Response 404** — 文章不存在

---

## POST /api/admin/articles

建立新文章（預設草稿）。

**Request Body**
```json
{
  "title": "新文章標題",
  "slug": "",
  "summary": "摘要",
  "body": "## Markdown 內文",
  "coverImage": "",
  "categoryId": 1
}
```
> `slug` 留空時由後端自動產生（中文轉拼音 kebab-case）

**Response 201** — 建立成功，回傳新文章（含自動產生的 slug）
**Response 409** — Slug 重複（手動指定時）
**Response 400** — 欄位驗證失敗

---

## PUT /api/admin/articles/{id}

更新文章內容。

**Request Body**（同 POST）

**Response 200** — 更新成功
**Response 404** — 文章不存在
**Response 409** — Slug 重複

---

## PATCH /api/admin/articles/{id}/publish

切換發布狀態。

**Request Body**
```json
{ "isPublished": true }
```

**Response 200**
```json
{ "id": 1, "isPublished": true, "publishedAt": "2026-04-29T10:00:00Z" }
```

---

## DELETE /api/admin/articles/{id}

刪除文章。

**Response 204** — 刪除成功
**Response 404** — 文章不存在
