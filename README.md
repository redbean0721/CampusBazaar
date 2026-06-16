# 🏫 校園一手掌握 - 模組化校園二手交易市集 (CampusBazaar)

## 📌 一、 背景與動機

隨著大學生校內生活需求的變動，教科書、宿舍家具、電子產品等物資的流轉需求極高。現有的校園交流管道（如 Dcard 校版、Facebook
交流社團）存在三大痛點：

1. **資訊碎片化**：商品貼文容易被刷掉，缺乏系統化的分類與搜尋。
2. **交易缺乏保障**：無法即時確認庫存狀態，容易發生一物多賣的糾紛。
3. **身份驗證缺失**：無法有效限制只有校內人士參與，增加詐騙風險。

因此，本專案旨在建構一個類似 「7-11 賣貨便」的校園專屬二手市集平台，整合高併發庫存控制與動態權限升級機制，提供校內師生一個安全、直覺且高效的物資循環平台。

---

## 🎯 二、 專案目的

1. **電商級狀態機架構**：實現從「商品上架 -> 買家下單 -> 庫存扣減 -> 訂單生成」的完整電商交易履歷。
2. **高防禦性動態權限**：設計「買家」與「賣家」的分離權限，模擬真實電商平台的「開通賣場」業務流程。
3. **高併發資料一致性**：核心庫存採用**樂觀併發控制 (Optimistic Concurrency Control)**，確保熱門商品（如期末二手
   iPhone、熱門原文書）在多人同時搶購時絕不超賣。

---

## 🛠️ 三、 開發方法與技術棧

本專案採用 **MVC (Model-View-Controller)** 架構進行模組化開發：

* **開發框架**：.NET 10.0 (C# 13)
* **資料庫架構**：Entity Framework Core 10.0 搭配 **Azure SQL Database** (雲端託管)
* **身分驗證**：ASP.NET Core Identity (基於 Role-Based 角色權限控制)
* **前端介面**：Bootstrap 5 + Razor Views (動態視圖渲染)
* **容器化部署**：Docker (Linux 容器環境整合)(開發時使用)

---

## 👥 四、 身份組與權限架構

平台針對不同使用者設計了嚴格的權限隔離牆：

| 角色 (Role)         | 說明              | 權限範圍                                          |
|-------------------|-----------------|-----------------------------------------------|
| **訪客 (Guest)**    | 未登入之使用者（非正式角色）。 | 僅能瀏覽首頁、商品列表、商品詳情。無法下單。                        |
| **一般買家 (Buyer)**  | 正式會員，預設註冊之身份組。  | 具備訪客權限，並可操作購物車、建立訂單、查看個人買家訂單。                 |
| **賣家 (Seller)**   | 完成「賣家開通」流程的會員。  | 具備買家所有權限，並解鎖「賣家後台」，可進行商品上架、修改、查看賣場銷售訂單。       |
| **平台管理員 (Admin)** | 系統最高權限擁有者。      | 具備全站管理權限，可進入「系統總後台」，進行違規商品強制下架、會員權限變更與全站報表查閱。 |

---

## 📂 五、 系統目錄與檔案架構 (System Directory)

專案結構依據職責分離（SoC）原則設計如下：

```text
CampusBazaar/   <-- 專案根目錄
│
├── Areas/
│   ├── Admin/                           <-- ⚙️ 平台管理員總後台
│   │   ├── Controllers/
│   │   │   ├── DashboardController.cs   <-- 數據大盤
│   │   │   └── UsersController.cs       <-- 會員審查、強制下架
│   │   └── Views/
│   │
│   └── Seller/                          <-- 🛒 賣家後台 (賣貨便模式)
│       ├── Controllers/
│       │   ├── ProductManagementController.cs <-- 商品上架/修改
│       │   └── SalesOrdersController.cs       <-- 處理別人跟我買的訂單
│       └── Views/
│
├── Controllers/                         <-- 🧑 前台控制器 (訪客與買家)
│   ├── HomeController.cs                <-- 市集首頁
│   ├── ProductsController.cs            <-- 商品瀏覽與詳情
│   └── OrderController.cs               <-- 買家結帳與下單
│
├── Data/
│   ├── ApplicationDbContext.cs          <-- EF Core 資料庫上下文 (Unique/Index 設定)
│   └── DbInitializer.cs                 <-- Azure SQL 資料初始化腳本
│
├── Models/                              <-- 🗃️ 資料庫實體模型
│   ├── ApplicationUser.cs               <-- 擴充會員欄位 (學號、是否開通賣家)
│   ├── Category.cs                      <-- 商品分類 (教科書、3C、生活用品)
│   ├── Product.cs                       <-- 商品主檔 (含 RowVersion 樂觀鎖)
│   ├── Order.cs                         <-- 訂單主檔
│   └── OrderItem.cs                     <-- 訂單明細
│
├── ViewModels/                          <-- 📋 前端傳輸專用模型
│   └── ProductDetailViewModel.cs
│
├── Views/                               <-- 🎨 前台 Razor 網頁畫面
│   ├── Shared/
│   │   ├── _Layout.cshtml               <-- 買家/訪客導覽列
│   │   └── _LoginPartial.cshtml         <-- 登入狀態控制
│   └── ...
│
├── appsettings.json                     <-- Azure SQL Server 連線字串設定
└── Program.cs                           <-- 核心服務註冊管道 (Pipeline)

```

---

1. **樂觀鎖防止商品超賣**：在 `Product` 模型中加入 `[Timestamp] byte[] RowVersion`
   。當兩位同學同時爭奪最後一本「資訊管理導論」原文書時，只有一位能下單成功，另一位會被 EF Core 攔截並友善提示，完美保護 Azure
   資料庫不鎖表。
2. **無縫權限升級**：一般買家在點擊「開通賣家」按鈕後，後端透過 `UserManager.AddToRoleAsync(user, "Seller")` 即時更新其身分，並重新整理其
   Cookie 權限，無需重新登入即可解鎖左側的「賣家專屬管理後台」。