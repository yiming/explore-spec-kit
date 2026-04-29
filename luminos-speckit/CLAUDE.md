# CLAUDE.md — Luminos 光明數位（Spec.Kit 路徑）

## 專案簡介
企業官網 + 電商網站，以 Spec.Kit 工作流程驅動開發。
技術棧：ASP.NET Core 10 / EFCore / SQLite / Vue 3

## 方案結構
- **Luminos.DAL**：Entity 定義、DbContext、Migration（不含業務邏輯）
- **Luminos.BLL**：Service、Repository、DTO（業務邏輯層）
- **Luminos.Web**：MVC Controllers + Views、Web API Controllers

## 前端原則
- 前台（消費者）：ASP.NET Core MVC（SSR，保持 SEO）
  - 電商互動（購物車、結帳）：Vue 3 CDN 嵌入 MVC 頁面
  - 樣式：Tailwind CSS + Daisy UI
- 後台（管理員）：獨立 Vue 3 CLI 專案（Element Plus），路由掛載於 /admin

## Identity 規則
- 前後台共用 AspNetUsers
- Consumer Role：一般消費者（前台）
- Admin Role：管理員（後台），需手動指派
- 後台 API 一律套用 `[Authorize(Roles = "Admin")]`

## Spec.Kit 規格位置
- 功能規格：`specs/features/`（每個功能一份 .md）
- 專案憲法：`specs/CONSTITUTION.md`

## Domain Knowledge
實作任何功能前，先閱讀 `docs/domain/summaries/` 中對應的業務邏輯文件：
- `membership.md`：會員角色、登入保護、邊界情況
- `content-categories.md`：文章與商品分類架構、slug 規則
- `pricing-rules.md`：定價結構、庫存、上下架規則
- `order-lifecycle.md`：訂單狀態流程、取消規則、付款方式
- `shipping-rules.md`：運費費率表、配送範圍、邊界情況

原始參考文件（Excel/PDF）在 `docs/domain/refs/`，供人工查閱。

## 開發守則
- 實作任何功能前，先確認 `specs/features/` 中對應規格存在
- 規格有歧義時，先列出問題請確認，不自行假設
- Migration 命名：`Stage{n}_{Description}`（例：Stage1_InitialSchema）
- Controller 不直接使用 DbContext，一律透過 BLL Service
- 每個 Stage 完成後執行 git commit

<!-- SPECKIT START -->
For additional context about technologies to be used, project structure,
shell commands, and other important information, read the current plan at:
specs/003-product-module/plan.md
<!-- SPECKIT END -->
