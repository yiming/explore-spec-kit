# Data Model: 內容管理模組

**Date**: 2026-04-29 | **Feature**: 002-content-module

## Entities

### Category

| 欄位 | 類型 | 說明 |
|---|---|---|
| Id | int | 主鍵（自動遞增） |
| Name | string (100) | 分類名稱，必填 |
| Slug | string (200) | URL 識別碼，唯一，必填 |
| ParentId | int? | 父分類 Id（null = 頂層分類） |
| SortOrder | int | 排序權重，預設 0 |
| IsActive | bool | 是否啟用，預設 true |

**關聯**：Category → Category（自參照，ParentId FK → Id）

### Article

| 欄位 | 類型 | 說明 |
|---|---|---|
| Id | int | 主鍵（自動遞增） |
| Title | string (300) | 文章標題，必填 |
| Slug | string (400) | URL 識別碼，唯一，必填 |
| Summary | string (500) | 摘要（用於 og:description），選填 |
| Body | string (text) | Markdown 內文，必填 |
| CoverImage | string (500)? | 封面圖 URL，選填 |
| CategoryId | int | FK → Category.Id，必填 |
| AuthorId | string | FK → AspNetUsers.Id，必填 |
| IsPublished | bool | 是否已發布，預設 false |
| PublishedAt | DateTime? | 發布時間（發布時自動設定） |
| CreatedAt | DateTime | 建立時間，自動設定 |
| UpdatedAt | DateTime | 最後更新時間，自動設定 |

**關聯**：Article → Category（多對一）；Article → IdentityUser（多對一，AuthorId）

## 業務規則

- Category.Slug 系統唯一（跨所有分類）
- Article.Slug 系統唯一（跨所有文章）；自動產生時重複則加 `-2`、`-3`；手動輸入重複則回傳 409 錯誤
- 分類深度最多兩層（ParentId 的 ParentId 必須為 null）
- 刪除分類前 MUST 檢查是否有 Article 參照（CategoryId），有則禁止刪除（回傳 409）
- IsPublished 改為 true 時自動設定 PublishedAt = DateTime.UtcNow（若尚未設定）
- 前台查詢只返回 IsPublished = true 的文章

## State Transitions（Article）

```
草稿（IsPublished=false）
    ↓ 管理員發布
已發布（IsPublished=true, PublishedAt 已設定）
    ↓ 管理員取消發布
草稿（IsPublished=false, PublishedAt 保留）
```

## Migration

名稱：`Stage2_ContentSchema`
新增：Categories 表、Articles 表
外鍵：Articles.CategoryId → Categories.Id；Articles.AuthorId → AspNetUsers.Id
索引：Slug（唯一索引）on both tables；Articles.IsPublished、Articles.PublishedAt（查詢效能）
