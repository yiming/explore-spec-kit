# 筆記：04 — Stage 4 電商模組（Spec.Kit）

> **參考 walkthru**：[04-stage4-ecommerce.md](../04-stage4-ecommerce.md)  
> **執行日期**：<!-- 填入 -->  
> **執行狀態**：<!-- 進行中 / 完成 / 中斷 -->

---

## 指令執行記錄

| 步驟 | 指令 | 結果 | 備註 |
|---|---|---|---|
| 4-A | `/speckit:specify`（ecommerce） | <!-- OK/失敗 --> | |
| 4-B | `/speckit:clarify` | <!-- OK/失敗 --> | |
| 4-C | `/speckit:plan` | <!-- OK/失敗 --> | |
| 4-D | `/speckit:tasks` | <!-- OK/失敗 --> | |
| 4-E | `/speckit:implement` | <!-- OK/失敗 --> | |
| 4-F | `/speckit:checklist` | <!-- OK/失敗 --> | |
| 4-G | `git commit` | <!-- OK/失敗 --> | |

---

## 4-A：Specify — 問題與回答記錄

**walkthru 預期 Claude 詢問的 5 個問題**：  
購物車存放位置、結帳需要收件資訊嗎、訂單狀態流程、庫存不足行為、是否發 Email

**Claude 實際問題 vs 預期**：<!-- 差異 -->

**重要決策記錄**：
- 購物車存資料庫（非 Session）：<!-- Claude 是否理解需要登入才能用 -->
- 訂單狀態流程（4 個狀態）：<!-- Claude 的版本 vs walkthru 的版本 -->
- 庫存不足整筆拒絕：<!-- Claude 是否提出「扣到上限」的替代方案 -->

---

## 4-B：Clarify — 歧義釐清記錄

**walkthru 預期確認事項**：  
購物車數量上限（99）、Vue CDN 嵌入方式、結帳頁是 MVC 還是 SPA、前台訂單列表

**Claude 實際列出的歧義**：<!-- 逐條記錄 -->

**最關鍵歧義**：
- 前台是否有 checkout 專屬頁面（/checkout）vs 直接 API：<!-- Claude 的理解 -->
- Vue CDN 的責任邊界（哪些是 MVC、哪些是 Vue）：<!-- Claude 的建議 -->

---

## 4-C/D：Plan + Tasks 觀察

**Transaction 設計是否在 Plan 中明確提出**：<!-- Yes/No -->

**OrderItem 快照設計**：
- ProductName 快照：<!-- 是否在 Plan 中提到 -->
- UnitPrice 快照：<!-- 是否在 Plan 中提到 -->

**walkthru 預期 14 個任務 vs 實際**：<!-- 差異 -->

**Vue CDN 的任務描述是否清楚**：<!-- cart-icon.js / product-detail.js / checkout.js 分開嗎 -->

---

## 4-E：Implement — 關鍵程式碼觀察

**OrderService.CreateOrderAsync Transaction**：
- 庫存驗證 → 扣減 → 建單 → 清車，都在同一 Transaction：<!-- ✅/❌ -->
- 錯誤時 RollbackAsync 是否實作：<!-- ✅/❌ -->

**狀態轉換驗證（AllowedTransitions）**：
- Shipped → Cancelled 被拒絕：<!-- ✅/❌ -->

**cart-icon.js（Vue CDN）**：
- 是否正確掛載到 #cart-icon：<!-- Yes/No -->
- 未登入時不顯示數字（不報錯）：<!-- Yes/No -->

**購物車累加邏輯**：
- 同商品第二次加入時 Quantity 累加而非新增行：<!-- ✅/❌ -->

---

## 4-F：Checklist — AC 驗收結果

| AC 項目 | 通過？ | 說明 |
|---|---|---|
| 未登入 → 重導至登入頁 | <!-- ✅/❌ --> | |
| 同商品加入兩次 → 數量累加 | <!-- ✅/❌ --> | |
| 庫存不足整筆拒絕，Cart 不清空 | <!-- ✅/❌ --> | |
| OrderItem ProductName/UnitPrice 為快照 | <!-- ✅/❌ --> | |
| 後台 Shipped→Cancelled 被拒 400 | <!-- ✅/❌ --> | |
| Header 購物車 icon 顯示正確件數 | <!-- ✅/❌ --> | |

---

## 總體觀察

**Transaction 實作的挑戰**：<!-- Claude 是否需要特別引導 -->
**Vue CDN 嵌入 MVC 的整合難度**：<!-- 最複雜的部分是什麼 -->
**Spec.Kit 在電商這個複雜 Stage 的表現**：<!-- Tasks 夠細嗎？Clarify 有沒有提前識別問題 -->

**意外發現**：<!-- 任何 walkthru 沒有預期的情況 -->

---

## 完成確認

- [ ] Migration Stage4_EcommerceSchema 成功
- [ ] 購物車 API 可運作（含未登入保護）
- [ ] 結帳 → 訂單建立流程可完成
- [ ] 後台訂單狀態更新可運作
- [ ] git commit 已建立

**完成時間**：<!-- 填入 -->
