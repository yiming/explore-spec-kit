# Feature Specification: 內容管理模組（分類 + 文章）

**Feature Branch**: `002-content-module`
**Created**: 2026-04-29
**Status**: Draft
**Input**: 管理員可在後台管理文章分類與文章；消費者可在前台瀏覽文章列表（依分類篩選）與詳細頁面。前台以 MVC SSR 渲染，保持 SEO。

## User Scenarios & Testing

### User Story 1 - 管理員管理文章分類 (Priority: P1)

管理員可在後台建立、編輯、刪除文章分類，支援兩層階層（父分類 + 子分類）。

**Why this priority**: 分類是文章的必要前提，沒有分類就無法建立文章。

**Independent Test**: 管理員建立一個父分類「新聞」與子分類「國際」，列表正確顯示層級關係；刪除有文章的分類時顯示錯誤，禁止刪除。

**Acceptance Scenarios**:

1. **Given** 管理員在後台分類管理頁，**When** 建立父分類（名稱、Slug），**Then** 分類出現在列表頂層
2. **Given** 已有父分類，**When** 建立子分類（選擇父分類），**Then** 子分類正確掛載於父分類下
3. **Given** 分類下有文章，**When** 管理員嘗試刪除該分類，**Then** 顯示錯誤訊息「此分類下有文章，無法刪除」
4. **Given** 空分類，**When** 管理員刪除，**Then** 分類從列表移除

---

### User Story 2 - 管理員 CRUD 文章 (Priority: P1)

管理員可建立、編輯文章，使用 Markdown 撰寫內文，並手動切換草稿 / 已發布狀態。

**Why this priority**: 文章是內容模組的核心功能，管理員操作的主體。

**Independent Test**: 管理員建立一篇 Markdown 文章並設為已發布，前台列表出現該文章；切換回草稿後，前台不再顯示。

**Acceptance Scenarios**:

1. **Given** 管理員在後台文章編輯頁，**When** 填入標題 / 摘要 / Markdown 內文 / 分類並儲存，**Then** 文章以草稿狀態建立，Slug 由標題自動產生
2. **Given** Slug 與已存在文章相同，**When** 儲存，**Then** 顯示錯誤「Slug 已存在」
3. **Given** 草稿文章，**When** 管理員按「發布」，**Then** 文章狀態改為已發布，PublishedAt 設為當下時間
4. **Given** 已發布文章，**When** 管理員按「取消發布」，**Then** 文章退回草稿，從前台消失

---

### User Story 3 - 消費者瀏覽前台文章列表 (Priority: P2)

消費者可在前台瀏覽已發布文章，支援分類篩選與分頁。

**Why this priority**: 前台展示是內容的最終目的，依賴後台先有資料。

**Independent Test**: 前台列表只顯示已發布文章，按 PublishedAt 降序排列，每頁 10 篇；點選分類篩選後只顯示該分類（含子分類）的文章。

**Acceptance Scenarios**:

1. **Given** 有 15 篇已發布文章，**When** 消費者訪問 `/articles`，**Then** 顯示第 1 頁 10 篇，有分頁導覽
2. **Given** 消費者訪問 `/articles?page=2`，**Then** 顯示第 11–15 篇
3. **Given** 選擇某分類，**When** 消費者訪問 `/articles?category=news`，**Then** 只顯示該分類（含子分類）的已發布文章
4. **Given** 草稿文章，**When** 消費者在任何前台頁面，**Then** 草稿文章完全不出現

---

### User Story 4 - 消費者瀏覽文章詳細頁（SEO） (Priority: P2)

消費者可讀取文章詳細內容，Markdown 渲染為 HTML；頁面包含完整 SEO meta 標籤。

**Why this priority**: SEO 是前台 SSR 的核心價值，每篇文章頁都必須符合。

**Independent Test**: 文章詳細頁 HTML `<head>` 包含 title、description、og:title、og:description、og:image、canonical；草稿文章 URL 回傳 404。

**Acceptance Scenarios**:

