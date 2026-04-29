# Quickstart: 內容管理模組

## 環境準備

```bash
# 安裝 NuGet 套件
dotnet add src/Luminos.BLL package Markdig
dotnet add src/Luminos.BLL package Slugify.Core

# 安裝 Vue CLI 前端依賴
cd src/Luminos.Admin
npm install
```

## 資料庫更新

```bash
cd <repo-root>/luminos-speckit
dotnet ef migrations add Stage2_ContentSchema --project src/Luminos.DAL --startup-project src/Luminos.Web
dotnet ef database update --project src/Luminos.DAL --startup-project src/Luminos.Web
```

## 啟動服務

**終端機 1 — .NET 後端**
```bash
dotnet run --project src/Luminos.Web
```

**終端機 2 — Vue 後台（開發模式）**
```bash
cd src/Luminos.Admin
npm run dev
# Vite dev server 啟動於 http://localhost:5173
```

## 驗收測試

### 後台分類管理
1. 登入 `https://localhost:PORT/admin/login`（admin@luminos.com）
2. 進入分類管理，建立父分類「新聞」（slug: `news`）
3. 建立子分類「國際」（slug: `international`，父分類選「新聞」）
4. 確認樹狀結構正確顯示
5. 嘗試刪除有文章的分類 → 應顯示錯誤

### 後台文章管理
1. 建立文章：標題「第一篇文章」，分類選「國際」，Markdown 內文隨意填寫
2. 確認 Slug 自動產生（中文→拼音）
3. 按「發布」→ 文章變為已發布
4. 到前台確認文章出現在列表

### 前台驗收
1. 訪問 `https://localhost:PORT/articles`
2. 確認只顯示已發布文章，按 PublishedAt 降序
3. 測試分頁：建立 11 篇已發布文章，確認第 2 頁有 1 篇
4. 訪問文章詳細頁，右鍵「檢視原始碼」確認 `<head>` 含 og:title、og:description、canonical
5. 訪問草稿文章 URL → 應回傳 404

### 資料庫重建測試
```bash
dotnet ef database drop --project src/Luminos.DAL --startup-project src/Luminos.Web
dotnet ef database update --project src/Luminos.DAL --startup-project src/Luminos.Web
dotnet run --project src/Luminos.Web  # Admin Seed Data 自動重建
```
