# Spec.Kit 與 Open Spec

---

## Spec.Kit

> "AI-Powered Specification-Driven Development Toolkit"
> — speckit.org

Spec.Kit 是由 **GitHub 官方**發布的開源工具包（MIT 授權），核心主張是：**開發者應專注於定義「要做什麼與為什麼」，而非直接投入實作細節**；規格寫好之後，由 AI Agent 負責轉換為可執行的程式碼。

### 三個核心原則

| 原則 | 說明 |
|------|------|
| **Focus on Intent（聚焦意圖）** | 先定義目標與產品情境，而非實作細節 |
| **AI Automation（AI 自動化）** | 由 AI Agent 將規格轉換為可運作的實作 |
| **Accelerated Delivery（加速交付）** | 縮短從規格到程式碼之間的距離 |

### 官方工作流程

Spec.Kit 將開發過程分為兩大階段、六個步驟，並以 **Slash Commands** 驅動每一步：

**Phase 1 — Foundation（奠基）**

```
/specify   → Constitution（建立專案原則）
           → Specification（定義需求）
           → Clarification（釐清歧義）
```

**Phase 2 — Implementation（實作）**

```
/plan      → Planning（選定技術堆疊與架構）
/tasks     → Tasks（將工作拆解為可執行單元）
/implement → Implementation（生成可運作的程式碼）
```

每個階段產出的工件（Artifact）都會經過 **Consistency Analysis**，確保前後規格互相對齊、不產生衝突。

### 支援的 AI Agent

Spec.Kit 官方支援 11+ 種 AI 編碼工具，包含：
- GitHub Copilot
- Claude Code
- Cursor
- Gemini CLI
- 以及其他 CLI 或 IDE 整合型 Agent

### 安裝

```bash
uv tool install specify-cli --from git+https://github.com/github/spec-kit.git
```

### 官方資源

