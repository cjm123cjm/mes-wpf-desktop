using MES.DeskApp.Upgrade.ViewModels;
using MES.DeskApp.Upgrade.Views;
using Prism.DryIoc;
using Prism.Ioc;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace MES.DeskApp.Upgrade
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// 启动应用程序时,必须要有参数
        /// </summary>
        /// <param name="e">要更新的文件集合,string类型：文件名称|文件路径|文件大小|文件MD5值</param>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            if (e.Args.Length == 0)
            {
                return;
            }

            MainWinViewModel mainWinViewModel = new MainWinViewModel(e.Args);
            MainWin mainWin = new MainWin();
            mainWin.DataContext = mainWinViewModel;
            mainWin.ShowDialog();
        }
    }
}
