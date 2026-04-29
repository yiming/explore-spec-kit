# Final Review Checklist: Luminos Demo — 全 Stage 最終驗收

**Purpose**: Stage 5 完成後，對所有 Stage 1–5 的驗收條件做最終品質確認
**Created**: 2026-04-30
**Feature**: [spec.md](../spec.md)
**Depth**: Standard | **Audience**: Author & Reviewer | **Focus**: Cross-Stage Completeness

---

## Stage 1：使用者認證系統

- [ ] CHK001 - 消費者在 `/account/register` 完成註冊後自動取得 Consumer Role 的需求是否在程式碼中有對應實作？ [Completeness, 001-user-auth §FR-001]
- [ ] CHK002 - Admin 帳號 MUST NOT 具備 Consumer Role 的規格是否與 AuthService.SeedAdminAsync 的實作行為一致？ [Consistency, 001-user-auth §FR-001]
- [ ] CHK003 - 5 次失敗鎖定 10 分鐘的需求是否在 Identity 設定中有可量測的配置（MaxFailedAccessAttempts=5）？ [Measurability, 001-user-auth §FR-003]

---

## Stage 2：內容管理模組

- [ ] CHK004 - 草稿文章「前台完全不出現」的需求是否同時覆蓋列表頁（publishedOnly=true）和詳細頁（404）兩個路徑？ [Coverage, 002-content-module §FR-006 + §FR-010]
- [ ] CHK005 - Slug 唯一性需求是否在 Article 和 Category 各自的資料模型中都有唯一索引定義？ [Completeness, 002-content-module data-model]
- [ ] CHK006 - 前台文章列表「每頁 10 篇」的需求是否有明確的數字定義而非隱含假設？ [Clarity, 002-content-module §FR-006]

---

## Stage 3：商品管理模組

- [ ] CHK007 - 下架商品「前台 URL 回傳 404」的需求是否與 ProductController.Detail 的 activeOnly=true 實作一致？ [Consistency, 003-product-module §FR-006]
- [ ] CHK008 - 「至少保留 1 張圖片」的圖片刪除保護需求是否在規格（FR-004）和 ImageService 實作兩處均有明確定義？ [Completeness, 003-product-module §FR-004]
- [ ] CHK009 - Category.Type 欄位的引入是否在 Stage 2 的規格文件中有任何說明或預告？ [Consistency, Gap — 002/003 cross-stage]

---

## Stage 4：電商核心模組

- [ ] CHK010 - 結帳 Transaction 的原子性（庫存扣減 + 清空購物車在同一 Transaction）是否在 spec 的 SC-002 和 OrderService 實作中一致描述？ [Consistency, 004-ecommerce §SC-002]
- [ ] CHK011 - 庫存競爭條件（Race Condition）的已知限制是否在規格的「已知限制」段落中正式記載？ [Completeness, 004-ecommerce §已知限制]
- [ ] CHK012 - 訂單狀態轉換規則（FR-011）是否可從規格直接推導出 AllowedTransitions Dictionary，無需額外詮釋？ [Clarity, 004-ecommerce §FR-011]
- [ ] CHK013 - 消費者訂單隔離（FR-012 回傳 403）是否在 API 層（OrderApiController.GetOrder）有明確的使用者驗證邏輯？ [Coverage, 004-ecommerce §FR-012]

---

## Stage 5：整合收尾

- [ ] CHK014 - 首頁「最新 3 篇文章 + 最新 6 個商品」的數量定義是否在規格 FR-001/FR-002 中有精確記載？ [Clarity, 005-finale §FR-001-002]
- [ ] CHK015 - 搜尋關鍵字為空時重導至首頁的需求是否在 FR-005 和 SearchController 實作一致？ [Consistency, 005-finale §FR-005]
- [ ] CHK016 - `/robots.txt` 的 Disallow 範圍（/admin）是否足以保護後台？是否需要同時 Disallow /account 和 /api？ [Coverage, 005-finale §FR-009]
- [ ] CHK017 - 通用分頁 Partial 是否覆蓋全站所有有分頁的頁面（文章列表、商品列表）？ [Completeness, 005-finale §FR-007]

---

## 跨 Stage 一致性

- [ ] CHK018 - Constitution 的 5 個原則（SSR 優先、分層嚴謹、安全邊界、單一 Identity、可重建性）是否在所有 5 個 Stage 的實作中均未被違反？ [Consistency, constitution.md]
- [ ] CHK019 - `/speckit-analyze` 的報告是否無 CRITICAL 問題？HIGH 問題（庫存競爭條件）是否已文件化為已知限制？ [Coverage, Stage 5 Analyze Report]
- [ ] CHK020 - 資料庫可從零重建（`dotnet ef database drop + update`）後所有 Seed Data 自動恢復的需求是否有對應的 SeedAdminAsync 實作？ [Measurability, constitution §V]

---

## Notes

- 本 checklist 是「需求品質」的最終驗收，不是功能測試
- 所有打勾項目表示需求在規格層有清晰定義且與實作意圖一致
- CHK009、CHK016 標記為潛在改善點（非阻礙 Demo 完成的問題）
