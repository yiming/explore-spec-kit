# FAQ-005：制定 Spec 前的資料收集過程，以及 docs/ 如何轉化為 Spec

## 整體流程概念

```
現實世界              整理階段                確認階段              Spec.Kit 流程
─────────────         ──────────────          ──────────            ──────────────
業務訪談              docs/domain/refs/        內部報告              /speckit:specify
會議記錄        →     （原始文件存檔）    →    開會確認        →     /speckit:clarify
Excel/PDF/Word                                 補映射表              /speckit:plan
口頭說明              docs/domain/summaries/                         ...
                      （人工摘要成 MD）
```

**Spec 之前有三個截然不同的工作**：

1. **資料收集與整理**（人主導，產出 `docs/domain/summaries/` 前四段）
2. **報告確認**（開會，業務決策在此凍結，補上功能映射表）
3. **規格撰寫**（AI 主導，人審閱，產出 `specs/NNN/`）

這三件事不能混在一起做。

---

## 第一階段：資料收集（人的工作）

### 目標

把散落在各處的業務知識，整理成「工程師不需要再問業務問題就能動手」的狀態。

### 來源管道


| 來源     | 常見形式                       | 處理方式                           |
| ------ | -------------------------- | ------------------------------ |
| 業務部門提供 | Excel 費率表、PDF SOP、Word 說明書 | 存入 `docs/domain/refs/`，再摘要成 MD |
| 客戶訪談   | 會議記錄、口頭說明                  | 人工整理成 MD，存入 `summaries/`       |
| 既有系統   | 舊系統截圖、資料庫 schema           | 反向工程整理成業務規則描述                  |
| 法規/公告  | 政府公文、稅務規定                  | 摘取與系統相關的部分，其餘略過                |


### 每份 summaries/ MD 應涵蓋

```
1. 來源標注      → 這份文件從哪裡來、誰確認過、哪個版本
2. 核心規則      → 正常情況下系統怎麼運作
3. 邊界情況      → 例外、極端值、衝突時怎麼處理
4. 明確的排除    → 「本系統不處理 X」也是重要的業務決策
```

### summaries/ 每份 MD 的兩層內容

| 段落 | 目的 | 讀者 |
|------|------|------|
| 來源標注、核心規則、邊界情況、明確排除 | 業務規則本身說清楚 | AI（Claude 讀取作為 spec 輸入） |
| 對應功能模組映射表 | 這些規則影響哪些 spec | 人（開發計畫的索引） |

映射表的格式：

```markdown
## 對應功能模組

| 規則 | 對應 spec | 備註 |
|------|----------|------|
| 鎖定 10 分鐘 | 001-user-auth | Acceptance Scenario |
| Consumer/Admin 互斥 | 001-user-auth、004-ecommerce | 兩個 spec 都要引用 |
```

**重要**：規則本身整理清楚之後才做映射。把模糊的描述貼上標籤沒有意義。

---

## 第二階段：報告確認（業務決策凍結點）

### 為什麼要開會報告

最務實的整理完成標準不是「文件寫好了」，而是：

> **你能不能對著聽眾把規則報告出來？**

「能報告」意味著：
- 能用口語說清楚規則，不需要翻原始文件
- 聽眾提問（包括邊界情況），你能當場回答
- 有人質疑時，你能說出「這樣決定的業務原因」

**講不出來的地方，就是還沒整理清楚的地方。** 這個標準比自己讀文件嚴格得多。

### 報告是天然的 Clarify 機制

聽眾在報告時問的問題，往往和 `/speckit:clarify` 之後會問的是同一批：

```
報告時被問到：「庫存歸零的商品，購物車裡已經有的怎麼辦？」
    ↕ 同一個問題
/speckit:clarify 會問：「庫存不足時的購物車處理方式？」
```

報告時已被逼著回答過一輪，進 Spec.Kit 流程就幾乎不會卡在 clarify 階段。

### 報告的另一個價值：決策留存

報告通過 = 業務決策正式確認。往後規格若有爭議，可以回溯：

> 「這個規則是在 2026-04-29 的業務確認會議中決定的，記錄在 shipping-rules.md。」

這是 `docs/domain/summaries/` 裡「來源標注」欄位的意義所在——不只是備查，而是決策的正式憑據。

### 報告後補上映射表

報告時聽眾往往會幫你釐清「這條規則影響哪些功能」，這正是填映射表的最佳時機。

---

## 第三階段：從 docs/ 到 Spec（以 Luminos 為例）

以下用實際建立的 domain 文件，示範如何轉化為 `/speckit:specify` 的輸入。

---

### 範例 A：`membership.md` → 001-user-auth spec

**domain 文件的關鍵內容**（[docs/domain/summaries/membership.md](../../../luminos-speckit/docs/domain/summaries/membership.md)）：

```
- Consumer 與 Admin 互斥
- 連續失敗 5 次 → 鎖定 10 分鐘
- 記住我 Cookie 有效期 30 天
- Admin 由 Seeder 建立
```

**轉化為 /speckit:specify 的輸入描述**：

