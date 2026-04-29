# FAQ-012：Spec 老化與同步——如何保持 spec 與程式碼一致？

> FAQ-008 解答「怎麼改 spec」，但沒談「怎麼知道 spec 已經過期了」。這篇補這個缺口。

---

## 什麼是 Spec 老化？

Spec 老化（Spec Drift）是指：**spec.md 描述的預期行為，和程式碼的實際行為，逐漸產生落差**。

不是因為有人犯錯，而是因為：

- 緊急修復直接改了程式碼，沒有回補 spec
- 客戶反饋導致行為微調，開了 PR 但忘了更新 spec
- 某個邊界情況在 implement 時才發現，解法和 spec 描述略有不同
- 跨模組改動影響了某份 spec，但沒人記得那份 spec 存在

時間一長，spec 就從「可信的參考」變成「過期的參考」，最終沒人再看它。

---

## 老化的代價

| 影響 | 說明 |
|------|------|
| 新人看 spec 學到錯的東西 | spec 說 A，程式碼實際是 B，新人照 spec 寫出 bug |
| `/speckit-clarify` 問出的是過時邊界 | AI 讀過時 spec 做出錯誤假設 |
| 跨模組改動缺乏可靠基準 | 不知道修改會破壞哪些已定義的行為 |
| Checklist 失去意義 | 驗收的是過時的規格，通過了也沒用 |

---

## 如何偵測 Spec 老化

Spec.Kit 沒有自動偵測機制，需要靠人為觸發的定期審查。

### 方法一：Git Diff 比對法

找出「程式碼最近改了，但對應 spec 沒動」的情況：

```bash
# 查看過去 30 天內修改過的 controller / service
git log --since="30 days ago" --name-only --pretty=format: -- "src/**/*.cs" | sort -u

# 對照 specs/ 目錄下對應的 spec.md 最後修改日期
git log --since="30 days ago" --name-only --pretty=format: -- "specs/**/*.md" | sort -u
```

程式碼有變動、但 spec 沒有對應變動，就是潛在老化點。

### 方法二：Implement 後的自我審查清單

每次 git commit 前，在腦中或實際執行這個快速檢查：

```
□ 這次改動有沒有改變任何 Acceptance Scenario 描述的行為？
□ 有沒有新增或移除 Edge Case 的處理？
□ 有沒有改動資料模型（欄位增減、型別變更）？
□ 有沒有改動 API 回傳格式或錯誤訊息？

有任何一個打勾 → 對應的 spec.md 需要同步更新。
```

### 方法三：季度 Spec 審查（Spec Review）

每季一次，對照程式碼的實際行為，逐份 spec 快速掃描：

```
每份 spec 審查 15–30 分鐘：
1. 讀 Acceptance Scenarios → 手動或自動驗證程式碼實際行為是否相符
2. 讀 Edge Cases → 確認當初記錄的邊界情況是否仍然存在
3. 讀 Known Limitations → 已知限制是否已經被修復？若修復了要移除
4. 讀 Assumptions → 假設是否仍然成立？
```

---

## 如何同步（分情況處理）

### 情況 A：微小行為差異（程式碼改了，spec 語意還是對的）

例如：spec 說「購物車最多 99 件」，程式碼因業務需求改成「最多 50 件」。

**處理**：直接更新 spec.md 的對應數字，不需要重跑任何 Spec.Kit 指令。
加一行 Change Log（見 FAQ-008），讓未來的人知道這裡改過。

### 情況 B：邊界情況有遺漏（實作發現但 spec 沒寫）

例如：當初 spec 沒預料到「購物車商品被下架後的處理」，implement 時自行決定了解法，但沒回補。

**處理**：補進 spec.md 的 Edge Cases 段落，說明實際行為。
這正是 FAQ-006「回補 Spec」步驟的核心場景。

### 情況 C：架構或資料模型有變動

例如：原本 OrderItem 存 ProductId，後來改成也存 ProductName 快照。

**處理**：
1. 更新 `specs/<feature>/data-model.md`
2. 更新 spec.md 中引用到此 entity 的段落
3. 如果影響到下游 spec（例如訂單報表的 spec 也引用了 OrderItem），一併更新

### 情況 D：功能整個重寫（舊 spec 完全過時）

**處理**：見 FAQ-008「情況 C：大幅改版」，建立 `product-next/` 走完整 Spec.Kit 循環，驗收後整合。

---

## 預防老化的習慣

**最有效的一件事**：把「回補 spec」從「最後才想到」變成「commit 流程的一部分」。

```bash
# 提交前的固定動作（加進 git commit template 或 checklist）：
□ 程式碼改動是否已回補到對應的 spec.md？
□ 若有新 Entity 欄位，data-model.md 是否更新？
□ 若有新的邊界情況，Edge Cases 是否補上？
```

**第二有效的一件事**：在 CLAUDE.md 加一條提醒：

```markdown
## Spec 同步原則
每次修改程式碼行為後，在 commit 前先確認對應的 spec.md 是否需要更新。
spec.md 是維護的基準，不是歷史文件。
```

讓 Claude 在每次 implement 結束時主動提示這件事。

---

## Spec 老化的根本原因

深層原因不是工程師懶，而是：

> **spec 的維護成本被低估，但程式碼的維護成本被高估。**

直覺上覺得「改程式碼才是真正的工作，改文件是額外負擔」——但這個直覺是錯的。

一份準確的 spec，讓下一個功能的 `/speckit-clarify` 不需要問業務方那麼多問題；
讓新人 onboarding 不需要讀程式碼猜規則；
讓每次跨模組改動有可靠的影響範圍評估依據。

spec 的維護成本是一次性的，spec 老化的代價是複利的。

---

## 小結：Spec 老化的防治三步

```
1. 預防：把「回補 spec」寫進 commit checklist，讓它成為習慣，不是事後補救
2. 偵測：每季一次 Spec Review，用 git diff 找「程式碼動了但 spec 沒動」的地方
3. 修復：依老化程度選工具——微調直接改、重構走完整循環
```

最理想的狀態是：**spec 是程式碼的預言，不是程式碼的後記。**
每次動程式碼之前，spec 已經描述了你要做的事；結束之後，spec 和程式碼完全吻合。
