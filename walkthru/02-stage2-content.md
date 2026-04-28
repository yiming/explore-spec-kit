# 02 — Stage 2：內容模組（分類 + 文章）

> **目標**：完成分類管理（後台 Vue CLI）、文章 CRUD（後台）、前台文章列表與詳細頁（MVC SSR）。  
> **預計時間**：3–4 小時  
> **完成訊號**：後台可新增/編輯/刪除分類與文章；前台可瀏覽文章列表與詳細頁，HTML 包含完整 meta 標籤

---

## 2-A　指定功能規格

```
/speckit:specify

功能名稱：內容管理模組（分類 + 文章）
說明：管理員可在後台管理文章分類與文章；
     消費者可在前台瀏覽文章列表（依分類篩選）與詳細頁面。
     前台以 MVC SSR 渲染，保持 SEO。
```

### Claude Code 提問（摘要）

```
Q1：分類是否有「層級」（父子分類）？
Q2：文章是否有「草稿 / 發布」狀態？發布日期可排程嗎？
Q3：前台列表每頁幾篇？支援分頁嗎？
Q4：文章詳細頁需要哪些 SEO meta 標籤？
Q5：後台文章編輯器要支援 Rich Text 嗎，還是純 Markdown？
```

### 開發者回答

```
A1：支援兩層（父分類 + 子分類），ParentId 為 null 代表頂層。
A2：有草稿 / 已發布狀態，不支援排程（手動設定 PublishedAt）。
A3：每頁 10 篇，支援分頁（URL 參數 ?page=N）。
A4：需要 title, description, og:title, og:description, og:image, canonical。
A5：使用 Markdown（前台渲染為 HTML），後台用 textarea + 即時預覽。
```

### 產出：`specs/features/02-content.md`（摘要）

```markdown
# 內容管理模組規格

## Entities
- Category: Id, Name, Slug, ParentId(nullable), Type=Article, SortOrder, IsActive
- Article: Id, Title, Slug, Summary, Body(Markdown), CoverImage, CategoryId,
           AuthorId(IdentityUser), IsPublished, PublishedAt, CreatedAt, UpdatedAt

## User Stories
- UC-1：管理員新增 / 編輯 / 刪除分類
- UC-2：管理員新增 / 編輯文章（含 Markdown 編輯器）
- UC-3：管理員切換文章發布狀態（草稿 ↔ 已發布）
- UC-4：消費者瀏覽前台文章列表（含分類篩選、分頁）
- UC-5：消費者瀏覽文章詳細頁（SEO meta 完整）

## Acceptance Criteria
- [ ] 後台可建立兩層分類並在列表正確顯示
- [ ] 文章 Slug 由標題自動產生（可手動覆寫），唯一性驗證
- [ ] 前台文章列表：已發布文章，按 PublishedAt 降序，每頁 10 篇
- [ ] 前台詳細頁 HTML <head> 包含 og:title / og:description / canonical
- [ ] 草稿文章不出現在前台任何頁面
```

---

## 2-B　釐清歧義

```
/speckit:clarify
```

**Claude Code 釐清後確認**：
- Slug 產生規則：中文轉拼音 + 轉 kebab-case（使用 `Slugify` 套件）
- 分類刪除保護：若分類下有文章，禁止刪除（回傳錯誤訊息）
- 後台分類管理：使用 Element Plus 的 Tree 元件呈現層級

---

## 2-C　技術規劃

```
/speckit:plan
```

**Claude Code 規劃要點**：

```
DAL 層：
  - 新增 Category、Article Entity
  - LuminosDbContext 加入 DbSet<Category>、DbSet<Article>
  - Migration：Stage2_ContentSchema

BLL 層：
  - CategoryService：GetTreeAsync, CreateAsync, UpdateAsync, DeleteAsync（含保護）
  - ArticleService：GetPagedAsync, GetBySlugAsync, CreateAsync, UpdateAsync, TogglePublishAsync

Web 層 — 後台（Vue 3 CLI）：
  - Admin API：/api/admin/categories（CRUD）、/api/admin/articles（CRUD）
  - Vue 組件：CategoryTree.vue, ArticleList.vue, ArticleEditor.vue（含 Markdown 預覽）

Web 層 — 前台（MVC）：
  - ArticleController：Index（列表）, Detail（詳細）
  - Views：使用 Tailwind + Daisy UI 排版
  - _ArticleMeta.cshtml（partial，注入 SEO meta）
```

