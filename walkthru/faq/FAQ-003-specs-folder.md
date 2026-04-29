# FAQ-003：specs/ 資料夾裡有什麼？各檔案的作用、產生方式與注意事項

## 目前的目錄結構

```
luminos-speckit/specs/
├── features/                          ← 手動建立的空目錄（CLAUDE.md 預留）
└── 001-user-auth/                     ← 由 /speckit:specify 自動建立
    ├── spec.md                        ← 功能規格
    ├── plan.md                        ← 技術實作計畫
    ├── data-model.md                  ← 資料模型
    ├── research.md                    ← 技術決策研究
    ├── quickstart.md                  ← 快速啟動指南
    └── checklists/
        └── requirements.md           ← 規格品質驗收清單
```

---

## 資料夾與檔案說明

### `specs/features/`

- **作用**：CLAUDE.md 原本預留的空目錄，作為功能規格的存放位置
- **由誰建**：Step 5 手動執行 `mkdir -p specs/features`
- **現狀**：目前為空。Spec.Kit 實際上不使用這個路徑——它自動在 `specs/` 下建立 `NNN-feature-name/` 格式的子目錄

> 注意：CLAUDE.md 寫的 `specs/features/` 和 Spec.Kit 實際建立的 `specs/001-user-auth/` **路徑不同**，這是兩套約定並存的現象，`features/` 目錄可以保留但目前用不到。

---

### `specs/001-user-auth/`

功能目錄，命名規則：**`NNN-feature-name`**（三位數編號 + 連字號 + 短名稱）。

- **由誰建**：`/speckit:specify` 自動建立
- **編號來源**：掃描 `specs/` 下現有目錄，取下一個可用的三位數（`001`, `002`, `003`...）
- **短名稱來源**：Claude 從功能描述中萃取 2–4 個關鍵字自動生成

---

## 角色分工一覽

三種角色：**人**（提需求、做決策、審閱）、**AI**（Claude，撰寫文件內容）、**工具**（specify CLI，建資料夾與複製範本，不寫內容）。

| 檔案 | 工具建立結構 | AI 寫內容 | 人做什麼 |
|------|:-----------:|:---------:|---------|
| `spec.md` | ✓ | ✓ 起草 | **提供功能描述**（seed）；回答澄清問題；審閱確認 |
| `plan.md` | ✓ | ✓ 全部 | 審閱；有架構異議時介入修改 |
| `data-model.md` | ✓ | ✓ 全部 | 審閱；確認欄位與業務邏輯吻合 |
| `research.md` | ✓ | ✓ 全部 | 審閱；補充 AI 不知道的業務限制 |
| `quickstart.md` | ✓ | ✓ 全部 | 審閱；確認環境步驟在本機可執行 |
| `checklists/requirements.md` | ✓ | ✓ 生成項目 | **逐項勾選**（這是人工最重要的介入點） |

> **核心原則**：AI 是「執筆者」，人是「決策者與審閱者」。  
> 人不需要親自寫這些文件，但每份文件都需要人過目確認，尤其是 spec.md（功能邊界）和 checklist（規格品質把關）。

---

## 各檔案詳解

### `spec.md` — 功能規格

| 項目 | 說明 |
|------|------|
| **由誰建** | `/speckit:specify` |
| **由誰寫** | **AI** 起草；**人** 提供初始描述、回答澄清問題、最終審閱 |
| **內容** | User Story、驗收情境、功能需求、成功標準、邊界條件 |
| **寫作原則** | 聚焦「要什麼、為什麼」，**不涉及技術細節**（不寫語言、框架、API） |
| **讀者** | 非技術背景的利害關係人也能讀懂 |
| **後續修改** | `/speckit:clarify` 會在此檔追加 `## Clarifications` 段落 |

---

### `plan.md` — 技術實作計畫

| 項目 | 說明 |
|------|------|
| **由誰建** | `/speckit:plan` |
| **由誰寫** | **AI** 全部；人審閱，有架構異議時介入 |
| **內容** | 技術棧選擇、架構設計、Phases 分解、憲法合規閘門 |
| **寫作原則** | 技術層面的 How，對照 spec.md 的 What |
| **特殊結構** | 含 `## Constitution Check` 表格，驗證每項原則是否符合憲法 |
| **CLAUDE.md 連結** | 產生後會更新 CLAUDE.md 的 `<!-- SPECKIT START -->` 區塊，讓 Claude 後續對話能找到計畫 |

