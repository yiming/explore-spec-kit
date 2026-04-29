# Product & Upload Requirements Quality Checklist: 商品管理模組

**Purpose**: 驗證商品管理模組規格的完整性、清晰度與可量測性，聚焦圖片上傳限制、商品生命週期與庫存需求品質
**Created**: 2026-04-30
**Feature**: [spec.md](../spec.md)
**Depth**: Standard | **Audience**: Reviewer (PR) | **Focus**: Upload Requirements + Product Lifecycle Quality

---

## Requirement Completeness

- [ ] CHK001 - 圖片上傳失敗時（格式錯誤、超過 2MB）的錯誤訊息內容與格式是否在規格中定義？ [Completeness, Spec §FR-003, Gap]
- [ ] CHK002 - 商品建立與圖片上傳是否為分步操作（先建商品，再上傳圖片）的需求是否在規格中明確記載？ [Completeness, Gap]
- [ ] CHK003 - 商品無圖片時（上傳失敗或全部刪除後）前台的顯示需求（預設圖 URL / 破圖處理）是否完整定義？ [Completeness, Spec Edge Cases]
- [ ] CHK004 - 圖片排序調整後，前台詳細頁的即時性需求是否定義（下次頁面載入才生效，還是即時更新）？ [Completeness, Gap]
- [ ] CHK005 - 商品軟刪除（IsActive=false）後，管理員是否可以重新上架（恢復）的需求是否定義？ [Completeness, Gap]

---

## Requirement Clarity

- [ ] CHK006 - 「SortOrder=0 為主圖」的定義是否與「第一張圖為主圖」的說法一致，無歧義？ [Clarity, data-model.md]
- [ ] CHK007 - 「禁止加入購物車」（庫存=0 時）的範圍是否明確：僅禁用按鈕，還是也禁止直接 API 呼叫？ [Clarity, Spec §FR-010]
- [ ] CHK008 - 商品「描述」欄位是否有字數上限或格式需求（純文字？是否支援換行或 HTML？）在規格中定義？ [Clarity, Spec §FR-001, Gap]
- [ ] CHK009 - 「軟刪除（IsActive=false）」在需求層是否明確區分「刪除」動作的使用者認知（用戶知道商品只是下架，還是覺得永久刪除）？ [Clarity, Spec §US1 AC4]
- [ ] CHK010 - 商品排序「預設按 CreatedAt 降序」中，CreatedAt 相同時的 tiebreaker 是否定義？ [Clarity, Spec §FR-008]

---

## Requirement Consistency

- [ ] CHK011 - 圖片上限「1 至 5 張」是否在 FR-003（文字）、US2 AC1~3（情境）和 contracts 中表述一致？ [Consistency, Spec §FR-003 vs §US2]
- [ ] CHK012 - 「下架商品前台不出現」（FR-006）和「下架商品 URL 回 404」（FR-006）是否與 US1 AC3 的驗收情境一致，無矛盾？ [Consistency, Spec §FR-006 vs §US1]
- [ ] CHK013 - SC-003「下架商品 0% 出現在前台」的定義是否與 FR-006 的「前台不顯示 + URL 404」完全一致？ [Consistency, Spec §SC-003 vs §FR-006]

---

## Acceptance Criteria Quality

- [ ] CHK014 - SC-004「圖片上傳保護 100% 有效」是否定義了測試方式（哪些格式、哪些大小應被拒絕）？ [Measurability, Spec §SC-004]
- [ ] CHK015 - SC-005「庫存 0 時加入購物車按鈕 100% 禁用」的「無法觸發」是否涵蓋 API 層級的防護，還是僅限 UI 層級？ [Measurability, Spec §SC-005]
- [ ] CHK016 - SC-002「前台分頁正確：⌈N/12⌉ 頁」是否與圖片/篩選組合下（如有 0 筆上架商品）的行為需求一致？ [Measurability, Spec §SC-002]
- [ ] CHK017 - SC-001「5 分鐘內完成建立商品到前台可見」的計時起點與終點是否明確（含圖片上傳流程）？ [Measurability, Spec §SC-001]

---

## Scenario Coverage

- [ ] CHK018 - 是否定義了「圖片上傳進行中（網路延遲）」的 UX 需求（loading 狀態、取消選項）？ [Coverage, Gap]
- [ ] CHK019 - 是否定義了「所有商品下架後」前台商品列表的空狀態顯示需求？ [Coverage, Gap]
- [ ] CHK020 - 「Stage 4 訂單關聯後的刪除保護」是否在本 Stage 的規格中預留擴展點或明確標注為 Stage 4 責任？ [Coverage, Spec §US1 AC4, Assumption]
- [ ] CHK021 - 消費者在商品詳細頁加入購物車後（Stage 4 實作），本 Stage 的加入購物車按鈕 UI 需求是否與 Stage 4 介面設計一致？ [Coverage, Spec Assumptions]

---

## Edge Case Coverage

- [ ] CHK022 - 商品 Slug 與文章 Slug 重複時（兩者可相同），是否定義了前台路由的解析規則或潛在衝突處理？ [Edge Case, Spec Edge Cases]
- [ ] CHK023 - 圖片 SortOrder 排序後若出現重複值（例如兩張圖都是 SortOrder=0），規格是否定義主圖的決定規則？ [Edge Case, Gap]
- [ ] CHK024 - 價格為 0 時（免費商品）是否允許，以及前台顯示格式是否在規格中明確？ [Edge Case, Gap]

---

## Dependencies & Assumptions

- [ ] CHK025 - Category.Type 修改對 Stage 2 現有資料的影響（現有分類自動變 "Article"）是否在規格或 data-model 中明確記載？ [Assumption, data-model.md]
- [ ] CHK026 - 圖片存放路徑（wwwroot/uploads/products/）在生產環境的可寫入性假設是否在 Assumptions 中記載？ [Assumption, Spec §Assumptions]

---

## Notes

- `[Gap]` 標記的項目為規格中尚未明確定義的潛在空缺
- 本 checklist 測試需求品質，不驗證實作行為
- CHK005、CHK009、CHK020 與 Stage 4 有直接關聯，建議在 Stage 4 規格制定前重新審閱
