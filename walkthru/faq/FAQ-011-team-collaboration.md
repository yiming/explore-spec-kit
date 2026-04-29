# FAQ-011：多人協作下的 Spec.Kit

> 10 篇 FAQ 的視角都是單人開發者。這篇討論當團隊多於一人時，流程哪裡需要補充設計。

---

## Spec.Kit 預設的單人假設

Spec.Kit 的設計預設：

- 一個人提需求、一個人（Claude）寫文件、同一個人審閱確認
- 同一時間只有一個 feature 在進行中
- `/speckit-clarify` 的問題由同一個人回答

這些假設在個人或小型專案下成立。超過 2 人、或多個 feature 並行，就需要補充約定。

---

## 問題一：誰來回答 clarify 的問題？

`/speckit-clarify` 會問最多 5 個歧義問題，這些答案直接影響 spec 邊界。

**問題**：如果開需求的人（業務）和寫 spec 的人（工程師）不同，誰來回答？如果答錯了，後面全錯。

**建議做法**：

```
角色分工明確化：

  PO / 業務方        工程師 / Tech Lead      Claude
  ───────────        ──────────────────      ──────
  提供需求描述   →   執行 /speckit-specify →  生成 spec 草稿
                     把草稿發給 PO 審閱
  回答 clarify  →   把答案帶入對話        →  更新 spec
  問題（≤5 個）
  確認最終 spec  ←  發送 spec.md 給 PO 確認 ←  產出
```

關鍵原則：**clarify 問題的答案必須來自有業務決策權的人**，工程師不應自行猜測業務邊界。

---

## 問題二：Spec.md 的 Git Merge Conflict

spec.md 是純文字 Markdown，多人同時修改會產生 conflict。

**常見場景**：
- 工程師 A 執行 `/speckit-clarify` 更新了 spec.md
- 同時工程師 B 手動補充了 Edge Cases
- 兩人都 push，產生 conflict

**建議做法**：

| 規則 | 說明 |
|------|------|
| spec.md 每次只有一個人操作 | 用 git branch 隔離，PR 合併前不交叉編輯 |
| 以 feature branch 為單位 | 一個 feature 一個 branch，spec 文件跟著 branch 走 |
| clarify 前先 pull | 執行任何 Spec.Kit 指令前，先確認本地是最新版 |
| conflict 以 PO 版本為準 | spec 邊界有爭議時，以業務方決策為優先，技術方不單方面定案 |

---

## 問題三：多個 Feature 並行開發

`.specify/feature.json` 記錄「當前進行中的 feature」，全域只有一個。

**問題**：工程師 A 在做 `003-product`，工程師 B 想開始 `004-ecommerce`，執行 `/speckit-specify` 會覆蓋 feature.json，導致 A 的工作流被干擾。

**解法一（簡單）：序列化**

約定同一時間只有一個 active feature，其他人等待或做 review。適合 2–3 人小團隊。

**解法二（進階）：人工管理 feature.json**

每個開發者在切換 feature 前，手動更新 feature.json 指向自己的功能目錄：

```json
{
  "feature_directory": "specs/003-product"
}
```

切換到另一個 feature 時改成：

```json
{
  "feature_directory": "specs/004-ecommerce"
}
```

feature.json 不進 git（加入 .gitignore），各自本地管理。

**解法三（最乾淨）：每人一個 git worktree**

```bash
git worktree add ../luminos-003 feature/003-product
git worktree add ../luminos-004 feature/004-ecommerce
```

兩個工作目錄完全獨立，feature.json 各自不干擾。

---

## 問題四：誰來審 spec？

Spec.Kit 的流程在 specify → clarify → plan 之間有多個「停頓檢查點」（見 FAQ-006），這些停頓在單人時是自我審閱，多人時需要變成正式 review。

**建議的 review 分工**：

| 文件 | 審閱者 | 關注點 |
|------|--------|--------|
| spec.md | **PO / 業務方** | 功能邊界正確？驗收情境完整？ |
| plan.md | **Tech Lead** | 架構合理？憲法合規？技術風險？ |
| tasks.md | **開發工程師** | 任務可執行？依賴順序正確？有遺漏？ |
| checklists/ | **QA / 任何人** | 規格品質夠高？歧義是否消除？ |

---

## 問題五：憲法由誰維護？

`.specify/memory/constitution.md` 是全局唯一的，理論上只有一份。

**建議**：憲法的修改需要 Tech Lead 或架構委員會審核，不接受單人自行修改後 push。
憲法變更應建立獨立 PR，明確說明：哪條原則改了、為什麼改、影響哪些已有 spec。

---

## 最小可行的團隊約定（2–5 人）

```
1. 每個 feature 一個 git branch，spec 文件跟著 branch 走
2. feature.json 不進 git（各自本地管理）
3. spec.md 由工程師起草，PO 確認邊界，Tech Lead 確認技術方向
4. clarify 問題的答案必須有業務方背書
5. plan.md 完成後建 PR，Tech Lead review 後才能開始 tasks
6. 憲法修改需獨立 PR + 至少一人 review
```

---

## 小結

Spec.Kit 是一套「人機協作」的流程工具，本身不內建多人協作機制。
多人環境下需要補充：

- **角色分工**（誰答 clarify、誰審哪份文件）
- **並行隔離**（feature.json 的管理方式）
- **決策留存**（spec 邊界由業務方確認，不由工程師單邊定案）

這三件事補齊了，Spec.Kit 才能從「個人工作流」升級為「團隊標準流程」。
