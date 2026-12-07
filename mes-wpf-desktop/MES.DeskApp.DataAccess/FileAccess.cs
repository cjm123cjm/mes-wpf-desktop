using MES.DeskApp.Entities;
using MES.DeskApp.IDataAccess;
using System;
using System.Data;
using System.Data.SQLite;
using System.Threading.Tasks;

namespace MES.DeskApp.DataAccess
{
    public class FileAccess : WebAccess, IFileAccess
    {
        public FileAccess(GlobalValues globalValues) : base(globalValues)
        {
        }

        /// <summary>
        /// 获取本地更新文件
        /// </summary>
        /// <returns></returns>
        public DataTable GetLocalUpgradeFiles()
        {
            SQLiteConnection conn = new SQLiteConnection(@"data source=db\mes.db");
            SQLiteDataAdapter adaper = null;

            try
            {
                conn.Open();

                string sql = "select * from upgrade_info";
                adaper = new SQLiteDataAdapter(sql, conn);

                DataTable dataTable = new DataTable();
                adaper.Fill(dataTable);

                return dataTable;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (adaper != null)
                {
                    adaper.Dispose();
                }
                if (conn != null)
                {
                    conn.Close();
                    conn.Dispose();
                }
            }
        }

        /// <summary>
        /// 获取服务器文件
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public async Task<string> GetServerUpgradeFiles(string fileName)
        {
            fileName = string.IsNullOrWhiteSpace(fileName) ? "none" : fileName;

            string uri = $"api/file/filelist/{fileName}";

            return await Get(uri);
        }
    }
}
