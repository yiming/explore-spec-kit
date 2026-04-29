# Feature Specification: 商品管理模組

**Feature Branch**: `003-product-module`
**Created**: 2026-04-30
**Status**: Draft
**Input**: 管理員可在後台管理商品（含多張圖片、庫存）；消費者可在前台瀏覽商品列表（含分類篩選）與詳細頁面。共用 Stage 2 建立的 Category（Type=Product）。

## User Scenarios & Testing

### User Story 1 - 管理員 CRUD 商品 (Priority: P1)

管理員可在後台建立、編輯、刪除商品，設定價格與庫存，並上傳 1 至 5 張圖片，可控制商品上下架。

**Why this priority**: 商品是電商的核心資料，後台管理是一切的前提。

**Independent Test**: 管理員建立一筆商品（含 2 張圖片），確認商品出現在後台列表；將第一張設為主圖，詳細頁正確顯示；下架後前台不可見。

**Acceptance Scenarios**:

1. **Given** 管理員在後台商品管理頁，**When** 填入商品名稱、描述、價格、庫存、分類並上傳 2 張圖片送出，**Then** 商品以上架狀態建立，Slug 由名稱自動產生
2. **Given** 圖片檔案超過 2MB，**When** 上傳，**Then** 顯示錯誤「圖片不得超過 2MB」，拒絕上傳
3. **Given** 已有商品，**When** 管理員切換為下架，**Then** 商品從前台完全消失，直接訪問 URL 回 404
4. **Given** 商品下有訂單紀錄（Stage 4 建立），**When** 管理員刪除商品，**Then** 改為軟刪除（IsActive=false），不實際移除資料

---

### User Story 2 - 管理員管理商品圖片 (Priority: P1)

管理員可對商品圖片進行新增、刪除、調整排序，第一張圖為主圖。

**Why this priority**: 圖片是商品展示的核心，是 US1 的重要附屬功能。

**Independent Test**: 上傳 3 張圖後刪除第 2 張，確認剩 2 張；調整排序，詳細頁主圖隨之更新；嘗試刪除最後一張圖，顯示錯誤。

**Acceptance Scenarios**:

1. **Given** 商品有 3 張圖，**When** 管理員刪除第 2 張，**Then** 剩 2 張，順序維持正確
2. **Given** 商品只有 1 張圖，**When** 管理員嘗試刪除，**Then** 顯示錯誤「至少保留一張圖片」
3. **Given** 管理員調整圖片排序，**When** 儲存，**Then** 前台詳細頁圖片顯示順序更新，SortOrder=0 為主圖

---

### User Story 3 - 消費者瀏覽前台商品列表 (Priority: P2)

消費者可在前台瀏覽上架商品，支援商品分類篩選、排序切換（預設最新 / 價格低到高 / 價格高到低）、分頁。

**Why this priority**: 前台展示依賴後台先有資料，且不影響後台管理功能。

**Independent Test**: 有 13 筆上架商品，前台列表第 1 頁顯示 12 筆，第 2 頁 1 筆；切換「價格由低到高」後順序改變；下架商品完全不出現。

**Acceptance Scenarios**:

1. **Given** 有 13 筆上架商品，**When** 消費者訪問 `/products`，**Then** 顯示 12 筆，有分頁導覽
2. **Given** 消費者選擇「價格由低到高」排序，**Then** 商品依價格升序重新排列
3. **Given** 消費者選擇商品分類，**When** 篩選，**Then** 只顯示該分類的上架商品
4. **Given** 下架商品，**When** 消費者在任何前台頁面，**Then** 完全不出現

---

### User Story 4 - 消費者瀏覽商品詳細頁 (Priority: P2)

消費者可查看商品完整資訊：多張圖片輪播、詳細描述、價格、庫存狀態（可購買 / 已售完）。

**Why this priority**: 詳細頁是加入購物車的前置步驟，也需要 SEO meta。

**Independent Test**: 商品詳細頁顯示圖片輪播；庫存 0 時按鈕顯示「已售完」且不可點；頁面含 SEO meta；下架商品 URL 回 404。

**Acceptance Scenarios**:

