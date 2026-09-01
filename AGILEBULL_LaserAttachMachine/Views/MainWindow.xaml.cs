using AGILEBULL_LaserAttachMachine.Views;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AGILEBULL_LaserAttachMachine
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            RadioButton_Checked(null,null);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("确定关闭软件?", "提示", MessageBoxButton.OKCancel, MessageBoxImage.Question) == MessageBoxResult.OK)
            {
                this.Close();
            }
            
        }

        private void ButtonMax_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = this.WindowState == WindowState.Maximized? WindowState.Normal: WindowState.Maximized;
        }

        private void Btn_Minisize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState= WindowState.Minimized;
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (MainNavigation == null)
            {
                return;
            }
            MainNavigation.Navigate(new MainRunPage());
        }

        private void RadioButton_Checked_1(object sender, RoutedEventArgs e)
        {
            MainNavigation.Navigate(new ParameterPage());
        }
    }
}