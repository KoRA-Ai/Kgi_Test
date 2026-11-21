DECLARE @exists BIT = 0
IF EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'Table_Field_Mapping')
BEGIN
    SET @exists = 1
    SELECT * INTO #Table_Field_Mapping
    FROM Table_Field_Mapping
    
    DROP TABLE Table_Field_Mapping
END
--權證基本檔 
CREATE TABLE Table_Field_Mapping
(
     TableName  VARCHAR(100)
    ,Field      VARCHAR(100)
    ,FieldName  NVARCHAR(150)
    ,PRIMARY KEY (TableName)
)		

IF @exists = 1
BEGIN
    INSERT Table_Field_Mapping
    SELECT * FROM #Table_Field_Mapping

    DROP TABLE #Table_Field_Mapping

END