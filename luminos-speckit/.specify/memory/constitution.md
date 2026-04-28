<!-- SYNC IMPACT REPORT
Version change: (new) → 1.0.0
Added sections: Core Principles (5), Technology Stack, Exclusion Scope, Governance
Removed sections: N/A (initial ratification)
Templates checked:
  ✅ .specify/templates/plan-template.md — Constitution Check gate retained
  ✅ .specify/templates/spec-template.md — FR/SC structure aligned
  ✅ .specify/templates/tasks-template.md — phase structure compatible
Deferred TODOs: none
-->

# Luminos 光明數位 Constitution

## Core Principles

### I. SSR 優先（SEO Non-Negotiable）

前台所有頁面 MUST 以 ASP.NET Core MVC Server-Side Rendering 輸出；
禁止將前台頁面改為純 SPA（Vue/React）渲染。
電商互動元件（購物車、結帳）以 Vue 3 CDN 嵌入 MVC View，不取代 SSR。

**Rationale**: 企業官網與商品頁面的搜尋引擎可見度直接影響業務，任何破壞 SEO 的架構決策都不被允許。

### II. 分層嚴謹（Strict Layering）

Controller MUST NOT 直接依賴 DbContext 或執行資料庫查詢；
所有業務邏輯 MUST 封裝於 BLL Service 層；
DAL 層只包含 Entity、DbContext、Migration，不含業務判斷。

**Rationale**: 維持三層分離確保可測試性與可維護性；違反此原則會導致 Controller 肥大化。

### III. 安全邊界（Authorization Boundary）

後台所有 Controller Action MUST 套用 `[Authorize(Roles = "Admin")]`；
Consumer Role 帳號 MUST NOT 能存取任何 `/admin/*` 路由；
庫存扣減操作 MUST 在 BLL Transaction 中完成，禁止在 Controller 直接修改庫存。

**Rationale**: Admin 與 Consumer 的存取邊界是系統安全的核心防線，不允許任何邊緣案例繞過。

### IV. 單一 Identity（Unified Identity）

前後台 MUST 共用同一個 AspNetUsers 資料表；
Consumer 與 Admin MUST 以 ASP.NET Identity Role 區隔，而非獨立帳號系統；
Admin 帳號 MUST NOT 同時具備 Consumer Role 功能。

**Rationale**: 兩套帳號系統會造成維護成本倍增與資料不一致風險。

### V. 可重建性（Resettability）

執行 `dotnet ef database drop && dotnet ef database update` MUST 能從零重建完整資料庫結構；
Seed Data（Admin 帳號、角色）MUST 在應用程式啟動時自動重建；
Migration 命名 MUST 遵循 `Stage{n}_{Description}` 格式（例：Stage1_InitialSchema）。

**Rationale**: 開發環境可重建性確保每個開發者都能快速建立一致的測試環境。

## Technology Stack

| 層 | 技術 | 說明 |
|----|------|------|
| DAL | EFCore 10 + SQLite | Entity 定義、DbContext、Migration |
| BLL | ASP.NET Core 10 Service | 業務邏輯、DTO、Repository Pattern |
| Web 前台 | MVC + Vue 3 CDN | SSR 頁面；電商互動嵌入 Vue 3 CDN |
| Web 後台 | Vue 3 CLI + Element Plus | SPA，掛載於 `/admin` |
| 樣式（前台）| Tailwind CSS + Daisy UI | |
| 認證 | ASP.NET Identity | Consumer / Admin Role 區隔 |

## Exclusion Scope

本 Demo 明確**不實作**以下功能：

- 第三方金流整合（綠界、藍新等）
- 多語言（i18n / l10n）
- 行動 App / PWA
- 忘記密碼（Email 寄送）
- 第三方 OAuth 登入

## Governance

本 Constitution 是 Luminos 專案所有技術決策的最高準則。

**修訂程序**：任何原則修訂須在 notes 文件中記錄修訂原因、影響範圍，並更新版本號。

**版本政策**：
- MAJOR：原則移除或不相容的重新定義
- MINOR：新增原則或章節
- PATCH：措辭修正、說明補充

**合規審查**：每個 Stage 完成前，執行 `/speckit-checklist` 確認所有 AC 符合本 Constitution 規範。

**Version**: 1.0.0 | **Ratified**: 2026-04-29 | **Last Amended**: 2026-04-29
