# FAQ-002：Spec.Kit 有哪些指令？各自做什麼？

Spec.Kit 的指令分兩類：**核心工作流程指令**（規格 → 實作流水線）和 **Git 擴展指令**（分支與 commit 管理）。

---

## 核心工作流程指令

### 流程圖

```
/speckit:constitution
        ↓
/speckit:specify  →  /speckit:clarify  →  /speckit:plan  →  /speckit:tasks  →  /speckit:implement
                                                                    ↓
                                                           /speckit:analyze  （任何時間點都可執行）
                                                           /speckit:checklist （任何時間點都可執行）
```

---

### `/speckit:constitution`

**執行時機**：整個專案只執行一次（最先執行）

**做什麼**：建立或更新「專案憲法」（`.specify/memory/constitution.md`）。
憲法是全程的北極星：定義不可違反的原則、技術守則、治理規範。
後續每一道閘門都會對照憲法做合規檢查，若有衝突會報錯。

**產出**：`.specify/memory/constitution.md`

---

### `/speckit:specify`

**執行時機**：每個新功能開始時

**做什麼**：接收一段自然語言的功能描述，生成結構化的功能規格 `spec.md`。
內容聚焦在「要什麼、為什麼」，**不涉及技術實作細節**。
同時自動建立規格目錄（例如 `specs/001-user-auth/`）並生成初步驗收清單。

若有重大歧義（最多 3 項），會以選項表格方式提問，等待確認後才完成規格。

**產出**：`specs/<NNN>-<feature-name>/spec.md`、`checklists/requirements.md`

---

### `/speckit:clarify`

**執行時機**：`/speckit:specify` 之後、`/speckit:plan` 之前（可選，但建議執行）

**做什麼**：對現有 `spec.md` 進行系統性的歧義掃描，涵蓋：
功能範圍、資料模型、使用者流程、非功能需求、整合依賴、邊界情況等。

每次最多提問 5 個問題，**一次問一題**，答案會即時寫回 `spec.md`。

**產出**：更新後的 `spec.md`（新增 `## Clarifications` 段落）

---

### `/speckit:plan`

**執行時機**：`spec.md` 確認完成後

**做什麼**：根據規格產出技術設計文件，包含：
- `research.md`：技術選型決策與替代方案評估
- `data-model.md`：實體、欄位、關係
- `contracts/`：API 或介面契約（若適用）
- `plan.md`：整體實作計畫

同時對照憲法執行合規閘門，違規時報錯停止。

**產出**：`specs/<feature>/plan.md`、`research.md`、`data-model.md`、`contracts/`

---

### `/speckit:tasks`

**執行時機**：`plan.md` 完成後

**做什麼**：將設計文件拆解為依賴排序的可執行任務清單 `tasks.md`。
任務按 User Story 分 Phase 組織，標記哪些可平行執行（`[P]`）。
每個任務都有格式嚴格的 ID（T001, T002...）和明確的檔案路徑。

**產出**：`specs/<feature>/tasks.md`

---

### `/speckit:implement`

**執行時機**：`tasks.md` 確認後

**做什麼**：逐 Phase、逐 Task 執行實作。
先檢查所有 checklist 是否通過，有未完成項目會先詢問是否繼續。
依照任務依賴順序執行，平行任務（`[P]`）同時進行，完成後在 `tasks.md` 打勾。

**產出**：實際的程式碼，`tasks.md` 中完成的任務標記為 `[X]`

---

### `/speckit:analyze`

**執行時機**：`tasks.md` 產生後、實作前（或任何需要做品質檢查的時間點）

**做什麼**：唯讀分析，不修改任何檔案。
跨 `spec.md`、`plan.md`、`tasks.md` 三份文件做一致性檢查：
- 重複需求
- 模糊描述
- 需求未被任何任務覆蓋
- 任務未對應任何需求
- 憲法合規（違規直接列為 CRITICAL）

輸出結構化分析報告，並詢問是否要提供修正建議。

**產出**：Console 報告（不寫檔案）

---

### `/speckit:checklist`

**執行時機**：任何時間點（依需要產生特定領域的驗收清單）

**做什麼**：產生「需求品質的單元測試」清單。
**不是**測試程式是否正確運作，而是測試規格本身是否寫清楚。

例如：不是「確認登入按鈕可點擊」，而是「登入失敗的錯誤訊息格式是否在規格中定義？」

常見清單類型：`ux.md`、`api.md`、`security.md`、`performance.md`

**產出**：`specs/<feature>/checklists/<domain>.md`

---

### `/speckit:taskstoissues`

**執行時機**：`tasks.md` 完成後（需要有 GitHub remote）

**做什麼**：將 `tasks.md` 中的任務逐一轉換為 GitHub Issues，
並保留依賴關係與 User Story 分類。**只會在對應 remote 的 repo 建立 Issue，不會跨 repo 操作。**

**產出**：GitHub Issues（在對應的 GitHub repo）

---

## Git 擴展指令

這些指令屬於 git 擴展（`.specify/extensions/git/`），負責分支與 commit 的自動化。

| 指令 | 用途 |
|------|------|
| `/speckit-git-feature` | 建立功能分支（自動加編號前綴） |
| `/speckit-git-validate` | 驗證當前分支命名是否符合規範 |
| `/speckit-git-commit` | 在 Spec.Kit 指令完成後自動 commit |
| `/speckit-git-initialize` | 初始化 Git repo 並建立首次 commit |
| `/speckit-git-remote` | 偵測 Git remote URL（供 GitHub 整合使用） |

> 注意：Git 指令使用連字號（`-`）而非冒號（`:`），例如 `/speckit-git-commit`，和核心指令的格式不同。

---

## 完整速查表

| 指令 | 簡介 | 執行次數 | 是否修改檔案 |
|------|------|---------|-------------|
| `/speckit:constitution` | 建立專案憲法 | 一次 | 是 |
| `/speckit:specify` | 生成功能規格 spec.md | 每個功能一次 | 是 |
| `/speckit:clarify` | 澄清規格歧義（最多 5 題） | 視需要 | 是 |
| `/speckit:plan` | 產出技術設計文件 | 每個功能一次 | 是 |
| `/speckit:tasks` | 拆解任務清單 tasks.md | 每個功能一次 | 是 |
| `/speckit:implement` | 依任務清單實作程式碼 | 每個功能一次 | 是 |
| `/speckit:analyze` | 跨文件一致性分析（唯讀） | 任意次 | **否** |
| `/speckit:checklist` | 產生需求品質驗收清單 | 任意次 | 是 |
| `/speckit:taskstoissues` | 任務轉 GitHub Issues | 視需要 | 否（建 GitHub Issues） |
