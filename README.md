# 🏫 CampusBazaar - 校園一手掌握二手市集

CampusBazaar 是一個專為大學生設計的二手資源循環平台。透過模組化的 MVC 架構與雲端部署，解決了校內傳統交易資訊碎片化、缺乏庫存保障與交易風險高等問題。

## 🚀 專案狀態：部署完成 (Azure)

---

## 📌 一、 背景與動機

隨著大學生生活需求變動，教科書、宿舍家具、電子產品等物資流轉需求極高。現有的校園交流管道（如 Dcard、Facebook 社團）存在以下痛點：

1. **資訊碎片化**：貼文容易被刷掉，缺乏系統化分類與搜尋。
2. **交易缺乏保障**：無法即時確認庫存，易發生一物多賣糾紛。
3. **身份驗證缺失**：難以限制校內人士使用，增加詐騙風險。

因此，本專案建構了一個校園專屬市集，整合高併發庫存控制與動態權限系統，打造安全且高效的循環經濟平台。

---

## 🎯 二、 專案亮點與技術邏輯

* **樂觀鎖定機制 (Optimistic Locking)**：使用 Entity Framework Core `[Timestamp] RowVersion`
  欄位，確保熱門商品在多人同時搶購時，僅有第一筆交易成功，徹底防止超賣。
* **電商級狀態機**：嚴謹定義 `ProductStatus` 與 `OrderStatus`，確保商品從「上架 -> 已下訂 -> 已售出」的狀態轉換具備一致性。
* **動態權限分流 (Role-Based)**：利用 ASP.NET Core Identity，買家可透過一鍵升級流程即時解鎖賣家後台權限，無需重新登入。
* **系統上帝視角 (Admin Dashboard)**：透過資料庫端聚合運算 (CountAsync/SumAsync)，確保儀表板在面對龐大交易數據時，依然具備毫秒級的響應速度。

---

## 🛠️ 三、 技術棧 (Tech Stack)

* **開發框架**：.NET 10.0 (C# 13)
* **資料庫**：Entity Framework Core 10.0 + **Azure SQL Database**
* **身份驗證**：ASP.NET Core Identity (Role-Based Access Control)
* **前端渲染**：Bootstrap 5 + Razor Pages/Views
* **開發工具**：JetBrains Rider

---

## 📂 四、 系統架構概念



---

## 👥 五、 身份組架構

| 角色                | 權限範圍                     |
|:------------------|:-------------------------|
| **訪客 (Guest)**    | 僅能瀏覽商品，無下單權限。            |
| **一般買家 (Buyer)**  | 可進行商品結帳、查看個人歷史訂單。        |
| **校園賣家 (Seller)** | 可進行商品 CRUD、管理個人賣場銷售訂單。   |
| **平台管理員 (Admin)** | 可進行會員封鎖、違規商品強制下架、全站報表查閱。 |

---

## 📂 六、 系統檔案結構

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
│       │   ├── ProductManagementController.cs <-- 商品上架/下架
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

## 🎮 七、 系統實測 (Demo)

系統已於 Azure 部署，並內建自動初始化腳本，可直接使用以下帳號進行流程測試：

* **網址**：`https://campus-bazaar.azurewebsites.net`
* **登入密碼**：`Demo123!`
* **管理員**：`admin@campus.edu.tw`
* **賣家**：`seller@campus.edu.tw`
* **買家**：`buyer@campus.edu.tw`

> **注意**：系統啟動時會自動進行資料庫遷移與初始化。若您是第一次啟動，請稍候約 10~30 秒，待 Azure SQL 建表完成後即可登入。

---

## 💡 八、 開發筆記

* **為什麼用樂觀鎖？**：防止在 Azure SQL 的高併發場景下，出現庫存扣減不一致的 Race Condition。
* **圖片存哪？**：本專案採用 Unsplash 外部圖片連結存儲，確保首頁載入速度。
* **資料庫初始化**：專案啟動時會偵測資料庫狀態，若為全新環境，會自動載入預設的商品分類、測試帳號與 Demo 假資料。