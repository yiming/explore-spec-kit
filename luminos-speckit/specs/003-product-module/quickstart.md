# Quickstart: 商品管理模組

## 資料庫更新

```bash
cd luminos-speckit
dotnet ef migrations add Stage3_AddCategoryType --project src/Luminos.DAL --startup-project src/Luminos.Web
dotnet ef migrations add Stage3_ProductSchema --project src/Luminos.DAL --startup-project src/Luminos.Web
dotnet ef database update --project src/Luminos.DAL --startup-project src/Luminos.Web
```

## 啟動服務

**終端機 1 — .NET 後端**
```bash
dotnet run --project src/Luminos.Web
```

**終端機 2 — Vue 後台**
```bash
cd src/Luminos.Admin && npm run dev
```

## 驗收測試

### 後台商品管理
1. 登入 `/admin`，進入商品管理
2. 新增商品：名稱「測試商品」、價格 299、庫存 10、選擇商品分類
3. 上傳 2 張圖片（JPG，<2MB）
4. 確認商品出現在列表，主圖（SortOrder=0）正確顯示
5. 嘗試上傳 3MB 圖片 → 應顯示錯誤
6. 切換下架 → 前台確認消失

### 前台商品瀏覽
1. 訪問 `/products` → 確認只顯示上架商品，每頁 12 筆
2. 切換「價格由低到高」排序 → 確認商品重新排列
3. 選擇商品分類篩選 → 只顯示該分類商品
4. 點入商品詳細頁：確認圖片輪播可切換、價格正確顯示
5. 庫存改為 0 後：確認「已售完」顯示，按鈕禁用
6. 訪問下架商品 URL → 確認 404

### Migration 重建測試
```bash
dotnet ef database drop --project src/Luminos.DAL --startup-project src/Luminos.Web
dotnet ef database update --project src/Luminos.DAL --startup-project src/Luminos.Web
dotnet run --project src/Luminos.Web  # Admin Seed Data 自動重建
```
