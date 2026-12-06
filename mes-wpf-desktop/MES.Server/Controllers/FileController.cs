using MES.Server.Entities;
using MES.Server.IService;
using MES.Server.Model;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;

namespace MES.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly IFileService _fileService;

        public FileController(IFileService fileService)
        {
            _fileService = fileService;
        }

        /// <summary>
        /// 下载更新文件
        /// </summary>
        /// <param name="path"></param>
        /// <param name="fileName"></param>
        /// <returns></returns>
        [HttpGet("download/{path}/{fileName}")]
        public IActionResult Download([FromRoute] string path, [FromRoute] string fileName)
        {
            //服务器存放更新目录
            var root = AppDomain.CurrentDomain.SetupInformation.ApplicationBase;
            string filePath = Path.Combine(root, "WebFiles", "UpgradeFiles");
            //如果UpgradeFiles有子目录，则拼进来
            if (path != "none")
            {
                filePath = Path.Combine(filePath, path);
            }
            //最终文件路径
            filePath = Path.Combine(filePath, fileName);

            FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);

            var type = new MediaTypeHeaderValue("application/oct-stream").MediaType;

            return File(fileStream, type, fileDownloadName: fileName);
        }

        /// <summary>
        /// 从db中获取文件
        /// </summary>
        /// <param name="fileName">文件名。如果文件名为none，则获取所有文件；否则模糊查询</param>
        /// <returns></returns>
        [HttpGet("filelist/{fileName}")]
        public async Task<ResponseDto<UpgradeInfo[]>> GetFiles([FromRoute] string fileName)
        {
            var files = await _fileService.GetUpgradeInfos(fileName == "none" ? "" : fileName);

            return new ResponseDto<UpgradeInfo[]>
            {
                Result = files.ToArray()
            };
        }
    }
}
