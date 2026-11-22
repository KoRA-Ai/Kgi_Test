using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q1_WarrantSystem
{
    internal class CalcFuncs
    {
        /// <summary>
        /// 理論價值計算：
        /// CALL：Max(0, (標的價 − 履約價) × 行使比例)
        /// PUT ：Max(0, (履約價 − 標的價) × 行使比例)
        /// </summary>
        /// <param name="marketPrice">標的價</param>
        /// <param name="currentMaster">權證主檔資料</param>
        /// <returns></returns>
        public static decimal CalcTheoryPrice(decimal marketPrice, WarrantMaster currentMaster)
        {
            decimal theoryPrice = 0;
            switch (currentMaster.WarrantType)
            {
                case "CALL":
                    theoryPrice = Math.Max(0, (marketPrice - currentMaster.StrikePrice) * currentMaster.ConversionRatio);

                    break;

                case "PUT":
                    theoryPrice = Math.Max(0, (currentMaster.StrikePrice - marketPrice) * currentMaster.ConversionRatio);

                    break;
            }
            return theoryPrice;
        }

        /// <summary>
        /// 避險張數試算 (Delta 簡化模型)：
        /// 公式：避險張數 = 庫存張數 × 行使比例 × Delta
        ///
        /// Delta 定義：
        /// 價內(ITM)：標的價 > 履約價(Call) 或 標的價<履約價(Put) → Delta = 0.8
        /// 價平(ATM)：標的價 = 履約價 → Delta = 0.5
        /// 價外(OTM)：其餘狀況 → Delta = 0.2
        /// </summary>
        /// <param name="marketPrice">標的價</param>
        /// <param name="currentMaster">權證主檔資料</param>
        /// <returns></returns>
        public static decimal CalcHedgeQty(decimal marketPrice, WarrantMaster currentMaster)
        {
            decimal delta;
            if ((currentMaster.WarrantType == "CALL" && marketPrice > currentMaster.StrikePrice) || (currentMaster.WarrantType == "PUT" && marketPrice < currentMaster.StrikePrice))
            {
                delta = 0.8m;
            }
            else if (marketPrice == currentMaster.StrikePrice)
            {
                delta = 0.5m;
            }
            else
            {
                delta = 0.2m;
            }

            return currentMaster.PositionQty * currentMaster.ConversionRatio * delta;
        }
    }
}