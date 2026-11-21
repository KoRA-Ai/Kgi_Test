DECLARE @exists BIT = 0
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'Warrant_Master')
BEGIN
    SET @exists = 1
    SELECT * INTO #Warrant_Master
    FROM Warrant_Master
    
    DROP TABLE Warrant_Master
END
--權證基本檔 
CREATE TABLE Warrant_Master
(
     Warrant_ID         VARCHAR(10)		NOT NULL-- 權證代碼 (如: 03001P) 
    ,Strike_Price       DECIMAL(18,4)	NOT NULL-- 履約價格 (執行價) 
    ,Conversion_Ratio   DECIMAL(18,4)	NOT NULL-- 行使比例 (例: 0.1 代表 10 換 1) 
    ,Warrant_Type       VARCHAR(4)		NOT NULL-- 類型 (CALL / PUT) 
    ,Position_Qty       INT		        NOT NULL-- 庫存張數 (發行商持有部位) 
    ,PRIMARY KEY (Warrant_ID)
)		

IF @exists = 1
BEGIN
    INSERT Warrant_Master
    SELECT * FROM #Warrant_Master

    DROP TABLE #Warrant_Master

END

DELETE Table_Field_Mapping WHERE TableName = 'Warrant_Master'
INSERT Table_Field_Mapping (TableName, Field, FieldName) SELECT 'Warrant_Master', 'Warrant_ID'      , '權證代碼'
INSERT Table_Field_Mapping (TableName, Field, FieldName) SELECT 'Warrant_Master', 'Strike_Price'    , '履約價格'
INSERT Table_Field_Mapping (TableName, Field, FieldName) SELECT 'Warrant_Master', 'Conversion_Ratio', '行使比例'
INSERT Table_Field_Mapping (TableName, Field, FieldName) SELECT 'Warrant_Master', 'Warrant_Type'    , '權證類型'
INSERT Table_Field_Mapping (TableName, Field, FieldName) SELECT 'Warrant_Master', 'Position_Qty'    , '庫存張數'
