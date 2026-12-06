using System.Data;
using System.Threading.Tasks;

namespace MES.DeskApp.IDataAccess
{
    public interface IFileAccess
    {
        /// <summary>
        /// 获取本地更新文件
        /// </summary>
        /// <returns></returns>
        DataTable GetLocalUpgradeFiles();

        /// <summary>
        /// 获取服务器文件
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        Task<string> GetServerUpgradeFiles(string fileName);
    }
}