1. **Given** 商品有 3 張圖片，**When** 消費者訪問詳細頁，**Then** 顯示圖片輪播（可切換）
2. **Given** 商品庫存 > 0，**When** 消費者訪問詳細頁，**Then** 顯示「加入購物車」按鈕（可點擊）
3. **Given** 商品庫存 = 0，**When** 消費者訪問詳細頁，**Then** 顯示「已售完」，按鈕禁用
4. **Given** 下架商品 Slug，**When** 消費者訪問，**Then** 回傳 404

---

### Edge Cases

- 商品無圖片時前台顯示預設圖（不應出現破圖）
- 圖片格式限制：JPG / PNG，其他格式拒絕上傳
- 商品 Slug 與 Article Slug 的唯一性範圍各自獨立（兩者可以相同）
- `?page=N` 超出範圍時 302 redirect 至最後一頁
- 價格輸入負數或非數字時顯示驗證錯誤

## Clarifications

### Session 2026-04-30

- Q: Category.Type 欄位如何加入？ → A: 新增 Migration 在 Category 資料表加 Type 欄位（string，預設 "Article"），商品分類使用 Type="Product"
- Q: 商品建立時圖片是否為必填？ → A: 必填，建立商品時 MUST 至少上傳 1 張圖片

## Requirements

### Functional Requirements

- **FR-001**: 管理員 MUST 能建立商品，包含：名稱、Slug（自動產生可覆寫）、描述、價格、庫存數量、商品分類
- **FR-002**: 商品 Slug MUST 在商品系統中唯一；手動重複輸入時 MUST 顯示錯誤
- **FR-003**: 管理員 MUST 能上傳 1 至 5 張圖片；每張 MUST 為 JPG 或 PNG 且不超過 2MB；建立商品時 MUST 至少上傳 1 張圖片
- **FR-004**: 管理員 MUST 能刪除圖片，但商品至少保留 1 張圖片；MUST 能調整圖片排序
- **FR-005**: 管理員 MUST 能切換商品上下架狀態（IsActive）
- **FR-006**: 下架商品 MUST NOT 出現在前台任何頁面；直接訪問其 URL MUST 回傳 404
- **FR-007**: 前台商品列表 MUST 只顯示上架商品，每頁 12 筆，支援 `?page=N` 分頁
- **FR-008**: 前台商品列表 MUST 支援分類篩選（`?category=slug`）和排序（`?sort=price_asc|price_desc`，預設 `createdAt_desc`）
- **FR-009**: 前台商品詳細頁 MUST 顯示多張圖片輪播、商品描述、價格
- **FR-010**: 庫存為 0 時，詳細頁 MUST 顯示「已售完」並禁用加入購物車按鈕
- **FR-011**: 前台商品詳細頁 MUST 包含 SEO meta（title、description、og:title、og:image、canonical）

### Key Entities

- **Product**: Id, Name, Slug, Description, Price (decimal), Stock (int), CategoryId, IsActive, CreatedAt, UpdatedAt
- **ProductImage**: Id, ProductId, ImagePath, SortOrder, IsMain (SortOrder=0 為主圖)

## Success Criteria

### Measurable Outcomes

- **SC-001**: 管理員可在 5 分鐘內完成建立商品（含上傳 2 張圖片、設定分類）到前台可見的完整流程
- **SC-002**: 前台商品列表分頁正確：N 筆上架商品分 ⌈N/12⌉ 頁，每頁最多 12 筆
- **SC-003**: 下架商品 0% 出現在前台（列表、詳細頁均不可見）
- **SC-004**: 圖片上傳保護 100% 有效：超過 2MB 或非 JPG/PNG 的檔案均被拒絕
- **SC-005**: 庫存 0 時，加入購物車按鈕 100% 禁用（無法透過任何前台操作觸發購買）

## Assumptions

- 商品分類共用 Stage 2 的 Category，Stage 3 新增 Migration 在 Category 加 Type 欄位（預設 "Article"），商品分類使用 Type="Product"
- 圖片儲存於本機 `wwwroot/uploads/products/`，不使用 cloud storage（Demo 環境）
- 圖片輪播使用 Swiper.js CDN（前台），不需要另裝 npm 套件
- 不支援 SKU 變體（顏色、尺寸等），每筆商品只有單一規格
- 商品刪除：若有訂單關聯（Stage 4 建立）則軟刪除；目前 Stage 3 暫以 IsActive=false 實作保護
- 加入購物車按鈕在 Stage 3 只是 UI 呈現（disabled/enabled），實際購物車功能在 Stage 4 實作
