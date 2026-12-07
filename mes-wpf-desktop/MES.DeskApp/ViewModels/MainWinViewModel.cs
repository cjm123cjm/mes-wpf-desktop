using Prism.Dialogs;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MES.DeskApp.ViewModels
{
    public class MainWinViewModel : BindableBase
    {
        public MainWinViewModel(IDialogService dialogService)
        {
            dialogService.ShowDialog("LoginUC", callback =>
            {
                if (callback.Result != ButtonResult.Yes)
                {
                    return;
                }
            });
        }
        private string title = "主界面";

        public string Title
        {
            get => title;
            set => SetProperty(ref title, value);
        }
    }
}
