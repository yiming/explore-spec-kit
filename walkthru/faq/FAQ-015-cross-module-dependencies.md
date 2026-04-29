# FAQ-015：跨模組依賴——當 Spec A 改動影響 Spec B

> Spec.Kit 的流程以單一功能為單位，但系統的模組之間有依賴。這篇討論跨模組影響的識別與處理。

---

## 問題的本質

Spec.Kit 每次以一個 `specs/NNN-feature/` 為作業單元，但真實系統的模組不是孤立的：

```
001-user-auth    002-content      003-product     004-ecommerce
     ↓                ↓                ↓                ↓
   User           Category         Product           Order
  (entity)        Article         ProductImage      OrderItem
                                  Stock             ShoppingCart
```

`004-ecommerce` 的 `OrderItem` 依賴 `003-product` 的 `Product` entity。
如果 Product 加了一個 `DiscountPrice` 欄位，`OrderItem` 的快照邏輯需要跟著更新——
但 `003-product/data-model.md` 和 `004-ecommerce/spec.md` 是兩份獨立文件，
沒有系統性機制告訴你「改了這裡，那裡也要跟著改」。

---

## 依賴的三種類型

### 類型一：Entity 欄位依賴

一個 spec 引用了另一個 spec 定義的 entity 欄位。

**例**：`004-ecommerce` 的 OrderItem 快照了 Product 的 `Name` 和 `Price`。
若 `003-product` 新增了 `SpecialPrice`（促銷價），OrderItem 是否也要快照？

**影響方向**：上游 spec 的資料模型變動 → 下游 spec 的業務邏輯需要審查。

### 類型二：業務規則依賴

一個 spec 的行為前提，依賴另一個 spec 定義的規則。

**例**：`004-ecommerce` 的結帳流程假設「庫存由 Product 管理」。
若 `003-product` 把庫存管理拆出為獨立的 Inventory 模組，結帳流程需要完全重新設計。

**影響方向**：核心業務規則改變 → 所有依賴該規則的 spec 需要重新評估。

### 類型三：User Role / 權限依賴

一個 spec 假設某種角色存在，而角色由另一個 spec 定義。

**例**：所有後台 spec 假設 `Admin` Role 存在，這由 `001-user-auth` 定義。
若 Auth 改為多級管理員（SuperAdmin / Admin / Editor），所有後台 spec 的授權邏輯都需要審查。

---

## 如何識別跨模組依賴

### 方法一：在 spec.md 中明確標記依賴

每份 spec.md 的 Assumptions 或 Dependencies 段落，明確列出它依賴的其他模組：

```markdown
## Dependencies

- **001-user-auth**：依賴 Consumer Role 和 Admin Role 的存在
- **003-product**：依賴 Product entity（Id, Name, Price, Stock, IsActive）
  - 若 Product 新增或移除欄位，需審查本 spec 的 FR-009（OrderItem 快照邏輯）
```

這讓未來改動 `003-product` 的人，知道要去檢查 `004-ecommerce`。

### 方法二：全域 data dictionary（FAQ-009 的 `00-global/data-model.md`）

共用 entity 集中定義在 `specs/00-global/data-model.md`，各功能 spec 的 data-model.md 只寫自己新增的。

改動共用 entity 時，影響範圍自然就是「所有引用該 entity 的 spec」，可以 grep 找到：

```bash
grep -r "→ 見 specs/00-global/data-model.md" specs/
```

### 方法三：Spec.Kit Analyze 的跨文件能力

`/speckit-analyze` 雖然以單一 feature 為分析單元，但它會掃描 constitution.md。
對於跨模組的已知影響，可以在 constitution.md 加一條顯式的依賴聲明：

```markdown
### 模組依賴聲明

- 所有使用 Product entity 的模組，MUST 在其 spec 的 Dependencies 段落列出依賴欄位
- User Role 結構變更時，MUST 審查所有含 `[Authorize(Roles=...)]` 的 spec
```

這讓 analyze 的 Constitution Check 能夠捕捉到遺漏的依賴聲明。

---

## 改動發生時的處理流程

```
上游 spec（003-product）有改動
        ↓
1. 在 003-product 的 PR 描述中列出「可能影響的下游模組」
        ↓
2. grep 所有 spec.md 的 Dependencies 段落，找到依賴 003-product 的 spec 清單
        ↓
3. 逐一審查每份下游 spec：
   - 業務邏輯是否仍然正確？
   - Acceptance Scenarios 是否需要更新？
   - data-model.md 是否需要同步？
        ↓
4. 視情況更新下游 spec.md
   - 微調 → 直接改，不需要重跑 Spec.Kit 指令
   - 行為有根本改變 → 走 specify → clarify → plan → tasks → implement
        ↓
5. 確認所有受影響的 spec 都已更新後，才合併上游改動
```

---

## 實際案例：Luminos 的跨模組影響

以 Luminos Demo 為例，以下依賴關係在開發時就已存在，但沒有被明確文件化：

| 上游改動 | 影響的下游 spec | 需要審查的內容 |
|---------|--------------|--------------|
| Product 加 DiscountPrice | 004-ecommerce | OrderItem 快照是否要加 DiscountPrice？ |
| Category 加 Type 欄位（Stage 3 加的） | 002-content | Category spec 是否需要補這個欄位的說明？ |
| Auth 加新 Role（例如 Editor） | 所有後台 spec | [Authorize(Roles="Admin")] 是否仍正確？ |

`Category.Type` 欄位的跨模組問題，正是 `/speckit-analyze` 在 Stage 5 識別為 CHK009 的那個問題——就是因為 Stage 2 spec 沒有預告這個欄位，Stage 3 突然加進來，造成跨 spec 的不一致。

---

## 最小可行的跨模組追蹤做法

如果不想建複雜的依賴系統，以下三件事可以覆蓋 80% 的情況：

```
1. 每份 spec.md 結尾加一段 Dependencies，
   明確列出「我依賴哪個 spec 的哪個 entity 的哪些欄位」

2. 共用 entity 集中定義在 00-global/data-model.md，
   功能 spec 的 data-model.md 只寫自己新增的，並引用共用定義

3. 改動上游模組時，必須把「可能受影響的下游 spec 清單」
   寫進 PR 描述或 commit 訊息
```

這樣即使沒有自動化工具，人工 review 時也有足夠的線索。
