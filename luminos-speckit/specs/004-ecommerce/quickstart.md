# Quickstart: 電商核心模組

## 資料庫更新

```bash
cd luminos-speckit
dotnet ef migrations add Stage4_EcommerceSchema --project src/Luminos.DAL --startup-project src/Luminos.Web
dotnet ef database update --project src/Luminos.DAL --startup-project src/Luminos.Web
```

## 啟動服務

```bash
dotnet run --project src/Luminos.Web
# 後台 Vue（若需修改）
cd src/Luminos.Admin && npm run dev
```

## 驗收測試

### 購物車流程
1. 未登入，訪問商品詳細頁，點「加入購物車」→ 確認重導至登入頁（含 returnUrl）
2. 登入後，加入商品 A（數量 2）→ Header icon 顯示 2
3. 再加入商品 A（數量 1）→ CartItem.Quantity 變 3，icon 顯示 3（不建新行）
4. 訪問 `/checkout`，確認購物車摘要正確顯示

### 結帳流程
1. 填入姓名、電話、地址，送出 → 訂單建立，跳轉至 `/account/orders/{id}`
2. 確認庫存已扣減（Product.Stock 減少）
3. 確認購物車已清空（Header icon 歸零）
4. 故意讓某商品庫存 = 0，再結帳 → 應看到「商品 X 庫存不足」，購物車保留

### 訂單管理（後台）
1. 登入後台，進入訂單管理
2. 找到 Pending 訂單，更新為 Paid → 成功
3. 找到 Shipped 訂單，嘗試更新為 Cancelled → 應顯示錯誤

### 消費者訂單歷史
1. 訪問 `/account/orders` → 只顯示自己的訂單
2. 點入訂單詳情 → 確認商品名稱/單價為快照（即使事後改了商品也不變）

### Migration 重建
```bash
dotnet ef database drop --project src/Luminos.DAL --startup-project src/Luminos.Web
dotnet ef database update --project src/Luminos.DAL --startup-project src/Luminos.Web
dotnet run --project src/Luminos.Web
```
