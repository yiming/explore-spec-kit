# 筆記：02 — Stage 2 內容模組（Spec.Kit）

> **參考 walkthru**：[02-stage2-content.md](../02-stage2-content.md)  
> **執行日期**：<!-- 填入 -->  
> **執行狀態**：<!-- 進行中 / 完成 / 中斷 -->

---

## 指令執行記錄

| 步驟 | 指令 | 結果 | 備註 |
|---|---|---|---|
| 2-A | `/speckit:specify`（content） | <!-- OK/失敗 --> | |
| 2-B | `/speckit:clarify` | <!-- OK/失敗 --> | |
| 2-C | `/speckit:plan` | <!-- OK/失敗 --> | |
| 2-D | `/speckit:tasks` | <!-- OK/失敗 --> | |
| 2-E | `/speckit:implement` | <!-- OK/失敗 --> | |
| 2-F | `/speckit:checklist` | <!-- OK/失敗 --> | |
| 2-G | `git commit` | <!-- OK/失敗 --> | |

---

## 2-A：Specify — 問題與回答記錄

**walkthru 預期 Claude 詢問的 5 個問題**：  
分類層級、文章狀態/排程、分頁數量、SEO meta 需求、編輯器類型

**Claude 實際問題 vs 預期**：
<!-- 記錄差異 -->

**回答是否與 walkthru 一致**：
<!-- 記錄任何調整 -->

**02-content.md 規格的重要差異**：
- Category.Type 欄位是否有在規格中明確說明：<!-- Yes/No -->
- Slug 自動產生規則：<!-- 是否與 walkthru 描述相同 -->

---

## 2-B：Clarify — 歧義釐清記錄

**walkthru 預期確認事項**：Slug 產生規則（拼音 kebab-case）、分類刪除保護、後台用 Tree 元件

**Claude 實際列出的歧義**：
<!-- 逐條記錄 -->

**`[walkthru 未預期]` 的新歧義**：
<!-- 若有，記錄並說明如何決定 -->

---

## 2-C/D：Plan + Tasks 觀察

**任務拆解的合理性**：
<!-- 任務顆粒度是否適當，有無遺漏關鍵任務 -->

**walkthru 預期 13 個任務 vs 實際**：
<!-- 差異說明 -->

**後台 Vue CLI 路由設定是否在任務清單中**：<!-- Yes/No -->

---

## 2-E：Implement — 關鍵程式碼觀察

**CategoryService.GetTreeAsync 遞迴邏輯**：
- 是否使用遞迴方式建樹：<!-- Yes/No -->
- 與 walkthru 的差異：<!-- 說明 -->

**ArticleController.Detail 未發布文章保護**：
- 是否正確回 404：<!-- Yes/No -->

**_ArticleMeta.cshtml SEO meta**：
- canonical URL 是否為絕對路徑：<!-- Yes/No -->
- og:image 是否有加入：<!-- Yes/No -->

**Markdig 套件是否安裝並正確使用**：<!-- Yes/No -->

---

## 2-F：Checklist — AC 驗收結果

| AC 項目 | 通過？ | 說明 |
|---|---|---|
| 後台可建立兩層分類 | <!-- ✅/❌ --> | |
| 文章 Slug 自動產生，唯一驗證 | <!-- ✅/❌ --> | |
| 前台已發布文章列表，每頁 10 篇 | <!-- ✅/❌ --> | |
| 詳細頁 og:title / og:description / canonical | <!-- ✅/❌ --> | |
| 草稿文章前台不出現 | <!-- ✅/❌ --> | |

---

## 總體觀察

**SEO-first MVC 的實作是否自然**：
<!-- Claude 是否需要特別提示才能維持 SSR？ -->

**後台 Vue CLI 的 CRUD 品質**：
<!-- 問題或亮點 -->

**意外發現**：<!-- 任何 walkthru 沒有預期的情況 -->

---

## 完成確認

- [ ] Migration Stage2_ContentSchema 成功
- [ ] 後台分類 Tree 可操作
- [ ] 前台文章列表 + 詳細頁可瀏覽
- [ ] git commit 已建立

**完成時間**：<!-- 填入 -->
