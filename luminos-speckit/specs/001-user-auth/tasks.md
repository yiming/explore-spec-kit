# Tasks: 使用者認證系統

**Input**: specs/001-user-auth/plan.md, spec.md, data-model.md, research.md
**Prerequisites**: plan.md ✅ spec.md ✅ data-model.md ✅ research.md ✅

---

## Phase 1: Setup（共用基礎設施）

**Purpose**: 建立 DAL 層 DbContext 與資料庫遷移基礎

- [x] T001 建立 `src/Luminos.DAL/LuminosDbContext.cs`，繼承 `IdentityDbContext<IdentityUser>`，設定建構子
- [x] T002 在 `src/Luminos.Web/appsettings.json` 加入 `ConnectionStrings:Default` 佔位設定
- [x] T003 建立 `src/Luminos.Web/appsettings.Development.json`，填入 SQLite 連線字串與 `SeedAdmin:Email`、`SeedAdmin:Password`

---

## Phase 2: Foundational（阻塞性前置，所有 US 依賴）

**Purpose**: DI 注入、Migration、AuthService — 所有 User Story 均依賴此 Phase 完成

**⚠️ CRITICAL**: 所有 User Story 必須等待此 Phase 完成

- [x] T004 在 `src/Luminos.Web/Program.cs` 注入 `AddDbContext<LuminosDbContext>`（SQLite）與 `AddIdentity<IdentityUser, IdentityRole>` (Lockout: 5 次 / 10 分鐘)
- [x] T005 建立 `src/Luminos.BLL/Services/IAuthService.cs`，定義 `RegisterAsync`、`LoginAsync`、`LogoutAsync`、`SeedAdminAsync` 介面
- [x] T006 建立 `src/Luminos.BLL/Services/AuthService.cs`，實作 IAuthService（注入 UserManager、SignInManager、RoleManager、IConfiguration）
- [x] T007 在 `src/Luminos.BLL/Services/AuthService.cs` 實作 `SeedAdminAsync`：建立 Admin/Consumer Role + admin 帳號（讀 appsettings）
- [x] T008 在 `src/Luminos.Web/Program.cs` 注冊 `IAuthService → AuthService`，並於 `app.Run()` 前呼叫 `SeedAdminAsync()`
- [x] T009 執行 `dotnet ef migrations add Stage1_InitialSchema` 並 `dotnet ef database update`

**Checkpoint**: `dotnet build` 0 errors；SQLite 資料庫建立；Seed Data 存在

---

## Phase 3: User Story 1 — 消費者自行註冊 (Priority: P1) 🎯 MVP

**Goal**: 訪客可在 `/account/register` 建立帳號，自動取得 Consumer Role 並跳轉首頁

**Independent Test**: 訪問 `/account/register`，填入有效 Email + 密碼送出，確認帳號建立並指派 Consumer Role

- [x] T010 [P] [US1] 建立 `src/Luminos.Web/Controllers/AccountController.cs`，加入 `Register GET` action（回傳 View）
- [x] T011 [US1] 在 `AccountController` 加入 `Register POST` action：呼叫 `AuthService.RegisterAsync`，成功後指派 Consumer Role，Redirect 至首頁
- [x] T012 [US1] 建立 `src/Luminos.Web/Views/Account/Register.cshtml`（Tailwind + Daisy UI 表單：Email、Password、ConfirmPassword）

**Checkpoint**: 訪客可完成前台消費者帳號註冊

---

## Phase 4: User Story 2 — 消費者登入與記住我 (Priority: P1)

**Goal**: 消費者可登入前台，支援「記住我」（30 天 cookie），5 次失敗觸發 10 分鐘鎖定

**Independent Test**: 已有帳號的消費者登入成功；5 次錯誤後帳號鎖定並顯示提示

