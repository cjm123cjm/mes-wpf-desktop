using MES.DeskApp.Entities;
using System.Threading.Tasks;

namespace MES.DeskApp.IService
{
    public interface IFileService
    {
        /// <summary>
        /// 获取本地文件列表
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        FileEntity[] GetLocalUpgradeFiles();

        /// <summary>
        /// 获取服务器文件列表
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        Task<FileEntity[]> GetServerUpgradeFiles(string fileName);
    }
}
