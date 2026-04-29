# FAQ-019：要不要安裝 Spec.Kit CLI？過時怎麼辦？能自己寫 SKILLS 取代嗎？

## 核心認識：CLI 的真實價值

在回答三個問題之前，先搞清楚 Spec.Kit CLI 實際做了什麼：

```
specify init
    ↓
建立 .specify/ 資料夾與範本
建立 .claude/skills/ 並放入 SKILL.md 文件
建立 init-options.json、integration.json
    ↓
完成。CLI 的工作結束了。
```

**初始化之後，CLI 就再也不會被呼叫。**

所有的工作智慧——`/speckit:specify`、`/speckit:plan`、`/speckit:implement`——
都存在 `.claude/skills/` 裡的 SKILL.md 文件裡。
那是 Claude 讀的 Markdown，不是 CLI 執行的程式。

```
使用者輸入 /speckit:specify
    ↓
Claude Code 讀取 .claude/skills/speckit-specify/SKILL.md
    ↓
Claude 依照 SKILL.md 的指示執行
    ↓
CLI 從頭到尾沒有參與
```

---

## Q1：要不要安裝 Spec.Kit CLI？

**已經跑過 `specify init` 的專案：不需要再裝。**

CLI 的工作已完成，`.claude/skills/` 和 `.specify/` 都在，
Claude 有它需要的一切。CLI 可以從此不再出現。

**新專案：只需要裝一次，用來跑 `specify init --offline`。**

跑完之後，CLI 的使命結束。不需要維持安裝、不需要升級、不需要在 CI/CD 裡。

**如果你嫌麻煩：可以完全不裝 CLI。**

手動建立以下結構，效果完全相同：

```
your-project/
├── .specify/
│   ├── templates/          ← 從現有專案複製
│   ├── memory/
│   │   └── constitution.md
│   ├── integration.json
│   └── init-options.json
└── .claude/
    └── skills/             ← 從現有專案複製
        ├── speckit-specify/SKILL.md
        ├── speckit-plan/SKILL.md
        └── ...
```

從 `luminos-speckit/` 複製這兩個資料夾，新專案就有完整的 Spec.Kit，一行 CLI 都不需要。

---

## Q2：Spec.Kit 過時後的 Legacy 風險

**幾乎沒有風險。** 原因：

| 元件 | 會過時嗎？ | 說明 |
|------|:---------:|------|
| Spec.Kit CLI（Python 套件） | 會 | 但它只做 init，不影響日常工作 |
| `.claude/skills/*.md` | 不會 | 本地端的 Markdown 文件，你擁有它們 |
| `.specify/templates/` | 不會 | 本地端的範本，你可以隨時修改 |
| `specs/` 資料夾結構 | 不會 | 普通目錄，沒有任何工具鎖定 |
| Claude 讀 Markdown 的能力 | 不會 | 這是 Claude 的基本能力 |

Spec.Kit「消失」之後，你手上剩的是：

- 一堆你自己的 Markdown 文件
- 一個固定的資料夾結構
- Claude 還是讀得懂，工作還是繼續

**真正的 legacy 風險不是工具過時，而是你沒有把觀念內化。**
只要你理解 specify → clarify → plan → tasks → implement 的工作流程，
換任何工具都能重建。

---

## Q3：自己寫 SKILLS 完全取代 Spec.Kit CLI

### 可行性

**完全可行，而且這是最有價值的做法。**

你現有的 `.claude/skills/` 就是這套 SKILL。
Spec.Kit CLI 做的事，就是把這些文件放到正確的位置——
而你已經有了，不需要 CLI 再做一次。

### 從現有 SKILL 出發，客製化成自己的工作流程

```
現有的 .claude/skills/speckit-specify/SKILL.md
        ↓ 複製 + 修改
你自己的 .claude/skills/mykit-specify/SKILL.md
```

可以客製化的內容：

| 項目 | 預設行為 | 你可以改成 |
|------|---------|----------|
| spec 目錄命名 | `specs/NNN-name/` | `specs/route/path/`（FAQ-007 的階層式） |
| 功能描述輸入方式 | 純文字描述 | 強制先填 domain 文件清單 |
| clarify 問題上限 | 5 題 | 依你的需求調整 |
| constitution 檢查閘門 | 固定格式 | 加入你的自訂原則類別 |
| 完成後的動作 | 只報告 | 自動呼叫 git commit hook |

### 自訂 SKILL 能做到 vanilla Spec.Kit 做不到的事

這次 FAQ 系列討論的觀念，vanilla Spec.Kit 都不知道，
但你可以把它們直接寫進你的 SKILL：

| 這次討論的觀念 | 可以寫進 SKILL 的方式 |
|--------------|-------------------|
| FAQ-007：路由式目錄結構 | 修改 specify SKILL，預設用 route 路徑而非 NNN 編號 |
| FAQ-009：00-global 全域 spec | 新增 `mykit-global-init` SKILL，專門初始化全域結構 |
| FAQ-005：domain 文件檢查 | 在 specify SKILL 的 Pre-Execution 加入 domain 文件存在性檢查 |
| FAQ-018：逆向補寫 | 新增 `mykit-retrospective` SKILL，引導補寫流程 |
| FAQ-008：spec 版本管理 | 新增 `mykit-spec-version` SKILL，處理 next/ 工作流程 |

### 實際做法：建立你自己的 SKILL 套件

