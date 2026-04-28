# Research: 使用者認證系統

**Date**: 2026-04-29 | **Feature**: 001-user-auth

## Decision 1：Identity DbContext 繼承方式

**Decision**: `LuminosDbContext : IdentityDbContext<IdentityUser>`（使用內建 IdentityUser，不自訂）

**Rationale**: 本 Stage 不需要額外的使用者欄位（如姓名、電話），內建 IdentityUser 已足夠。
後續若需擴充，可改繼承自 `IdentityUser` 的自訂類別並修改 DbContext 泛型參數。

**Alternatives considered**:
- 自訂 `ApplicationUser : IdentityUser`：增加彈性但 Stage 1 不需要，延後至有明確需求時再重構。

## Decision 2：Identity 服務注冊方式

**Decision**: `AddIdentity<IdentityUser, IdentityRole>` + `AddEntityFrameworkStores<LuminosDbContext>`

**Rationale**: `AddIdentity` 提供完整的 Role 管理（`RoleManager<IdentityRole>`）、
Lockout、Cookie 認證，是前後台雙 Role 系統的正確選擇。
（`AddDefaultIdentity` 不含 RoleManager，不適用。）

**Alternatives considered**:
- `AddDefaultIdentity`：缺少 RoleManager，無法支援 Admin Role，排除。

## Decision 3：後台路由策略

**Decision**: 使用 ASP.NET Core Areas，後台 Controller 放在 `Areas/Admin/Controllers/`，
套用 `[Area("Admin")]` + `[Authorize(Roles="Admin")]`。

**Rationale**: Areas 提供獨立的 View 查找路徑（`Areas/Admin/Views/`），
可使後台 Layout（`_AdminLayout.cshtml`）與前台 `_Layout.cshtml` 完全分離。

**Alternatives considered**:
- 自訂路由前綴（非 Areas）：可行，但喪失 View 隔離優勢，維護成本較高。

## Decision 4：Seed Data 密碼儲存

**Decision**: 密碼從 `appsettings.Development.json` 的 `SeedAdmin:Password` 讀取；
`appsettings.json` 不含密碼（僅設定 key 佔位）；`.gitignore` 確保 Development.json 不 commit。

**Rationale**: Hardcode 密碼是安全反模式，開發環境讀設定檔可在不同開發者間有不同密碼。

**Alternatives considered**:
- 環境變數：更安全，但在 Windows 開發環境設定較繁瑣，留待生產環境再升級。

## Decision 5：Cookie 認證設定

**Decision**: 使用 Identity 內建 Cookie 認證，`IsPersistent = true` 搭配 `ExpireTimeSpan = 30 days`
由 `SignInManager.PasswordSignInAsync` 的 `rememberMe` 參數控制。

**Rationale**: Identity 預設 Cookie 認證已整合 Lockout 與滑動過期，不需要自訂 middleware。

## 所有 NEEDS CLARIFICATION 已解決

無殘留未決項目。
