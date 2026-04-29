# Feature Specification: 電商核心模組（購物車 + 訂單）

**Feature Branch**: `004-ecommerce`
**Created**: 2026-04-30
**Status**: Draft
**Input**: 消費者在前台以 Vue 3 CDN 操作購物車（加入、修改數量、移除）；結帳時建立訂單並扣減庫存。管理員在後台 Vue CLI 介面查看訂單列表，並更新訂單狀態。

## User Scenarios & Testing

### User Story 1 - 消費者操作購物車 (Priority: P1)

已登入的消費者可在商品詳細頁加入商品至購物車，並在購物車頁面調整數量或移除商品。未登入時加入購物車應引導至登入。

**Why this priority**: 購物車是電商流程的入口，沒有它就無法結帳。

**Independent Test**: 加入商品後購物車件數正確顯示於 Header；同一商品加入兩次，CartItem 數量累加而非新增一行；調整數量、移除商品後立即反映。

**Acceptance Scenarios**:

1. **Given** 未登入消費者在商品詳細頁，**When** 點「加入購物車」，**Then** 重導至登入頁（含 returnUrl 返回商品頁）
2. **Given** 已登入消費者加入商品，**When** 同一商品再加入一次，**Then** CartItem 數量累加，不新增新行
3. **Given** 購物車有商品，**When** 消費者更改數量（1–99），**Then** 數量即時更新，Header icon 件數同步
4. **Given** 購物車有商品，**When** 消費者移除某商品，**Then** 該 CartItem 刪除，購物車件數更新
5. **Given** 單一商品數量嘗試超過 99 件，**Then** 顯示上限錯誤，不允許超過

---

### User Story 2 - 消費者結帳與建立訂單 (Priority: P1)

消費者在結帳頁填寫收件資訊並送出，系統驗證庫存後建立訂單、扣減庫存、清空購物車。

**Why this priority**: 結帳是電商變現的核心，是 US1 的直接後續。

**Independent Test**: 正常結帳後訂單建立、庫存扣減、購物車清空；庫存不足時整筆拒絕，購物車保留。

**Acceptance Scenarios**:

1. **Given** 購物車有商品，消費者填入姓名/電話/地址，**When** 送出結帳，**Then** 訂單建立（Pending 狀態）、庫存扣減、購物車清空，跳轉至訂單確認頁
2. **Given** 結帳時某商品庫存不足，**When** 送出，**Then** 整筆拒絕，購物車不清空，顯示「商品 X 庫存不足」
3. **Given** 購物車為空，**When** 嘗試進入結帳頁，**Then** 重導至商品列表
4. **Given** 訂單建立成功，**Then** OrderItem 記錄當時的商品名稱與單價（快照），事後商品更動不影響訂單記錄

---

### User Story 3 - 消費者查看訂單歷史 (Priority: P2)

已登入消費者可在帳號頁面查看自己的歷史訂單列表與單筆訂單詳情。

**Why this priority**: 訂單查詢是購後服務的基礎，不影響購買流程本身。

**Independent Test**: `/account/orders` 只顯示當前登入消費者的訂單；他人訂單不可見。

**Acceptance Scenarios**:

1. **Given** 消費者有 3 筆訂單，**When** 訪問 `/account/orders`，**Then** 顯示 3 筆，含訂單編號、狀態、金額、日期
2. **Given** 消費者嘗試訪問他人訂單 ID，**Then** 回傳 403 或 404

---

### User Story 4 - 管理員查看與管理訂單 (Priority: P2)

管理員在後台查看全部訂單，可依狀態篩選，並將訂單推進至下一合法狀態。

**Why this priority**: 訂單管理是後台運營的基礎，依賴前台先有訂單資料。

**Independent Test**: 管理員可將 Pending → Paid；嘗試 Shipped → Cancelled 被拒絕並回傳錯誤。

**Acceptance Scenarios**:

1. **Given** 管理員在後台訂單列表，**When** 篩選「Pending」，**Then** 只顯示待付款訂單
2. **Given** Pending 訂單，**When** 管理員更新為 Paid，**Then** 狀態更新成功
3. **Given** Shipped 訂單，**When** 管理員嘗試更新為 Cancelled，**Then** 拒絕並顯示「該狀態不允許取消」

---

### Edge Cases

- 結帳過程中（送出後到 DB 寫入前）庫存被他人搶購耗盡：Transaction 保護，整筆 Rollback
- 購物車中的商品在結帳前被下架：結帳時驗證商品 IsActive，下架商品拒絕結帳
- 消費者登出後重新登入：購物車資料保留（存 DB，不隨 Session 消失）

