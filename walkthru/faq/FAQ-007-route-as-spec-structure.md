# FAQ-007：路由設計應體現業務邏輯，並與 Spec 結構一致

## 核心觀點

> **路由是業務邏輯的對外宣告。**
> 路由設計好了，spec 的位置自然就確定了。
> 如果兩者對不上，問題在路由，不在 spec。

路由不是實作細節，而是系統對外宣告「它提供哪些業務能力、在哪裡」。
這個宣告應該在 spec 階段就確定，而不是等 Controller 寫好才決定。

---

## Spec.Kit 預設結構 vs Route-based 結構

**Spec.Kit 預設（功能線性排列）**：

```
specs/
├── 001-user-auth/
├── 002-content-module/
├── 003-product-module/
└── 004-ecommerce/
```

適合初始開發、功能依序建構的階段。
缺點：迭代時須做「URL → 功能編號」的心智翻譯，降低導航效率。

**Route-based（路由對應 spec 位置）**：

```
specs/
├── account/               ← /account/*
├── product/               ← /product + /admin/product
├── order/                 ← /cart + /checkout + /admin/orders
└── inventory/             ← /admin/inventory/*
    ├── receiving/         ← /admin/inventory/receiving
    └── outbound/          ← /admin/inventory/outbound
```

迭代時看到 URL，直接找到對應 spec，無需翻譯。

---

## 判斷原則：spec 邊界由業務邏輯決定，不由 URL 深度決定

### 同一份 spec：同一業務 domain 的不同介面

`/product` 和 `/admin/product` 雖然是不同路由，但業務規則共用（同一份商品資料、同一套定價邏輯），只是使用者角色不同（消費者看、管理員管）。

```
specs/product/             ← 一份 spec，涵蓋前後台
```

### 各自一份 spec：獨立的業務流程

`/admin/inventory/receiving`（進貨）和 `/admin/inventory/outbound`（出庫）雖然同屬 inventory domain，但 actor 不同、業務規則不同、資料流不同。

```
specs/inventory/
├── receiving/             ← 獨立 spec
└── outbound/              ← 獨立 spec
```

### 判斷依據

| 情況 | 結果 |
|------|------|
| 業務規則共用，只是呈現角色不同 | 同一份 spec |
| 不同 actor、不同規則、不同資料流 | 各自一份 spec |
| 路由層級對不上業務邊界 | **路由本身需要重新設計** |

---

## 路由設計是前置工作，不是實作細節

### 調整後的開發流程

```
業務知識整理（docs/domain/summaries/）
        ↓
路由設計                        ← 在 /speckit:specify 之前完成
  確認每個業務 domain 的路由位置
  路由層級 = spec 資料夾層級
  前後台路由保持一致的對應關係
        ↓
/speckit:specify
（按路由結構建立 spec 目錄）
        ↓
實作
（Controller / View / Vue 路由直接對應，無需二次翻譯）
```

### 路由設計完成的標準

路由設計好之後，應該能直接回答：

- 這個路由對應哪個 spec？（導航方向 A）
- 這個 spec 對應哪些路由？（導航方向 B）
- 前台的 `/X` 和後台的 `/admin/X` 是否對應同一份 spec？

三個問題都能直接回答，路由設計才算完成。

---

## 路由設計是業務切割決策

路由設計那一步，本質上是在用 URL 的語言做「業務 domain 的切割」：

```
/product              → 商品是一個獨立的業務 domain
/inventory/receiving  → 進貨是庫存 domain 下的獨立流程
/inventory/outbound   → 出庫是庫存 domain 下的另一個獨立流程
```

切割決策做好了，後面所有東西都有了天然的對齊基準：

```
路由              spec                  Controller / View        Vue 路由
──────────        ──────────────        ──────────────────        ──────────
/product     ↔   specs/product/    ↔   ProductController     ↔   /product
/admin/product   （同一份 spec）        Admin/ProductController    /admin/product
```

一條線貫穿，不需要任何心智翻譯。

---

## 如果路由與 spec 對不上

路由和 spec 對不上，通常是以下原因之一：

| 原因 | 解法 |
|------|------|
| 路由是實作完才決定的 | 把路由設計提前到 spec 階段之前 |
| 路由層級切得太細（一個 CRUD 動作一個路由） | spec 以業務 domain 為單位，不以 HTTP 動作為單位 |
| 路由命名不反映業務語言（用技術詞彙） | 改用業務語言命名路由 |
| 前後台路由命名不一致 | 統一命名規則，確保 `/X` 和 `/admin/X` 的對應關係顯而易見 |

路由對不上 spec，是業務切割沒做清楚的徵兆，應該回頭修路由，而不是將就 spec 的結構。

---

## 小結

| 觀點 | 說明 |
|------|------|
| 路由的本質 | 業務邏輯的對外宣告，不是實作細節 |
| Spec 結構 | 應與路由層級一致，而非線性編號 |
| Spec 邊界 | 由業務邏輯的凝聚性決定，不由 URL 深度決定 |
| 路由設計時機 | spec 之前，業務知識整理完成後 |
| 對不上時 | 問題在路由，回頭修路由 |
