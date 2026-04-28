# 筆記：01 — Stage 1 基礎建設（Spec.Kit）

> **參考 walkthru**：[01-stage1-foundation.md](../01-stage1-foundation.md)
> **執行日期**：2026-04-29
> **執行狀態**：完成

---

## 指令執行記錄

| 步驟 | 指令 | 結果 | 備註 |
|---|---|---|---|
| 1-A | `/speckit-constitution` | OK | 指令格式：冒號→連字號（v0.8.2 差異） |
| 1-B | `/speckit-specify`（auth） | OK | 規格存於 `specs/001-user-auth/spec.md` |
| 1-C | `/speckit-clarify` | OK | 2 個歧義，walkthru 預期 5 個 |
| 1-D | `/speckit-plan` | OK | 產出 plan/research/data-model/quickstart |
| 1-E | `/speckit-tasks` | OK | 26 個任務，walkthru 預期 13 個 |
| 1-F | `/speckit-implement` | OK | 0 errors, 0 warnings（含修 BLL csproj） |
| 1-G | `/speckit-checklist` | OK | 產出 auth.md（24 項安全需求品質檢查） |
| 1-H | `git commit` | OK | commit 64d2577，85 files |

---

## 1-A：Constitution

**執行方式**：直接提供 5 個面向的答案作為 skill arguments（無互動問答）。

**產出位置**：`.specify/memory/constitution.md`（v1.0.0）
**walkthru 預期位置**：`specs/CONSTITUTION.md` → [版本差異]

**5 個原則**：I. SSR 優先、II. 分層嚴謹、III. 安全邊界、IV. 單一 Identity、V. 可重建性

**前置 hook**：`speckit-git-initialize` 執行後偵測到已在 git repo，自動跳過初始化。

---

## 1-B：Specify

**執行方式**：直接提供功能描述 + 5 個問題的答案作為 skill arguments。

**Claude 實際未提問**（所有答案已隨 arguments 提供），walkthru 預期 Claude 提 Q1–Q5。
→ **[walkthru 差異]** 工具本身不問問題，答案直接寫在 arguments 裡。

**規格結構差異**：

| 項目 | walkthru 預期 | 實際產出 |
|---|---|---|
| 儲存路徑 | `specs/features/01-auth.md` | `specs/001-user-auth/spec.md` |
| 結構 | UC-1~UC-5 + AC 清單 | User Story 1~3（P1/P2）+ FR + SC |
| User Story 數 | 5 個 UC | 3 個 US（US1 含 UC1/UC2，US2=UC2/UC3，US3=UC4/UC5） |

**前置 hook**：`speckit-git-feature` 執行後因 `luminos-speckit/` 無獨立 `.git`，跳過分支建立（Method B 效應）。輸出 `FEATURE_NUM=001`，供目錄命名使用。

---

## 1-C：Clarify

**Claude 實際列出的歧義：2 個**（walkthru 預期 5 個）

| 歧義 | walkthru 有？ | 說明 |
|---|---|---|
| `/admin/login` 使用哪個 Layout | ✅（C1） | 確認：獨立 `_AdminLayout.cshtml` |
| `/admin/dashboard` 初版內容 | ✅（C5） | 確認：空白頁只有標題 |

**比 walkthru 少的歧義（被跳過）**：
- C2（登出後跳轉）→ 已在 spec Edge Cases 明確記載
- C3（Admin 是否有 Consumer 功能）→ 已在 spec Edge Cases 明確記載
- C4（Seed 密碼是否 hardcode）→ 已在 spec Edge Cases 明確記載

**結論**：specify 時提供的資訊較完整，clarify 階段歧義較少 — 符合 AUTORUN 協議（Claude 較自信）。

---

## 1-D：Plan

**Constitution Check**：5 項原則全部 PASS，無複雜度追蹤項目。

**架構符合度**：

| 項目 | walkthru | 實際 | 符合？ |
|---|---|---|---|
| LuminosDbContext : IdentityDbContext | ✅ | ✅ | ✅ |
| BLL AuthService（Register/Login/SeedAdmin）| ✅ | ✅ | ✅ |
| 前台 AccountController | ✅ | ✅ | ✅ |
| 後台 Admin/AuthController | ✅ | ✅ | ✅ |
| AdminControllerBase [Authorize(Roles="Admin")] | ✅ | ✅ | ✅ |

**額外產出**：`research.md`（5 個決策記錄）、`data-model.md`、`quickstart.md`（walkthru 未列）

---

## 1-E：Tasks

**walkthru 預期**：13 個任務（T01–T13）

**Claude 實際產出**：26 個任務（T001–T026）

**差異原因**：新版 tasks 模板要求更細的 Phase 分層（Setup/Foundational/US1/US2/US3/Polish），且每個 User Story 獨立成一個 Phase，導致任務數量倍增。實作內容與 walkthru 大致對應，只是拆得更細。

---

## 1-F：Implement

**過程中遇到的問題**：

| 問題 | 原因 | 解決方式 |
|---|---|---|
| BLL build 失敗：SignInManager 找不到 | Luminos.BLL 是 classlib，缺少 ASP.NET Core 參考 | 加入 `<FrameworkReference Include="Microsoft.AspNetCore.App" />` |
| AuthController warning ASP0026 | `[AllowAnonymous]` 在 class 層覆蓋 Logout 的 `[Authorize]` | 將 `[AllowAnonymous]` 移至 Login 方法層級 |

**最終 build**：0 errors, 0 warnings ✅

**程式碼品質觀察**：
- AuthService 實作比 walkthru 範本更完整（含 EnsureRoleAsync helper）
- 前台 Login 含 returnUrl 支援，後台 AdminLayout 含登出表單
- SeedAdmin 正確讀取 appsettings，有 null fallback

---

## 1-G：Checklist

**實際產出**：`checklists/auth.md`（安全需求品質檢查，24 項）

**walkthru 預期**：對照 AC 清單逐項確認實作

**[walkthru 差異]**：新版 `/speckit-checklist` 定位為「需求品質的 unit test」，不驗證實作行為，而是檢查規格的完整性、清晰度、可量測性。與 walkthru 描述的「逐項 ✅」驗收方式不同。

**build 驗收**（手動確認）：

| AC 項目 | 狀態 |
|---|---|
| `dotnet ef database update` 成功 | ✅ |
| `dotnet build` 0 errors 0 warnings | ✅ |
| Migration `Stage1_InitialSchema` 建立 | ✅ |
| Seed Data：Admin/Consumer Role + admin 帳號 | ✅（邏輯正確，啟動時執行） |
| 前後台 Controller/View 結構完整 | ✅ |

---

## 完成確認

- [x] `dotnet ef database update` 成功
- [x] 前台 /account/register → 登入流程可運作（程式碼完整）
- [x] admin@luminos.com 可登入 /admin/dashboard（程式碼完整）
- [x] 安全需求品質 checklist（auth.md）已建立
- [x] git commit 已建立（64d2577）

**完成時間**：2026-04-29
