using MES.DeskApp.Upgrade.DataAccess;
using MES.DeskApp.Upgrade.Models;
using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace MES.DeskApp.Upgrade.ViewModels
{
    public class MainWinViewModel : BindableBase
    {
        /// <summary>
        /// 参数启动
        /// </summary>
        /// <param name="args">要更新的文件集合,string类型：文件名称|文件路径|文件大小|文件MD5值</param>
        public MainWinViewModel(string[] args)
        {
            for (int i = 0; i < args.Length; i++)
            {
                string[] info = args[i].Split('|');
                FileLists.Add(new FileModel
                {
                    Index = i + 1,
                    FileName = info[0],
                    FilePath = info[1],
                    FileLength = int.Parse(info[2]),
                    FileMd5 = info[3],
                });
            }

            StartUpdateCommand = new DelegateCommand(StartUpdate);
        }

        /// <summary>
        /// 要显示的文件列表
        /// </summary>
        public ObservableCollection<FileModel> FileLists { get; set; } = new ObservableCollection<FileModel>();

        private int completedFileCount;
        /// <summary>
        /// 已完成的数量
        /// </summary>
        public int CompletedFileCount
        {
            get => completedFileCount;
            set => SetProperty(ref completedFileCount, value);
        }

        LocalAccess localAccess = new LocalAccess();
        AutoResetEvent autoResetEvent = new AutoResetEvent(false);
        public DelegateCommand StartUpdateCommand { get; set; }
        /// <summary>
        /// 开始更新
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        private void StartUpdate()
        {
            CompletedFileCount = 0;
            foreach (var file in FileLists)
            {
                if (file.HasCompleted)
                {
                    CompletedFileCount++;
                    continue;
                }
                file.ErrorMessage = "";
                file.HasError = false;
                file.State = "";
            }

            string server = "http://localhost:5136";

            Task.Run(() =>
            {
                foreach (var file in FileLists)
                {
                    if (file.HasCompleted)
                        continue;

                    //文件名称|文件路径|文件大小|文件MD5值
                    string localFile = Path.Combine(file.FilePath, file.FileName);
                    if (!Directory.Exists(file.FilePath))
                    {
                        Directory.CreateDirectory(file.FilePath);
                    }
                    string folder = file.FilePath;
                    string webFile = folder + "/" + file.FileName; //Modules/.dll

                    WebAccess webAccess = new WebAccess(server);

                    webAccess.DownloadFile(webFile, localFile,
                    args =>
                    {
                        if (args != null && args.Error != null)
                        {
                            //需要提示异常
                            file.HasError = true;
                            file.ErrorMessage = args.Error.Message;
                            file.State = "异常";
                            file.StateColor = "Red";
                        }
                        else
                        {
                            file.State = "完成";
                            file.StateColor = "Green";
                            file.HasCompleted = true;

                            //更新本地记录
                            if (!localAccess.UpdateLocalFileInfo(file.FileName, file.FilePath))
                            {
                                file.HasError = true;
                                file.ErrorMessage = "更新本地记录异常";
                                file.State = "异常";
                                file.StateColor = "Red";
                            }
                        }
                        CompletedFileCount++;
                        file.Progress = 0;

                        autoResetEvent.Set();
                    },
                    //下载进度发生变化时
                    (progress, byte_len) =>
                    {
                        file.Progress = progress / 100;
                        file.CompletedLen = byte_len;
                    });

                    autoResetEvent.WaitOne();
                }

                if (FileLists.ToList().Exists(t => !t.HasCompleted))
                {
                    return;
                }

                //关闭自动更新,启动主应用
                Application.Current.Dispatcher.Invoke(() =>
                {
                    //启动主应用
                    Process.Start("MES.DeskApp.exe");

                    Environment.Exit(0);
                });
            });
        }
    }
}
