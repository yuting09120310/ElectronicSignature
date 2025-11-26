# 電子簽核系統 (Electronic Signature System)

ASP.NET Core MVC (.NET 8) + MySQL 企業內部電子簽核系統

## 系統特色

- ✅ Cookie-based 身份驗證與角色授權
- ✅ 響應式側邊欄導航 (依角色顯示功能)
- ✅ 可視化表單設計器 (拖拉式 Form Builder)
- ✅ 動態簽核流程引擎
- ✅ 完整的審核歷程記錄
- ✅ 附件上傳支援
- ✅ 現代化美觀UI設計

## 技術棧

- **後端**: ASP.NET Core MVC (.NET 8)
- **資料庫**: MySQL 8.0
- **ORM**: Entity Framework Core with MySQL connector
- **密碼加密**: BCrypt.Net
- **前端**: Bootstrap 5 + Bootstrap Icons + jQuery

## 資料庫連線

```
Server=alexdb.neko-meow.com
Port=3307
Database=ElectronicSignature
User=pos_user
Password=Alex0310
```

## 快速開始

### 1. 初始化資料庫

執行 `Database/init.sql` 以建立資料表與初始資料:

```bash
mysql -h alexdb.neko-meow.com -P 3307 -u pos_user -pAlex0310 < Database/init.sql
```

### 2. 還原套件

```bash
cd ElectronicSignature
dotnet restore
```

### 3. 執行專案

```bash
dotnet run
```

或使用 Visual Studio/Rider 開啟 `ElectronicSignature.sln` 並按 F5

### 4. 訪問系統

瀏覽器開啟: `https://localhost:5001` 或 `http://localhost:5000`

## 預設帳號

| 帳號 | 密碼 | 角色 | 說明 |
|------|------|------|------|
| admin | password | Admin | 系統管理員 |
| manager | password | Manager | 部門經理 |
| user | password | User | 一般使用者 |
| ceo | password | Admin | 總經理 |

## 系統功能

### 一般使用者功能

1. **新增表單**: 選擇範本並填寫表單內容
2. **待簽核表單**: 查看需要審核的表單
3. **歷史表單**: 檢視已送出表單與簽核進度
4. **關於部門**: 查看個人資訊、所屬部門、主管資訊

### 管理員額外功能

1. **製作表單**: 視覺化表單設計器
   - 拖拉式欄位設計
   - 支援多種欄位類型 (文字、數字、日期、下拉選單、檔案等)
   - 設定簽核流程
   - 預覽功能

2. **部門管理**: 新增/編輯/刪除部門

3. **人員管理**: 
   - 建立/編輯使用者
   - 指派部門
   - 設定主管權限

## 簽核流程引擎特色

### 動態流程

- StageOrder 決定簽核順序
- 可指定特定使用者或部門主管
- 支援退回、加簽、核准、駁回

### 管轄單位規則

系統自動檢查並新增管轄單位主管簽核:

- 會計部/財務部/資訊部主管 → 總經理單位
- 企劃部/業務部主管 → 董事長單位

### 審核動作

- **Approve**: 核准並進入下一關
- **Reject**: 駁回表單
- **Return**: 退回申請人修改
- **AddSign**: 加簽給其他人

## 專案結構

```
ElectronicSignature/
├── Controllers/          # MVC Controllers
│   ├── AccountController.cs
│   ├── ApprovalController.cs
│   ├── DepartmentController.cs
│   ├── FormController.cs
│   ├── FormDesignerController.cs
│   ├── HomeController.cs
│   └── UserController.cs
├── Data/
│   └── ApplicationDbContext.cs
├── Database/
│   └── init.sql         # 資料庫初始化腳本
├── Models/              # 資料模型
├── Services/
│   └── FormFlowService.cs    # 簽核流程引擎
├── ViewModels/          # View Models
├── Views/               # Razor Views
│   ├── Account/
│   ├── Approval/
│   ├── Department/
│   ├── Form/
│   ├── FormDesigner/
│   ├── Home/
│   ├── User/
│   └── Shared/
│       └── _Layout.cshtml
├── wwwroot/            # 靜態檔案
├── appsettings.json
└── Program.cs
```

## 範例表單模板

系統預設包含兩個範例表單:

### 1. 請購單

包含欄位:
- 申請人資訊 (姓名、部門、日期)
- 採購資訊 (品名、數量、單價、總金額、供應商)
- 用途說明與備註

簽核流程:
1. 部門主管審核
2. 財務部審核
3. 總經理核准

### 2. 請假單

包含欄位:
- 員工資訊 (姓名、員工編號、部門)
- 請假資訊 (假別、起迄日期、天數)
- 事由說明
- 聯絡方式與職務代理人
- 證明文件附件

簽核流程:
1. 直屬主管審核
2. 人資部審核

## 開發注意事項

### 密碼雜湊

使用 BCrypt.Net 進行密碼加密:

```csharp
var hash = BCrypt.Net.BCrypt.HashPassword("password");
var verified = BCrypt.Net.BCrypt.Verify("password", hash);
```

### 表單 JSON Schema 格式

```json
{
  "Title": "表單標題",
  "Fields": [
    {
      "Name": "fieldName",
      "Type": "text|number|date|select|textarea|file|checkbox|radio",
      "Label": "欄位標籤",
      "Required": true,
      "Placeholder": "提示文字",
      "Options": ["選項1", "選項2"]
    }
  ]
}
```

## 測試建議

建議測試流程:

1. 以 admin 登入 → 製作表單模板
2. 以 user 登入 → 填寫並送出表單
3. 以 manager 登入 → 審核表單
4. 測試退回、加簽功能
5. 檢查歷史記錄與審核軌跡

## 授權

MIT License

## 作者

開發團隊
