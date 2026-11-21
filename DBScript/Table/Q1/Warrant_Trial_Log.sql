DECLARE @exists BIT = 0
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'Warrant_Trial_Log')
BEGIN
    SET @exists = 1
    SELECT * INTO #Warrant_Trial_Log
    FROM Warrant_Trial_Log
    
    DROP TABLE Warrant_Trial_Log
END
--權證試算紀錄檔
CREATE TABLE Warrant_Trial_Log
(
     Log_ID			INT IDENTITY(1, 1)	NOT NULL--自動編號 
    ,Warrant_ID		VARCHAR(10)			NOT NULL--關聯之權證代碼 
    ,Market_Price	DECIMAL(18,4)		NOT NULL--試算時輸入的標的股價 
    ,Theory_Price	DECIMAL(18,4)		NOT NULL--計算出之理論價值
    ,Hedge_Qty		DECIMAL(18,2)		NOT NULL--建議避險張數 
    ,Created_Time	DATETIME			NOT NULL--存檔時間
    ,PRIMARY KEY (Log_ID)
)		

IF @exists = 1
BEGIN
    SET IDENTITY_INSERT Warrant_Trial_Log ON

    INSERT Warrant_Trial_Log (Log_ID, Warrant_ID, Market_Price, Theory_Price, Hedge_Qty, Created_Time)
    SELECT Log_ID, Warrant_ID, Market_Price, Theory_Price, Hedge_Qty, Created_Time
    FROM #Warrant_Trial_Log

    SET IDENTITY_INSERT Warrant_Trial_Log OFF

    DROP TABLE #Warrant_Trial_Log
END

DELETE Table_Field_Mapping WHERE TableName = 'Warrant_Trial_Log'
INSERT Table_Field_Mapping (TableName, Field, FieldName) SELECT 'Warrant_Trial_Log', 'Log_ID'       , '自動編號'
INSERT Table_Field_Mapping (TableName, Field, FieldName) SELECT 'Warrant_Trial_Log', 'Warrant_ID'   , '權證代碼'
INSERT Table_Field_Mapping (TableName, Field, FieldName) SELECT 'Warrant_Trial_Log', 'Market_Price' , '標的股價'
INSERT Table_Field_Mapping (TableName, Field, FieldName) SELECT 'Warrant_Trial_Log', 'Theory_Price' , '理論價值'
INSERT Table_Field_Mapping (TableName, Field, FieldName) SELECT 'Warrant_Trial_Log', 'Hedge_Qty'    , '建議避險張數'
INSERT Table_Field_Mapping (TableName, Field, FieldName) SELECT 'Warrant_Trial_Log', 'Created_Time' , '存檔時間'
