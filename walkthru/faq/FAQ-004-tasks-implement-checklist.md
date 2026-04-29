# FAQ-004：`/speckit-tasks`、`/speckit-implement`、`/speckit-checklist` 深入說明

> FAQ-002 有整體概述。本篇針對這三個指令，說明「實際產出長什麼樣、如何執行、需要注意什麼」。

---

## `/speckit-tasks` — 任務拆解

### 做什麼

讀取 `plan.md`、`spec.md`、`data-model.md`（如有）、`contracts/`（如有），
將設計文件拆解成**依 User Story 分 Phase 的可執行任務清單**，存入 `tasks.md`。

### 產出：`specs/<NNN>-<feature>/tasks.md`

格式嚴格，每行固定：

```markdown
- [ ] T001 建立 `src/Luminos.DAL/Entities/Category.cs`
- [ ] T002 建立 `src/Luminos.DAL/Entities/Article.cs`
- [ ] T003 [P] 更新 `src/Luminos.DAL/LuminosDbContext.cs`，加入 DbSet<Category>、DbSet<Article>
- [ ] T009 [US1] 實作 CategoryService.GetTreeAsync() 於 `src/Luminos.BLL/Services/CategoryService.cs`
```

格式說明：
- `[ ]`：未完成（implement 後改為 `[x]`）
- `T001`：全局唯一任務 ID（三位數）
- `[P]`：可平行執行（不同檔案、無依賴）
- `[US1]`：對應 spec.md 的 User Story 編號

### 分 Phase 組織

```
Phase 1: Setup（共用基礎設施）
Phase 2: Foundational（阻塞性前置，所有 US 依賴）
Phase 3: User Story 1（P1 功能）
Phase 4: User Story 2（P1 功能）
Phase 5: User Story 3（P2 功能）
Phase N: Polish（整理、驗收）
```

每個 Phase 有 **Checkpoint**，說明此 Phase 完成後應能驗收什麼。

### 執行方式

```
→ 呼叫 /speckit-tasks skill
→ 自動跑 check-prerequisites.ps1 確認 plan.md / spec.md 存在
→ 讀取所有設計文件
→ 產生 tasks.md
```

不需要人工輸入。執行前提：`plan.md` 必須已存在。

---

## `/speckit-implement` — 實作程式碼

### 做什麼

讀取 `tasks.md`，依 Phase 順序逐一執行每個 task，**真正產生程式碼檔案**。
每完成一個 task 就把 `[ ]` 改成 `[x]`，並繼續下一個。

### 產出

實際的程式碼檔案，例如：

```
src/Luminos.DAL/Entities/Category.cs         ← 新建
src/Luminos.DAL/Entities/Article.cs          ← 新建
src/Luminos.BLL/Services/CategoryService.cs  ← 新建
src/Luminos.Web/Controllers/ArticleController.cs ← 新建
src/Luminos.Admin/src/views/CategoryManage.vue   ← 新建
...
```

以及副作用：
- `dotnet ef migrations add ...` → 新增 Migration 檔
- `dotnet ef database update` → 更新 SQLite DB
- `dotnet build` → 驗證 0 errors

### 執行流程（每個 Phase）

```
1. 讀取 tasks.md，找出下一個未完成 task
2. 依 plan.md / data-model.md / contracts/ 決定內容
3. 用 Write / Edit tool 建立或修改檔案
4. 在 tasks.md 把該 task 標為 [x]
5. 繼續下一個 task
6. 每個 Phase 結尾跑 dotnet build，有錯誤先修再繼續
```

### 執行前會先檢查 checklist

implement 啟動時，會掃描 `checklists/` 目錄：
- 全部打勾 → 自動繼續
- 有未打勾項目 → 詢問「是否仍要繼續？」，等待確認

### 常見問題

**Q：任務做到一半失敗可以重跑嗎？**
可以。已打 `[x]` 的任務不會重做，從第一個 `[ ]` 繼續執行。

**Q：implement 會改規格文件嗎？**
不會。只動程式碼檔案和 tasks.md 的完成標記，spec/plan/data-model 保持唯讀。

---

## `/speckit-checklist` — 需求品質驗收

### 做什麼

**重要概念**：這個指令測的是**規格本身寫得好不好**，不是程式碼對不對。

就像程式碼有 unit test，spec.md 也有它的「unit test」：
- ❌ 「確認登入按鈕可以點擊」→ 這是 QA 測試，不是 checklist 的工作
- ✅ 「登入失敗的錯誤訊息格式，是否在規格中有明確定義？」→ 這才是 checklist

### 產出：`specs/<NNN>-<feature>/checklists/<domain>.md`

常見的 domain 類型：

| 檔案名稱 | 焦點 |
|----------|------|
| `requirements.md` | 規格完整性、可測試性（由 `/speckit-specify` 自動生成） |
| `security.md` | 安全需求是否明確、可量測 |
| `api.md` | API 契約是否完整、錯誤格式是否定義 |
| `ux.md` | UI 互動需求是否具體、一致 |

每個項目有 `[CHK001]` 格式的 ID 和品質維度標記：

```markdown
- [ ] CHK001 - 「5 次錯誤後鎖定」的計數範圍是否明確（跨 session 或單 session）？[Clarity, Spec §FR-003]
- [ ] CHK002 - 鎖定解除後的登入流程是否在規格中定義？[Completeness, Gap]
- [ ] CHK003 - Slug 重複時的錯誤訊息格式是否有規格？[Coverage, Spec §FR-004]
```

品質維度標記：`[Completeness]`、`[Clarity]`、`[Consistency]`、`[Measurability]`、`[Gap]`

### 勾選的工作要人做

**AI 產生所有項目，但勾選是人的工作**。

這是人在整個 Spec.Kit 流程中最重要的介入點之一——逐項審閱規格，
確認每個驗收條件真的寫清楚了，才能打勾。

有未勾選項目時，`/speckit-implement` 啟動前會提醒並詢問是否繼續。

---

## 三個指令的關係

```
spec.md + plan.md + data-model.md
        ↓
  /speckit-tasks
        ↓
     tasks.md        checklists/*.md（人工逐項勾選）
        ↓                  ↓
  /speckit-implement（先檢查 checklist，再逐 task 實作）
        ↓
   程式碼檔案（tasks.md 所有項目變成 [x]）
        ↓
  /speckit-checklist（任何時間點都可執行，產生新的品質清單）
```

---

## 本專案的實際路徑

以 Stage 1（user-auth）為例：

| 指令 | 產出路徑 |
|------|---------|
| `/speckit-tasks` | `specs/001-user-auth/tasks.md` |
| `/speckit-implement` | `src/Luminos.BLL/Services/AuthService.cs` 等 25 個檔案 |
| `/speckit-checklist` | `specs/001-user-auth/checklists/auth.md`（24 個安全需求品質項目） |
