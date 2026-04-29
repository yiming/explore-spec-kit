# FAQ-017：模板式專案的客製化工作流程（Scenario A：Fork 後獨立）

## 適用情境

同一套基底產品，Fork 給不同客戶後各自獨立開發，不需要回頭同步 base 的更新。

```
base-template/          ← 你維護的基底（完整的 docs/ specs/ src/）
        ↓ fork
client-A/               ← 獨立，之後自己演進
client-B/               ← 獨立，之後自己演進
```

**Spec.Kit 對此沒有官方規範。** 以下是根據本系列 FAQ 討論推導出的實務做法。

---

## 第一步：Fork 時帶走什麼

**全部帶走**：

```
docs/                          ← 業務知識（之後改成 client 的）
specs/                         ← 所有 base spec（代表已完成的功能）
src/                           ← 實作程式碼
.specify/                      ← Spec.Kit 設定與範本
CLAUDE.md                      ← 之後更新指向 client 的資料
```

Base 的 spec 代表「已完成並可運作的功能」，不需要重新 implement，直接繼承。

---

## 第二步：更新全域設定（優先於任何客製化）

Fork 完成後，**先做這些，才開始任何客製化工作**：

```
1. 更新 docs/domain/summaries/     ← client 的業務規則（最重要）
2. 更新 .specify/memory/constitution.md  ← client 的原則與技術守則
3. 更新 specs/00-global/           ← client 的 tech stack、data dictionary
4. 更新 CLAUDE.md                  ← 指向 client 的 domain 文件
```

這四件事定案後，才做第三步的 spec 審查。原因：客製化的判斷依據來自 client 的業務規則，規則沒定清楚就開始改 spec，方向容易跑偏。

---

## 第三步：Spec 審查（Spec Audit）

對 specs/ 下的每一份 spec 逐一審查，分類處理：

```
審查每份 base spec
        ↓
┌───────────────────────────────────────┐
│  與 client 需求完全吻合？              │
│  → 保留，不動                          │
│                                       │
│  行為需要調整？                        │
│  → 標記為「待修改」                    │
│                                       │
│  Client 不需要這個功能？               │
│  → 標記為「排除」                      │
│                                       │
│  Client 需要 base 沒有的新功能？       │
│  → 標記為「待新增」                    │
└───────────────────────────────────────┘
```

審查結果建議記錄在一份清單裡：

```markdown
# Client-A Spec Audit

| Spec | 分類 | 說明 |
|------|------|------|
| specs/account/ | 保留 | 登入邏輯完全相同 |
| specs/product/ | 待修改 | 定價規則改為階梯費率 |
| specs/inventory/ | 排除 | Client-A 不需要庫存模組 |
| specs/dealer/ | 待新增 | Client-A 特有：特約經銷商模組 |
```

---

## 第四步：依分類處理

### 保留（不動）

無需任何操作。Git 記錄這份 spec 來自 base，直接使用。

### 排除（Client 不需要的功能）

**不要刪除 spec 目錄**，在 `spec.md` 開頭加一行標注：

```markdown
> **[Client-A 排除]** 此模組不在 Client-A 的實作範圍內。
> 原因：Client-A 為純企業官網，不含庫存管理功能。
```

保留 spec 目錄的原因：未來若需求改變，有完整的規格可以恢復，不需要從頭重寫。對應的 src/ 程式碼則實際移除。

### 待修改（調整既有功能行為）

依改動幅度，按 FAQ-008 處理：


| 幅度           | 做法                                  |
| ------------ | ----------------------------------- |
| 小幅（調整規則、加欄位） | 直接改 spec.md，加 Change Log 一行         |
| 大幅（流程重寫）     | 建 `product-next/`，驗收後整合回 `product/` |


修改前先確認 `docs/domain/summaries/` 裡的 client 業務規則已更新，再改 spec，再走相關的 Spec.Kit 指令（plan / tasks / implement）。

### 待新增（Client 專有的新功能）

建新的 spec 目錄，走完整的 Spec.Kit 循環：

```
/speckit:specify SPECIFY_FEATURE_DIRECTORY=specs/dealer
  描述：特約經銷商模組，允許 B2B 客戶以批發價下單...
```

---

## 建議的處理順序

```
更新全域設定（domain / constitution / 00-global）
        ↓
Spec Audit（分類所有 base spec）
        ↓
先處理「排除」（最快，加標注即完成）
        ↓
再處理「待修改」（依幅度走 FAQ-008）
        ↓
最後處理「待新增」（走完整 Spec.Kit 循環）
```

先做排除和修改，讓系統快速對齊 client 需求；新功能最後加，不影響已知部分的驗收。

---

## 如何區分 Base 與 Client 客製化


| 方式                   | 說明                                          |
| -------------------- | ------------------------------------------- |
| Git history          | 初始 commit = base，後續 commit = client 客製化，最自然 |
| spec.md 的 Change Log | 記錄哪些是 client 特定的修改（FAQ-008 的做法）             |
| 排除標注                 | `> [Client-A 排除]` 清楚標示不實作的部分                |


不需要另建「base 層」和「client 層」的資料夾分離——Git commit 記錄就是最好的追蹤機制。

---

## 完整流程總覽

```
Fork base-template → client-A/
        ↓
更新全域設定
  docs/domain/summaries/（client 業務規則）
  constitution.md（client 原則）
  specs/00-global/（client tech stack）
  CLAUDE.md
        ↓
Spec Audit（逐一分類）
        ↓
處理排除 → 加標注，移除對應程式碼
處理修改 → FAQ-008 流程
處理新增 → 完整 Spec.Kit 循環
        ↓
驗收，Git commit
```