```
整合 ASP.NET Identity，提供消費者自行註冊、登入、登出；
管理員由 Seeder 預設，後台登入後以 Role 限制存取。
```

**AI 根據 domain 知識（透過 CLAUDE.md 指引讀取）自動填入 spec.md 的內容**：

```markdown
## User Story 2 - 消費者登入與記住我

**Acceptance Scenarios**:
1. 連續失敗 5 次 → 帳號鎖定 10 分鐘，顯示剩餘時間
2. 勾選記住我 → Cookie 保留 30 天
3. 已登入 Consumer 訪問 /admin → 重導至前台首頁
```

domain 文件裡定義的邊界情況，直接成為 spec 的 Acceptance Scenarios，不需要人重新想一遍。

---

### 範例 B：`pricing-rules.md` + `order-lifecycle.md` → 004-ecommerce spec

**兩份 domain 文件的關鍵交叉點**：

```
pricing-rules.md:
  → 購物車期間價格變動 → 結帳時以當下售價為準
  → 庫存為 0 → 不可加入購物車

order-lifecycle.md:
  → 訂單建立時快照商品名稱與售價
  → 已出貨後消費者不可取消
```

**這兩份文件對應到 spec 的不同段落**：

```markdown
## User Story 3 - 結帳流程

**Acceptance Scenarios**:
1. 購物車內商品售價已變動 → 結帳頁顯示最新售價（非加入時的價格）
2. 購物車內商品庫存歸零 → 提示移除後才能繼續結帳

## User Story 4 - 訂單管理

**Acceptance Scenarios**:
1. 訂單建立後商品資料變更 → 訂單顯示下單當時的快照價格
2. 已出貨的訂單 → 消費者取消按鈕不顯示
```

---

### 範例 C：`shipping-rules.md` → 004-ecommerce spec（運費段落）

**domain 文件的費率表**：

```
未滿 NT$1,000 → NT$150
NT$1,000~2,999 → NT$100
NT$3,000 以上 → 免運
```

**轉化為 spec 的 Success Criteria**：

```markdown
## Success Criteria

- 訂單金額未滿 NT$1,000 時，運費欄位顯示 NT$150
- 訂單金額達 NT$3,000 時，運費欄位顯示「免運」
- 縣市選單不包含澎湖、金門、馬祖、綠島、蘭嶼
```

費率表的每一列，直接對應 spec 的一條可驗收標準。

---

## 兩種變更是獨立的


| 變更類型                 | 改哪裡                                       | 不動哪裡                 |
| -------------------- | ----------------------------------------- | -------------------- |
| 免運門檻從 3,000 改成 2,500 | `docs/domain/summaries/shipping-rules.md` | spec.md 視情況更新        |
| 新增「訂單備註」功能           | `specs/004-ecommerce/spec.md`             | shipping-rules.md 不動 |
| 新增離島配送選項             | `docs/domain/summaries/shipping-rules.md` | 同時更新 spec.md 的驗收條件   |


---

## 常見誤區

**誤區一：直接把業務文件貼進 spec**

`spec.md` 應該描述「使用者需要什麼」，不是把費率表或 SOP 全文複製進去。
domain 文件是背景知識，spec 是從中提煉出來的需求陳述。

**誤區二：邊收集資料邊寫 spec**

業務規則還沒確認清楚時就開始 spec，會導致 `/speckit:clarify` 問出大量根本性問題，
甚至必須推倒重來。正確做法是先把 `summaries/` 寫到足夠清晰，再啟動 Spec.Kit 流程。

**誤區三：以為 AI 會自己讀 Excel/PDF**

AI（Claude）讀的是 `docs/domain/summaries/` 裡的 MD 文件。
原始 Excel/PDF 是給人看的，不是給 AI 看的。
把費率表整理成 MD 表格這個動作，是人的責任。

---

## 小結：進入 /speckit:specify 的完整前置流程

```
收集原始資料（Excel/PDF/Word/訪談）
        ↓
整理成 summaries/ MD
  - 來源標注
  - 核心規則
  - 邊界情況
  - 明確排除
        ↓
內部報告、開會確認          ← 業務決策在此凍結
  - 講不出來 → 回去補整理
  - 聽眾的問題 → 補進 MD
        ↓
補上「對應功能模組」映射表   ← 報告後趁熱補
        ↓
更新 CLAUDE.md 指向 docs/domain/summaries/
        ↓
/speckit:specify 開始        ← 才是正確的起點
```

### 進入 /speckit:specify 的檢查清單

```
□ docs/domain/summaries/ 裡有對應的業務邏輯文件
□ 每份 MD 都有：來源標注、核心規則、邊界情況、明確排除
□ 每份 MD 結尾有「對應功能模組」映射表
□ 業務規則已在會議中報告並確認（有會議記錄或日期可回溯）
□ 「不做什麼」也已明確記錄（例：不串接金流、不支援離島）
□ CLAUDE.md 已更新，指向 docs/domain/summaries/
```

全部勾選，才是開始 `/speckit:specify` 的正確時機。