using Pages_Genomgang.Pages;
using System.Windows;
using System.Windows.Navigation;

namespace Pages_Genomgang
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {

            InitializeComponent();
            //Hämta frame och ändra på content
            //MainFrame.Content = new AboutPage();
            MainFrame.Navigated += MainFrame_Navigated;
            //Börjar på homepage MainFrame.navigate(new Homepage())
            //UpdateBtn()
        }

        private void InfoPage_Open(object sender, RoutedEventArgs e)
        {
            ////Skapa instans av window
            //InfoWindow newWindow = new InfoWindow();
            ////Anropa show()
            //newWindow.Show();

            //Hämta Mainframe & ändra på content
            //MainFrame.Content = new InfoPage();
            MainFrame.Navigate(new InfoPage());
        }

        private void AboutPage_Open(object sender, RoutedEventArgs e)
        {
            //MainFrame.Content = new AboutPage();

            //Ändra på navigeringen för mainframe
            MainFrame.Navigate(new AboutPage());
        }



        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
            {
                MainFrame.GoBack();
            }
        }

        private void ForwardBtn_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoForward)
            {
                MainFrame.GoForward();
            }
        }

        private void UpdateBtns()
        {
            BackBtn.IsEnabled = MainFrame.CanGoBack;
            ForwardBtn.IsEnabled = MainFrame.CanGoForward;
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            UpdateBtns();
        }
    }
}