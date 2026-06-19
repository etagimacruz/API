using AEI.DB;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

namespace AEI.IntuitiveAPI.Data
{
    public class ErpRepository
    {
        public async Task<object> ExecuteScalarAsync(
            string sql,
            SqlParameter[] parameters,
            bool useTest)
        {
            DbManager.LoadConnections();

            string dbName = useTest ? "ERP90_Test" : "iERP87";

            return await DbManager.ExecuteScalarAsync(
                dbName,
                sql,
                CommandType.Text,
                CancellationToken.None,
                parameters
            );
        }

        public async Task<string> GetBomRecordIdAsync(string itemId, bool useTest)
        {
            string sql = @"
            select PSH_RecordID 
            from dbo.ProductStructureHeader  
            where PSH_IMA_RecordID in
            (
                select IMA_RecordID 
                from dbo.item 
                where ima_itemid = @ima_ItemID
            )";

            var parameters = new[]
            {
            new SqlParameter("@ima_ItemID", SqlDbType.VarChar) { Value = itemId }
            };

            var result = await ExecuteScalarAsync(sql, parameters, useTest);

            return result?.ToString();
        }
    }
}
