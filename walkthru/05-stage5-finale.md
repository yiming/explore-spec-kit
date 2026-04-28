# 05 — Stage 5：整合收尾

> **目標**：完成首頁、全站搜尋、分頁通用元件、基礎 SEO，並以 `/speckit:analyze` 執行跨規格一致性審查，最終全面驗收。  
> **預計時間**：3–4 小時  
> **完成訊號**：`/speckit:analyze` 無重大衝突；所有 Stage 的 AC 均可人工操作確認

---

## 5-A　指定功能規格

```
/speckit:specify

功能名稱：整合收尾（首頁 + 搜尋 + 收尾）
說明：建立前台首頁（展示最新文章 + 推薦商品）；
     實作全站文字搜尋（文章 + 商品，前台 MVC）；
     抽取通用分頁 Partial；
     補齊缺漏的 SEO meta（首頁 og:image 等）；
     清理 TODO / 確認無遺漏功能。
```

### Claude Code 提問（摘要）

```
Q1：首頁展示多少篇最新文章？多少個推薦商品？
Q2：搜尋結果頁：文章與商品分開顯示還是混合列表？
Q3：搜尋是否需要全文索引，還是 LIKE 查詢即可（SQLite Demo）？
Q4：是否需要網站地圖（sitemap.xml）？
```

### 開發者回答

```
A1：首頁：最新 3 篇文章 + 最新 6 個商品（上架中）。
A2：搜尋結果：同一頁，文章區塊在上，商品區塊在下。
A3：SQLite LIKE 查詢即可（Demo 用）。
A4：不做 sitemap.xml（Demo 範圍外）。
```

### 產出：`specs/features/05-finale.md`（摘要）

```markdown
# 整合收尾規格

## 功能清單
1. 前台首頁 /：最新 3 篇已發布文章 + 最新 6 個上架商品
2. 全站搜尋 /search?q=：文章（Title/Summary LIKE）+ 商品（Name/Description LIKE）
3. 通用分頁 Partial：_Pagination.cshtml（接受 PagedList 參數）
4. 首頁 og:image：使用第一個上架商品的主圖
5. robots.txt：Disallow /admin

## Acceptance Criteria
- [ ] 首頁正確顯示 3 篇文章 + 6 個商品（均為已發布/上架）
- [ ] 搜尋「測試」可同時返回文章結果與商品結果（若存在）
- [ ] 搜尋關鍵字為空時，重導至首頁
- [ ] 全站分頁元件（文章列表、商品列表、訂單列表、搜尋結果）使用同一 Partial
- [ ] /robots.txt 回應 Disallow: /admin
```

---

## 5-B　釐清歧義

```
/speckit:clarify
```

**確認**：
- 通用分頁 Partial 接受 `IPagedList<T>` 介面（使用 X.PagedList 套件）
- 首頁 Hero 區塊：靜態文案（品牌標語），不需後台設定
- 搜尋結果為空時顯示「找不到符合「{q}」的結果」

---

## 5-C　技術規劃

```
/speckit:plan
```

```
BLL：
  - SearchService：SearchAsync(q) → (articles: List<ArticleSummary>, products: List<ProductCard>)

Web — 前台 MVC：
  - HomeController：Index（查詢最新文章 + 商品）
  - SearchController：Index（呼叫 SearchService）
  - Views/Shared/_Pagination.cshtml（通用分頁 Partial）

靜態檔：
  - wwwroot/robots.txt
```

---

## 5-D　拆解任務

```
/speckit:tasks
```

```markdown
- [ ] T01：安裝 X.PagedList.Mvc.Core，重構 ArticleController / ProductController 使用
- [ ] T02：建立 Views/Shared/_Pagination.cshtml
- [ ] T03：實作 SearchService.SearchAsync
- [ ] T04：建立 SearchController + Views/Search/Index.cshtml
- [ ] T05：建立 HomeController.Index（查最新文章 + 商品）
- [ ] T06：建立 Views/Home/Index.cshtml（Hero + 文章區塊 + 商品區塊）
- [ ] T07：補齊首頁 og:image（取第一個上架商品主圖）
- [ ] T08：建立 wwwroot/robots.txt
- [ ] T09：補齊後台 Admin/DashboardController（顯示訂單數量、商品數量統計卡片）
```

---

## 5-E　跨規格一致性審查

在所有任務完成後，執行：

```
/speckit:analyze
```

### Claude Code 審查結果（示例）

```
正在分析 specs/ 目錄下的所有規格文件...

✅ 01-auth.md ↔ 04-ecommerce.md
   購物車需要登入 → AccountController.Login 實作了 returnUrl 參數，一致。

✅ 02-content.md ↔ 03-products.md
   兩者均使用 Category Entity（type 欄位區分），DbContext 設計一致。

⚠️  04-ecommerce.md ↔ 03-products.md
   規格 04 提到「庫存不足整筆拒絕」，但 ProductService.GetBySlugAsync
   目前不鎖定庫存（可能 race condition）。
   → 建議：CreateOrderAsync 使用 SELECT FOR UPDATE 或樂觀鎖（RowVersion）。
   → Demo 範圍內接受此限制，但應在規格中標注。

✅ 05-finale.md ↔ 01-auth.md
   /robots.txt Disallow /admin → AdminControllerBase [Authorize] 已實作。

總結：1 個警告（庫存競爭條件，Demo 已知限制），0 個衝突。
```

### 開發者處置

```
警告已知悉，在 specs/features/04-ecommerce.md 的底部加入：

## 已知限制（Demo）
> 庫存扣減使用樂觀檢查，高並發下可能出現超賣。
> 生產環境應使用資料庫行鎖定或樂觀鎖（RowVersion）。
```

---

## 5-F　最終全面驗收

```
/speckit:checklist
```

### Stage 1 複驗

```
✅ 消費者可在 /account/register 完成註冊
✅ admin@luminos.com 可登入 /admin/dashboard
✅ 5 次錯誤登入後帳號鎖定
```

### Stage 2–4 抽查

```
✅ 文章分類 Tree 在後台正確顯示兩層
✅ 草稿文章不出現在前台
✅ 商品上傳圖片成功，前台顯示輪播
✅ 購物車加入同商品兩次，數量累加
✅ 結帳庫存不足整筆拒絕
✅ 後台訂單狀態更新（Pending→Paid 允許；Shipped→Cancelled 拒絕）
```

### Stage 5

```
✅ 首頁顯示最新 3 篇文章 + 6 個商品
✅ 搜尋關鍵字返回文章 + 商品混合結果
✅ 全站分頁元件一致
✅ /robots.txt 返回正確內容
```

---

## 5-G　最終提交

```bash
git add .
git commit -m "feat: Stage5 - Homepage, search, pagination, SEO, final review"
git tag v1.0.0-demo
```

---

## Spec.Kit 演示回顧

| 特色 | 本次演示體現 |
|---|---|
| **Constitution 作為北極星** | 架構決策（Controller 不碰 DbContext）全程貫徹 |
| **Specify → Clarify 雙重確認** | 競爭條件風險在 Clarify 階段被 Claude 主動提出 |
| **跨規格 Analyze** | 庫存問題在 Stage 5 的 Analyze 中被識別並文件化 |
| **Checklist 作為驗收儀式** | 每個 Stage 結尾以 AC 清單確認，不留模糊空間 |

**演示完成。** 對比路徑請見 [specs/openspec/](../../openspec/)。
