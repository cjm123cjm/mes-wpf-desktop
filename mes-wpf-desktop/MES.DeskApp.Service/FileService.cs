using MES.DeskApp.Entities;
using MES.DeskApp.IDataAccess;
using MES.DeskApp.IService;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace MES.DeskApp.Service
{
    public class FileService : ServiceBase,IFileService
    {
        private readonly IFileAccess _fileAccess;

        public FileService(IFileAccess fileAccess)
        {
            _fileAccess = fileAccess;
        }

        /// <summary>
        /// 获取本地文件列表
        /// </summary>
        /// <returns></returns>
        public FileEntity[] GetLocalUpgradeFiles()
        {
            var files = _fileAccess.GetLocalUpgradeFiles();

            List<FileEntity> filesList = new List<FileEntity>();
            foreach (DataRow row in files.Rows)
            {
                var fileEntity = new FileEntity
                {
                    FileName = row["FileName"].ToString(),
                    FileMD5 = row["FileName"].ToString(),
                };

                filesList.Add(fileEntity);
            }

            return filesList.ToArray();
        }

        /// <summary>
        /// 获取服务器文件列表
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public async Task<FileEntity[]> GetServerUpgradeFiles(string fileName)
        {
            var result = await _fileAccess.GetServerUpgradeFiles(fileName);

            return GetResult<FileEntity[]>(result);
        }
    }
}
