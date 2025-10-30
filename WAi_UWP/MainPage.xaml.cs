using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace WAi_UWP
{
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            this.InitializeComponent();
            NavigateToHomePage();
        }

        private void NavigateToHomePage()
        {
            ContentFrame.Navigate(typeof(HomePage));
        }

        private void HomeButton_Click(object sender, RoutedEventArgs e)
        {
            NavigateToHomePage();
        }

        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(typeof(SettingsPage));
        }

        private void AboutButton_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(typeof(AboutPage));
        }
    }
}