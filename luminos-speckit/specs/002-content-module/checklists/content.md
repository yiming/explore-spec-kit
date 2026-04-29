# Content & SEO Requirements Quality Checklist: 內容管理模組

**Purpose**: 驗證內容管理模組規格的完整性、清晰度與可量測性，聚焦 SEO、API 契約與資料完整性需求
**Created**: 2026-04-29
**Feature**: [spec.md](../spec.md)
**Depth**: Standard | **Audience**: Reviewer (PR) | **Focus**: SEO Requirements + API Contract Quality

---

## Requirement Completeness

- [ ] CHK001 - 六個必要 SEO meta 標籤（title、description、og:title、og:description、og:image、canonical）是否在規格中完整列舉？ [Completeness, Spec §FR-009]
- [ ] CHK002 - `og:image` 無封面圖時的 fallback 值是否在規格中有明確定義（預設圖片 URL 或省略標籤）？ [Completeness, Spec Edge Cases]
- [ ] CHK003 - 分類樹狀結構的深度限制（最多兩層）是否在規格的 FR 或 Data Model 中明確記載，而非僅出現在 Assumptions？ [Completeness, Spec §FR-001]
- [ ] CHK004 - 後台文章列表是否有排序需求的規格（依建立時間降序）？ [Completeness, Spec §Assumptions]
- [ ] CHK005 - Admin API 端點的認證需求（需 Admin Role）是否在規格層級有明確記載？ [Completeness, Spec §FR-003, Gap]

---

## Requirement Clarity

- [ ] CHK006 - Slug 自動產生後「重複加 `-2`、`-3`」的規則是否明確：最大後綴數、無限重試的終止條件是否定義？ [Clarity, Spec Edge Cases]
- [ ] CHK007 - 「手動輸入重複 Slug 時顯示錯誤」的時機是否清楚：儲存前（即時驗證）還是送出後（伺服器端）？ [Clarity, Spec §FR-004]
- [ ] CHK008 - 「已發布文章按 PublishedAt 降序」中，PublishedAt 相同時的排序 tiebreaker 是否定義？ [Clarity, Spec §FR-006]
- [ ] CHK009 - `canonical` URL 的格式規格是否明確（含 scheme/hostname、不含 querystring？）？ [Clarity, Spec §FR-009]
- [ ] CHK010 - Markdown 內文渲染的支援範圍是否在規格中定義（CommonMark 標準？是否支援 HTML 標籤、程式碼區塊？）？ [Clarity, Spec §FR-008, Gap]

---

## Requirement Consistency

- [ ] CHK011 - 分類篩選「包含子分類文章」（FR-007）是否與 User Story 3 的驗收情境（AC 3）表述一致？ [Consistency, Spec §FR-007 vs §US3]
- [ ] CHK012 - 草稿文章保護需求在「列表不顯示」（FR-006）和「詳細頁 404」（FR-010）兩處是否一致，無矛盾？ [Consistency, Spec §FR-006 vs §FR-010]
- [ ] CHK013 - `PublishedAt` 的設定時機（「發布時自動記錄」）在 FR-005 和 Data Model 的狀態轉換圖中是否一致描述？ [Consistency, Spec §FR-005 vs data-model.md]

---

## Acceptance Criteria Quality

- [ ] CHK014 - SC-002「分 ⌈N/10⌉ 頁」的公式是否在所有整除和非整除情境下均可量測（例：10 篇 = 1 頁；11 篇 = 2 頁）？ [Measurability, Spec §SC-002]
- [ ] CHK015 - SC-004「100% 包含六個 SEO meta 標籤」的量測方式是否可客觀驗證（HTML 原始碼層級，而非瀏覽器解析後）？ [Measurability, Spec §SC-004]
- [ ] CHK016 - SC-005「分類刪除保護 100% 有效」中「無論透過何種方式」是否有明確邊界（API 直接呼叫？繞過 UI 的工具？）？ [Measurability, Spec §SC-005]
- [ ] CHK017 - SC-001「3 分鐘內完成分類 + 文章 + 發布流程」的起點與終點是否明確（從開啟後台到文章出現在前台）？ [Measurability, Spec §SC-001]

---

## Scenario Coverage

- [ ] CHK018 - 是否定義了「無已發布文章」時前台列表的顯示需求（空狀態 UI）？ [Coverage, Gap]
- [ ] CHK019 - 是否定義了分類下同時有文章和子分類時，刪除分類的處理規則？ [Coverage, Spec Edge Cases]
- [ ] CHK020 - 是否定義了管理員編輯「已發布文章」後，前台立即反映更新的時效需求？ [Coverage, Gap]
- [ ] CHK021 - 消費者訪問不存在 Slug 的文章頁面，404 行為是否在規格中明確（與草稿 404 相同處理？）？ [Coverage, Spec §FR-010]

---

## Edge Case Coverage

- [ ] CHK022 - 分類 Slug 與文章 Slug 的唯一性範圍是否明確定義：兩者之間是否可以重複？ [Edge Case, data-model.md, Gap]
- [ ] CHK023 - 文章 Body 為空字串時，Markdown 渲染的行為是否在規格中定義？ [Edge Case, Gap]
- [ ] CHK024 - `?category=slug` 使用不存在分類 Slug 時，前台回傳空列表還是 404，是否在規格中定義？ [Edge Case, Spec §FR-007, Gap]

---

## API Requirements Quality

- [ ] CHK025 - API 契約（contracts/）中，所有端點的認證失敗（401）回傳格式是否在規格層級定義？ [Completeness, contracts/]
- [ ] CHK026 - `PATCH /api/admin/articles/{id}/publish` 端點，Request Body 結構是否在 spec 或 contracts 中有明確格式規格？ [Clarity, contracts/articles-api.md]
- [ ] CHK027 - 後台文章列表 API 的分頁參數（page, pageSize）預設值和最大值是否在規格中定義？ [Clarity, contracts/articles-api.md, Gap]

---

## Notes

- `[Gap]` 標記的項目為規格中尚未明確定義的潛在空缺，建議在 `/speckit-clarify` 後續回合補充
- 本 checklist 測試需求品質，不驗證實作行為
- SEO 相關項目（CHK001, CHK009, CHK015）是本 Stage 最高風險區域，建議優先審閱
