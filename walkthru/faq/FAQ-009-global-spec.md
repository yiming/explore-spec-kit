# FAQ-009：全域資訊（Tech Stack、Data Dictionary）應放在哪裡？

## 核心判斷標準

> **有工作要做 → 放 `specs/`**
> **純查閱用的輸入資料 → 放 `docs/`**

這條線比「全域 vs 模組」更準確。

| 放 `docs/` | 放 `specs/` |
|-----------|------------|
| 業務知識（domain summaries） | boilerplate 設定（tsconfig、.gitignore、ESLint...） |
| 原始參考文件（Excel/PDF/Word） | 全域 data dictionary（定義和維護它是工作） |
| 純查閱、不需要實作的資料 | 所有有任務要執行、有產出要驗收的東西 |

---

## 為什麼 Global 設定應該在 `specs/` 裡

初始 boilerplate 的工作經常被忽略，但它是真實存在的工作單元：

- 建立 `tsconfig.json`
- 建立 `.gitignore`
- 設定 ESLint / Prettier 規則
- 建立專案資料夾結構
- 決定並記錄 tech stack（語言版本、框架、套件）

這些有任務要執行、有產出要驗收——放進 `specs/` 才能被 Spec.Kit 的流程（tasks → implement）管理。如果只放在 `docs/`，就變成「知道但沒做」的灰色地帶。

---

## 建議結構：`specs/00-global/`

```
specs/
├── 00-global/                 ← 專案級設定（非功能模組）
│   ├── spec.md                ← 技術決策（tech stack、TypeScript、lint 規則）
│   ├── plan.md                ← boilerplate 實作計畫
│   ├── tasks.md               ← 具體任務清單
│   └── data-model.md          ← 全域 data dictionary（跨模組共用 entity）
├── account/                   ← 功能模組（階層式）
├── product/
└── inventory/
    ├── receiving/
    └── outbound/
```

或線性結構下：

```
specs/
├── 00-global/                 ← 專案級設定
├── 001-user-auth/
├── 002-content-module/
└── 003-product-module/
```

`00` 前綴確保它永遠排在所有功能模組之前，也清楚表示「這不是一般的功能 spec」。

---

## `00-global/spec.md` 涵蓋什麼

```markdown
# Global Specification

## Tech Stack
- 語言：TypeScript 5.x / C# 12 / .NET 10
- 前端框架：Vue 3 + Vite
- 後端框架：ASP.NET Core 10 MVC
- 資料庫：SQLite（開發）/ SQL Server（正式）
- ORM：EF Core 10
- 樣式：Tailwind CSS + DaisyUI

## 專案結構規範
- 前台：ASP.NET Core MVC（SSR）
- 後台：Vue 3 SPA（/admin）
- API：RESTful，統一回傳格式

## 開發環境設定
- Node.js 版本：22.x
- .NET SDK：10.0
- 套件管理：npm / NuGet
```

---

## `00-global/tasks.md` 涵蓋什麼

```markdown
- [ ] T001 建立 .gitignore（Node、.NET、IDE 通用規則）
- [ ] T002 建立 tsconfig.json（strict mode、path aliases）
- [ ] T003 設定 ESLint + Prettier（Vue 3 + TypeScript 規則集）
- [ ] T004 建立專案資料夾結構（src/、docs/、specs/）
- [ ] T005 建立 README.md（專案說明、啟動指令）
- [ ] T006 確認 .NET SDK 版本並建立 global.json
```

這些任務以前容易「知道但沒做」，放進 tasks.md 就能被 `/speckit:implement` 管理。

---

## `00-global/data-model.md` 涵蓋什麼

跨模組共用的 entity，各功能模組的 data-model.md **只寫自己新增的**：

```markdown
# Global Data Dictionary

## User（AspNetUsers）
所有模組共用，定義於此，各 feature 以連結引用。

| 欄位 | 類型 | 說明 |
|------|------|------|
| Id | GUID | 主鍵 |
| Email | string | 登入識別，唯一 |
| ...  | ...  | ... |

## Role（AspNetRoles）
| 名稱 | 說明 |
|------|------|
| Consumer | 前台消費者 |
| Admin | 後台管理員 |
```

各功能模組的 `data-model.md` 只記錄新增 entity，共用 entity 指向此檔：

```markdown
# Data Model: 電商模組

## Order（新增）
...

## OrderItem（新增）
...

## User（引用）
→ 見 specs/00-global/data-model.md
```

---

## Spec.Kit 對此有無規範

**沒有。** Spec.Kit 唯一的全域文件是 `.specify/memory/constitution.md`，定位是「原則與守則」，不是技術細節的存放處。

`specs/00-global/` 是自訂做法，不是 Spec.Kit 原生概念。建立時需要明確指定路徑（同 FAQ-007 的階層式結構），不能依賴自動編號：

```
/speckit:specify SPECIFY_FEATURE_DIRECTORY=specs/00-global
  描述：專案初始 boilerplate 設定、tech stack 決策、全域 data dictionary
```

---

## 完整的資料夾全貌

```
luminos-speckit/
├── .specify/
│   └── memory/
│       └── constitution.md    ← Spec.Kit 官方全域（原則守則）
├── docs/
│   └── domain/
│       ├── refs/              ← 原始業務文件（Excel/PDF/Word）
│       └── summaries/         ← 業務知識 MD（spec 的輸入）
└── specs/
    ├── 00-global/             ← 技術設定、boilerplate、data dictionary
    ├── account/               ← 功能模組
    ├── product/
    └── inventory/
        ├── receiving/
        └── outbound/
```

`docs/` 是輸入，`specs/` 是工作，`.specify/memory/` 是憲法。三者各司其職。
