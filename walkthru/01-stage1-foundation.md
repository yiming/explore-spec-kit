# 01 — Stage 1：基礎建設

> **目標**：建立 CONSTITUTION、完成 Identity 認證系統、前後台登入/登出，並以 EFCore Migration 初始化資料庫結構。  
> **預計時間**：2–3 小時  
> **完成訊號**：瀏覽器可完成前台消費者註冊/登入、後台管理員登入，並以 Role 區隔

---

## 1-A　建立專案憲法

### 執行指令

```
/speckit:constitution
```

### Claude Code 的引導問題

Claude Code 會逐一詢問以下面向：

```
請告訴我這個專案的：
1. 核心目標（使用者是誰？要解決什麼問題？）
2. 主要技術限制或偏好
3. 品質標準（效能、安全性、SEO 等）
4. 明確不做的事（排除範圍）
5. 任何不可妥協的設計原則
```

### 開發者回答

```
1. 目標：Luminos 光明數位的企業官網 + 線上商店。
   前台消費者可瀏覽文章、商品，並完成購物流程。
   後台管理員可管理內容、商品、訂單。

2. 技術：ASP.NET Core 10, EFCore + SQLite, ASP.NET Identity,
   前台 MVC + Vue 3 CDN, 後台 Vue 3 CLI + Element Plus,
   Tailwind CSS + Daisy UI（前台樣式）

3. 品質：前台 SSR 必須保持 SEO。庫存扣減需 Transaction 保護。
   管理 API 均需 [Authorize(Roles="Admin")]。

4. 不做：付款金流整合（本次 Demo）、多語言、行動 App。

5. 原則：Controller 不直接碰 DbContext；BLL 封裝所有業務邏輯。
```

### 產出：`specs/CONSTITUTION.md`

```markdown
# Luminos 光明數位 — Project Constitution

## 核心目標
為 Luminos 光明數位建立企業官網（內容發布）與線上商店（電商），
兩者共用一套後台管理介面，前後台以 ASP.NET Identity Role 區隔。

## 技術原則
| 層 | 技術 | 說明 |
|----|------|------|
| DAL | EFCore 10 + SQLite | Entity 定義、DbContext、Migration |
| BLL | ASP.NET Core 服務 | 業務邏輯、DTO、Repository |
| Web - 前台 | MVC + Vue 3 CDN | SSR 頁面；電商互動嵌入 Vue CDN |
| Web - 後台 | Vue 3 CLI + Element Plus | SPA，掛載於 /admin |
| 樣式（前台）| Tailwind + Daisy UI | |

## 設計原則（不可妥協）
1. **SEO 優先**：前台所有頁面以 MVC SSR 渲染，不使用純 SPA
2. **分層嚴謹**：Controller 不直接使用 DbContext，一律透過 BLL Service
3. **安全邊界**：後台 API 一律 `[Authorize(Roles = "Admin")]`；
   庫存扣減在 BLL Transaction 中完成
4. **單一 Identity**：Consumer / Admin 共用 AspNetUsers，以 Role 區隔

## 排除範圍
- 第三方金流整合
- 多語言（i18n）
- 行動 App / PWA

## 驗收標準（全局）
- 每個 Stage 完成後，所有相關功能可在開發環境正常運作
- `dotnet ef database drop && dotnet ef database update` 可從零重建
- 所有管理 API 在未授權狀態下回傳 401
```

---

## 1-B　指定功能規格：使用者認證系統

### 執行指令

```
/speckit:specify

功能名稱：使用者認證系統
說明：整合 ASP.NET Identity，提供消費者自行註冊、登入、登出；
     管理員由 Seeder 預設，後台登入後以 Role 限制存取。
```

### Claude Code 提問（摘要）

```
為了產生完整規格，我需要確認幾件事：

Q1：消費者可以自行在前台註冊帳號，還是需要管理員建立？
Q2：Admin 帳號的初始資料如何建立（Seed Data）？
Q3：登入失敗的鎖定策略為何（幾次失敗鎖定幾分鐘）？
Q4：後台的入口路由是 /admin 還是 /backend？
Q5：前台登入頁需要支援「記住我」功能嗎？
```

### 開發者回答

```
A1：消費者可自行在前台 /account/register 註冊。
A2：Seed Data：admin@luminos.com / Admin@1234，啟動時若無 Admin Role 則自動建立。
A3：5 次失敗鎖定 10 分鐘（使用 Identity 預設 Lockout 設定）。
A4：後台入口路由：/admin。
A5：支援「記住我」，cookie 有效期 30 天。
```

### 產出：`specs/features/01-auth.md`

