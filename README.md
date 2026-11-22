# KGI-TEST

題目選擇: 題目一：權證發行風險監控與避險試算系統
使用技術: WinForm (.net Framework)

## 環境需求

- .NET Framework 4.8
- SQL Server 2019


## 建置步驟
1. 還原DB備份檔 OR 在SQL server 新增一個新DB，並依序執行DBScript資料夾的:
  1-1. Table資料夾裡的 Table_Field_Mapping.sql、Q1\Warrant_Master.sql、Q1\Warrant_Trial_Log.sql
  1-2. OtherScript\Q1_insert_master.sql
2. 用 Visual Studio 開啟 `KGITest.sln` 並建置
3. 複製bin資料夾底下的`dbsetting-template.txt`到同一資料夾，並調整命名為`dbsetting.txt` ，再填入連線字串。目前**暫不支援windows** 驗證登入
- 第1行: sql server 名稱
- 第2行: database name
- 第3行: user id
- 第4行: password
4. 按 F5 執行 or 開啟bin資料夾底下的 `KGITest.exe`

## 操作說明
1. 在 `dbsetting.txt `填寫連線資訊
2. 開啟 `KGITest.exe`
3. 點選Q1按鈕，會開啟Q1的功能視窗
4. 左方grid說明: 顯示權證基本資料
權證代碼(查詢欄位): 輸入關鍵字(區分大小寫)後點選查詢按鈕，會顯示含有該關鍵字的權證基本資料

右方grid說明: 顯示該標的最近10筆試算明細
輸入標的價格後，會試算出理論價值跟避險張數，點選儲存試算結果按鈕會將本次試算結果儲存至資料庫，並顯示於下方grid

## 程式架構
程式分三個project: KGITest、BaseLogicQ1_WarrantSystem。
區分三個project 的契機是因為想要保有可以做其他題目彈性，以此為基礎上，KGITest是初始畫面，類似menu的功能，BaseLogic存放的是共用邏輯，Q1_WarrantSystem則是放要開發的功能。

### KGITest (程式初始畫面)

### BaseLogic (程式共用邏輯)
- GridFuncs.cs --> grid 設定
- SqlFuncs.cs -->  sql連線設定

### Q1_WarrantSystem (題目一的功能畫面與邏輯)
- FormWarrantTrialLog.cs --> 權證試算畫面
- DsQ1.xsd --> grid 會用到的table
- CalcFuncs.cs --> 計算方法

FormWarrantTrialLog 的grid 使用DsQ1.xsd當作資料來源
--> 因要顯示的資料較單純，所以就直接拉資料庫裡的table出來，且省去了另外設定欄位型態的時間
