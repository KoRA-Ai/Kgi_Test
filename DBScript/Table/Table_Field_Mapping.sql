DECLARE @exists BIT = 0
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'Table_Field_Mapping')
BEGIN
    SET @exists = 1
    SELECT * INTO #Table_Field_Mapping
    FROM Table_Field_Mapping
    
    DROP TABLE Table_Field_Mapping
END
--資料表欄位名稱對照檔
CREATE TABLE Table_Field_Mapping
(
     TableName  VARCHAR(100)
    ,Field      VARCHAR(100)
    ,FieldName  NVARCHAR(150)
    ,PRIMARY KEY (TableName, Field)
)		

IF @exists = 1
BEGIN
    INSERT Table_Field_Mapping
    SELECT * FROM #Table_Field_Mapping

    DROP TABLE #Table_Field_Mapping

END


DELETE Table_Field_Mapping WHERE TableName = 'Table_Field_Mapping'
INSERT Table_Field_Mapping (TableName, Field, FieldName) SELECT 'Table_Field_Mapping', 'TableName', '表格名稱'
INSERT Table_Field_Mapping (TableName, Field, FieldName) SELECT 'Table_Field_Mapping', 'Field'    , '欄位'
INSERT Table_Field_Mapping (TableName, Field, FieldName) SELECT 'Table_Field_Mapping', 'FieldName', '欄位名稱'
