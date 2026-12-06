using MES.Server.Entities;
using MES.Server.IService;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MES.Server.Service
{
    public class FileService : IFileService
    {
        private readonly ISqlSugarClient _sqlSugarClient;

        public FileService(ISqlSugarClient sqlSugarClient)
        {
            _sqlSugarClient = sqlSugarClient;
        }

        /// <summary>
        /// 获取文件
        /// </summary>
        /// <param name="fileName">文件名。文件名如果为""，则获取所有文件</param>
        /// <returns></returns>
        public async Task<List<UpgradeInfo>> GetUpgradeInfos(string fileName)
        {
            return await _sqlSugarClient.Queryable<UpgradeInfo>()
                                        .Where(t => string.IsNullOrWhiteSpace(fileName) || t.FileName.Contains(fileName))
                                        .ToListAsync();
        }
    }
}
