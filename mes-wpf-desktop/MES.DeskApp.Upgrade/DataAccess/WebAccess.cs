using System;
using System.ComponentModel;
using System.Net;

namespace MES.DeskApp.Upgrade.DataAccess
{
    public class WebAccess
    {
        private string _serverUrl;
        WebClient webClient = new WebClient();

        public WebAccess(string serverUrl)
        {
            _serverUrl = serverUrl;
        }

        /// <summary>
        /// 文件下载
        /// </summary>
        /// <param name="webFile">文件在服务器上的路径</param>
        /// <param name="localFile">存到本地的路径</param>
        /// <param name="completed">委托。下载完成后要干什么</param>
        /// <param name="progress">委托。下载过程中要干什么</param>
        public void DownloadFile(string webFile, string localFile,
            Action<AsyncCompletedEventArgs> completed,
            Action<int, long> progress)
        {
            webClient.DownloadFileCompleted += (se, ev) =>
            {
                completed.Invoke(ev);

                webClient.Dispose();
            };

            webClient.DownloadProgressChanged += (se, ev) =>
            {
                progress.Invoke(ev.ProgressPercentage, ev.BytesReceived);

                webClient.Dispose();
            };

            //http://localhost:5136/api/file/download/none/MES.DeskApp.dll
            //http://localhost:5136/api/file/download/Moudle/MES.DeskApp.dll
            //开始下载
            webClient.DownloadFileAsync(new Uri($"{_serverUrl}/api/file/download/{webFile}"), localFile);
        }
    }
}