```markdown
# 使用者認證系統規格

## 功能範圍
- 消費者前台：註冊、登入、登出
- 管理員後台：登入（不開放自行註冊）
- 以 ASP.NET Identity Role 區隔：Consumer / Admin

## 使用情境（User Stories）

### UC-1：消費者自行註冊
**Given** 訪客在 /account/register
**When** 填入 Email + Password（符合 Identity 密碼規則）並送出
**Then** 帳號建立，自動指派 Consumer Role，跳轉至前台首頁

### UC-2：消費者登入
**Given** 消費者在 /account/login
**When** 輸入正確 Email + Password
**Then** 登入成功，跳轉至原請求頁（或首頁）；可選「記住我」（30 天）

### UC-3：消費者登入失敗鎖定
**Given** 消費者連續 5 次輸入錯誤密碼
**Then** 帳號鎖定 10 分鐘，顯示提示訊息

### UC-4：管理員登入後台
**Given** 管理員在 /admin/login
**When** 輸入 admin@luminos.com 的正確密碼
**Then** 跳轉至後台首頁 /admin/dashboard

### UC-5：Seed Data 自動建立
**Given** 應用程式啟動
**When** 資料庫中不存在 Admin Role 或 admin@luminos.com 帳號
**Then** 自動建立 Admin Role + Consumer Role + admin 帳號

## 排除範圍
- 忘記密碼（Email 寄送）
- 第三方 OAuth（Google、GitHub）
- 消費者個人資料編輯

## 驗收條件（Acceptance Criteria）
- [ ] 消費者可在 /account/register 完成註冊，並自動擁有 Consumer Role
- [ ] 消費者登入後，/account/profile 顯示歡迎訊息（含 Email）
- [ ] 5 次錯誤登入後，帳號鎖定並顯示提示
- [ ] admin@luminos.com 可在 /admin/login 登入並進入 /admin/dashboard
- [ ] 無 Admin Role 的帳號直接訪問 /admin/dashboard 被重導至 /admin/login
- [ ] `dotnet ef database drop && dotnet ef database update` 後，Seed Data 自動重建
```

---

## 1-C　釐清歧義

### 執行指令

```
/speckit:clarify
```

### Claude Code 釐清清單

```
根據 specs/features/01-auth.md，我找到以下需要確認的地方：

[C1] 後台的「登入入口」是獨立的 MVC 頁面（/admin/login）
     還是共用前台的 /account/login？
     → 建議：獨立頁面，避免前後台 URL 混用。

[C2] 消費者登出後，應跳轉至「前台首頁」還是「登入頁」？

[C3] Admin Role 的帳號是否可以同時在前台購物（具備 Consumer 功能）？
     → 建議：Admin 帳號不具 Consumer 功能，兩個 Role 明確分離。

[C4] Seed Data 的密碼「Admin@1234」是 hardcode 還是讀取 appsettings？
     → 建議：讀取 appsettings（開發環境）。

[C5] 後台 /admin/dashboard 的初版內容為何（空白頁、統計卡片？）
```

### 開發者確認

```
C1：獨立登入頁 /admin/login，有自己的 Layout（後台 Layout）。
C2：消費者登出後跳轉至前台首頁 /。
C3：Admin 帳號不具 Consumer 功能，兩個 Role 明確分離。
C4：Seed 密碼讀取 appsettings.Development.json 的 SeedAdmin:Password。
C5：後台 dashboard 先做空白頁（只有標題），後續 Stage 再填充。
```

---

## 1-D　技術規劃

### 執行指令

```
/speckit:plan
```

### Claude Code 提出架構方案

```
## 技術架構規劃：使用者認證系統

### DAL 層
- 新增 Entity：（使用 ASP.NET Identity 內建 Entity，不另建 User Entity）
- DbContext：LuminosDbContext : IdentityDbContext<IdentityUser>
- Migration：Stage1_InitialSchema

### BLL 層
- AuthService：包裝 UserManager / SignInManager
  - RegisterAsync(email, password) → ServiceResult
  - LoginAsync(email, password, rememberMe) → ServiceResult
  - SeedAdminAsync() → void（啟動時呼叫）

### Web 層 — 前台 MVC
- AccountController：Register / Login / Logout actions
- Views：Register.cshtml / Login.cshtml（Tailwind + Daisy UI 樣式）

### Web 層 — 後台 MVC
- Admin/AuthController：Login / Logout
- Views：Admin/Auth/Login.cshtml（後台 Layout）
- AdminController（Base）：[Authorize(Roles = "Admin")]

### Program.cs
- 注入 Identity + EFCore
- 呼叫 AuthService.SeedAdminAsync() 於 app.Run() 之前

### 資料庫
- Migration：Stage1_InitialSchema（建立所有 Identity 表）
```

---

## 1-E　拆解任務

### 執行指令

```
/speckit:tasks
```

### Claude Code 產出任務清單（存入 `specs/features/01-auth-tasks.md`）