---

## 2-D　拆解任務

```
/speckit:tasks
```

**任務清單（`specs/features/02-content-tasks.md`）**：

```markdown
- [ ] T01：建立 Category、Article Entity；更新 LuminosDbContext
- [ ] T02：Stage2_ContentSchema Migration + update database
- [ ] T03：實作 CategoryService（含樹狀結構輔助方法）
- [ ] T04：實作 ArticleService（含 Slug 唯一驗證）
- [ ] T05：建立 /api/admin/categories Web API Controller
- [ ] T06：建立 /api/admin/articles Web API Controller
- [ ] T07：Vue CLI — CategoryTree.vue（Element Plus Tree + CRUD Drawer）
- [ ] T08：Vue CLI — ArticleList.vue（Table + 狀態 Tag + 新增/編輯按鈕）
- [ ] T09：Vue CLI — ArticleEditor.vue（Markdown textarea + 即時預覽）
- [ ] T10：前台 ArticleController.Index（分頁 + 分類篩選）
- [ ] T11：前台 Article/Index.cshtml（列表卡片 + 分頁元件）
- [ ] T12：前台 ArticleController.Detail（取 Slug，404 若未發布）
- [ ] T13：前台 Article/Detail.cshtml（Markdown→HTML 渲染 + SEO meta）
```

---

## 2-E　實作（關鍵片段）

```
/speckit:implement
```

### T03：CategoryService 樹狀結構

```csharp
// src/Luminos.BLL/Services/CategoryService.cs（摘要）
public async Task<List<CategoryTreeDto>> GetTreeAsync(string type)
{
    var all = await _db.Categories
        .Where(c => c.Type == type && c.IsActive)
        .OrderBy(c => c.SortOrder)
        .ToListAsync();
    return BuildTree(all, null);
}

private List<CategoryTreeDto> BuildTree(List<Category> all, int? parentId)
{
    return all.Where(c => c.ParentId == parentId)
              .Select(c => new CategoryTreeDto
              {
                  Id = c.Id,
                  Name = c.Name,
                  Children = BuildTree(all, c.Id)
              }).ToList();
}
```

### T12：前台詳細頁（含 404 保護）

```csharp
// src/Luminos.Web/Controllers/ArticleController.cs
public async Task<IActionResult> Detail(string slug)
{
    var article = await _articleService.GetBySlugAsync(slug);
    if (article == null || !article.IsPublished)
        return NotFound();
    return View(article);
}
```

### T13：SEO Meta Partial

```html
<!-- Views/Shared/_ArticleMeta.cshtml -->
@model ArticleDetailDto
<title>@Model.Title — Luminos 光明數位</title>
<meta name="description" content="@Model.Summary" />
<meta property="og:title" content="@Model.Title" />
<meta property="og:description" content="@Model.Summary" />
<meta property="og:image" content="@Model.CoverImage" />
<link rel="canonical" href="@Url.Action("Detail", "Article", new { slug = Model.Slug }, Request.Scheme)" />
```

---

## 2-F　驗收確認

```
/speckit:checklist
```

```
✅ 後台可建立兩層分類並在列表正確顯示
✅ 文章 Slug 自動產生，唯一性驗證（重複時加 -2, -3 後綴）
✅ 前台文章列表：已發布、按 PublishedAt 降序、每頁 10 篇
✅ 前台詳細頁 <head> 包含 og:title / og:description / canonical
✅ 草稿文章不出現在前台（Detail 回 404，Index 不列出）
```

---

## 2-G　提交 Stage 2

```bash
git add .
git commit -m "feat: Stage2 - Content module (categories + articles, MVC SSR front-end)"
```

**下一步** → [03-stage3-products.md](03-stage3-products.md)