- [x] T013 [P] [US2] 在 `AccountController` 加入 `Login GET` action（回傳 View，附 returnUrl 參數）
- [x] T014 [US2] 在 `AccountController` 加入 `Login POST` action：呼叫 `AuthService.LoginAsync`，處理 IsLockedOut / 失敗 / 成功（支援 RememberMe + returnUrl redirect）
- [x] T015 [US2] 在 `AccountController` 加入 `Logout POST` action：呼叫 `AuthService.LogoutAsync`，Redirect 至首頁 `/`
- [x] T016 [US2] 建立 `src/Luminos.Web/Views/Account/Login.cshtml`（Email、Password、記住我 checkbox，顯示鎖定錯誤訊息）

**Checkpoint**: 消費者完整登入/登出流程可用；鎖定機制正常運作

---

## Phase 5: User Story 3 — 管理員後台登入 (Priority: P2)

**Goal**: Admin 透過獨立後台頁面登入，Consumer 帳號無法訪問後台

**Independent Test**: `admin@luminos.com` 登入後進入 `/admin/dashboard`；Consumer 帳號訪問 `/admin/*` 被重導

- [x] T017 [US3] 建立 `src/Luminos.Web/Areas/Admin/Controllers/AdminControllerBase.cs`，套用 `[Area("Admin")]` 與 `[Authorize(Roles="Admin")]`
- [x] T018 [P] [US3] 建立 `src/Luminos.Web/Views/Admin/Shared/_AdminLayout.cshtml`（簡單後台 Layout，含登出連結）
- [x] T019 [US3] 建立 `src/Luminos.Web/Areas/Admin/Controllers/AuthController.cs`，加入 `Login GET/POST`（後台登入），`Logout POST`
- [x] T020 [US3] 建立 `src/Luminos.Web/Views/Admin/Auth/Login.cshtml`（後台登入表單，使用 `_AdminLayout`）
- [x] T021 [US3] 建立 `src/Luminos.Web/Areas/Admin/Controllers/DashboardController.cs`（繼承 AdminControllerBase），`Index` action 回傳空白 View
- [x] T022 [US3] 建立 `src/Luminos.Web/Views/Admin/Dashboard/Index.cshtml`（只顯示「後台管理中心」標題）
- [x] T023 [US3] 在 `src/Luminos.Web/Program.cs` 設定 Areas 路由（`MapControllerRoute` 加入 admin area 路由）

**Checkpoint**: Admin 登入後台完整流程可用；Consumer 帳號 100% 被攔截

---

## Phase 6: Polish & Cross-Cutting Concerns

- [x] T024 確認 `dotnet build` 全解方案 0 errors、0 warnings（修正所有警告）
- [x] T025 執行 quickstart.md 的完整驗收流程，確認所有 SC 達成
- [x] T026 [P] 確認 `dotnet ef database drop && dotnet ef database update` 後 Seed Data 自動重建（SC-005）

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: 無依賴，立即開始
- **Foundational (Phase 2)**: 依賴 Phase 1 完成 — 阻塞所有 User Story
- **US1 (Phase 3)**: 依賴 Phase 2 完成
- **US2 (Phase 4)**: 依賴 Phase 2 完成（可與 US1 並行）
- **US3 (Phase 5)**: 依賴 Phase 2 完成（可與 US1/US2 並行）
- **Polish (Phase 6)**: 依賴所有 User Story 完成

### Within Each User Story

- GET action → POST action → View（循序）
- T010/T012 在不同檔案，可並行

### Parallel Opportunities

```bash
# Phase 3 + Phase 4 可並行（依賴 Phase 2）：
Task: T010-T012 (US1 Register)
Task: T013-T016 (US2 Login)

# Phase 5 可與上述並行：
Task: T017-T023 (US3 Admin)
```

---

## Implementation Strategy

### MVP First (US1 Only)

1. Phase 1 + 2（Setup + Foundational）
2. Phase 3（US1 消費者註冊）
3. **STOP & VALIDATE**：確認消費者可完成註冊
4. 繼續 Phase 4 → Phase 5

### Suggested MVP

最小可展示版本 = Phase 1 + 2 + 3（T001–T012）。

---

## Notes

- [P] = 不同檔案、無依賴，可並行執行
- [US#] = 對應 spec.md 的 User Story 編號
- 不包含測試任務（spec 未要求 TDD）
- 每個 Phase Checkpoint 後執行 `dotnet build` 確認 0 errors
