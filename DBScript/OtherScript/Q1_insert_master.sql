SET NOCOUNT ON

BEGIN TRAN
drop table Warrant_Trial_Log
;WITH cte_num AS (
    SELECT      TOP (800)
                ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
    FROM        sys.all_columns a
    CROSS JOIN  sys.all_columns b
)
,cte_src AS (
    SELECT      n
               ,CASE WHEN n % 2 = 1 THEN 'CALL' ELSE 'PUT' END AS warrant_type
    FROM        cte_num
)
INSERT      Warrant_Master (Warrant_ID, Strike_Price, Conversion_Ratio, Warrant_Type, Position_Qty)
SELECT      RIGHT('00000' + CAST(s.n AS VARCHAR(5)), 5)
              + CASE s.warrant_type WHEN 'PUT' THEN 'P' ELSE 'C' END              -- 權證代碼 (00001C / 00002P)
           ,isnull(CAST(10 + ABS(CHECKSUM(NEWID())) % 99001 / 100.0 AS DECIMAL(18,4)), 0)   -- 履約價格 10.00 ~ 1000.00
           ,isnull(CHOOSE(ABS(CHECKSUM(NEWID())) % 5 + 1, 0.05, 0.1, 0.2, 0.5, 1.0), 0)      -- 行使比例
           ,s.warrant_type                                                        -- 權證類型 CALL / PUT
           ,ABS(CHECKSUM(NEWID())) % 5001                                         -- 庫存張數 0 ~ 5000
FROM        cte_src s
WHERE       NOT EXISTS (
                SELECT  1
                FROM    Warrant_Master w
                WHERE   w.Warrant_ID = RIGHT('00000' + CAST(s.n AS VARCHAR(5)), 5)
                                       + CASE s.warrant_type WHEN 'PUT' THEN 'P' ELSE 'C' END
            )

SELECT      @@ROWCOUNT AS inserted_rows

-- 確認結果
SELECT      Warrant_Type
           ,COUNT(1)          AS cnt
           ,MIN(Strike_Price) AS min_strike
           ,MAX(Strike_Price) AS max_strike
FROM        Warrant_Master
GROUP BY    Warrant_Type

  COMMIT TRAN
 