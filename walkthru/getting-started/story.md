# 大綱

- 以一個企業官網+電商網站為例
  - 內容: 文章/訊息/商品, 分類+詳細
  - 電商: 購物車/會員/訂單
  - 操作入口: 前台:消費者, 後台:管理者
- 技術棧:
  - 資料庫: SQLite
  - 後端: 
    - asp.net core 10, EFCore, 
    - Project: DAL/BLL/WEB
    - MVC, WEB API, 
    - aspnet identity (前後台共用, 以ROLE區隔)
  - 前端-前台(消費者): asp.net core mvc + vue 3 CDN
    - 內容: 一律以MVC製作, 以保持SEO優勢
    - 電商: 一律以VUE+CDN嵌合到MVC頁面中
    - Tailwind + Daisy UI + VUE
  - 前端-後台(管理員): 
    - vue3 + element plus (CLI) + TypeScript
- 執行需求:
  - 模擬不同開發階段, 訂定資料結構及開發進程
    - 資料結構: 基本一致
    - 開發進程: 可分3~5階段
  - 都以claude code做為AI開發的基礎工具
  - VSCode : 偏好使用Cursor, 但主體是Claude Code
  - Cursor把它當Editor/IDE用就好, 不要涉入太多
  - 分別以: spec.kit, openspec開發
    - 要依執行階段訂出劇本, 流程相似, 但各有特色
    - 資料夾: 先分別寫"執行劇本", 再分別開發
      - ~\specs\openspec
      - ~\specs\spec-kit
    - 寫劇本時, 以現在專案寫
    - 但執行開發時, 會分別另開CURSOR, 模擬獨立作業
    - 務必以各自:特色, 理念進行

# 共同腳本

共同腳本是兩條演示路徑（Spec.Kit 與 OpenSpec）的**共同前提**，執行到「分叉點」之後，再各自進入獨立的劇本。

---

## 場景設定

**虛構企業**: Luminos 光明數位  
**任務**: 建立品牌官網 + 線上商店，取代現有靜態頁面  
**開發者**: 一人獨立開發，以 Claude Code（in Cursor）為主要 AI 工具  
**IDE**: Cursor（僅作 Editor/IDE，核心指令由 Claude Code 驅動）

---

## 資料結構（兩條路徑共用）

### 核心 Entities

```
Identity（ASP.NET Identity）
  ├── AspNetUsers         → 統一管理消費者 + 管理員帳號
  └── AspNetRoles         → Consumer / Admin（以 Role 區隔前後台）

內容模組
  ├── Categories          → 通用分類（支援 ParentId 階層，文章 & 商品共用）
  ├── Articles            → 文章 / 最新消息
  └── Products            → 商品
      └── ProductImages   → 商品圖片（一對多）

電商模組
  ├── ShoppingCarts       → 購物車（對應 User）
  ├── CartItems           → 購物車項目（Cart + Product）
  ├── Orders              → 訂單（含總金額、狀態）
  └── OrderItems          → 訂單項目（Order + Product，含下單時單價快照）
```

### 主要欄位速覽


| Entity     | 關鍵欄位                                                                                       |
| ---------- | ------------------------------------------------------------------------------------------ |
| Categories | Id, Name, Slug, ParentId, Type (Article/Product), SortOrder                                |
| Articles   | Id, Title, Slug, Summary, Body, CoverImage, CategoryId, AuthorId, IsPublished, PublishedAt |
| Products   | Id, Name, Slug, Description, Price, Stock, CategoryId, IsActive                            |
| Orders     | Id, UserId, Status (Pending/Paid/Shipped/Done/Cancelled), TotalAmount, CreatedAt           |
| OrderItems | Id, OrderId, ProductId, Qty, UnitPrice（快照）                                                 |


---

## 開發階段（兩條路徑共用）


| 階段          | 名稱   | 主要產出                                                                              |
| ----------- | ---- | --------------------------------------------------------------------------------- |
| **Stage 1** | 基礎建設 | 方案架構（DAL/BLL/WEB）、EFCore + SQLite 初始化、ASP.NET Identity（前後台共用 + Role 設定）、前後台登入/登出頁 |
| **Stage 2** | 內容模組 | 分類 CRUD（後台 Vue CLI）、文章 CRUD（後台）、前台文章列表 + 詳細（MVC，保持 SEO）                           |
| **Stage 3** | 商品模組 | 商品 CRUD + 圖片管理（後台）、前台商品列表 + 詳細（MVC）                                               |
| **Stage 4** | 電商模組 | 購物車（前台 Vue CDN 嵌入 MVC）、訂單成立流程、後台訂單管理（Vue CLI）                                     |
| **Stage 5** | 整合收尾 | 首頁、全站搜尋、分頁、Email 通知、基本 SEO meta、最終驗收                                              |


