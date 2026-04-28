# Quickstart: 使用者認證系統

## 環境準備

```bash
dotnet tool install --global dotnet-ef   # 若尚未安裝
```

確認 `appsettings.Development.json` 存在且包含：

```json
{
  "ConnectionStrings": {
    "Default": "Data Source=data/luminos.db"
  },
  "SeedAdmin": {
    "Email": "admin@luminos.com",
    "Password": "Admin@1234"
  }
}
```

## 建立資料庫

```bash
cd src/Luminos.Web
dotnet ef migrations add Stage1_InitialSchema --project ../Luminos.DAL
dotnet ef database update
```

## 啟動應用程式

```bash
dotnet run --project src/Luminos.Web
```

## 驗收測試

### 消費者流程
1. 訪問 `https://localhost:PORT/account/register`
2. 填入新 Email + 密碼（至少 6 字元）→ 送出
3. 確認跳轉至首頁，且導覽列顯示登入狀態

### 管理員流程
1. 訪問 `https://localhost:PORT/admin/login`
2. 輸入 `admin@luminos.com` / `Admin@1234` → 登入
3. 確認跳轉至 `/admin/dashboard`
4. 開新分頁訪問 `/admin/dashboard`（未登入狀態）→ 確認被重導至 `/admin/login`

### 資料庫重建測試
```bash
dotnet ef database drop --project src/Luminos.DAL --startup-project src/Luminos.Web
dotnet ef database update --project src/Luminos.DAL --startup-project src/Luminos.Web
dotnet run --project src/Luminos.Web   # Seed Data 自動重建
```
