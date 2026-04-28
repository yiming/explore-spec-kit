# Spec.Kit 自動執行指南（Auto Mode）

這份文件告訴 Claude Code 如何在「自動執行模式」下跑完 Spec.Kit 演示。
你同時扮演**開發者**（發指令、回答問題）與**記錄者**（寫 notes）兩個角色。

---

## 使用方式

在 Cursor 的 Claude Code 對話框輸入：

```
請照 Stage 1 自動執行 Spec.Kit walkthru
```

或一次跑多個 Stage：

```
請從 Stage 0 開始，依序自動執行 Spec.Kit 全部 walkthru
```

---

## 執行前必讀

**工作目錄**：`spec-kit/luminos-speckit/`（在本 repo 內，由 Stage 0 的 `mkdir` 建立）  
**參考劇本**：`spec-kit/walkthru/{N}-*.md`（與 `luminos-speckit/` 同層）  
**筆記位置**：`spec-kit/walkthru/notes/{N}-*-notes.md`

---

## 路徑安全規則

> **所有 shell 指令一律使用相對路徑。**  
> 嚴禁對 `spec-kit/` 以外的路徑執行建立、修改或刪除操作。

- `walkthru/*.md`、`AUTORUN.md`、`README.md` 在執行期間為**唯讀**，不得修改。
- 唯一合法的寫入區：`luminos-speckit/`（專案程式碼）與 `walkthru/notes/`（筆記）。
- 此規則由 `.claude/hooks/check-paths.py` 在機制層強制執行。

---

## 角色定義

### 角色 A：開發者（你主動扮演）

- 發出所有 shell 指令（dotnet, git, specify）
- 當 `/speckit:specify` 等指令詢問問題時，**根據 walkthru「開發者回答」欄位作答**
- 若 Claude Code 的實際問題與 walkthru 描述不同，以最接近的答案回應，並在 notes 標注差異
- 做出所有技術決策（安裝套件、決定路徑等）

### 角色 B：記錄者（每個步驟後執行）

- 每完成一個主要步驟（每個 N-X 小節），更新 notes 文件
- 記錄「walkthru 預期 vs 實際發生」的差異
- 記錄 Claude Code 實際問了哪些問題、實際產出了哪些程式碼（摘要）
- **不美化**：若有問題、繞路、失敗，都要寫下來

---

## 執行協議

### 每個 Stage 的執行流程

```
1. 讀取 walkthru/{stage}.md
2. 依序執行每個 {N}-{X} 小節
3. 在對應的 notes 文件中即時記錄
4. Stage 結尾的 git commit 執行前，確認 AC 清單
5. 完成後在 notes 文件寫下「完成時間」與「總結」
```

### 回答 Claude Code 問題的原則

當 `/speckit:specify`、`/speckit:clarify` 等指令提問時：

1. **先查 walkthru** — 找到對應的「開發者回答」欄位，使用那些答案
2. **若問題不同** — 以 walkthru 答案的**精神**作答，記錄差異
3. **若出現 walkthru 沒有的新問題** — 做出合理的技術決策，在 notes 中標注 `[walkthru 未預期]`

### 實作程式碼的原則

`/speckit:implement` 產出的程式碼可能與 walkthru 的「關鍵片段」不完全相同：

- 差異是正常的——walkthru 只展示重點，實際會更完整
- 若架構差異較大，在 notes 中標注並說明
- 程式碼本身以**可執行、符合規格**為準，不需要強制對齊 walkthru 的片段

---

## 模擬審閱協議（Spec.Kit 特有）

Spec.Kit 的 `/speckit:clarify` 是主要的「雙向確認」點。

**執行 `/speckit:clarify` 時**：
1. 讓 Claude Code 列出所有歧義點
2. 對照 walkthru 中「開發者確認」欄位，逐一回應
3. 若 Claude 列出的歧義比 walkthru 多，代表 Claude 比較謹慎——做出合理決定並記錄
4. 若比 walkthru 少，代表 Claude 較自信——在 notes 標注哪些歧義被跳過了

---

## 筆記格式（每個 Stage 的 notes 文件）

詳見 `walkthru/notes/{N}-*-notes.md` 模板。  
記錄的核心是：**計畫（walkthru）vs 實際（執行）的差異**。

---

## 遇到問題時

| 情況 | 處理方式 |
|---|---|
| 指令失敗（build error 等）| 修復後繼續，在 notes 記錄錯誤與修復方式 |
| Claude 問了完全不同的問題 | 以 walkthru 精神作答，在 notes 標注 `[問題偏差]` |
| Claude 拒絕執行某個任務 | 調整提示，在 notes 記錄 `[需要調整提示]` |
| 無法繼續執行 | 停下來說明卡在哪裡，附上當前狀態 |

---

## 完成標準

每個 Stage 完成的判斷：

- [ ] `walkthru/{N}-*.md` 的所有步驟均已執行
- [ ] git commit 已建立（使用 walkthru 建議的 commit message）
- [ ] `walkthru/notes/{N}-*-notes.md` 已更新（不可為空）
- [ ] 沒有未處理的 `dotnet build` 錯誤
