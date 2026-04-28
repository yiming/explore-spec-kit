# 03 — Stage 3：商品模組

> **目標**：完成商品 CRUD（後台，含多圖上傳）、前台商品列表與詳細頁（MVC SSR）。  
> **預計時間**：3–4 小時  
> **完成訊號**：後台可管理商品與圖片；前台可瀏覽商品列表（含分類篩選）與詳細頁

---

## 3-A　指定功能規格

```
/speckit:specify

功能名稱：商品管理模組
說明：管理員可在後台管理商品（含多張圖片、庫存）；
     消費者可在前台瀏覽商品列表（含分類篩選）與詳細頁面。
     共用 Stage 2 建立的 Category（Type=Product）。
```

### Claude Code 提問（摘要）

```
Q1：商品圖片存放位置（本地 wwwroot 還是 cloud storage）？
Q2：庫存為 0 時，商品頁面如何呈現？
Q3：商品有「上架 / 下架」狀態嗎？
Q4：是否需要商品規格（例如尺寸、顏色的 SKU 變體）？
Q5：前台商品列表排序規則（最新 / 價格高低）？
```

### 開發者回答

```
A1：本地 wwwroot/uploads/products/，Demo 不用 cloud。
A2：庫存為 0 時顯示「已售完」，禁止加入購物車。
A3：有 IsActive（上架/下架），下架商品前台不顯示。
A4：不做 SKU 變體，Demo 只有單一規格。
A5：預設按 CreatedAt 降序，使用者可選「價格由低到高 / 高到低」。
```

### 產出：`specs/features/03-products.md`（摘要）

```markdown
# 商品管理模組規格

## Entities
- Product: Id, Name, Slug, Description, Price(decimal), Stock(int),
           CategoryId, IsActive, CreatedAt, UpdatedAt
- ProductImage: Id, ProductId, ImagePath, SortOrder, IsMain

## Acceptance Criteria
- [ ] 後台可新增商品，並上傳 1~5 張圖片（第一張為主圖）
- [ ] 商品 Slug 由名稱自動產生，唯一性驗證
- [ ] 前台商品列表：僅顯示 IsActive=true，支援分類篩選 + 排序 + 分頁（每頁 12 筆）
- [ ] 前台詳細頁：顯示商品圖片輪播（若有多張）、價格、庫存狀態
- [ ] 庫存為 0 時，「加入購物車」按鈕禁用並顯示「已售完」
- [ ] 下架商品（IsActive=false）在前台任何頁面不出現
```

---

## 3-B　釐清歧義

```
/speckit:clarify
```

**確認事項**：
- 圖片上傳格式：JPG / PNG，單檔不超過 2MB，後端驗證
- 圖片刪除：後台可單獨刪除某張圖，但至少保留一張
- 商品刪除：若已有訂單關聯，改為「軟刪除」（IsActive=false），不實際刪除記錄

---

## 3-C　技術規劃

```
/speckit:plan
```

```
DAL：新增 Product、ProductImage Entity；Migration：Stage3_ProductSchema

BLL：
  - ProductService：GetPagedAsync（含篩選排序）, GetBySlugAsync,
                    CreateAsync, UpdateAsync, ToggleActiveAsync
  - ImageService：UploadAsync（存 wwwroot）, DeleteAsync, ReorderAsync

Web — 後台 API：
  - /api/admin/products（CRUD）
  - /api/admin/products/{id}/images（上傳、刪除、排序）

Web — 後台 Vue CLI：
  - ProductList.vue（Table + 上下架切換）
  - ProductEditor.vue（表單 + 多圖上傳 el-upload）

Web — 前台 MVC：
  - ProductController：Index（列表 + 篩選排序分頁）, Detail（含 SEO meta）
  - Views：Product/Index.cshtml, Product/Detail.cshtml（含庫存狀態）
```

---

## 3-D　拆解任務

```
/speckit:tasks
```

**任務清單**：

```markdown
- [ ] T01：建立 Product、ProductImage Entity；更新 DbContext
- [ ] T02：Stage3_ProductSchema Migration
- [ ] T03：實作 ProductService（含篩選、排序邏輯）
- [ ] T04：實作 ImageService（上傳到 wwwroot/uploads/products/，生成唯一檔名）
- [ ] T05：/api/admin/products CRUD Controller
- [ ] T06：/api/admin/products/{id}/images Controller（上傳/刪除/排序）
- [ ] T07：Vue — ProductList.vue（含上下架 Toggle Switch）
- [ ] T08：Vue — ProductEditor.vue（el-form + el-upload 多圖，拖曳排序）
- [ ] T09：前台 ProductController.Index（篩選 + 排序 + 分頁）
- [ ] T10：前台 Product/Index.cshtml（商品卡片格 + 篩選 sidebar）
- [ ] T11：前台 ProductController.Detail（404 if 下架）
- [ ] T12：前台 Product/Detail.cshtml（圖片輪播 + 庫存狀態 + SEO meta）
```

---

## 3-E　實作（關鍵片段）

```
/speckit:implement
```

### T04：ImageService 上傳

```csharp
// src/Luminos.BLL/Services/ImageService.cs（摘要）
public async Task<string> UploadAsync(IFormFile file, string folder)
{
    var ext = Path.GetExtension(file.FileName).ToLower();
    if (file.Length > 2 * 1024 * 1024)
        throw new InvalidOperationException("圖片不得超過 2MB");

    var fileName = $"{Guid.NewGuid()}{ext}";
    var dir = Path.Combine(_env.WebRootPath, "uploads", folder);
    Directory.CreateDirectory(dir);

    await using var stream = new FileStream(Path.Combine(dir, fileName), FileMode.Create);
    await file.CopyToAsync(stream);
    return $"/uploads/{folder}/{fileName}";
}
```

### T09：前台排序篩選

```csharp
// ProductController.Index（摘要）
public async Task<IActionResult> Index(int? categoryId, string sort, int page = 1)
{
    var query = _productService.GetActiveQuery(categoryId);
    query = sort switch
    {
        "price_asc"  => query.OrderBy(p => p.Price),
        "price_desc" => query.OrderByDescending(p => p.Price),
        _            => query.OrderByDescending(p => p.CreatedAt)
    };
    var vm = await query.ToPagedListAsync(page, 12);
    ViewBag.CategoryId = categoryId;
    ViewBag.Sort = sort;
    return View(vm);
}
```

### T12：庫存狀態呈現（View 片段）

```html
<!-- Product/Detail.cshtml（庫存狀態按鈕）-->
@if (Model.Stock > 0)
{
    <button class="btn btn-primary btn-wide" id="addToCart"
            data-product-id="@Model.Id">
        加入購物車
    </button>
}
else
{
    <button class="btn btn-disabled btn-wide" disabled>已售完</button>
}
```

---

## 3-F　驗收確認

```
/speckit:checklist
```

```
✅ 後台可新增商品並上傳 1~5 張圖片
✅ 主圖（SortOrder=0）在列表與詳細頁正確顯示
✅ 前台商品列表：分類篩選 + 排序切換 + 每頁 12 筆分頁
✅ 前台詳細頁：圖片輪播（Swiper.js CDN）、價格、庫存狀態
✅ 庫存 0 → 按鈕 disabled + 顯示「已售完」
✅ 下架商品前台不出現，直接訪問 /product/slug 回 404
```

---

## 3-G　提交 Stage 3

```bash
git add .
git commit -m "feat: Stage3 - Product module (CRUD, image upload, MVC SSR front-end)"
```

**下一步** → [04-stage4-ecommerce.md](04-stage4-ecommerce.md)
