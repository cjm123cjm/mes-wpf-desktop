using MES.DeskApp.IService;
using Prism.Commands;
using Prism.Dialogs;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace MES.DeskApp.ViewModels
{
    public class LoginUCViewModel : BindableBase, IDialogAware
    {
        private readonly IFileService _fileService;
        public LoginUCViewModel(IFileService fileService)
        {
            LoadedCommand = new DelegateCommand(Loaded);
            _fileService = fileService;
        }

        #region IDialogAware
        public DialogCloseListener RequestClose { get; set; }

        public bool CanCloseDialog() => true;

        public void OnDialogClosed()
        {
            RequestClose.Invoke(ButtonResult.No);
        }

        public void OnDialogOpened(IDialogParameters parameters)
        {
        }
        #endregion

        #region 登录
        private bool isShowCheck;
        /// <summary>
        /// 是否显示检查
        /// </summary>
        public bool IsShowCheck
        {
            get => isShowCheck;
            set
            {
                SetProperty(ref isShowCheck, value);
                if (value)
                {
                    Blur = 10;
                }
                else
                {
                    Blur = 0;
                }
            }
        }

        private int blur;
        /// <summary>
        /// 模糊度
        /// </summary>
        public int Blur
        {
            get => blur;
            set => SetProperty(ref blur, value);
        }

        private string errorInfo;
        /// <summary>
        /// 错误消息
        /// </summary>
        public string ErrorInfo
        {
            get => errorInfo;
            set => SetProperty(ref errorInfo, value);
        }


        private string title = "登录";

        public string Title
        {
            get => title;
            set => SetProperty(ref title, value);
        }
        private string userName;

        public string UserName
        {
            get => userName;
            set => SetProperty(ref userName, value);
        }
        private string passWord;

        public string PassWord
        {
            get => passWord;
            set => SetProperty(ref passWord, value);
        }
        #endregion

        #region 自动更新
        public DelegateCommand LoadedCommand { get; set; }

        void Loaded()
        {
            IsShowCheck = true;

            Task.Run(async () =>
            {
                try
                {
                    //获得本地文件
                    var localFiles = _fileService.GetLocalUpgradeFiles().ToList();
                    //获取服务器文件列表
                    var serverFiles = (await _fileService.GetServerUpgradeFiles("")).ToList();

                    //文件名称|文件路径|文件大小|文件MD5值
                    List<string> updateFiles = new List<string>();

                    //将本地文件与服务器文件做对比，看看哪些文件需要更新
                    //1.服务器上有的文件，本地没有 2.服务器上有的文件，本地有，但版本号（md5）不同
                    foreach (var sf in serverFiles)
                    {
                        if (!localFiles.Exists(t => t.FileName == sf.FileName) ||
                            localFiles.Exists(t => t.FileName == sf.FileName && t.FileMD5 != sf.FileMD5))
                        {
                            updateFiles.Add(sf.FileName + "|" + sf.FilePath + "|" + sf.Length + "|" + sf.FileMD5);
                        }
                    }

                    //有文件需要更新;1.启动自动更新应用 2.同时退出主应用
                    if (updateFiles.Count > 0)
                    {
                        //启动自动更新应用
                        Process.Start("MES.DeskApp.Upgrade.exe", updateFiles);

                        //退出主应用
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            Environment.Exit(0);
                        });
                    }
                }
                catch (Exception ex)
                {
                    ErrorInfo = ex.Message;
                }
                finally
                {
                    IsShowCheck = false;
                }
            });
        }
        #endregion
    }
}