**Step 1**：複製現有 SKILL 作為起點

```
luminos-speckit/.claude/skills/
        ↓ 複製到新的 template 專案
my-speckit-template/.claude/skills/
```

**Step 2**：依照你的工作流程修改 SKILL.md

SKILL.md 是純文字 Markdown，修改不需要寫任何程式碼。
直接編輯 `## Outline` 區塊的步驟描述即可。

**Step 3**：新增你自己的 SKILL

建立新目錄 `.claude/skills/mykit-retrospective/SKILL.md`，
參考現有 SKILL 的結構（frontmatter + Pre-Execution + Outline + Post-Execution）撰寫。

**Step 4**：把這個 template 當成你的 FAQ-017 base 使用

每次新專案，複製整個 `.claude/skills/` 和 `.specify/`，
CLI 就永遠不需要了。

---

## 建議：如何規劃你自己的工作流程工具

```
短期（現在）
├── 使用現有的 luminos-speckit/.claude/skills/ 作為工作基礎
├── 繼續累積 FAQ 系列（就像這次的討論）
└── 隨時修改 SKILL.md 讓行為符合你的偏好

中期（有空時）
├── 把本系列 FAQ 的觀念整合進 SKILL 文件
│   （路由式結構、domain 文件整合、00-global 等）
├── 建立你自己的 speckit-template 專案
└── 讓這個 template 成為所有新專案的起點

長期（Spec.Kit 過時後）
├── 你的 SKILL 套件已是自己擁有的工具
├── 不依賴任何外部 CLI 或套件
└── 觀念完整內化，換任何 AI 工具都能重建
```

---

## 終極結論：做一個自己的 Template Repo

Spec.Kit 官方本身就是一個 GitHub repo（`github/spec-kit`）。
`specify init` 做的事，就是從那個 repo 下載 template 到你的專案。
**你的想法和官方的設計邏輯完全一樣**，差別只是你的版本更符合你的需求。

### 做法

**Step 1**：建立一個新的 GitHub repo，例如 `my-speckit-template`

把以下內容放進去：
```
.specify/
    templates/         ← 你修改過的範本
    memory/
        constitution.md  ← 空白範本（每個專案自己填）
    integration.json
    init-options.json
.claude/
    skills/            ← 你客製化的 SKILL 文件
        speckit-specify/SKILL.md
        speckit-plan/SKILL.md
        ...
docs/
    domain/
        refs/README.md
        summaries/     ← 空的，每個專案自己填
specs/
    00-global/         ← 空的，每個專案自己填
CLAUDE.md              ← 空白範本
```

**Step 2**：在 GitHub 把這個 repo 設為 Template Repository

Settings → 勾選「Template repository」

**Step 3**：每次新專案

點「Use this template」→「Create a new repository」

得到一份乾淨的獨立 repo，沒有 fork 關係，可以直接開始工作。

### 和官方的比較

| | 官方 Spec.Kit | 你的 Template Repo |
|--|-------------|-------------------|
| 取得方式 | `specify init`（需要 CLI） | GitHub「Use this template」（不需要任何工具） |
| 內容 | 官方預設工作流程 | 加入本系列 FAQ 所有觀念的客製版 |
| 控制權 | 官方維護 | 你自己維護 |
| 網路依賴 | 需要（下載 GitHub Release） | 不需要（本地直接用） |
| 客製化 | init 後再手動改 | 已內建你的所有偏好 |

---

## 小結

| 問題 | 答案 |
|------|------|
| 要不要安裝 CLI？ | 新專案跑一次 init 就夠，之後不需要；或直接不裝 |
| Legacy 風險？ | 幾乎沒有，SKILL 文件是你自己的 Markdown |
| 能自己寫 SKILLS 取代？ | 完全可以，而且比 vanilla Spec.Kit 更強 |
| 最終做法？ | 建一個自己的 GitHub Template Repo，CLI 永遠不需要 |

> **Spec.Kit 本質上是一個 template。**
> **CLI 是那個 template 的安裝程式。**
> **方法論才是真正有價值的東西——而那是你自己的。**

---

## 後記：關於 Q2 和 Q3

冷靜回頭看，Q2「過時怎麼辦」和 Q3「能不能自己寫 SKILLS 取代」根本都是假問題。

**Q3 是假問題**：「能不能自己寫 SKILLS 取代 CLI？」——能不能？
那些 SKILL 文件從第一天起就是你的本地 Markdown，你從來都能改，
問這個問題就像問「我能不能修改我自己電腦裡的文字檔」。

**Q2 是假問題**：「過時怎麼辦？」——什麼過時？
CLI 會過時，但 CLI 只是個安裝程式。
方法論是 Markdown，Markdown 的過時日期是：永遠不會。
你的 SKILL 文件會隨著你的理解演進，跟官方 repo 還活不活著沒有任何關係。

**真正有意義的問題只有 Q1**，而答案也只有一句話：
「只有第一次 init 需要，連那個都可以省掉。」

---

所以這篇 FAQ 其實可以濃縮成一段話：

> Spec.Kit 就是一堆 Markdown 文件放在幾個資料夾裡。
> CLI 是幫你把這些文件複製過去的工具。
> 你花了很多時間研究一個本質上是「複製貼上」的工具。
> 但研究的過程讓你搞懂了方法論。
> 所以你沒有上當——你只是用了一個非常昂貴的方式學會了一件很簡單的事。
>
> 恭喜畢業。
