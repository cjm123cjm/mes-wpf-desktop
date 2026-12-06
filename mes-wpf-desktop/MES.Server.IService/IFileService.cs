using MES.Server.Entities;

namespace MES.Server.IService
{
    public interface IFileService
    {
        /// <summary>
        /// 获取文件
        /// </summary>
        /// <param name="fileName">文件名。文件名如果为""，则获取所有文件</param>
        /// <returns></returns>
        Task<List<UpgradeInfo>> GetUpgradeInfos(string fileName);
    }
}
