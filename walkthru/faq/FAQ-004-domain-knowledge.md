# FAQ-004：業務知識（Domain Knowledge）如何融入 Spec.Kit 流程？

## 核心觀念

**業務知識是 spec 的「輸入」，不是 spec 的「內容」。**

```
業務知識（輸入）          Spec.Kit 流程（處理）        程式碼（輸出）
─────────────────         ──────────────────────        ──────────────
docs/domain/        →     spec.md                 →     實作
  pricing-logic.md        plan.md
  tax-rules.md            tasks.md
  approval-flow.md        research.md
```

`spec.md` 描述「這個功能要做什麼」，不是「業務規則本身是什麼」。
業務規則是前提，spec 是根據業務規則推導出來的需求。

---

## 什麼情況需要獨立整理業務知識？

當功能涉及以下任一情況，業務知識就不適合直接塞進 spec：

- 有大量領域術語或計算規則（保險、稅務、會計、醫療...）
- 參考資料以 Excel / PDF / Word 等形式存在
- 多個功能模組共用同一套業務規則
- 規則本身會隨政策改變，與功能範圍的變化是獨立的

---

## 建議的目錄結構

```
luminos-speckit/
├── docs/
│   └── domain/
│       ├── refs/              ← 原始參考文件（供人工查閱）
│       │   ├── pricing.xlsx
│       │   ├── tax-rules.pdf
│       │   └── approval-workflow.docx
│       └── summaries/         ← 摘要成 Claude 可讀的 MD（核心）
│           ├── pricing-logic.md
│           ├── tax-rules.md
│           └── approval-workflow.md
├── specs/
│   └── 001-xxx/
│       ├── spec.md            ← 根據 domain 知識推導功能需求
│       └── research.md        ← 記錄決策，並指向 docs/domain/
└── CLAUDE.md                  ← 告訴 Claude 去哪裡找 domain 文件
```

---

## 各文件的角色

| 文件類型 | 放哪裡 | 由誰維護 | 說明 |
|---------|--------|---------|------|
| 原始 Excel / PDF / Word | `docs/domain/refs/` | 人（業務部門） | 原始參考，不進 Spec.Kit 流程 |
| MD 業務邏輯摘要 | `docs/domain/summaries/` | **人寫** | 這是整個流程最關鍵的前置工作 |
| 決策記錄 | `specs/NNN/research.md` | AI 寫，人審 | 因 domain 知識所做的技術選型決策 |
| 功能規格 | `specs/NNN/spec.md` | AI 寫，人審 | 根據 domain 知識推導出的功能需求 |

> **MD 業務邏輯摘要是唯一需要人親自撰寫的核心文件。**
> 把 Excel/PDF 裡的領域知識「翻譯」成 Claude 能理解並正確運用的結構化文件，
> 這個語意轉換工作目前只有人做得可靠。

---

## 告訴 Claude 去哪裡找

在 `CLAUDE.md` 加一段明確的指引：

```markdown
## Domain Knowledge
實作任何功能前，先閱讀 `docs/domain/summaries/` 中對應的業務邏輯文件。
原始參考文件在 `docs/domain/refs/`（Excel/PDF/Word，供人工查閱）。
```

`research.md` 裡的決策條目指向具體來源：

```markdown
## Decision 3：稅率計算方式

**Decision**: 採用分級累進稅率，依 docs/domain/summaries/tax-rules.md §2.3 定義實作

**Rationale**: 原始規則見 docs/domain/refs/tax-rules.pdf 第 12–18 頁，
已確認三種邊界情況的處理方式（見 tax-rules.md §4）。
```

---

## 何時算「業務知識準備好了」？

**判斷標準**：

> 把 `docs/domain/summaries/` 裡的 MD 交給一個不認識這個行業的工程師，
> 他能不能根據這些文件把功能寫出來、不需要再問任何業務問題？

如果答案是「可以」，才算準備好進入 spec 流程。

---

進入 spec 之前，以下三個層次都要確認清楚：

```
層次 1：業務規則本身         「稅率怎麼算」
層次 2：邊界情況的處理方式   「跨縣市怎麼算、免稅品怎麼算」
層次 3：例外流程的決策       「計算失敗時擋單還是放行」
```

這三件事如果在 spec 階段還沒答案，`/speckit:clarify` 雖然會問出來，
但那時候問的是技術層面的歧義，而不是幫你定業務政策——帶著模糊進 spec 只會拖慢整個流程。

---

## 兩種變更是獨立的

業務邏輯改變 vs 功能範圍改變，是兩件不同的事：

| 情境 | 改哪裡 | 不動哪裡 |
|------|--------|---------|
| 稅率從 5% 改成 8% | `docs/domain/summaries/tax-rules.md` | `spec.md` 不一定要動 |
| 「結帳時讓使用者看到稅額明細」 | `spec.md` | 稅率規則文件不動 |

把這兩層分離乾淨，每次開新功能時 Claude 讀到的 domain 知識是整個專案共用的，
不需要在每份 spec 裡重複解釋業務背景。

---

## 小結

整個 Spec.Kit 流程最難的部分不是技術，而是：

**在寫第一行 spec 之前，人已經把業務想清楚了。**

Spec.Kit 能幫你把清晰的業務知識高效轉換成程式碼，
但它無法替你解決業務本身的模糊與矛盾。