---

### `data-model.md` — 資料模型

| 項目 | 說明 |
|------|------|
| **由誰建** | `/speckit:plan` |
| **由誰寫** | **AI** 全部；人確認欄位與業務邏輯吻合 |
| **內容** | Entity 清單、欄位定義、資料型別、關聯關係、狀態轉換 |
| **是否必然存在** | **不一定**——純行為型功能（無資料儲存）可能沒有此檔 |

---

### `research.md` — 技術決策研究

| 項目 | 說明 |
|------|------|
| **由誰建** | `/speckit:plan`（Phase 0 Research 階段） |
| **由誰寫** | **AI** 全部；人可補充 AI 不知道的業務或環境限制 |
| **內容** | 技術選型決策、選擇理由、曾考慮的替代方案 |
| **格式** | 每個 Decision 包含：Decision / Rationale / Alternatives considered |
| **用途** | 供 `/speckit:tasks` 和 `/speckit:implement` 參考，避免重複評估 |

---

### `quickstart.md` — 快速啟動指南

| 項目 | 說明 |
|------|------|
| **由誰建** | `/speckit:plan` |
| **由誰寫** | **AI** 全部；人確認指令在本機環境可實際執行 |
| **內容** | 環境準備步驟、資料庫初始化指令、基本驗收測試情境 |
| **用途** | 開發者拿到這個功能後，不需要翻其他文件，能快速跑起來驗收 |
| **是否必然存在** | **不一定**——視功能複雜度而定 |

---

### `checklists/requirements.md` — 規格品質驗收清單

| 項目 | 說明 |
|------|------|
| **由誰建** | `/speckit:specify`（規格完成時自動生成） |
| **由誰寫** | **AI** 生成所有 checklist 項目；**人** 逐項勾選（這是最重要的人工介入點） |
| **內容** | 規格品質的「單元測試」——驗收的是**規格本身寫得好不好**，不是程式碼對不對 |
| **格式** | `- [x]` / `- [ ]` 的 Checklist，全部打勾才算規格完成 |
| **注意** | `/speckit:implement` 執行前會先檢查此目錄，有未勾選項目會詢問是否繼續 |

---

## 完整生命週期對照

```
指令                    產生的檔案
──────────────────────────────────────────────────────
/speckit:specify   →   specs/001-user-auth/
                       specs/001-user-auth/spec.md
                       specs/001-user-auth/checklists/requirements.md

/speckit:clarify   →   更新 spec.md（追加 Clarifications 段落）

/speckit:plan      →   specs/001-user-auth/plan.md
                       specs/001-user-auth/research.md
                       specs/001-user-auth/data-model.md      （視情況）
                       specs/001-user-auth/quickstart.md      （視情況）
                       更新 CLAUDE.md（SPECKIT 區塊指向 plan.md）

/speckit:tasks     →   specs/001-user-auth/tasks.md           （下一步產生）

/speckit:checklist →   specs/001-user-auth/checklists/<domain>.md
```

---

## 注意事項

1. **不要手動建立這些檔案**：都由 Spec.Kit 指令管理，手動建立可能導致路徑或格式不符預期，後續指令找不到檔案。

2. **`specs/features/` 目前是空的**：CLAUDE.md 的舊約定，Spec.Kit 實際使用 `specs/NNN-name/` 格式，兩者不衝突，但要知道真實的功能目錄在 `specs/001-user-auth/`。

3. **checklists/ 的項目全勾才能順暢 implement**：`/speckit:implement` 遇到未勾選的 checklist 項目會暫停詢問，確保規格品質關卡有人過。

4. **下一個功能**：執行 `/speckit:specify` 時，Spec.Kit 會自動掃描 `specs/` 取下一個編號 `002`，不需要手動管理。

5. **`tasks.md` 目前尚未建立**：執行 `/speckit:tasks` 後才會出現在 `specs/001-user-auth/tasks.md`。
