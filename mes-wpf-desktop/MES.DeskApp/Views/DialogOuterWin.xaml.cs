using Prism.Dialogs;
using System.Windows;

namespace MES.DeskApp.Views
{
    /// <summary>
    /// DialogOuterWin.xaml 的交互逻辑
    /// </summary>
    public partial class DialogOuterWin : Window, IDialogWindow
    {
        public DialogOuterWin()
        {
            InitializeComponent();
        }

        public IDialogResult Result { get; set; }
    }
}
