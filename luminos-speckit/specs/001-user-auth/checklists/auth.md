# Security Requirements Quality Checklist: 使用者認證系統

**Purpose**: 驗證認證系統規格的安全性需求品質、完整性、明確性與可量測性
**Created**: 2026-04-29
**Feature**: [spec.md](../spec.md)
**Depth**: Standard | **Audience**: Reviewer (PR) | **Focus**: Security + Acceptance Criteria Quality

---

## Requirement Completeness

- [ ] CHK001 - 規格是否定義了所有需要認證的路由範圍（Consumer 路由 vs Admin 路由）？ [Completeness, Spec §FR-005]
- [ ] CHK002 - 是否指定了 Session / Cookie 過期後的行為（使用者被導向哪個頁面）？ [Completeness, Gap]
- [ ] CHK003 - 是否定義了帳號鎖定解除後的登入流程（使用者需要再次手動登入還是自動恢復）？ [Completeness, Gap]
- [ ] CHK004 - Seed Data 的建立時機（應用程式啟動時）是否在規格中明確記載為功能需求？ [Completeness, Spec §FR-006]
- [ ] CHK005 - 是否定義了帳號密碼規則（最低長度、複雜度）的具體指標？ [Completeness, Assumptions §5]

---

## Requirement Clarity

- [ ] CHK006 - 「記住我」的 30 天有效期是否明確說明為 sliding expiration 還是 absolute expiration？ [Clarity, Spec §FR-002]
- [ ] CHK007 - `SeedAdmin:Password` 讀取失敗時（key 不存在）的行為是否有明確規格（fallback 值 vs 啟動失敗）？ [Clarity, Spec §FR-008]
- [ ] CHK008 - 「5 次失敗」的計數範圍是否清晰：是跨 session 累計還是單一 session 內計數？ [Clarity, Spec §FR-003]
- [ ] CHK009 - Consumer 登出跳轉至「首頁」是否明確定義為 `/`（根路徑）還是可能隨語系/多站點改變？ [Clarity, Spec Edge Cases]

---

## Requirement Consistency

- [ ] CHK010 - Admin 登入成功後的跳轉目標（`/admin/dashboard`）是否與後台路由定義保持一致？ [Consistency, Spec §US3]
- [ ] CHK011 - 「Admin 帳號不具 Consumer 功能」的規格是否在 Role 定義和 Edge Cases 段落中表述一致，無矛盾？ [Consistency, Spec §FR-001 vs Edge Cases]
- [ ] CHK012 - Seed Data 自動重建需求（Edge Cases）是否與 SC-005 的成功標準表述一致？ [Consistency, Spec §SC-005]

---

## Acceptance Criteria Quality

- [ ] CHK013 - SC-001「2 分鐘內完成帳號註冊」的量測方式是否明確（端到端時間 vs 表單填寫時間）？ [Measurability, Spec §SC-001]
- [ ] CHK014 - SC-004「100% 無法繞過後台保護」是否定義了測試條件範圍（哪些 `/admin/*` 路由）？ [Measurability, Spec §SC-004]
- [ ] CHK015 - SC-003「5 秒內完成 Admin 登入流程」的起點與終點是否有明確定義？ [Measurability, Spec §SC-003]
- [ ] CHK016 - 「5 次錯誤後帳號自動鎖定並顯示明確的鎖定時間提示」中，「明確」是否需要進一步量化（顯示剩餘分鐘數？）？ [Clarity, Spec §SC-002]

---

## Scenario Coverage

- [ ] CHK017 - 規格是否涵蓋「已登入 Consumer 訪問 `/account/login`」的行為（重導？顯示表單？）？ [Coverage, Gap]
- [ ] CHK018 - 規格是否定義「Admin 帳號嘗試透過前台 `/account/login` 登入」的結果？ [Coverage, Gap]
- [ ] CHK019 - 「首次啟動但 appsettings.Development.json 不存在」的情境是否有明確的行為定義？ [Coverage, Exception Flow]
- [ ] CHK020 - Consumer 註冊使用已存在 Email 的錯誤訊息格式是否在規格中指定？ [Coverage, Spec §US1 Acceptance Scenarios 2]

---

## Edge Case Coverage

- [ ] CHK021 - 鎖定期間（10 分鐘內）嘗試再次登入的行為是否明確描述（顯示錯誤、鎖定計時器重置？）？ [Edge Case, Gap]
- [ ] CHK022 - 資料庫重建（drop + update）後 Seed Data 自動重建的完整性是否定義（所有 Role + 帳號都需重建）？ [Edge Case, Spec Edge Cases]

---

## Dependencies & Assumptions

- [ ] CHK023 - 「Identity 密碼規則使用 ASP.NET Identity 預設值」的假設是否在規格中以可驗收方式記錄（而非僅在 Assumptions）？ [Assumption, Spec §Assumptions 5]
- [ ] CHK024 - appsettings.Development.json 不加入 git 的安全假設是否在規格層級記錄（而非僅在實作層面）？ [Assumption, Gap]

## Notes

- 所有 `[Gap]` 標記項目為規格中未明確定義的部分，建議在 `/speckit-clarify` 後續回合中補充
- 本 checklist 測試需求品質，不驗證實作行為
- 標記完成時將 `[ ]` 改為 `[x]`
