using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;

namespace BulkUploadAndExportWithHelpOfExcell.Services
{
    public class BulkUploadService
    {
        private readonly string _sqlConnStr;

        public BulkUploadService(IConfiguration configuration)
        {
            _sqlConnStr = configuration.GetConnectionString("DefaultConnection");
        }

        public void BulkInsertClientsFromExcel(string excelPath)
        {
            // 1. Read data from Excel into DataTable
            DataTable dt = new DataTable();
            string excelConnStr = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={excelPath};Extended Properties='Excel 12.0 Xml;HDR=YES;'";

            using (OleDbConnection excelConn = new OleDbConnection(excelConnStr))
            {
                excelConn.Open();
                using (OleDbCommand cmd = new OleDbCommand("SELECT * FROM [Clients$]", excelConn))
                {
                    OleDbDataAdapter da = new OleDbDataAdapter(cmd);
                    da.Fill(dt);
                }
            }

            // 2. Bulk insert into SQL Server
            using (SqlConnection sqlConn = new SqlConnection(_sqlConnStr))
            {
                sqlConn.Open();
                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(sqlConn))
                {
                    bulkCopy.DestinationTableName = "Clients";
                    bulkCopy.ColumnMappings.Add("Id", "Id");
                    bulkCopy.ColumnMappings.Add("Name", "Name");
                    bulkCopy.ColumnMappings.Add("Email", "Email");
                    bulkCopy.ColumnMappings.Add("Phone", "Phone");
                    bulkCopy.ColumnMappings.Add("Address", "Address");
                    bulkCopy.WriteToServer(dt);
                }
            }
        }
    }
}


