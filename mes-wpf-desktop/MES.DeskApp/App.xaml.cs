using MES.DeskApp.DataAccess;
using MES.DeskApp.Entities;
using MES.DeskApp.IDataAccess;
using MES.DeskApp.IService;
using MES.DeskApp.Service;
using MES.DeskApp.Views;
using Prism.DryIoc;
using Prism.Ioc;
using System.Windows;

namespace MES.DeskApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : PrismApplication
    {
        GlobalValues globalValues = new GlobalValues();
        public App()
        {
            globalValues.ServerHost = "http://localhost:5136";
        }

        protected override Window CreateShell()
        {
            return Container.Resolve<MainWin>();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterDialogWindow<DialogOuterWin>();
            containerRegistry.RegisterDialog<LoginUC>();

            //注册文件访问、服务
            containerRegistry.Register<IFileAccess, FileAccess>();
            containerRegistry.Register<IFileService, FileService>();

            //全局变量
            containerRegistry.RegisterSingleton<GlobalValues>(() => globalValues);

            //注册用户访问、服务
            containerRegistry.Register<IUserAccess, UserAccess>();
            containerRegistry.Register<IUserService, UserService>();
        }
    }
}
