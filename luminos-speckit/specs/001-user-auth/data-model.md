# Data Model: 使用者認證系統

**Date**: 2026-04-29 | **Feature**: 001-user-auth

## Entities（使用 ASP.NET Identity 內建 Schema）

### IdentityUser（AspNetUsers）

| 欄位 | 類型 | 說明 |
|---|---|---|
| Id | string (GUID) | 主鍵 |
| UserName | string | 與 Email 相同（Identity 預設） |
| Email | string | 登入識別碼，唯一 |
| PasswordHash | string | bcrypt 雜湊 |
| EmailConfirmed | bool | Seed admin 預設 true |
| LockoutEnabled | bool | 預設 true（啟用鎖定功能） |
| LockoutEnd | DateTimeOffset? | 鎖定解除時間（null = 未鎖定） |
| AccessFailedCount | int | 連續失敗次數，達 5 次觸發鎖定 |

### IdentityRole（AspNetRoles）

| 欄位 | 類型 | 說明 |
|---|---|---|
| Id | string (GUID) | 主鍵 |
| Name | string | "Consumer" 或 "Admin" |
| NormalizedName | string | 大寫版本（Identity 內部使用） |

### IdentityUserRole（AspNetUserRoles）

| 欄位 | 類型 | 說明 |
|---|---|---|
| UserId | string | FK → AspNetUsers.Id |
| RoleId | string | FK → AspNetRoles.Id |

## 業務規則

- 一個使用者只能有一個 Role（Consumer XOR Admin）
- Admin Role 的使用者 MUST NOT 同時具備 Consumer Role
- 新註冊消費者自動指派 Consumer Role
- Admin 帳號只能透過 SeedAdminAsync 或手動資料庫操作建立

## Migration

名稱：`Stage1_InitialSchema`
產生所有 Identity 相關資料表（AspNetUsers, AspNetRoles, AspNetUserRoles 等 7 張表）。
