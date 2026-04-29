# Tasks: 商品管理模組

**Input**: specs/003-product-module/plan.md, spec.md, data-model.md, contracts/, research.md
**Prerequisites**: plan.md ✅ spec.md ✅ data-model.md ✅ contracts/ ✅ research.md ✅

---

## Phase 1: Setup（Entity + Migration）

**Purpose**: 修改 Category 加 Type 欄位、建立商品相關 Entity、更新 DbContext、執行 Migrations

- [x] T001 更新 `src/Luminos.DAL/Entities/Category.cs`，加入 `Type` 屬性（string，預設 "Article"）
- [x] T002 [P] 建立 `src/Luminos.DAL/Entities/Product.cs`（Id, Name, Slug, Description, Price, Stock, CategoryId, IsActive, CreatedAt, UpdatedAt）
- [x] T003 [P] 建立 `src/Luminos.DAL/Entities/ProductImage.cs`（Id, ProductId, ImagePath, SortOrder）
- [x] T004 更新 `src/Luminos.DAL/LuminosDbContext.cs`，加入 `DbSet<Product>`、`DbSet<ProductImage>`，設定 FK 與 Product.Slug 唯一索引
- [x] T005 執行 `dotnet ef migrations add Stage3_AddCategoryType`（在 Category 加 Type 欄位）
- [x] T006 執行 `dotnet ef migrations add Stage3_ProductSchema` 並 `dotnet ef database update`

**Checkpoint**: `dotnet build` 0 errors；Products / ProductImages 資料表建立完成；Category 有 Type 欄位

---

## Phase 2: Foundational（BLL Services — 阻塞所有 US）

**Purpose**: ProductService、ImageService — 所有後台 API 與前台 Controller 均依賴此 Phase

**⚠️ CRITICAL**: 所有 User Story 必須等待此 Phase 完成

- [x] T007 [P] 建立 `src/Luminos.BLL/Services/IProductService.cs`（GetPagedAsync, GetBySlugAsync, GetByIdAsync, CreateAsync, UpdateAsync, ToggleActiveAsync, DeleteAsync 介面）
- [x] T008 [P] 建立 `src/Luminos.BLL/Services/IImageService.cs`（UploadAsync, DeleteAsync, ReorderAsync, GetByProductIdAsync 介面）
- [x] T009 實作 `src/Luminos.BLL/Services/ProductService.cs`：含分類篩選（Type="Product"）、排序（createdAt_desc / price_asc / price_desc）、分頁（每頁 12）、Slug 自動產生/去重（沿用 Slugify.Core）、軟刪除（IsActive=false）
- [x] T010 實作 `src/Luminos.BLL/Services/ImageService.cs`：含 `UploadAsync`（IWebHostEnvironment，存至 wwwroot/uploads/products/，驗證 JPG/PNG ≤2MB，最多 5 張）、`DeleteAsync`（至少保留 1 張）、`ReorderAsync`
- [x] T011 在 `src/Luminos.Web/Program.cs` 注冊 `IProductService → ProductService`、`IImageService → ImageService`（注入 IWebHostEnvironment）
- [x] T012 建立目錄 `src/Luminos.Web/wwwroot/uploads/products/`（並加入 `.gitkeep`）

**Checkpoint**: `dotnet build` 0 errors；ImageService 可接收 IFormFile

---

## Phase 3: User Story 1 — 管理員 CRUD 商品 (Priority: P1) 🎯

**Goal**: 管理員可在後台建立、編輯、刪除商品，控制上下架

**Independent Test**: API `POST /api/admin/products` 建立商品；`PATCH /{id}/toggle` 切換狀態；刪除後 IsActive=false

- [x] T013 [US1] 建立 `src/Luminos.Web/Areas/Admin/Controllers/ProductsApiController.cs`（繼承 AdminControllerBase，實作 GET 列表分頁、GET 單筆、POST、PUT、PATCH toggle、DELETE 軟刪除）
- [x] T014 [P] [US1] 建立 `src/Luminos.Admin/src/api/products.js`（axios 封裝所有商品端點）
- [x] T015 [US1] 建立 `src/Luminos.Admin/src/views/ProductList.vue`（Element Plus Table + 上下架 Toggle Switch + 操作按鈕）
- [x] T016 [US1] 建立 `src/Luminos.Admin/src/views/ProductEditor.vue`（el-form：名稱、Slug、描述、價格、庫存、分類下拉，圖片區留待 US2）
- [x] T017 [US1] 更新 `src/Luminos.Admin/src/router/index.js`，加入 `/products`、`/products/new`、`/products/:id/edit` 路由

**Checkpoint**: 後台商品 CRUD 完整；上下架切換正常

