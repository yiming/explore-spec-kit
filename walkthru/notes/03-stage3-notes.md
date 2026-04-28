# 筆記：03 — Stage 3 商品模組（Spec.Kit）

> **參考 walkthru**：[03-stage3-products.md](../03-stage3-products.md)  
> **執行日期**：<!-- 填入 -->  
> **執行狀態**：<!-- 進行中 / 完成 / 中斷 -->

---

## 指令執行記錄

| 步驟 | 指令 | 結果 | 備註 |
|---|---|---|---|
| 3-A | `/speckit:specify`（products） | <!-- OK/失敗 --> | |
| 3-B | `/speckit:clarify` | <!-- OK/失敗 --> | |
| 3-C | `/speckit:plan` | <!-- OK/失敗 --> | |
| 3-D | `/speckit:tasks` | <!-- OK/失敗 --> | |
| 3-E | `/speckit:implement` | <!-- OK/失敗 --> | |
| 3-F | `/speckit:checklist` | <!-- OK/失敗 --> | |
| 3-G | `git commit` | <!-- OK/失敗 --> | |

---

## 3-A：Specify — 問題與回答記錄

**walkthru 預期 Claude 詢問的 5 個問題**：  
圖片存放位置、庫存為 0 的行為、上下架狀態、SKU 變體、前台排序規則

**Claude 實際問題 vs 預期**：<!-- 差異 -->

**重要決策記錄**：
- 圖片存本地 wwwroot：<!-- Claude 是否自動理解限制 -->
- 不做 SKU：<!-- Claude 是否提出 SKU 建議，如何拒絕 -->

---

## 3-B：Clarify — 歧義釐清記錄

**walkthru 預期確認事項**：圖片格式/大小限制、圖片刪除保護、商品軟刪除邏輯

**Claude 實際列出的歧義**：<!-- 逐條記錄 -->

**重要歧義處理**：
- 軟刪除 vs 硬刪除的判斷邏輯（有訂單關聯時）：<!-- Claude 是否主動提出 -->

---

## 3-C/D：Plan + Tasks 觀察

**ImageService 設計**：
- 是否獨立出 ImageService（與 ProductService 分離）：<!-- Yes/No -->
- Guid 命名、大小驗證、副檔名白名單是否在設計中：<!-- Yes/No -->

**walkthru 預期 12 個任務 vs 實際**：<!-- 差異 -->

---

## 3-E：Implement — 關鍵程式碼觀察

**ImageService.UploadAsync**：
- 副檔名白名單（.jpg/.jpeg/.png）：<!-- ✅/❌ -->
- 2MB 大小驗證：<!-- ✅/❌ -->
- Guid 命名：<!-- ✅/❌ -->

**ProductController.Index 篩選排序**：
- sort 參數（price_asc/price_desc/最新）：<!-- ✅/❌ -->

**Product/Detail.cshtml 庫存狀態**：
- 庫存 0 時按鈕 disabled：<!-- ✅/❌ -->
- 下架商品 404：<!-- ✅/❌ -->

**Swiper.js 圖片輪播**：
- 是否成功整合（CDN）：<!-- Yes/No -->

---

## 3-F：Checklist — AC 驗收結果

| AC 項目 | 通過？ | 說明 |
|---|---|---|
| 後台可新增商品並上傳 1~5 張圖片 | <!-- ✅/❌ --> | |
| 主圖在列表與詳細頁正確顯示 | <!-- ✅/❌ --> | |
| 前台商品列表：篩選 + 排序 + 分頁 | <!-- ✅/❌ --> | |
| 庫存 0 → disabled + 已售完 | <!-- ✅/❌ --> | |
| 下架商品 /product/slug 回 404 | <!-- ✅/❌ --> | |

---

## 總體觀察

**圖片上傳功能的實作難度**：<!-- Claude 是否需要多次提示 -->
**商品規格（SKU）的誘惑**：<!-- Claude 是否試圖加入不在規格內的功能 -->
**意外發現**：<!-- 任何 walkthru 沒有預期的情況 -->

---

## 完成確認

- [ ] Migration Stage3_ProductSchema 成功
- [ ] 後台商品 CRUD + 圖片上傳可運作
- [ ] 前台商品列表 + 詳細頁可瀏覽
- [ ] git commit 已建立

**完成時間**：<!-- 填入 -->
