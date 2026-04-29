# FAQ-018：已有系統，如何回頭補寫 Spec.Kit？

## 這個做法叫做「逆向補寫 Spec（Retrospective Spec）」

Spec.Kit 設計是 **spec → implement**，逆向補寫是 **implement → spec**，順序顛倒。
大部分 Spec.Kit 指令在這個情境下**不適用**，需要大量人工完成。

---

## 目的與對應深度

| 目的 | 需要的深度 |
|------|-----------|
| A：讓 Claude 理解系統，協助未來開發 | 夠用就好——constitution + 00-global + 各模組 spec.md |
| B：建立正式 baseline，之後修改走 Spec.Kit 流程 | 較完整——每個模組都需要 spec.md + plan.md + data-model.md |

---

## 哪些 Spec.Kit 指令有用、哪些沒用

| 指令 | 逆向補寫能用嗎？ | 說明 |
|------|:--------------:|------|
| `/speckit:constitution` | ✓ **有用** | 把既有系統的隱性原則正式化 |
| `/speckit:specify` | ✗ 不適用 | 設計給新功能，不適合描述既有實作 |
| `/speckit:clarify` | △ 有限 | 若 spec.md 寫完後有歧義可用 |
| `/speckit:plan` | ✗ 不適用 | 計畫已執行完畢 |
| `/speckit:tasks` | ✗ 不適用 | 任務已完成 |
| `/speckit:implement` | ✗ 不適用 | 程式碼已存在 |
| `/speckit:analyze` | ✓ **有用** | 補寫完成後，檢查跨文件一致性 |

**逆向補寫主要是人工作業，不是靠 Spec.Kit 指令自動產生。**

---

## 建議的執行順序

### 第一步：建立 docs/domain/summaries/（最先做）

從既有系統反向理解業務規則，整理成 domain 文件。

來源：
- 讀現有程式碼（Controller、Service、資料庫 schema）
- 訪談當初設計的開發者（若還在）
- 翻當初的需求文件、會議記錄、email

重點：**寫的是業務規則，不是程式怎麼寫的**。若程式有 bug，domain 文件寫的是正確行為，不是有 bug 的行為。

### 第二步：執行 `/speckit:constitution`

把既有系統的隱性架構原則正式化。

引導 Claude 的方式：
```
/speckit:constitution
這個系統已存在，請根據以下現況萃取並正式化憲法原則：
- 技術棧：ASP.NET Core 10 / Vue 3 / SQLite
- 分層架構：DAL / BLL / Web
- 前後台路由規則：/admin/* 需 Admin Role
- 現有的隱性原則：Controller 不直接用 DbContext...
```

### 第三步：補 `specs/00-global/`（tech stack + data dictionary）

- `spec.md`：記錄 tech stack 決策（語言版本、框架、套件）
- `data-model.md`：從資料庫 schema 反向建立全域 data dictionary

資料來源：EF Core Migration 檔、資料庫直接查詢、現有 Entity class。

### 第四步：逐模組補寫 spec.md

按路由層級（若用階層式）或重要性順序，逐一補寫。

**每份 spec.md 的寫法**：

```markdown
# Feature Specification: [模組名稱]

> **[逆向補寫]** 本 spec 根據既有實作反向整理，建立於 2026-05-xx。
> 如發現與實際行為不符，以程式碼為準並更新此 spec。

## User Scenarios & Testing
（描述使用者能做什麼，不是程式怎麼寫）

## Functional Requirements
（描述功能邊界，含已知的邊界情況）

## Known Deviations
（記錄程式碼與理想規格的已知差異，例如技術債、已知 bug）
```

`Known Deviations` 段落是逆向補寫特有的——誠實記錄「程式碼做了什麼、但 spec 認為應該怎樣」的落差。

### 第五步：逐模組補寫 plan.md

描述**現有的**技術架構，不是理想的架構。

```markdown
# Implementation Plan: [模組名稱]

> **[逆向補寫]** 描述現有實作架構，非規劃文件。

## 現有技術架構
- Controller：ProductController（Luminos.Web/Controllers）
- Service：ProductService（Luminos.BLL/Services）
- Repository：ProductRepository（Luminos.BLL/Repositories）
- Entity：Product（Luminos.DAL/Entities）

## 已知技術債
（誠實記錄，不迴避）
```

### 第六步：執行 `/speckit:analyze`

補寫完成後，用 analyze 做一次跨文件一致性檢查，找出：
- spec.md 描述的功能在 plan.md 裡沒有對應的實作說明
- data-model.md 裡的 entity 在某些 spec 裡沒有被引用
- constitution 原則和某個 spec 的描述衝突

---

## 關鍵原則

### Spec 寫的是「意圖」，不是「現況」

若程式有 bug，spec 寫的是**正確行為**，不是有 bug 的行為。
若程式有歷史包袱，spec 寫的是**應有的邏輯**，包袱記錄在 `Known Deviations`。

這個區分讓 spec 成為未來改善的依據，而不是把問題永久固化。

### 不需要一次補完

從最重要、最常修改的模組開始，其餘的可以分批補。
沒有 spec 的模組，在 CLAUDE.md 裡標注「尚未補寫 spec，修改前請先讀程式碼」。

### 驗證方式

逆向補寫的 spec 完成後，交給一個**不熟悉這個系統的人**閱讀，請他回答：

> 「根據這份 spec，這個功能做了什麼？」

如果他的回答和系統實際行為一致，spec 就算合格。

---

## 完成後如何切換到正向 Spec.Kit 流程

逆向補寫完成後，系統進入「有 spec baseline」的狀態，之後：

- **修改既有功能** → FAQ-008（直接改 spec.md，或建 next 目錄）
- **新增功能** → 正常走 Spec.Kit 完整循環（specify → plan → tasks → implement）
- **Bug 修正** → FAQ-008 的情況 B（直接改 spec.md）

逆向補寫是一次性的投資，完成後就回到正向流程。

---

## 注意事項

| 風險 | 處理方式 |
|------|---------|
| 不確定某段邏輯的業務意圖 | 在 spec.md 標注 `[待確認]`，不要猜測 |
| 程式行為和理想規格有落差 | 記錄在 `Known Deviations`，不要把 bug 寫成 spec |
| 找不到當初的決策依據 | research.md 可以省略，或只寫「決策依據不明，現況如此」 |
| 補寫範圍太大，不知從哪開始 | 先補 constitution + 00-global，再按使用頻率排模組優先順序 |
