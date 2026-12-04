using MES.DeskApp.Views;
using Prism.DryIoc;
using Prism.Ioc;
using System;
using System.Windows;

namespace MES.DeskApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : PrismApplication
    {
        protected override Window CreateShell()
        {
            return Container.Resolve<MainWin>();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterDialogWindow<DialogOuterWin>();
            containerRegistry.RegisterDialog<LoginUC>();
        }
    }
}
