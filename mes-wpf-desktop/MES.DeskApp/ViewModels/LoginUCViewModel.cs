using Prism.Dialogs;
using Prism.Mvvm;

namespace MES.DeskApp.ViewModels
{
    public class LoginUCViewModel : BindableBase, IDialogAware
    {
        public DialogCloseListener RequestClose { get; set; }

        public bool CanCloseDialog() => true;

        public void OnDialogClosed()
        {
            RequestClose.Invoke(ButtonResult.No);
        }

        public void OnDialogOpened(IDialogParameters parameters)
        {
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

    }
}
