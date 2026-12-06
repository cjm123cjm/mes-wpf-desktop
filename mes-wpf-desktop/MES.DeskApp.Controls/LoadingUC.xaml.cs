using System.Windows;
using System.Windows.Controls;

namespace MES.DeskApp.Controls
{
    /// <summary>
    /// LoadingUC.xaml 的交互逻辑
    /// </summary>
    public partial class LoadingUC : UserControl
    {
        public LoadingUC()
        {
            InitializeComponent();
        }

        public string Text
        {
            get { return (string)GetValue(TextProperty); }
            set { SetValue(TextProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Text.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty TextProperty =
            DependencyProperty.Register("Text", typeof(string), typeof(LoadingUC), new PropertyMetadata("正在加载..."));


    }
}
