# Feature Specification: 整合收尾（首頁 + 搜尋 + 收尾）

**Feature Branch**: `005-finale`
**Created**: 2026-04-30
**Status**: Draft
**Input**: 建立前台首頁、全站文字搜尋、通用分頁 Partial、補齊 SEO meta、Admin Dashboard 統計。

## User Scenarios & Testing

### User Story 1 - 消費者瀏覽首頁 (Priority: P1)

消費者訪問首頁，一眼看到最新文章和推薦商品，快速進入感興趣的內容。

**Why this priority**: 首頁是所有流量的入口，是整站整合的展示窗口。

**Independent Test**: 首頁顯示最新 3 篇已發布文章 + 最新 6 個上架商品；草稿文章和下架商品不出現。

**Acceptance Scenarios**:

1. **Given** 有已發布文章和上架商品，**When** 消費者訪問 `/`，**Then** 顯示最新 3 篇文章與最新 6 個商品
2. **Given** 已發布文章不足 3 篇，**When** 訪問首頁，**Then** 只顯示實際有的篇數（不顯示空佔位）
3. **Given** 草稿文章或下架商品，**When** 任何人訪問首頁，**Then** 這些內容完全不出現

---

### User Story 2 - 消費者使用全站搜尋 (Priority: P1)

消費者在搜尋框輸入關鍵字，同時搜尋文章和商品，結果在同一頁面顯示（文章在上，商品在下）。

**Why this priority**: 搜尋是使用者找到內容的核心路徑，整合文章和商品提供完整覆蓋。

**Independent Test**: 搜尋「測試」返回包含該字的文章和商品；關鍵字為空時重導至首頁；無結果時顯示提示訊息。

**Acceptance Scenarios**:

1. **Given** 消費者在搜尋框輸入「測試」，**When** 送出搜尋，**Then** 結果頁顯示文章區塊（上）和商品區塊（下）
2. **Given** 搜尋關鍵字為空，**When** 送出，**Then** 重導至首頁 `/`
3. **Given** 搜尋結果無符合項目，**Then** 顯示「找不到符合「{q}」的結果」
4. **Given** 草稿文章或下架商品，**When** 任何搜尋，**Then** 不出現在結果中

---

### User Story 3 - 全站分頁元件統一 (Priority: P2)

文章列表、商品列表、搜尋結果等所有分頁介面，使用同一個 Partial 元件渲染分頁導覽。

**Why this priority**: 統一分頁元件確保視覺一致性，減少維護成本。

**Independent Test**: 文章列表、商品列表的分頁導覽外觀與行為一致，均來自同一 Partial。

**Acceptance Scenarios**:

1. **Given** 文章列表有多頁，**When** 消費者切換頁碼，**Then** 分頁導覽元件外觀與商品列表相同
2. **Given** 只有一頁時，**Then** 不顯示分頁導覽

---

### User Story 4 - Admin Dashboard 資料統計 (Priority: P2)

管理員登入後台後，Dashboard 首頁顯示有意義的統計數字，而非空白頁。

**Why this priority**: Admin Dashboard 目前是空白頁，補上基本統計讓後台有實際用途。

**Independent Test**: Dashboard 顯示訂單總數、商品總數、上架商品數；數字反映資料庫實際狀態。

**Acceptance Scenarios**:

1. **Given** 管理員登入後台，**When** 訪問 `/admin/dashboard`，**Then** 顯示訂單總數、商品總數、上架商品數統計卡片
2. **Given** 資料庫有新訂單，**When** 重新整理 Dashboard，**Then** 數字即時更新

---

### Edge Cases

- 首頁：文章和商品均為零時，顯示友善的「目前尚無內容」提示
- 搜尋：關鍵字含特殊字元（`%`, `_`）時，LIKE 查詢應正確處理，不洩漏 SQL 語法
- `robots.txt`：/robots.txt 路徑回傳純文字，Disallow: /admin

## Requirements

### Functional Requirements

- **FR-001**: 前台首頁 MUST 顯示最新 3 篇已發布文章（按 PublishedAt 降序）
- **FR-002**: 前台首頁 MUST 顯示最新 6 個上架商品（按 CreatedAt 降序）
- **FR-003**: 全站搜尋 MUST 對文章（標題、摘要）和商品（名稱、描述）同時執行關鍵字搜尋
- **FR-004**: 搜尋只回傳已發布文章和上架商品
- **FR-005**: 搜尋關鍵字為空時 MUST 重導至首頁
- **FR-006**: 搜尋無結果時 MUST 顯示「找不到符合「{關鍵字}」的結果」
- **FR-007**: 全站分頁介面 MUST 使用同一個通用分頁 Partial（不依賴第三方套件）
- **FR-008**: 首頁 `<head>` MUST 包含 og:image（取第一個上架商品主圖，若無則省略）
- **FR-009**: `/robots.txt` MUST 回傳純文字，包含 `Disallow: /admin`
- **FR-010**: Admin Dashboard MUST 顯示訂單總數、商品總數、上架商品數統計卡片

## Success Criteria

### Measurable Outcomes

- **SC-001**: 首頁載入後，消費者無需捲動即可看到文章和商品推薦區塊
- **SC-002**: 搜尋關鍵字的結果在 2 秒內呈現
- **SC-003**: 全站所有分頁介面的分頁元件外觀與行為 100% 一致（來自同一 Partial）
- **SC-004**: Admin Dashboard 的統計數字 100% 反映資料庫實際狀態（非寫死）

## Assumptions

- 搜尋使用資料庫 LIKE 查詢，不使用全文索引（Demo 範圍，資料量小）
- 搜尋特殊字元使用參數化查詢防止 SQL Injection，但不做前端格式限制
- 首頁 Hero 區塊為靜態品牌標語，不需後台設定
- 不實作 sitemap.xml（Demo 範圍外）
- 分頁 Partial 不依賴第三方套件，以 HTML + Tailwind 實作
- Admin Dashboard 統計為即時查詢，不使用快取
