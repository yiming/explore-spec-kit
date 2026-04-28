# FAQ-001：specify init 是什麼？會建立什麼？為什麼常常卡住？

## 何謂 `specify init`

`specify` 是一個 **Python CLI 工具**（套件名：`specify-cli`），來自 `github/spec-kit` 開源專案。`specify init` 是它的初始化指令，用來把 Spec.Kit 工作流程「裝進」你的專案。

---

## 會建立什麼

執行 `specify init` 後，它會在專案根目錄產生以下結構：

```
luminos-speckit/
├── .specify/                        ← Spec.Kit 核心資料夾
│   ├── templates/                   ← 規格、計畫、任務等 Markdown 範本
│   │   ├── spec-template.md
│   │   ├── plan-template.md
│   │   ├── tasks-template.md
│   │   ├── constitution-template.md
│   │   └── checklist-template.md
│   ├── memory/                      ← 持久化記憶（constitution.md）
│   ├── integrations/                ← AI 整合 manifest（claude.manifest.json）
│   ├── extensions/git/              ← Git 擴展指令
│   ├── init-options.json            ← 當次 init 的設定快照
│   └── integration.json             ← 整合資訊
│
└── .claude/
    ├── skills/                      ← Claude Code Skill 檔（實際邏輯）
    │   ├── speckit-specify/SKILL.md
    │   ├── speckit-plan/SKILL.md
    │   ├── speckit-tasks/SKILL.md
    │   └── ...（共 9 個）
    └── commands/                    ← Slash Command 捷徑（如 /speckit:specify）
```

簡單說：**範本 + Skill 定義 + Slash Command 入口**，三件事一次到位。

---

## 為什麼卡了好多次

有兩個根本原因：

**原因一：下載 GitHub Release（網路）**

`specify init` 預設會從 GitHub Releases 下載最新版範本包，而不是直接用 CLI 內建的版本。在網路不穩、GitHub 速率限制、或防火牆環境下，就會無限等待。

**原因二：互動式提示（stdin）**

`specify init` 會問你幾個問題（選 AI integration、選腳本類型等）。如果 terminal 環境不支援互動輸入（例如在 Claude Code 的 Bash 工具內執行），process 就會掛住等待 stdin，永遠不會繼續。

---

## 解法：`--offline` flag

```bash
specify init --offline
```

`--offline` 告訴它：**跳過 GitHub 下載，直接用 CLI 內建的範本**。不需要網路，也避免互動卡住的問題。
