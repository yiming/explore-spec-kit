# Transaction & Order State Requirements Quality Checklist: 電商核心模組

**Purpose**: 驗證電商模組規格的 Transaction 完整性、訂單狀態機、資料隔離與購物車需求品質
**Created**: 2026-04-30
**Feature**: [spec.md](../spec.md)
**Depth**: Standard | **Audience**: Reviewer (PR) | **Focus**: Transaction Integrity + Order State Machine Quality

---

## Requirement Completeness

- [ ] CHK001 - Transaction 範圍是否在規格中完整定義（庫存驗證、扣減、建立訂單、清空購物車四個步驟是否全部列出）？ [Completeness, Spec §FR-007]
- [ ] CHK002 - 購物車 API 需要哪種登入驗證（Consumer Role 還是任何已登入帳號）是否在規格中明確定義？ [Completeness, Spec §FR-001]
- [ ] CHK003 - 訂單建立成功後的跳轉目標（/account/orders/{id}）是否在規格中有明確的 FR 或 AC 記載？ [Completeness, Spec Clarifications]
- [ ] CHK004 - Admin 查看與管理訂單的分頁需求是否在規格中定義（每頁幾筆）？ [Completeness, Spec §FR-013, Gap]
- [ ] CHK005 - 購物車同一商品累加的數量上限（99 件）是否在 FR 和 AC 兩個位置一致定義？ [Completeness, Spec §FR-003]

---

## Requirement Clarity

- [ ] CHK006 - SC-002「庫存扣減與購物車清空 100% 在同一 Transaction」的「100%」是否定義了測試方式（如何驗證沒有 Partial Success）？ [Clarity, Spec §SC-002]
- [ ] CHK007 - 「整筆拒絕」（FR-008）的範圍是否明確：是所有商品都不扣減，還是在第一個庫存不足商品時停止？ [Clarity, Spec §FR-008]
- [ ] CHK008 - 訂單狀態轉換規則（FR-011）中，「Cancelled 不可再轉換」是否明確說明 Cancelled 是終態？ [Clarity, Spec §FR-011]
- [ ] CHK009 - 「消費者只能查看自己的訂單」（FR-012）回傳 403 的情況是否與「訂單不存在」的 404 有明確區分？ [Clarity, Spec §FR-012]
- [ ] CHK010 - 結帳時「下架商品拒絕結帳」（Edge Cases）的錯誤訊息格式是否與庫存不足的錯誤格式一致定義？ [Clarity, Spec Edge Cases]

---

## Requirement Consistency

- [ ] CHK011 - SC-002（Transaction 原子性）與 SC-003（庫存不足拒絕）是否互相一致——兩者都意味著失敗時購物車不清空？ [Consistency, Spec §SC-002 vs §SC-003]
- [ ] CHK012 - 訂單狀態轉換規則在 FR-011（文字描述）與 Clarifications（Q1 回答）中是否一致，無矛盾？ [Consistency, Spec §FR-011 vs Clarifications]
- [ ] CHK013 - US2 AC1（結帳成功跳轉 /account/orders/{id}）與 Clarifications 中記載的「訂單詳情頁」是否一致？ [Consistency, Spec §US2 vs Clarifications]

---

## Acceptance Criteria Quality

- [ ] CHK014 - SC-002「100% 在同一 Transaction」是否定義了「部分成功」的不存在條件（購物車未清空但庫存已扣減的情況）？ [Measurability, Spec §SC-002]
- [ ] CHK015 - SC-005「消費者訂單資料隔離 100% 有效」是否定義了測試場景（消費者 A 訪問消費者 B 的訂單 ID）？ [Measurability, Spec §SC-005]
- [ ] CHK016 - SC-004「訂單狀態非法轉換 100% 被拒絕」是否定義了被測試的轉換組合（如 Shipped→Cancelled）？ [Measurability, Spec §SC-004]

---

## Scenario Coverage

- [ ] CHK017 - 購物車存在商品但結帳頁尚未確認時，商品被下架的處理需求是否在規格中定義？ [Coverage, Spec Edge Cases]
- [ ] CHK018 - 同一使用者同時開兩個分頁（Race Condition），兩個結帳請求同時送出的行為是否在規格中定義或明確排除？ [Coverage, Gap]
- [ ] CHK019 - 訂單 TotalAmount 計算時機是否明確：是結帳時後端計算，還是接受前端傳入？ [Coverage, Spec §FR-007, Gap]
- [ ] CHK020 - 「購物車為空時嘗試結帳」（US2 AC3 重導至商品列表）是否也在 API 層面有明確的錯誤回應需求？ [Coverage, Spec §US2]

---

## Edge Case Coverage

- [ ] CHK021 - Transaction Rollback 後（例如 DB 寫入失敗）的使用者顯示需求（錯誤訊息、購物車狀態）是否在規格中定義？ [Edge Case, Gap]
- [ ] CHK022 - 訂單取消後庫存不恢復的決策是否在規格 Assumptions 中明確記載（而非僅在 research.md 的技術說明中）？ [Edge Case, Spec Clarifications vs Assumptions]
- [ ] CHK023 - 購物車清空後（結帳成功），若使用者回上一頁再次嘗試結帳，規格是否定義此邊界行為？ [Edge Case, Gap]

---

## Security & Data Isolation

- [ ] CHK024 - 購物車 API 的授權需求（FR-001 需登入）是否明確說明 Admin 帳號是否可以存取自己的購物車？ [Completeness, Spec §FR-001, Gap]
- [ ] CHK025 - 訂單 API 的消費者隔離（FR-012 回傳 403）是否與 Admin 訂單 API（FR-013 可查全部）的設計一致且無衝突？ [Consistency, Spec §FR-012 vs §FR-013]

---

## Notes

- `[Gap]` 標記的項目為規格中尚未明確定義的潛在空缺
- CHK018（Race Condition）和 CHK021（Transaction Rollback 後 UX）是最高風險的 Gap 項目
- CHK022 提醒檢查「取消後不恢復庫存」決策是否在 spec 層有明確記載（目前僅在 Clarifications 和 research.md）
- 本 checklist 測試需求品質，不驗證實作行為
