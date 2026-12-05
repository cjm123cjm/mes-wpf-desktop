using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Net.Http.Headers;

namespace MES.Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {
        /// <summary>
        /// 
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
    }
}
