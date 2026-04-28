# Spec.Kit 演示路徑 — Luminos 光明數位

本資料夾是以 **Spec.Kit** 工具驅動的完整開發演示。
閱讀前請先確認已讀過 `specs/story.md` 的共同腳本，了解專案背景與技術棧。

## 核心特色

Spec.Kit 是「**規格優先，Claude 驅動**」的工作流程：

- 一次性建立 **CONSTITUTION**（專案憲法），作為全程的北極星
- 每個功能依序經過 **Specify → Clarify → Plan → Tasks → Implement** 六道閘門
- Claude Code 在每個階段都主動提問、產出工件，開發者扮演審閱者與決策者
- `/speckit:analyze` 在任何時間點都可執行，確保跨階段規格一致

## Walkthrough 單元

| 檔案 | 對應階段 | 重點 |
|---|---|---|
| [00-setup.md](walkthru/00-setup.md) | 環境準備 | 方案骨架 + `specify init` |
| [01-stage1-foundation.md](walkthru/01-stage1-foundation.md) | Stage 1：基礎建設 | Constitution + Identity + 前後台登入 |
| [02-stage2-content.md](walkthru/02-stage2-content.md) | Stage 2：內容模組 | 分類 + 文章，MVC SEO 前台 |
| [03-stage3-products.md](walkthru/03-stage3-products.md) | Stage 3：商品模組 | 商品 CRUD + 圖片，前台商品頁 |
| [04-stage4-ecommerce.md](walkthru/04-stage4-ecommerce.md) | Stage 4：電商模組 | Vue CDN 購物車 + 訂單 |
| [05-stage5-finale.md](walkthru/05-stage5-finale.md) | Stage 5：整合收尾 | 首頁 + 搜尋 + 最終驗收 |

## 執行說明

1. 開啟獨立的 Cursor 視窗，載入 `luminos-speckit/` 專案
2. 確保 Claude Code 已連線（`claude` CLI 可用）
3. 按照 walkthru 單元**依序執行**，不要跳過
4. 每個單元結束時都有 `git commit` 指令，務必執行以保留進度

## Spec.Kit 指令速查

```
/speckit:constitution  → 建立專案憲法（僅執行一次）
/speckit:specify       → 從功能描述生成詳細規格
/speckit:clarify       → 列出規格歧義，逐一確認
/speckit:plan          → 提出技術架構方案
/speckit:tasks         → 將計畫拆解為可執行任務
/speckit:implement     → 依任務清單生成程式碼
/speckit:analyze       → 審查產出物的一致性
/speckit:checklist     → 驗收條件逐項確認
```
