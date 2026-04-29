# FAQ-006：一個完整的 Spec.Kit 開發循環

## 兩種執行節奏

Spec.Kit 的指令分兩類：**只執行一次**（專案級）和**每個模組都執行一輪**（模組級）。

```
專案啟動（只做一次）
└── /speckit:constitution

          ┌─────────────────────────────────────────┐
          │  每個功能模組重複一輪                      │
          │                                          │
          │  前置準備 → specify → clarify → plan      │
          │         → tasks → implement → 回補        │
          │                                          │
          └─────────────────────────────────────────┘
```

---

## 專案啟動（只做一次）

### `/speckit:constitution`

| 項目 | 說明 |
|------|------|
| **做什麼** | 建立專案憲法，定義全程不可違反的原則與技術守則 |
| **產出** | `.specify/memory/constitution.md` |
| **人的工作** | 提供專案原則與技術決策；審閱確認 |
| **停頓檢查** | ✋ **必須停頓**：憲法確認後才能開始第一個模組 |

---

## 每個模組的完整循環

### 第 0 步：前置準備（Spec.Kit 流程外）

在執行任何指令之前，業務知識必須已整理就緒。

| 工作 | 說明 |
|------|------|
| 整理 `docs/domain/summaries/` | 把業務規則整理成 Claude 可讀的 MD |
| 內部報告、開會確認 | 業務決策在此凍結，講不清楚就退回去補 |
| 補上功能映射表 | 確認這些規則影響哪個 spec |

**停頓檢查** ✋：報告通過、規則確認，才進第 1 步。

---

### 第 1 步：`/speckit:specify`

| 項目 | 說明 |
|------|------|
| **輸入** | 一段自然語言的功能描述 |
| **做什麼** | 建立功能目錄、生成 `spec.md`、生成初始 `checklists/requirements.md` |
| **AI 行為** | 讀取 `docs/domain/summaries/` 的業務知識；若有歧義最多提 3 個問題等待回答 |
| **產出** | `specs/NNN-name/spec.md`、`specs/NNN-name/checklists/requirements.md` |
| **人的工作** | 提供功能描述；回答 AI 的澄清問題；審閱 spec.md |

**停頓檢查** ✋：讀完 spec.md，確認功能邊界正確，才進第 2 步。

---

### 第 2 步：`/speckit:clarify`（建議執行，可視情況跳過）

| 項目 | 說明 |
|------|------|
| **做什麼** | 對 spec.md 做系統性歧義掃描，一次問一題，最多 5 題 |
| **AI 行為** | 每題提供建議選項，等待人回答後即時回寫 spec.md |
| **產出** | 更新後的 `spec.md`（追加 `## Clarifications` 段落） |
| **人的工作** | 逐題回答；若發現大量問題，考慮退回第 0 步重整業務知識 |

**停頓檢查** ✋：確認 spec.md 的所有澄清已解決，才進第 3 步。

---

### 第 3 步：`/speckit:plan`

| 項目 | 說明 |
|------|------|
| **做什麼** | 產出技術設計文件；執行憲法合規閘門（違規報錯停止） |
| **AI 行為** | Phase 0 研究技術選型；Phase 1 設計資料模型與介面契約 |
| **產出** | `plan.md`、`research.md`、`data-model.md`（視情況）、`quickstart.md`（視情況） |
| **人的工作** | 審閱技術選型是否符合實際環境；確認資料模型 |

**停頓檢查** ✋：確認 plan.md 的技術方向正確，才進第 4 步。

---

### 第 4 步：`/speckit:tasks`

| 項目 | 說明 |
|------|------|
| **做什麼** | 將 plan.md 拆解為依賴排序的可執行任務清單 |
| **AI 行為** | 按 User Story 分 Phase；標記可平行執行的任務（`[P]`） |
| **產出** | `specs/NNN-name/tasks.md` |
| **人的工作** | 審閱任務清單；確認沒有明顯遺漏或錯誤依賴 |

**可選**：執行 `/speckit:analyze` 做跨文件一致性檢查（唯讀，不修改任何檔案）

**停頓檢查** ✋：確認 tasks.md 可執行，才進第 5 步。

---

### 第 5 步：`/speckit:implement`

| 項目 | 說明 |
|------|------|
| **做什麼** | 依 tasks.md 逐 Phase 逐 Task 執行實作；完成的任務標記 `[X]` |
| **AI 行為** | 先檢查 checklists/ 是否全部通過；有未勾選項目會暫停詢問 |
| **產出** | 實際程式碼；tasks.md 中完成項目標記為 `[X]` |
| **人的工作** | 監看執行過程；遇到技術問題提供判斷；手動測試驗收 |

**停頓檢查** ✋：implement 完成後不是直接結束，還有第 6 步。

---

### 第 6 步：回補 Spec（實作後）

implement 完成、git commit 之前，逐一對照 spec.md 確認實際結果：

| 情況 | 處理方式 |
|------|---------|
| 實作行為與 spec 完全吻合 | 無需動作 |
| 發現 spec 描述不完整 | **回補到 spec.md** |
| 技術限制導致行為與 spec 有差異 | 在 spec.md 記錄「已知偏差」並說明原因 |
| 發現新的邊界情況 | 補進 spec.md 的 Edge Cases 段落 |

**為什麼重要**：spec 是後續維護與新功能開發的參考基準。實作與 spec 脫節，日後開發就失去可靠依據。

---

### 第 7 步：Git Commit

```bash
# 或使用 Git 擴展指令
/speckit-git-commit
```

每個模組完成後建立一個 commit，訊息清楚標注 stage 與模組名稱。

---

## 完整循環一覽表

| 步驟 | 指令 / 工作 | 產出 | 停頓檢查 |
|------|------------|------|:--------:|
| 0 | 前置準備（docs/domain/） | summaries/ MD + 映射表 | ✋ 報告通過 |
| 1 | `/speckit:specify` | spec.md、checklists/requirements.md | ✋ 功能邊界確認 |
| 2 | `/speckit:clarify` | 更新 spec.md | ✋ 歧義全部解決 |
| 3 | `/speckit:plan` | plan.md、research.md、data-model.md | ✋ 技術方向確認 |
| 4 | `/speckit:tasks` | tasks.md | ✋ 任務清單確認 |
| — | `/speckit:analyze`（選用） | Console 報告（不寫檔） | — |
| 5 | `/speckit:implement` | 程式碼、tasks.md `[X]` | ✋ 實作完成 |
| 6 | 回補 Spec | 更新 spec.md | ✋ 實作與 spec 對齊 |
| 7 | git commit | Commit 記錄 | — |

接著從步驟 0 開始，進行下一個功能模組。

---

## 哪些指令可以在任意時間點執行

| 指令 | 說明 |
|------|------|
| `/speckit:analyze` | 跨文件一致性分析，唯讀，不修改任何檔案 |
| `/speckit:checklist` | 針對特定領域產生需求品質清單（UX、安全、API 等） |
