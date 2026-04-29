# Luminos 光明數位 — Spec.Kit Demo 結案報告

**日期**：2026-04-30 | **版本**：v1.0.0-demo | **Commit**：8fe13ac | **Tag**：`v1.0.0-demo`

---

## 一、我們做了什麼

### Spec.Kit 工作流程演示（完整 5 Stage）

從零開始，以 Spec.Kit 的「規格優先、Claude 驅動」工作流程，建立一個完整的企業官網 + 電商系統。

| Stage | 功能 | 主要產出 |
|---|---|---|
| 0 | 環境初始化 | dotnet sln、specify init、.claude/ hooks、.gitignore |
| 1 | Identity 認證 | 前台消費者註冊/登入、後台 Admin 登入、Seed Data |
| 2 | 內容管理 | 文章分類（Tree）、文章 CRUD（Markdown）、前台 SSR + SEO |
| 3 | 商品管理 | 商品 CRUD、實體圖片上傳、前台商品頁（Swiper 輪播）|
| 4 | 電商核心 | 購物車（Vue CDN）、結帳 Transaction、訂單管理 |
| 5 | 整合收尾 | 首頁、全站搜尋、通用分頁、robots.txt、跨規格分析 |

### 實際程式碼規模

| 項目 | 數量 |
|---|---|
| C# / Vue / JS 原始碼檔案 | 90 |
| Razor Views（.cshtml） | 23 |
| git commits | 15 |
| Spec 文件（spec/plan/tasks 等） | ~50 份 |
| 技術決策記錄（research.md） | 5 份 |
| 需求品質 checklist | 10 份，150+ 項目 |

### 技術棧

- **後端**：ASP.NET Core 10 MVC + EF Core 10 + SQLite（5 個 Migration）
- **後台前端**：Vue 3 CLI + Element Plus
- **前台互動**：Vue 3 CDN（cart-icon / product-detail / checkout）
- **BLL Services**：Auth / Category / Article / Product / Image / Cart / Order / Search

### Spec.Kit 工作流程體現

| 特色 | 本次演示體現 |
|---|---|
| Constitution 作為北極星 | 架構決策（Controller → BLL → DAL）全程貫徹，無違規 |
| Specify → Clarify 雙重確認 | 每個 Stage 的歧義在進入 Plan 前均已消除 |
| 跨規格 Analyze | 庫存競爭條件在 Stage 5 被識別，補記為已知限制 |
| Checklist 作為驗收儀式 | 每個 Stage 有需求品質 checklist，Stage 5 有跨 Stage 最終驗收 |

---

## 二、還沒做 / 可以做

### 生產化必做（若要真正上線）

- [ ] 換 PostgreSQL / SQL Server（SQLite 不適合生產）
- [ ] 金流整合（綠界、藍新）
- [ ] Email 通知（訂單確認、密碼重置）
- [ ] 圖片 CDN / Cloud Storage（目前存本機）
- [ ] HTTPS 憑證 + 正確 CORS 設定
- [ ] 行鎖 / 樂觀鎖（庫存競爭條件，已在規格記為已知限制）
- [ ] 環境變數管理（目前 Seed 密碼在 appsettings.Development.json）

### Demo 可延伸（有興趣就做）

- [ ] 搜尋框加到 Header（現在只能直接輸入 `/search?q=`）
- [ ] 文章 Tag 系統
- [ ] 商品 SKU 變體（尺寸 / 顏色）
- [ ] 訂單取消後庫存恢復
- [ ] Admin Dashboard 更多統計（文章數、訂單金額折線圖）
- [ ] sitemap.xml
- [ ] 多語言（i18n）

---

## 三、人工測試 Checklist

> 本專案尚未執行人工手動測試。以下清單可逐項操作驗收。

### 環境準備

- [ ] `dotnet run --project src/Luminos.Web` 啟動成功，無 error
- [ ] `cd src/Luminos.Admin && npm run dev` Vue 後台 dev server 啟動（http://localhost:5173）
- [ ] 瀏覽器訪問 `https://localhost:{PORT}` 首頁可見

---

### Stage 1：認證系統

**前台消費者**

