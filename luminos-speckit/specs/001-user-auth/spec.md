# Feature Specification: 使用者認證系統

**Feature Branch**: `001-user-auth`
**Created**: 2026-04-29
**Status**: Draft
**Input**: 整合 ASP.NET Identity，提供消費者自行註冊、登入、登出；管理員由 Seeder 預設，後台登入後以 Role 限制存取。

## User Scenarios & Testing

### User Story 1 - 消費者自行註冊 (Priority: P1)

訪客可在前台自行建立帳號，完成後自動取得 Consumer 身份並登入。

**Why this priority**: 消費者帳號是所有電商功能（下單、查詢訂單）的前提，無此功能則前台完全無法進入會員流程。

**Independent Test**: 訪客訪問 `/account/register`，填入 Email 與符合規則的密碼並送出，系統建立帳號並指派 Consumer Role，自動跳轉至前台首頁。

**Acceptance Scenarios**:

1. **Given** 訪客在 `/account/register`，**When** 填入有效 Email + 符合密碼規則的密碼並送出，**Then** 帳號建立，自動指派 Consumer Role，跳轉至前台首頁
2. **Given** 訪客在 `/account/register`，**When** 填入已存在的 Email，**Then** 顯示「Email 已被使用」錯誤，帳號不建立
3. **Given** 訪客在 `/account/register`，**When** 密碼不符合規則（過短、無特殊字元），**Then** 顯示對應錯誤訊息

---

### User Story 2 - 消費者登入與記住我 (Priority: P1)

消費者可使用 Email / 密碼登入前台，並可選擇長期保持登入狀態。

**Why this priority**: 登入是所有已驗證功能的入口，與 US1 同等重要。

**Independent Test**: 已註冊消費者訪問 `/account/login`，輸入正確帳密並勾選「記住我」，成功登入後 cookie 有效期為 30 天。

**Acceptance Scenarios**:

1. **Given** 消費者在 `/account/login`，**When** 輸入正確 Email + 密碼，**Then** 登入成功，跳轉至原請求頁（或首頁）
2. **Given** 消費者勾選「記住我」，**When** 登入成功，**Then** 驗證 cookie 有效期 30 天
3. **Given** 消費者連續 5 次輸入錯誤密碼，**Then** 帳號鎖定 10 分鐘，顯示鎖定提示訊息

---

### User Story 3 - 管理員後台登入 (Priority: P2)

系統預設管理員帳號，管理員可透過獨立後台登入頁存取後台功能。

**Why this priority**: 後台管理功能依賴管理員認證，但不影響前台消費者流程，故優先級次於 P1。

**Independent Test**: 使用 `admin@luminos.com` 在 `/admin/login` 登入，成功後跳轉至 `/admin/dashboard`；Consumer 帳號嘗試訪問 `/admin/dashboard` 被重導至 `/admin/login`。

**Acceptance Scenarios**:

1. **Given** 管理員在 `/admin/login`，**When** 輸入正確帳密，**Then** 跳轉至 `/admin/dashboard`
2. **Given** 無 Admin Role 的帳號直接訪問 `/admin/dashboard`，**Then** 被重導至 `/admin/login`
3. **Given** 應用程式啟動且資料庫無 Admin Role，**Then** 自動建立 Admin Role、Consumer Role 與 admin 帳號

---

### Edge Cases

- 消費者登出後應跳轉至前台首頁 `/`
- Seed Data 的 Admin 密碼從 `appsettings.Development.json` 的 `SeedAdmin:Password` 讀取，不 hardcode
- Admin 帳號不具備 Consumer Role，兩者明確分離
- 執行 `dotnet ef database drop && dotnet ef database update` 後，Seed Data 自動重建

## Requirements

### Functional Requirements

- **FR-001**: 訪客 MUST 能在 `/account/register` 自行建立帳號，帳號建立後自動指派 Consumer Role
- **FR-002**: 消費者 MUST 能在 `/account/login` 使用 Email + 密碼登入，並可選擇「記住我」（30 天 cookie）
- **FR-003**: 連續 5 次登入失敗 MUST 觸發帳號鎖定（10 分鐘），並顯示提示訊息
- **FR-004**: 管理員 MUST 能在獨立的 `/admin/login` 頁面登入後台；此頁面 MUST 使用獨立的後台 Layout（`_AdminLayout.cshtml`），與前台視覺完全分離
- **FR-005**: 所有 `/admin/*` 路由 MUST 限制為 Admin Role，其他帳號訪問 MUST 被重導至 `/admin/login`
- **FR-006**: 應用程式啟動時 MUST 自動檢查並建立 Admin Role、Consumer Role 與 admin 帳號（若不存在）
- **FR-007**: 消費者登出後 MUST 跳轉至前台首頁 `/`
- **FR-008**: Seed 管理員密碼 MUST 從設定檔讀取，不得 hardcode

### Key Entities

- **IdentityUser**: 前後台共用帳號（Email, PasswordHash, LockoutEnd 等 Identity 內建欄位）
- **IdentityRole**: Consumer / Admin 兩種角色
- **IdentityUserRole**: 帳號與角色的關聯

## Success Criteria

### Measurable Outcomes

- **SC-001**: 訪客可在 2 分鐘內完成帳號註冊並取得 Consumer 身份
- **SC-002**: 5 次錯誤登入後帳號自動鎖定，並向使用者顯示明確的鎖定時間提示
- **SC-003**: 管理員登入後台的整個流程（輸入帳密 → 進入 dashboard）在 5 秒內完成
- **SC-004**: 無 Admin Role 的帳號 100% 無法繞過後台保護（任何 `/admin/*` 路由均被攔截）
- **SC-005**: 資料庫重建後 Seed Data 自動恢復，無需手動介入

## Clarifications

### Session 2026-04-29

- Q: `/admin/login` 使用哪個 Layout？ → A: 獨立後台 Layout（`_AdminLayout.cshtml`），與前台完全分離
- Q: `/admin/dashboard` 初版內容為何？ → A: 空白頁（只有標題），後續 Stage 填充

## Assumptions

- 本次不實作「忘記密碼」（Email 寄送）功能
- 本次不實作第三方 OAuth 登入（Google、GitHub）
- 消費者個人資料編輯（修改密碼、姓名）不在本 Stage 範圍內
- 後台 Dashboard（`/admin/dashboard`）初版為空白頁，只顯示「後台管理中心」標題，後續 Stage 填充真實內容
- Identity 密碼規則使用 ASP.NET Identity 預設值（至少 6 字元，含大小寫與數字）
