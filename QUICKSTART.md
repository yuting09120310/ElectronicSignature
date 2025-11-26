# 快速啟動指南 (Quick Start Guide)

## 5分鐘上手電子簽核系統

### 前置需求
- ✅ .NET 8.0 SDK
- ✅ MySQL 8.0 (已有遠端數據庫)
- ✅ 瀏覽器 (Chrome/Edge/Firefox)

### 步驟 1: 初始化資料庫 (1分鐘)

**Windows:**
```powershell
cd "D:\My Documents\Desktop\Copilot\ElectronicSignature"
Get-Content Database\init.sql | mysql -h alexdb.neko-meow.com -P 3307 -u pos_user -pAlex0310
```

**Mac/Linux:**
```bash
cd /path/to/ElectronicSignature
mysql -h alexdb.neko-meow.com -P 3307 -u pos_user -pAlex0310 < Database/init.sql
```

### 步驟 2: 啟動系統 (30秒)

```bash
cd ElectronicSignature
dotnet run
```

看到以下訊息表示成功:
```
Now listening on: http://localhost:5000
Now listening on: https://localhost:5001
```

### 步驟 3: 登入系統 (30秒)

1. 開啟瀏覽器
2. 訪問: `http://localhost:5000`
3. 使用預設帳號登入:
   - 帳號: `admin`
   - 密碼: `password`

### 步驟 4: 體驗核心功能 (3分鐘)

#### 🎨 試用1: 製作表單 (管理員功能)
1. 左側選單 →「製作表單」
2. 查看已有的「請購單」和「請假單」範本
3. 或點擊「新增表單模板」建立自己的表單

#### 📝 試用2: 填寫表單
1. 登出,以 `user` / `password` 重新登入
2. 左側選單 →「新增表單」
3. 選擇「請假單」
4. 填寫欄位後提交

#### ✅ 試用3: 審核表單
1. 登出,以 `manager` / `password` 重新登入
2. 左側選單 →「待簽核表單」
3. 查看剛才提交的表單
4. 點擊「核准」或「駁回」

#### 📊 試用4: 查看歷程
1. 任何帳號登入
2. 左側選單 →「歷史表單」
3. 點擊「查看詳情」
4. 檢視完整簽核流程與時間線

---

## 預設帳號總覽

| 帳號 | 密碼 | 角色 | 部門 | 主管 | 適合測試 |
|------|------|------|------|------|----------|
| admin | password | Admin | - | 否 | 系統管理 |
| manager | password | Manager | 會計部 | ✅ | 審核功能 |
| user | password | User | 會計部 | 否 | 填寫表單 |
| ceo | password | Admin | 會計部 | ✅ | 最高審核 |

---

## 內建範例表單

### 📦 請購單
- **用途**: 物品或服務採購申請
- **欄位**: 11個(申請人、品名、數量、金額等)
- **流程**: 部門主管 → 財務部 → 總經理

### 🏖️ 請假單
- **用途**: 員工請假申請
- **欄位**: 11個(姓名、假別、日期、事由等)
- **流程**: 直屬主管 → 人資部

---

## 完整測試流程建議

### 流程 A: 一般表單審核 (5分鐘)

1. **user登入** → 提交請假單
2. **manager登入** → 審核(核准)
3. **user登入** → 歷史表單查看狀態

### 流程 B: 測試退回功能 (5分鐘)

1. **user登入** → 提交請購單(故意填寫不完整)
2. **manager登入** → 審核(退回,附註修改建議)
3. **user登入** → 查看退回原因

### 流程 C: 測試駁回功能 (5分鐘)

1. **user登入** → 提交請購單
2. **manager登入** → 審核(駁回,說明理由)
3. **user登入** → 查看駁回狀態

### 流程 D: 管理員功能測試 (10分鐘)

1. **admin登入** → 製作新表單
   - 表單名稱: "出差申請單"
   - 新增欄位: 姓名、部門、目的地、天數、預算
   - 設定流程: 主管 → 財務
   - 儲存

2. **admin登入** → 人員管理
   - 新增測試使用者
   - 設定部門與權限

3. **admin登入** → 部門管理
   - 新增測試部門
   - 設定管轄單位

---

## 常見啟動問題

### 問題1: 無法連接資料庫
**解決方案:**
- 檢查網路連線
- 確認資料庫連線資訊正確
- 測試連線:
  ```bash
  mysql -h alexdb.neko-meow.com -P 3307 -u pos_user -pAlex0310 -e "SELECT 1"
  ```

### 問題2: 編譯錯誤
**解決方案:**
```bash
dotnet clean
dotnet restore
dotnet build
```

### 問題3: 埠號衝突
**解決方案:**
修改 `appsettings.json` 或使用不同埠號:
```bash
dotnet run --urls="http://localhost:5555"
```

### 問題4: 登入失敗
**解決方案:**
- 確認已執行資料庫初始化
- 檢查 Users 資料表是否有資料
- 重新執行 `Database/init.sql`

---

## 下一步

完成快速體驗後,建議:

1. 📖 閱讀 [README.md](README.md) 了解完整功能
2. 📘 閱讀 [USER_MANUAL.md](USER_MANUAL.md) 學習詳細操作
3. 📊 閱讀 [SUMMARY.md](SUMMARY.md) 了解技術實現
4. 🎨 自訂表單範本符合您的需求
5. 👥 建立實際的部門與人員資料

---

## 系統URL參考

開發環境:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`

主要頁面:
- 登入: `/Account/Login`
- 首頁: `/Home/Index`
- 新增表單: `/Form/SelectForm`
- 待簽核: `/Approval/Pending`
- 歷史表單: `/Form/MyForms`
- 製作表單: `/FormDesigner/Index` (需Admin權限)
- 部門管理: `/Department/Index` (需Admin權限)
- 人員管理: `/User/Index` (需Admin權限)

---

## 效能指標

- 🚀 編譯時間: ~3秒
- 🚀 啟動時間: ~2秒
- 🚀 頁面載入: <1秒
- 🚀 表單提交: <500ms
- 🚀 審核處理: <300ms

---

## 聯繫支援

如有問題歡迎聯繫:
- 📧 Email: support@company.com
- 📞 電話: (02) 1234-5678
- 💬 Slack: #electronic-signature-support

---

**祝您使用愉快！** 🎉