## Requirements

### Functional Requirements

- **FR-001**: 已登入消費者 MUST 能從商品詳細頁加入商品至購物車；未登入時 MUST 重導至登入頁
- **FR-002**: 同一商品加入購物車時 MUST 累加數量（不重複建立 CartItem）
- **FR-003**: 購物車單一商品數量 MUST 在 1–99 之間；超過 99 MUST 拒絕並提示
- **FR-004**: 消費者 MUST 能更改 CartItem 數量或移除 CartItem
- **FR-005**: Header MUST 即時顯示購物車總件數（Vue CDN 嵌入 MVC Layout）
- **FR-006**: 結帳頁（`/checkout`）MUST 顯示購物車摘要（商品、數量、小計）與收件資訊表單
- **FR-007**: 結帳送出後，系統 MUST 在單一 Transaction 中完成：庫存驗證 → 扣減 → 建立訂單 → 清空購物車
- **FR-008**: 庫存不足時 MUST 整筆拒絕結帳，購物車不清空，錯誤訊息 MUST 指出哪個商品庫存不足
- **FR-009**: OrderItem MUST 記錄下單當時的商品名稱與單價（快照）
- **FR-010**: 下架商品在結帳驗證時 MUST 被拒絕
- **FR-011**: 訂單狀態轉換 MUST 遵循：Pending→Paid / Cancelled；Paid→Shipped / Cancelled；Shipped→Done；Done / Cancelled 為終態
- **FR-012**: 消費者 MUST 只能查看自己的訂單；嘗試存取他人訂單 MUST 回傳 403
- **FR-013**: 管理員 MUST 能在後台查看全部訂單（含狀態篩選）並更新訂單狀態

## Clarifications

### Session 2026-04-30

- Q: 結帳成功後跳轉至哪個頁面？ → A: `/account/orders/{id}` 訂單詳情頁（顯示完整訂單內容、商品快照、收件資訊）
- Q: 訂單取消後庫存是否恢復？ → A: Demo 不恢復庫存；取消僅更改訂單狀態，庫存由管理員手動調整

### Key Entities

- **ShoppingCart**: Id, UserId (IdentityUser), CreatedAt
- **CartItem**: Id, CartId, ProductId, Quantity
- **Order**: Id, UserId, Status (enum: Pending/Paid/Shipped/Done/Cancelled), RecipientName, RecipientPhone, ShippingAddress, TotalAmount, CreatedAt, UpdatedAt
- **OrderItem**: Id, OrderId, ProductId, ProductName (快照), UnitPrice (快照), Quantity

## Success Criteria

### Measurable Outcomes

- **SC-001**: 消費者可在 3 分鐘內完成「加入購物車 → 填寫收件資訊 → 訂單建立確認」的完整流程
- **SC-002**: 庫存扣減與購物車清空 100% 在同一 Transaction 中完成（不存在部分成功狀態）
- **SC-003**: 庫存不足時 100% 整筆拒絕，購物車 0% 被清空
- **SC-004**: 訂單狀態非法轉換（如 Shipped → Cancelled）100% 被拒絕並回傳明確錯誤
- **SC-005**: 消費者訂單資料隔離 100% 有效：消費者 A 無法查看消費者 B 的訂單

## Assumptions

- Demo 不實作金流整合，訂單建立後直接為 Pending 狀態（付款狀態由管理員手動更新）
- Demo 不寄發確認 Email（Stage 5 視需求加入）
- 收件資訊不做格式驗證（電話號碼、地址格式皆為自由文字）
- 購物車資料以使用者 ID 關聯，同一使用者在不同裝置共用同一購物車
- 一個使用者同時只有一個有效購物車（GetOrCreate 模式）
- 前台購物車互動以 Vue 3 CDN 嵌入 MVC，不使用獨立 SPA
- 訂單取消後庫存不自動恢復（Demo 簡化，管理員手動補庫存）
- 結帳成功後跳轉至 `/account/orders/{id}` 訂單詳情頁

## 已知限制（Demo）

> **庫存競爭條件（Race Condition）**：庫存扣減使用「建立訂單前驗證」的樂觀策略，
> 高並發下（兩個使用者同時結帳同一商品的最後庫存）可能出現超賣。
> Demo 規模（單一開發者環境）下此風險可接受。
> 生產環境應使用資料庫行鎖（`SELECT FOR UPDATE`）或 EF Core 樂觀鎖（RowVersion）。
>
> 此為 `/speckit-analyze` 於 Stage 5 識別的已知限制，在此明確文件化。