1. **Given** 已發布文章 Slug 為 `intro-to-net`，**When** 消費者訪問 `/articles/intro-to-net`，**Then** 頁面顯示完整 Markdown 渲染內容
2. **Given** 文章頁，**When** 瀏覽器或爬蟲讀取 `<head>`，**Then** 包含 title、description、og:title、og:description、og:image、canonical 六個標籤
3. **Given** 草稿文章 Slug，**When** 消費者訪問，**Then** 回傳 404

---

### Edge Cases

- 文章 Slug 重複時自動加後綴（`-2`、`-3`）或顯示錯誤（手動覆寫時才顯示錯誤）
- 分類下的子分類刪除：子分類無文章時可刪；有文章時同樣禁止刪除
- 文章封面圖（CoverImage）為空時，`og:image` 標籤使用站台預設圖片
- 超過最後一頁的 `?page=N` 請求：自動 Redirect（302）至最後一頁

## Clarifications

### Session 2026-04-29

- Q: Slug 中文處理規則？ → A: 中文轉拼音 + kebab-case（例：「國際新聞」→ `guo-ji-xin-wen`）
- Q: 分頁超出邊界的行為？ → A: 自動 Redirect（302）至最後一頁
- Q: 後台分類 UI 呈現方式？ → A: 樹狀元件（Tree），以縮排顯示父子關係

## Requirements

### Functional Requirements

- **FR-001**: 管理員 MUST 能建立兩層文章分類（父分類、子分類），每個分類有名稱與 Slug
- **FR-002**: 管理員 MUST 能對空分類執行刪除；有文章的分類 MUST 禁止刪除並顯示提示
- **FR-003**: 管理員 MUST 能建立文章，包含：標題、Slug（自動產生可覆寫）、摘要、Markdown 內文、分類、封面圖
- **FR-004**: Slug MUST 在系統中唯一；手動輸入重複 Slug 時 MUST 顯示錯誤
- **FR-005**: 管理員 MUST 能切換文章狀態（草稿 ↔ 已發布）；發布時自動記錄 PublishedAt
- **FR-006**: 前台文章列表 MUST 只顯示已發布文章，按 PublishedAt 降序，每頁 10 篇，支援 `?page=N` 分頁
- **FR-007**: 前台文章列表 MUST 支援 `?category=slug` 篩選，包含子分類的文章
- **FR-008**: 前台文章詳細頁 MUST 將 Markdown 內文渲染為 HTML
- **FR-009**: 前台文章詳細頁 `<head>` MUST 包含：title、description、og:title、og:description、og:image、canonical
- **FR-010**: 草稿文章詳細頁 MUST 回傳 404

### Key Entities

- **Category**: Id, Name, Slug, ParentId (nullable), SortOrder, IsActive
- **Article**: Id, Title, Slug, Summary, Body (Markdown), CoverImage, CategoryId, AuthorId (IdentityUser), IsPublished, PublishedAt (nullable), CreatedAt, UpdatedAt

## Success Criteria

### Measurable Outcomes

- **SC-001**: 管理員可在 3 分鐘內完成建立分類 + 建立文章 + 發布的完整流程
- **SC-002**: 前台文章列表分頁正確：N 篇文章分 ⌈N/10⌉ 頁，每頁最多 10 篇
- **SC-003**: 草稿文章 0% 出現在前台任何頁面（列表或詳細頁均不可見）
- **SC-004**: 每篇前台文章詳細頁 100% 包含六個必要 SEO meta 標籤
- **SC-005**: 分類刪除保護 100% 有效：有文章的分類無論透過何種方式嘗試刪除均回傳錯誤

## Assumptions

- 文章作者（AuthorId）固定為當前登入的管理員，不支援多作者
- 不支援文章標籤（Tag）系統，僅以分類組織內容
- Slug 自動產生規則：中文字轉拼音，英數字轉 kebab-case、全小寫（例：「國際新聞」→ `guo-ji-xin-wen`）；特殊符號移除
- 後台文章列表不需要全文搜尋，依建立時間降序排列即可
- 封面圖（CoverImage）儲存為 URL 字串，不處理檔案上傳（本 Stage）