- 官網：[speckit.org](https://speckit.org/)
- GitHub：[github/spec-kit](https://github.com/github/spec-kit)（28K+ ⭐）
- 介紹文章：[The GitHub Blog](https://github.blog/ai-and-ml/generative-ai/spec-driven-development-with-ai-get-started-with-a-new-open-source-toolkit/)

---

## OpenSpec

> "The most loved spec framework"
> — Fission-AI/OpenSpec

OpenSpec 是由 **Fission-AI** 發布的開源輕量規格框架，專為 AI 輔助開發設計。它的核心主張是：**人與 AI 必須在編碼開始前就規格達成共識（Agreement-First）**，以此消除 AI 實作時的不確定性，同時避免過度的流程儀式感。

### 五個核心哲學

| 哲學 | 說明 |
|------|------|
| **Fluid over Rigid** | 不強制嚴格的階段閘門，流程保持彈性 |
| **Iterative** | 支援漸進式迭代，而非瀑布式開發 |
| **Simplicity First** | 以最少的結構達成最大的清晰度 |
| **Built for Established Codebases** | 不只適用新專案，同樣適合現有程式碼庫 |
| **Scalable** | 從個人專案到企業規模均適用 |

### 官方工作流程

OpenSpec 以三個主要指令構成核心循環：

```
/opsx:propose <feature-name>
  → 建立 change 資料夾，生成 proposal、specs、design、tasks

/opsx:apply
  → AI 依 tasks.md 逐一執行實作

/opsx:archive
  → 將完成的 change 移至 archive，更新規格紀錄
```

**延伸指令**（視情境使用）：

| 指令 | 說明 |
|------|------|
| `/opsx:new` | 從空白開始建立新 change |
| `/opsx:continue` | 繼續執行未完成的 change |
| `/opsx:ff` | Fast-forward，快速推進實作 |
| `/opsx:verify` | 驗證實作是否符合規格 |
| `/opsx:sync` | 同步規格與現有程式碼的狀態 |
| `/opsx:bulk-archive` | 批量封存已完成的 changes |
| `/opsx:onboard` | 初始化新成員或新 AI 的專案上下文 |

### 每個 Change 的檔案結構

執行 `/opsx:propose` 後，OpenSpec 自動建立以下結構：

```
openspec/
└── changes/
    └── <feature-name>/
        ├── proposal.md    ← 理由與範圍：為什麼做、做什麼
        ├── specs/         ← 需求與使用情境（人與 AI 共同確認）
        ├── design.md      ← 技術方案：怎麼做
        └── tasks.md       ← 實作清單（AI 逐項執行的 checklist）
```

### 支援的 AI 工具

OpenSpec 工具無關（Tool-Agnostic），官方支援 20+ 種 AI 助理，包含：
- Claude Code
- Cursor
- GitHub Copilot
- Gemini CLI
- 以及其他支援 Slash Commands 的 CLI 或 IDE 工具

### 安裝

需要 Node.js 20.19.0+：

```bash
npm install -g @fission-ai/openspec@latest
cd your-project
openspec init
```

### 官方資源

- GitHub：[Fission-AI/OpenSpec](https://github.com/Fission-AI/OpenSpec)

---

## 兩者的根本差異

Spec.Kit 與 OpenSpec 同樣是 Spec-Driven Development 框架，但設計哲學與流程結構不同：

| | Spec.Kit | OpenSpec |
|--|----------|-----------------------|
| **維護方** | GitHub（官方）| Fission-AI（開源）|
| **設計風格** | 結構化、有明確階段閘門 | 輕量、流體、Agreement-First |
| **核心流程** | Constitution → Specify → Clarify → Plan → Tasks → Implement | Propose → Apply → Archive |
| **主要指令數** | 9 個 Slash Commands | 3 個核心 + 7 個延伸指令 |
| **每次變更產出** | 規格文件集中在 specs/ | 獨立的 change 資料夾（proposal + specs + design + tasks）|
| **適合情境** | 新功能、需要嚴謹規格對齊 | 現有程式碼庫的迭代開發 |
| **支援 AI 工具** | 11+ | 20+ |

---

## Claude Code × Spec.Kit

### 整合方式

Spec.Kit 官方提供 **Claude Code Plugin**，在專案的 `.claude/` 目錄下安裝後，即可在 Claude Code 對話中直接呼叫 Spec.Kit 的完整工作流程。這是兩者最原生的整合路徑。

### 安裝 Plugin

```bash
# 先安裝 spec-kit CLI
uv tool install specify-cli --from git+https://github.com/github/spec-kit.git

# 初始化專案（會在 .claude/ 下生成 commands/ 與 skills/）
specify init
```

安裝後的目錄結構：

```
.claude/
├── commands/
│   ├── speckit_constitution.md
│   ├── speckit_specify.md
│   ├── speckit_clarify.md
│   ├── speckit_plan.md
│   ├── speckit_tasks.md
│   ├── speckit_implement.md
│   ├── speckit_analyze.md
│   ├── speckit_checklist.md
│   └── speckit_taskstoissues.md
└── skills/
    └── spec-driven-development/
        └── SKILL.md           ← SDD 方法論指引，Claude 自動載入
```

### 九個 Slash Commands

| 指令 | 對應 Spec.Kit 階段 | 說明 |
|------|--------------------|------|
| `/speckit:constitution` | Foundation | 建立專案原則與開發守則 |
| `/speckit:specify` | Foundation | 從目標與使用情境生成詳細規格 |
| `/speckit:clarify` | Foundation | 釐清規格中的歧義與未定事項 |
| `/speckit:plan` | Implementation | 規劃技術架構與技術堆疊 |
| `/speckit:tasks` | Implementation | 將計畫拆解為可執行的小任務 |
| `/speckit:implement` | Implementation | 依任務清單生成程式碼 |
| `/speckit:analyze` | 驗證 | 審查產出物，確認是否符合規格 |
| `/speckit:checklist` | 驗證 | 驗收條件逐項確認 |
| `/speckit:taskstoissues` | 追蹤 | 將任務轉換為 GitHub Issue |

### 典型對話流程

```
> /speckit:specify
（Claude 詢問功能目標與使用情境，產出 spec 草稿）

> /speckit:clarify
（Claude 列出規格中的模糊點，逐一確認）

> /speckit:plan
（Claude 依規格提出技術架構方案）

> /speckit:tasks
（Claude 將架構拆解為 5-15 個可實作的小任務）

> /speckit:implement
（Claude 逐一實作每個任務，完成後標記）

> /speckit:checklist
（Claude 對照驗收條件，確認全部完成）
```

### CLAUDE.md 設定

若不安裝 Plugin，也可在 `CLAUDE.md` 中手動告知 Claude 規格的位置與工作守則：

```markdown
# CLAUDE.md

## Spec-Driven Development
本專案採用 Spec.Kit 工作流程。

- 功能規格位於 specs/features/，實作前必須先閱讀對應檔案
- 未明確列在規格中的行為，不得擅自實作
- 驗收條件（Acceptance Criteria）全部完成，才視為任務結束
- 規格有歧義時，先提出問題，不要自行假設
```

---

## Claude Code × OpenSpec

### 整合方式

OpenSpec 安裝後會在 `.claude/commands/` 下自動生成對應的 Slash Command 檔案，讓 Claude Code 直接使用 `/opsx:*` 系列指令驅動完整的規格流程。

### 安裝與初始化

```bash
npm install -g @fission-ai/openspec@latest
cd your-project
openspec init
```

`openspec init` 執行後，會在專案中建立：

```
openspec/
└── changes/        ← 所有進行中的 change 存放於此

.claude/
└── commands/
    ├── opsx_propose.md
    ├── opsx_apply.md
    ├── opsx_archive.md
    ├── opsx_verify.md
    ├── opsx_sync.md
    └── ...          ← 完整的 /opsx:* 指令集
```

### 典型對話流程

```
> /opsx:propose user-login
（Claude 建立 openspec/changes/user-login/ 資料夾，
 生成 proposal.md 草稿，請使用者確認範圍與理由）

（使用者確認或修改 proposal.md 後）

> /opsx:apply
（Claude 閱讀 design.md 與 tasks.md，
 逐一執行任務清單，完成一項標記一項）

（實作完成後）

> /opsx:verify
（Claude 對照 specs/ 中的需求，確認實作是否符合）

> /opsx:archive
（Claude 將 user-login/ 移至 archive，更新規格紀錄）
```

### Agreement-First 的關鍵節點

OpenSpec 的核心是 `/opsx:propose` 產出後、`/opsx:apply` 執行前的**人工確認**環節：

```
/opsx:propose 生成草稿
       ↓
使用者審閱並修改 proposal.md / specs/ / design.md / tasks.md
       ↓  ← 這是 Agreement-First 的核心：人與 AI 對齊
/opsx:apply 開始實作
```

Claude Code 在這個模型中不是直接生成程式碼的工具，而是先扮演規格起草者，等人確認後才轉換為實作者。

---

## Cursor × Spec.Kit

### 整合方式

Cursor 目前沒有 Spec.Kit 的原生 Plugin，整合方式是透過 **`.cursor/rules/`（Cursor Rules）** 讓 AI 自動遵循 Spec.Kit 工作方法，並用 **`@` 引用**將規格文件帶入對話上下文。

### Cursor Rules 設定

在 `.cursor/rules/` 建立規則檔（Project Rules）：

```
.cursor/
└── rules/
    └── spec-driven.mdc
```

`spec-driven.mdc` 內容：

```markdown
---
description: Spec-Driven Development rules for this project
globs: ["**/*.ts", "**/*.py", "**/*.tsx"]
alwaysApply: true
---

# Spec-Driven Development

本專案採用 Spec.Kit 工作流程。

## 規格文件位置
- 功能規格：specs/features/（每個功能一份 Markdown 檔案）

## 開發守則
- 實作任何功能前，先閱讀 specs/features/ 中對應的規格檔案
- 若規格檔案不存在，先提示使用者建立，不要直接開始實作
- 驗收條件（Acceptance Criteria）全部完成才算完成任務
- 規格有歧義時，列出問題請使用者確認，不要自行假設
- 不要實作規格「排除範圍」中列出的功能
```

### @ 引用：帶入規格作為上下文

```
# 依規格實作功能
@specs/features/auth.md
請依照此規格實作使用者登入頁面（React + TypeScript）。
實作完成後，逐一確認每個驗收條件是否達成。

# 模擬 /speckit:clarify 釐清歧義
@specs/features/checkout.md
閱讀此規格，列出所有模糊或需要確認的地方，
不要開始實作，先等我回答這些問題。

# 模擬 /speckit:tasks 拆解任務
@specs/features/dashboard.md
將此規格拆解為具體的實作任務清單，
每個任務應在 1-2 小時內可完成，並說明相依順序。
```

### 注意事項

Cursor 沒有 `/speckit:constitution`、`/speckit:implement` 等原生指令，需要在對話中以自然語言描述意圖，並手動 `@` 引用規格檔案。工作流程的一致性依賴 Cursor Rules 的設定品質。

---

## Cursor × OpenSpec

### 整合方式

OpenSpec 的 `openspec init` 同樣會為 Cursor 生成對應的規則與指令檔案，讓 `/opsx:*` 系列指令在 Cursor 的對話中直接運作。

### 安裝與初始化

```bash
npm install -g @fission-ai/openspec@latest
cd your-project
openspec init
```

初始化後，OpenSpec 在 Cursor 相關目錄中生成：

```
.cursor/
└── rules/
    └── openspec.mdc    ← OpenSpec 工作守則，Cursor 自動套用

openspec/
└── changes/            ← 所有進行中的 change
```

### 典型對話流程

```
> /opsx:propose payment-integration
（Cursor 建立 change 資料夾，起草 proposal.md，
 與使用者確認功能範圍與技術方案）

（使用者確認 specs/ 與 design.md 內容後）

> /opsx:apply
（Cursor 逐一執行 tasks.md 中的任務，完成一項標記一項）

> /opsx:verify
（Cursor 對照規格，確認實作無遺漏）

> /opsx:archive
（封存此 change，規格歸檔）
```

### @ 引用規格輔助實作

在對話中，可以直接 `@` 引用 change 內的規格文件，讓 Cursor 在實作時保持上下文：

```
# 帶入規格進行實作
@openspec/changes/payment-integration/design.md
@openspec/changes/payment-integration/tasks.md
請繼續實作 Task 3：建立 payment webhook handler

# 帶入規格進行審查
@openspec/changes/payment-integration/specs/
@src/routes/payment.ts
確認這個實作是否符合 specs/ 中定義的所有使用情境
```

### 注意事項

Cursor 的 Slash Command 支援取決於 OpenSpec 版本與 Cursor 的設定；若指令無法觸發，可改以 `@` 引用 change 資料夾中的文件，以自然語言描述意圖，效果相同。OpenSpec 官方建議使用高推理能力模型（如 Claude Opus 4.7）以獲得最佳的規格生成品質。
