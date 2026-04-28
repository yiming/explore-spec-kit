# Implementation Plan: 使用者認證系統

**Branch**: `001-user-auth` | **Date**: 2026-04-29 | **Spec**: [spec.md](spec.md)
**Input**: Feature specification from `specs/001-user-auth/spec.md`

## Summary

為 Luminos 光明數位建立前後台雙軌認證系統。前台消費者自行在 `/account/register` 註冊，
取得 Consumer Role，並可使用「記住我」（30 天 cookie）登入。後台管理員透過獨立的
`/admin/login`（使用 `_AdminLayout.cshtml`）登入，受 `[Authorize(Roles="Admin")]` 保護。
Seed Data 在應用程式啟動時自動建立，密碼從 `appsettings.Development.json` 讀取。
資料庫以 EF Core Migration（`Stage1_InitialSchema`）初始化，支援一鍵重建。

## Technical Context

**Language/Version**: C# / .NET 10
**Primary Dependencies**: ASP.NET Core 10 MVC、ASP.NET Identity、EF Core 10 + SQLite
**Storage**: SQLite（`data/luminos.db`，路徑由 appsettings 設定）
**Testing**: 不在本 Stage 範圍（手動驗收為主）
**Target Platform**: Windows / Linux Server（開發環境 IIS Express / Kestrel）
**Project Type**: 三層式 Web Application（DAL / BLL / Web MVC）
**Performance Goals**: Admin 登入流程 < 5 秒（SC-003）；消費者註冊流程 < 2 分鐘（SC-001）
**Constraints**: 5 次失敗鎖定 10 分鐘；30 天 remember-me cookie；Admin 不具 Consumer 權限
**Scale/Scope**: Demo 規模，單一開發者環境

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| 原則 | 狀態 | 驗證說明 |
|---|---|---|
| I. SSR 優先 | ✅ Pass | Login / Register / Admin Login 均為 MVC SSR 頁面，無 SPA |
| II. 分層嚴謹 | ✅ Pass | AuthService 在 BLL 層；Controller 透過 IAuthService 介面存取，不碰 DbContext |
| III. 安全邊界 | ✅ Pass | `AdminControllerBase` 套用 `[Authorize(Roles="Admin")]`；Consumer 無法繞過 |
| IV. 單一 Identity | ✅ Pass | Consumer / Admin 共用 AspNetUsers，以 Role 區隔，Admin 不具 Consumer Role |
| V. 可重建性 | ✅ Pass | `SeedAdminAsync()` 於啟動時呼叫；Migration 名稱：`Stage1_InitialSchema` |

**Gate Result: PASS — 進入 Phase 0**

## Project Structure

### Documentation (this feature)

```text
specs/001-user-auth/
├── plan.md          ← 本檔案
├── research.md      ← Phase 0 產出
├── data-model.md    ← Phase 1 產出
├── quickstart.md    ← Phase 1 產出
└── tasks.md         ← Phase 2 產出（/speckit-tasks）
```

### Source Code

```text
src/
├── Luminos.DAL/
│   └── LuminosDbContext.cs          ← IdentityDbContext<IdentityUser>
│
├── Luminos.BLL/
│   └── Services/
│       ├── IAuthService.cs
│       └── AuthService.cs           ← Register / Login / SeedAdmin
│
└── Luminos.Web/
    ├── Program.cs                   ← DI 注入 + SeedAdmin 呼叫
    ├── appsettings.Development.json ← SeedAdmin:Password
    ├── Controllers/
    │   ├── AccountController.cs     ← Register / Login / Logout（前台）
    │   └── Admin/
    │       ├── AdminControllerBase.cs  ← [Authorize(Roles="Admin")] 基底
    │       ├── AuthController.cs       ← Admin Login / Logout
    │       └── DashboardController.cs  ← 空白首頁
    └── Views/
        ├── Account/
        │   ├── Register.cshtml
        │   └── Login.cshtml
        └── Admin/
            ├── Shared/
            │   └── _AdminLayout.cshtml
            └── Auth/
                └── Login.cshtml
```

**Structure Decision**: 三層分離（DAL/BLL/Web），Web 層以 Areas 區隔前後台。
Admin 路由掛在 `[Area("Admin")]`，前台路由維持預設慣例。

## Complexity Tracking

> 無 Constitution 違規，此欄位空白。
