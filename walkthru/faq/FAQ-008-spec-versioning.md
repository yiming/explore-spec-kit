# FAQ-008：現有模組的 Spec 修改、擴充與版本管理

## 基本原則

> **Spec 永遠代表「當前的預期行為」，不是歷史記錄。歷史是 Git 的工作。**

跟很多公告文件一樣：只保留最終結果，修改過程以簡表簡述（Change Log），不保留中間草稿。

---

## 情況 A：小幅修改或擴充

直接在原 `spec.md` 修改，Git 自動記錄 diff。
改完後視改動幅度決定要重跑哪些指令：

```
更新 spec.md
    ↓
/speckit:clarify   （若有新歧義）
    ↓
/speckit:plan      （若改動涉及架構）
    ↓
/speckit:tasks     （更新任務清單，只加差異部分）
    ↓
/speckit:implement
```

若需對利害關係人溝通變更，在 `spec.md` 結尾加選用的 Change Log：

```markdown
## Change Log

| 日期 | 變更摘要 | 原因 |
|------|---------|------|
| 2026-05-10 | 新增分批出貨規則 | 業務部門需求 |
| 2026-04-29 | 初始版本 | — |
```

---

## 情況 B：Bug 修正或補充不完善的部分

這正是 FAQ-006「回補 Spec」的場景，處理最直接：

**直接更新 spec.md，不需要任何特殊處理。**

Spec 本來就應該反映正確的預期行為。如果實作發現 spec 寫錯或寫漏，修正就是正確的動作。不需要另開文件、不需要保留錯誤的舊內容。

重跑 `/speckit:tasks` 加入修正任務，再 `/speckit:implement`。

---

## 情況 C：大幅改版（實質重寫）

適用場景：改版幅度大，舊版系統仍在運行，需要並行開發與驗收。

做法：把 git branching 的邏輯搬到 spec 目錄層。

```
specs/product/          ← 穩定版（不動，系統仍在跑）
specs/product-next/     ← 改版工作區（走完整 Spec.Kit 循環）
```

**流程**：

```
建立 specs/product-next/
    ↓
走完整循環：specify → clarify → plan → tasks → implement
    ↓
驗收通過
    ↓
整合回 specs/product/（見下方）
    ↓
刪除 specs/product-next/
```

**整合時，只帶回最終規格文件**：

| 文件 | 整合回 product/ | 說明 |
|------|:--------------:|------|
| `spec.md` | ✓ | 更新為最終規格，加一行 Change Log |
| `plan.md` | ✓（若架構有變） | 更新技術設計 |
| `data-model.md` | ✓（若資料模型有變） | 更新欄位與關聯 |
| `tasks.md` | ✗ | 過程文件，隨 next/ 一起刪除 |
| `research.md` | ✗ | 過程文件，隨 next/ 一起刪除 |
| `checklists/` | ✗ | 過程文件，隨 next/ 一起刪除 |

整合完成後，確認 `.specify/feature.json` 指向正確的目錄。

---

## 各情況總表

| 情況 | 做法 | Spec.Kit 指令 |
|------|------|--------------|
| 小幅修改現有行為 | 直接改 spec.md | 視改動重跑 plan / tasks |
| 大幅擴充（新功能） | 建新 spec 子目錄 | 走完整循環 |
| Bug 修正 | 直接改 spec.md | 只跑 tasks + implement |
| 規格寫漏（補完） | 直接改 spec.md | 只跑 tasks + implement |
| 大幅改版（並行開發） | 建 product-next/，驗收後整合 | 走完整循環，手動整合 |
| 需對業務方溝通變更 | spec.md 加 Change Log 段落 | — |

---

## Spec.Kit 對版本管理的官方立場

**Spec.Kit 對這個過程完全沒有規範。**

它只管理單一 feature 目錄的生命週期（specify → implement），沒有版本、合併、或廢棄目錄的概念。上述的 `product-next` 工作流程是借鑒 git branching 邏輯的自訂做法，不是 Spec.Kit 內建的機制。

---

## Spec.Kit 的結構性限制

從這次討論可以觀察到，Spec.Kit 在以下方面沒有系統性設計：

- 既有 spec 的版本管理
- 多版本並行開發的協調
- 改版完成後的合併流程

有 YouTuber 提到「Spec.Kit 適合新專案，OpenSpec 適合舊專案」這個比較說法。
從 Spec.Kit 的設計來看，這個說法有其道理——Spec.Kit 的流程預設是「從無到有」，
對「在既有基礎上迭代」的支援確實較薄弱，需要自行補足工作流程。

> **注意**：OpenSpec 與 Spec.Kit 的詳細比較，目前沒有足夠可靠的資訊可以確認，
> 建議參考各自的官方文件或社群討論再做判斷。
