using System;
using System.Collections.Generic;
using Windows.UI.Popups;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace WAi_UWP
{
    public sealed partial class HomePage : Page
    {
        public class QuickSite
        {
            public string Name { get; set; }
            public string Url { get; set; }
        }

        public class Tab
        {
            public string Title { get; set; }
            public string Url { get; set; }
        }

        public HomePage()
        {
            this.InitializeComponent();
            LoadQuickAccessSites();
            LoadTabs();
        }

        private void LoadQuickAccessSites()
        {
            var sites = new List<QuickSite>
            {
                new QuickSite { Name = "Google", Url = "https://google.com" },
                new QuickSite { Name = "Yandex", Url = "https://yandex.ru" },
                new QuickSite { Name = "GitHub", Url = "https://github.com" },
                new QuickSite { Name = "Stack Overflow", Url = "https://stackoverflow.com" }
            };
            QuickAccessGridView.ItemsSource = sites;
        }

        private void LoadTabs()
        {
            var tabs = new List<Tab>
            {
                new Tab { Title = "Главная", Url = "https://google.com" },
                new Tab { Title = "GitHub", Url = "https://github.com/ArtemITUser" }
            };
            TabsListView.ItemsSource = tabs;
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            var query = SearchBox.Text?.Trim();
            if (!string.IsNullOrEmpty(query))
            {
                ShowMessage($"Поиск: {query}");
            }
        }

        private void QuickAccessGridView_ItemClick(object sender, ItemClickEventArgs e)
        {
            var site = e.ClickedItem as QuickSite;
            if (site != null)
            {
                ShowMessage($"Открыть: {site.Name}");
            }
        }

        private void ShareButton_Click(object sender, RoutedEventArgs e)
        {
            ShowMessage("Функция 'Поделиться' будет реализована в следующей версии.");
        }

        private void NewTabButton_Click(object sender, RoutedEventArgs e)
        {
            ShowMessage("Создана новая вкладка.");
        }

        private void TabsButton_Click(object sender, RoutedEventArgs e)
        {
            TabsPopup.IsOpen = !TabsPopup.IsOpen;
        }

        private void FavoritesInPopup_Click(object sender, RoutedEventArgs e)
        {
            ShowMessage("Открыто избранное.");
        }

        private void HistoryInPopup_Click(object sender, RoutedEventArgs e)
        {
            ShowMessage("Открыта история.");
        }

        private void NewTabInPopup_Click(object sender, RoutedEventArgs e)
        {
            ShowMessage("Новая вкладка создана.");
        }

        private void ShowMessage(string message)
        {
            var dialog = new MessageDialog(message);
            dialog.ShowAsync().AsTask().Wait(); // Синхронное ожидание для не-async метода
        }
    }
}