---

## Phase 4: User Story 2 — 管理員管理商品圖片 (Priority: P1)

**Goal**: 管理員可上傳/刪除/排序商品圖片，至少保留 1 張

**Independent Test**: API `POST /images` 上傳成功；刪除最後一張圖回傳 409；`PUT /reorder` 更新排序

- [x] T018 [US2] 建立 `src/Luminos.Web/Areas/Admin/Controllers/ProductImagesApiController.cs`（繼承 AdminControllerBase，實作 GET 清單、POST 上傳 multipart、DELETE 單張、PUT 排序）
- [x] T019 [P] [US2] 建立 `src/Luminos.Admin/src/api/productImages.js`（axios 封裝圖片端點）
- [x] T020 [US2] 在 `src/Luminos.Admin/src/views/ProductEditor.vue` 加入圖片管理區塊（el-upload + 圖片列表 + 刪除 + 拖曳排序）

**Checkpoint**: 圖片上傳 / 刪除 / 排序完整；2MB / 5 張上限有效

---

## Phase 5: User Story 3 — 消費者瀏覽前台商品列表 (Priority: P2)

**Goal**: 前台 MVC SSR 顯示上架商品，支援分類篩選 + 排序 + 每頁 12 筆分頁

**Independent Test**: `/products` 只顯示上架商品；`?sort=price_asc` 重新排序；`?category=slug` 篩選；超出分頁 302 redirect

- [x] T021 [US3] 建立 `src/Luminos.Web/Controllers/ProductController.cs` 的 `Index` action（讀取 `page`/`category`/`sort` 參數，呼叫 `ProductService.GetPagedAsync`，超出範圍 302 redirect）
- [x] T022 [US3] 建立 `src/Luminos.Web/Views/Product/Index.cshtml`（商品卡片格狀列表 12 筆 + 左側分類 sidebar + 排序下拉 + 分頁導覽，Tailwind + Daisy UI）

**Checkpoint**: 前台商品列表功能完整；篩選、排序、分頁正確

---

## Phase 6: User Story 4 — 消費者瀏覽商品詳細頁 (Priority: P2)

**Goal**: 商品詳細頁含圖片輪播（Swiper CDN）、庫存狀態、SEO meta；下架 404

**Independent Test**: 詳細頁顯示 Swiper 輪播；庫存 0 → 按鈕禁用；頁面含 SEO meta；下架 URL → 404

- [x] T023 [US4] 在 `src/Luminos.Web/Controllers/ProductController.cs` 加入 `Detail(string slug)` action（取 slug，IsActive=false 或不存在回傳 404）
- [x] T024 [P] [US4] 建立 `src/Luminos.Web/Views/Shared/_ProductMeta.cshtml` partial（title、description、og:title、og:image、canonical 五個 SEO meta 標籤）
- [x] T025 [US4] 建立 `src/Luminos.Web/Views/Product/Detail.cshtml`（Swiper.js CDN 圖片輪播、商品描述、價格、庫存狀態按鈕，引入 `_ProductMeta`）

**Checkpoint**: 詳細頁 SEO、輪播、庫存狀態功能完整；下架 404 保護正常

---

## Phase 7: Polish & 整合

- [x] T026 確認 `src/Luminos.Web/wwwroot/uploads/products/` 目錄存在（`dotnet run` 時 ImageService 可寫入）
- [x] T027 確認 `dotnet build` 全解方案 0 errors、0 warnings
- [x] T028 執行 `npm run build`（`src/Luminos.Admin/`）更新 wwwroot/admin
- [x] T029 執行 quickstart.md 驗收流程

---

## Dependencies & Execution Order

- **Phase 1**: 無依賴，立即開始
- **Phase 2**: 依賴 Phase 1（需要 Entity 和 DbContext）
- **Phase 3, 4**: 依賴 Phase 2，可並行
- **Phase 5, 6**: 依賴 Phase 2，可與 Phase 3/4 並行
- **Phase 7**: 依賴所有 Phase 完成

### Parallel Opportunities

```bash
# Phase 2 完成後，可同時進行：
Group A: T013-T017 (US1 商品 CRUD)
Group B: T018-T020 (US2 圖片管理)  ← 依賴 T016 ProductEditor 存在
Group C: T021-T022 (US3 前台列表)
Group D: T023-T025 (US4 前台詳細頁)
```

---

## Notes

- `[P]` = 不同檔案、無依賴，可並行
- `[US#]` = 對應 spec.md User Story 編號
- Phase 4 (US2) 的 T020 依賴 T016（ProductEditor）的存在才能加入圖片區塊
- Swiper.js 使用 CDN，不需安裝 npm 套件
