using System;
using System.Data.SQLite;

namespace MES.DeskApp.Upgrade.DataAccess
{
    public class LocalAccess
    {
        public bool UpdateLocalFileInfo(string fileName, string fileMD5)
        {
            SQLiteConnection conn = new SQLiteConnection(@"data source=db\mes.db");
            SQLiteCommand command = null;
            try
            {
                conn.Open();

                string sql = $"update upgrade_info set FileMD5='{fileMD5}' where FileName='{fileName}'";
                command = conn.CreateCommand();
                command.CommandText = sql;
                int count = command.ExecuteNonQuery();
                if (count == 0)
                {
                    command.CommandText = $"insert into upgrade_info(FileName,FileMD5) values('{fileName}','{fileMD5}')";
                    count = command.ExecuteNonQuery();
                    if (count == 0)
                        return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                if (command != null)
                    command.Dispose();


                if (conn != null)
                {
                    conn.Close();
                    conn.Dispose();
                }
            }
        }
    }
}