- [ ] 訪問 `/account/register`，填入新 Email + 密碼，成功跳轉首頁
- [ ] 用相同 Email 再次註冊，顯示錯誤訊息
- [ ] 登入後，Header 顯示「我的訂單」和「登出」
- [ ] 連續輸入錯誤密碼 5 次，帳號鎖定並顯示提示
- [ ] 登出後跳轉首頁，Header 恢復「登入」

**後台管理員**

- [ ] 訪問 `/admin/login`，以 `admin@luminos.com` / `Admin@1234` 登入
- [ ] 成功進入 `/admin/dashboard`，顯示統計卡片
- [ ] 用消費者帳號訪問 `/admin/dashboard`，被重導至 `/admin/login`

---

### Stage 2：內容管理

**後台（Vue CLI — http://localhost:5173）**

- [ ] 建立父分類「新聞」（slug: news），子分類「國際」，Tree 正確顯示層級
- [ ] 嘗試刪除有文章的分類 → 顯示錯誤
- [ ] 建立文章，使用 Markdown 內文，確認即時預覽運作
- [ ] 發布文章，切換狀態為已發布

**前台**

- [ ] 訪問 `/articles`，只顯示已發布文章
- [ ] 訪問草稿文章的 URL → 回傳 404
- [ ] 文章詳細頁原始碼含 `og:title`、`canonical`

---

### Stage 3：商品管理

**後台**

- [ ] 建立商品，上傳 2 張圖片（JPG，< 2MB）
- [ ] 嘗試上傳 3MB 圖片 → 顯示「圖片不得超過 2MB」
- [ ] 調整圖片排序，前台主圖跟著更新
- [ ] 切換商品下架 → 前台消失

**前台**

- [ ] 訪問 `/products`，12 筆一頁，分頁正確
- [ ] 切換「價格由低到高」排序，商品重新排列
- [ ] 商品詳細頁 Swiper 輪播正常（多張圖可切換）
- [ ] 庫存設為 0 → 顯示「已售完」，按鈕禁用
- [ ] 訪問下架商品 URL → 404

---

### Stage 4：電商核心

**購物車**

- [ ] 未登入點「加入購物車」→ 重導至登入頁（含 returnUrl）
- [ ] 登入後加入商品 A 2 件，Header cart icon 顯示 2
- [ ] 再加入商品 A 1 件，icon 顯示 3（CartItem 累加，非新行）

**結帳**

- [ ] 訪問 `/checkout`，購物車摘要正確顯示
- [ ] 填入收件資訊，送出 → 訂單建立，跳轉 `/account/orders/{id}`
- [ ] 確認商品庫存已扣減
- [ ] 確認購物車已清空（Header icon 歸零）
- [ ] 讓某商品庫存 = 0，再結帳 → 顯示「商品 X 庫存不足」，購物車保留
- [ ] 購物車空時訪問 `/checkout` → 重導至商品列表

**訂單**

- [ ] 訪問 `/account/orders`，只顯示自己的訂單
- [ ] 嘗試訪問他人訂單 URL → 403
- [ ] 訂單詳情頁顯示商品快照（名稱/單價為下單時的值）

**後台訂單**

- [ ] 後台訂單列表依狀態篩選「Pending」正確
- [ ] 將 Pending → Paid，狀態更新成功
- [ ] 嘗試將 Shipped → Cancelled → 顯示錯誤「不允許取消」

---

### Stage 5：整合收尾

- [ ] 首頁顯示最新 3 篇文章 + 最新 6 個商品
- [ ] 草稿文章和下架商品不出現在首頁
- [ ] 訪問 `/search?q=測試`，文章結果在上、商品結果在下
- [ ] 訪問 `/search?q=`（空白）→ 重導至首頁
- [ ] 搜尋無結果 → 顯示「找不到符合...的結果」
- [ ] 訪問 `/robots.txt` → 純文字，含 `Disallow: /admin`
- [ ] Admin Dashboard 統計卡片數字反映資料庫實際狀態

---

### 資料庫重建測試（最終驗收）

```bash
dotnet ef database drop --project src/Luminos.DAL --startup-project src/Luminos.Web
dotnet ef database update --project src/Luminos.DAL --startup-project src/Luminos.Web
dotnet run --project src/Luminos.Web
```

- [ ] `admin@luminos.com` / `Admin@1234` 登入後台成功（Seed Data 自動重建）
- [ ] Consumer Role 和 Admin Role 均存在

---

*完成以上全部勾選 → Demo 正式通過人工驗收。*
