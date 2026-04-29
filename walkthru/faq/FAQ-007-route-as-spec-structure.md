# FAQ-007：Spec.Kit 的兩種目錄結構：編號線性 vs 階層式

> **注意**：「編號線性」是 Spec.Kit 的原生預設；「階層式」是本 FAQ 系列自訂的分類名稱，非 Spec.Kit 官方術語。

---

## 兩種結構概覽

### 編號線性（Spec.Kit 預設）

```
specs/
├── 001-user-auth/
├── 002-content-module/
├── 003-product-module/
└── 004-ecommerce/
```

骨架來自**開發順序**。每次 `/speckit:specify` 自動掃描 `specs/` 取下一個編號，建立新目錄。

### 階層式

```
specs/
├── account/
├── product/
├── order/
└── inventory/
    ├── receiving/
    └── outbound/
```

骨架來自**路由設計（業務地圖）**。目錄結構在專案開始時就定案，每次迭代是選一個空目錄來填內容。

---

## 根本差異

| | 編號線性 | 階層式 |
|--|---------|--------|
| 骨架來自 | 開發順序 | 路由設計（業務地圖）|
| 新增 spec 時 | 建立新東西 | 填一個洞 |
| 進度感知 | 看編號到幾了 | 看哪些目錄還是空的 |
| 路由與 spec 的關係 | 各自獨立 | 同一件事的兩種表達 |
| 適合階段 | 初始建構、功能依序開發 | 架構先行、長期迭代維護 |

---

## 階層式的核心觀念

### 路由是業務邏輯的對外宣告

> 路由設計好了，spec 的位置自然就確定了。
> 如果兩者對不上，問題在路由，不在 spec。

路由不是實作細節，而是系統對外宣告「它提供哪些業務能力、在哪裡」。
這個宣告應該在 spec 階段之前就確定。

### Spec 邊界由業務邏輯決定，不由 URL 深度決定

**同一份 spec**：同一業務 domain 的不同介面

`/product` 和 `/admin/product` 業務規則共用，只是使用者角色不同（消費者看、管理員管）。
→ 一份 `specs/product/spec.md` 涵蓋前後台。

**各自一份 spec**：獨立的業務流程

`/inventory/receiving`（進貨）和 `/inventory/outbound`（出庫）actor 不同、規則不同、資料流不同。
→ `specs/inventory/receiving/` 和 `specs/inventory/outbound/` 各自一份。

| 情況 | 結果 |
|------|------|
| 業務規則共用，只是呈現角色不同 | 同一份 spec |
| 不同 actor、不同規則、不同資料流 | 各自一份 spec |
| 路由層級對不上業務邊界 | 路由本身需要重新設計 |

### 「填洞」的心智模型

階層式的工作方式：

```
專案開始（路由定案，建立完整骨架）：

specs/
├── account/          □ 空的
├── product/          □ 空的
├── order/            □ 空的
└── inventory/
    ├── receiving/    □ 空的
    └── outbound/     □ 空的

每次迭代，選一個洞來填：

specs/
├── account/          ✓ 已填
├── product/          ← 這次填這個
├── order/            □ 空的
└── inventory/
    ├── receiving/    □ 空的
    └── outbound/     □ 空的
```

哪個目錄有 `spec.md` 就是做完的，哪個是空的就是待做的，進度不需要另外維護。

---

## 調整後的開發流程（階層式）

```
業務知識整理（docs/domain/summaries/）
        ↓
路由設計（整個 navigation tree 定案）  ← 一次性的架構決策
  └→ 建立 specs/ 完整骨架（空目錄）
        ↓
每次迭代：選一個空目錄
  └→ /speckit:specify SPECIFY_FEATURE_DIRECTORY=specs/xxx/yyy/
        ↓
clarify → plan → tasks → implement → 回補 spec
        ↓
下一個洞
```

---

## 對 Spec.Kit 工具的影響

### 唯一的摩擦點

`/speckit:specify` 預設自動產生 `specs/NNN-name/`。階層式下這個機制不適用，需要明確指定路徑：

```
/speckit:specify SPECIFY_FEATURE_DIRECTORY=specs/inventory/receiving
  描述：管理員登錄商品入庫數量...
```

若忘記指定，工具會在 `specs/` 根目錄自動建立 `005-xxx/`，破壞路由結構。
**建議在 CLAUDE.md 的開發守則中加一條提醒。**

### 下游指令完全不受影響

`/speckit:plan`、`/speckit:tasks`、`/speckit:implement` 全部讀 `.specify/feature.json` 定位當前功能目錄，對路徑層數沒有任何預設，2–3 層都能正常運作。

---

## 如果路由與 spec 對不上

| 原因 | 解法 |
|------|------|
| 路由是實作完才決定的 | 把路由設計提前到 spec 之前 |
| 路由以 HTTP 動作命名（create/edit/delete） | 改以業務語言命名，spec 以 domain 為單位而非動作 |
| 前後台路由命名不一致 | 統一命名，確保 `/X` 和 `/admin/X` 對應關係顯而易見 |
| 路由層級比業務邊界細 | spec 合併，不需要每個 endpoint 一份 spec |

路由對不上 spec，是業務切割沒做清楚的徵兆，回頭修路由，不是將就 spec 結構。

---

## 選哪種結構？

| 情境 | 建議 |
|------|------|
| 全新專案、功能依序建構、團隊習慣 Spec.Kit 預設 | 編號線性 |
| 架構先行、長期迭代、URL 是主要導航語言 | 階層式 |
| 混合（前期線性、穩定後轉換） | 可行，但轉換時需重整 specs/ 目錄，成本不低 |