> **說明**：兩條路徑的**功能範圍與資料結構**維持一致；差異在於**規格產生方式**與**任務拆解流程**，由各自的 Spec.Kit / OpenSpec 劇本負責呈現。

---

## 環境準備（分叉前的共同步驟）

以下步驟由開發者在 Cursor 終端機執行，與使用哪套規格工具無關。

### Step 1 — 建立 Git Repo 與方案骨架

```bash
# 在 Cursor 終端執行
mkdir luminos && cd luminos
git init

dotnet new sln -n Luminos
dotnet new classlib -n Luminos.DAL   -o src/Luminos.DAL
dotnet new classlib -n Luminos.BLL   -o src/Luminos.BLL
dotnet new mvc      -n Luminos.Web   -o src/Luminos.Web
dotnet sln add src/Luminos.DAL src/Luminos.BLL src/Luminos.Web
```

### Step 2 — 安裝共用套件

```bash
# DAL：EFCore + SQLite + Identity
dotnet add src/Luminos.DAL package Microsoft.EntityFrameworkCore.Sqlite
dotnet add src/Luminos.DAL package Microsoft.AspNetCore.Identity.EntityFrameworkCore

# Web：MVC Views + EFCore Design（for Migration）
dotnet add src/Luminos.Web package Microsoft.EntityFrameworkCore.Design
```

### Step 3 — 初始化 CLAUDE.md

在專案根目錄建立 `CLAUDE.md`，這份檔案是 Claude Code 在整個開發過程中的行為守則：

```markdown
# CLAUDE.md — Luminos 光明數位

## 專案簡介
企業官網 + 電商網站，技術棧：ASP.NET Core 10 / EFCore / SQLite / Vue 3

## 方案結構
- Luminos.DAL：Entity、DbContext、Migration（不含業務邏輯）
- Luminos.BLL：Service、Repository、DTO（業務邏輯層）
- Luminos.Web：MVC Controllers + Views、Web API Controllers、前台/後台入口

## 前端原則
- 前台（消費者）：ASP.NET Core MVC，保持 SSR 以利 SEO
  - 電商互動（購物車、結帳）以 Vue 3 CDN 嵌入 MVC 頁面
  - 樣式：Tailwind CSS + Daisy UI
- 後台（管理員）：獨立 Vue 3 CLI 專案（Element Plus），路由 /admin/*

## Identity 守則
- 前後台共用一套 AspNetUsers
- 以 Role 區隔：Consumer（預設註冊）、Admin（手動指派）
- 後台路由需套用 [Authorize(Roles = "Admin")] 

## 開發守則
- 每次實作前，先確認規格文件存在且已對齊
- 不實作規格外的功能
- Migration 以 Add-Migration 命名規則：Stage{n}_{Description}
- 每個 Stage 完成後執行 git commit
```

### Step 4 — 確認工具安裝

在分叉至各自劇本前，確認對應工具已備妥：

```bash
# Spec.Kit 路徑
uv tool install specify-cli --from git+https://github.com/github/spec-kit.git
specify --version

# OpenSpec 路徑
npm install -g @fission-ai/openspec@latest
openspec --version
```

---

## 分叉點

完成 Step 1–4 後，開發者**開啟兩個獨立的 Cursor 視窗**，分別載入同一份程式碼，模擬以不同工具獨立開發：

```
luminos/                  ← 共用 git repo（此時僅有骨架 + CLAUDE.md）
  ├── src/                
  └── CLAUDE.md           

  → Cursor 視窗 A：進入 specs\spec-kit\ 劇本，執行 specify init，開始 Stage 1
  → Cursor 視窗 B：進入 specs\openspec\ 劇本，執行 openspec init，開始 Stage 1
```

從此以後，兩條路徑**各自記錄規格文件、各自與 Claude Code 對話**，最終產出功能等價但過程迥異的兩份開發紀錄，作為 Spec.Kit 與 OpenSpec 特色的對比演示。