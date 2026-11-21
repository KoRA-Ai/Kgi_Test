using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BaseLogic
{
    public static class GridFuncs
    {
        /// <summary>
        /// 依 Table_Field_Mapping 設定 grid 欄位標題
        /// </summary>
        /// <param name="gv">要設定的 grid</param>
        /// <param name="tableName">DB 表名，對應 Table_Field_Mapping.TableName</param>
        public static void SetGridTitles(DataGridView gv, string tableName)
        {
            if (string.IsNullOrEmpty(tableName))
                return;

            DataTable dtFields = SqlFuncs.GetQueryTable("SELECT Field, FieldName FROM Table_Field_Mapping WHERE TableName = @TableName", new SqlParameter("@TableName", SqlDbType.VarChar, 100) { Value = tableName });

            Dictionary<string, string> captions = dtFields.AsEnumerable()
                .ToDictionary(r => r.Field<string>("Field"),
                              r => r.Field<string>("FieldName"));

            foreach (DataGridViewColumn col in gv.Columns)
            {
                string caption;
                if (captions.TryGetValue(col.DataPropertyName, out caption))
                    col.HeaderText = caption;
            }
        }
    }
}