```markdown
# 任務清單：01-auth

## 任務列表

- [ ] T01：建立 LuminosDbContext（繼承 IdentityDbContext），設定 SQLite 連線字串
- [ ] T02：建立 Stage1_InitialSchema Migration 並 update database
- [ ] T03：在 Program.cs 注入 Identity 服務（含 Lockout 設定：5次/10分鐘）
- [ ] T04：建立 AuthService（RegisterAsync / LoginAsync / SeedAdminAsync）
- [ ] T05：在 BLL 注入 AuthService，Program.cs 啟動時呼叫 SeedAdminAsync
- [ ] T06：建立前台 AccountController（Register / Login / Logout）
- [ ] T07：建立前台 Register.cshtml（Tailwind + Daisy UI 表單）
- [ ] T08：建立前台 Login.cshtml（含「記住我」checkbox）
- [ ] T09：建立後台 _AdminLayout.cshtml（簡單 sidebar，有登出連結）
- [ ] T10：建立後台 Admin/AuthController（Login / Logout）
- [ ] T11：建立後台 Admin/Auth/Login.cshtml
- [ ] T12：建立後台 Admin/DashboardController（空白首頁）
- [ ] T13：建立 AdminControllerBase（套用 [Authorize(Roles = "Admin")]）

## 相依順序
T01 → T02 → T03 → T04 → T05 → T06~T08（並行）→ T09 → T10~T11（並行）→ T12 → T13
```

---

## 1-F　實作

### 執行指令

```
/speckit:implement
```

Claude Code 會依序實作每個任務，完成一個後標記並繼續下一個。以下展示關鍵任務的實作摘要。

---

### T01：LuminosDbContext

Claude Code 在 `src/Luminos.DAL/` 產出：

```csharp
// src/Luminos.DAL/LuminosDbContext.cs
public class LuminosDbContext : IdentityDbContext<IdentityUser>
{
    public LuminosDbContext(DbContextOptions<LuminosDbContext> options) : base(options) { }

    // Stage 2+ 將陸續加入 DbSet
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
    }
}
```

---

### T03：Program.cs Identity 設定

```csharp
// src/Luminos.Web/Program.cs（摘要）
builder.Services.AddDbContext<LuminosDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
    options.Lockout.AllowedForNewUsers = true;
})
.AddEntityFrameworkStores<LuminosDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddScoped<IAuthService, AuthService>();
```

---

### T04：AuthService.SeedAdminAsync

```csharp
// src/Luminos.BLL/Services/AuthService.cs（摘要）
public async Task SeedAdminAsync()
{
    if (!await _roleManager.RoleExistsAsync("Admin"))
        await _roleManager.CreateAsync(new IdentityRole("Admin"));
    if (!await _roleManager.RoleExistsAsync("Consumer"))
        await _roleManager.CreateAsync(new IdentityRole("Consumer"));

    var adminEmail = _config["SeedAdmin:Email"] ?? "admin@luminos.com";
    var adminPwd   = _config["SeedAdmin:Password"] ?? "Admin@1234";

    if (await _userManager.FindByEmailAsync(adminEmail) == null)
    {
        var admin = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
        await _userManager.CreateAsync(admin, adminPwd);
        await _userManager.AddToRoleAsync(admin, "Admin");
    }
}
```

---

### T13：AdminControllerBase

```csharp
// src/Luminos.Web/Controllers/Admin/AdminControllerBase.cs
[Area("Admin")]
[Authorize(Roles = "Admin")]
public abstract class AdminControllerBase : Controller { }
```

---

## 1-G　驗收確認

### 執行指令

```
/speckit:checklist
```

### Claude Code 對照驗收條件逐項確認

```
根據 specs/features/01-auth.md 的 Acceptance Criteria：

✅ 消費者可在 /account/register 完成註冊，並自動擁有 Consumer Role
   → AccountController.Register POST 呼叫 AuthService.RegisterAsync，指派 Consumer Role

✅ 消費者登入後，/account/profile 顯示歡迎訊息（含 Email）
   → ProfileController.Index 使用 User.Identity.Name 取得 Email

✅ 5 次錯誤登入後，帳號鎖定並顯示提示
   → Identity Lockout 設定：MaxFailedAccessAttempts=5, DefaultLockoutTimeSpan=10min
   → Login Action 偵測 SignInResult.IsLockedOut，返回 "帳號已鎖定" 訊息

✅ admin@luminos.com 可在 /admin/login 登入並進入 /admin/dashboard
   → 手動測試確認（開發環境）

✅ 無 Admin Role 的帳號直接訪問 /admin/dashboard 被重導至 /admin/login
   → AdminControllerBase [Authorize(Roles = "Admin")] + Identity cookie auth 自動重導

✅ database drop + update 後 Seed Data 自動重建
   → SeedAdminAsync() 在 Program.cs 中 app.Run() 前呼叫
```

---

## 1-H　提交 Stage 1

```bash
git add .
git commit -m "feat: Stage1 - Identity auth, Consumer/Admin roles, seed data"
```

---

## 完成檢查

- [x] `dotnet ef database update` 成功，SQLite 資料庫建立
- [x] 前台 /account/register → /account/login 流程可運作
- [x] admin@luminos.com 可登入 /admin/dashboard
- [x] 無 Admin Role 帳號訪問 /admin 被重導
- [x] `/speckit:checklist` 所有 AC 打勾
- [x] Git commit 已建立

**下一步** → [02-stage2-content.md](02-stage2-content.md)
