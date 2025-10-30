using System;
using System.Linq;
using Windows.Storage;
using Windows.Storage.Pickers;
using Windows.UI.Popups;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace WAi_UWP
{
    public sealed partial class SettingsPage : Page
    {
        private ApplicationDataContainer _localSettings;

        public SettingsPage()
        {
            this.InitializeComponent();
            _localSettings = ApplicationData.Current.LocalSettings;
            LoadSettings();
        }

        private void LoadSettings()
        {
            // Загрузка настроек для ToggleSwitch
            AskDownloadLocationToggle.IsOn = GetSetting("AskDownloadLocation", true);
            DoNotTrackToggle.IsOn = GetSetting("DoNotTrack", true);
            SaveCookiesToggle.IsOn = GetSetting("SaveCookies", true);
            ForceDarkModeToggle.IsOn = GetSetting("ForceDarkMode", false);
            OfferSavePasswordsToggle.IsOn = GetSetting("OfferSavePasswords", true);

            // Загрузка настроек для ComboBox
            SetComboBoxSelectedItem(ThemeComboBox, GetSetting("Theme", "System"));
            SetComboBoxSelectedItem(SearchEngineComboBox, GetSetting("SearchEngine", "Google"));
            SetComboBoxSelectedItem(PageTypeComboBox, GetSetting("PageType", "Desktop"));
        }

        private T GetSetting<T>(string key, T defaultValue)
        {
            if (_localSettings.Values.ContainsKey(key))
            {
                return (T)_localSettings.Values[key];
            }
            return defaultValue;
        }

        private void SetComboBoxSelectedItem(ComboBox comboBox, string tag)
        {
            var item = comboBox.Items.Cast<ComboBoxItem>().FirstOrDefault(i => (string)i.Tag == tag);
            if (item != null)
            {
                comboBox.SelectedItem = item;
            }
        }

        private void SaveSetting(string key, object value)
        {
            _localSettings.Values[key] = value;
        }

        private async void ChooseFolderButton_Click(object sender, RoutedEventArgs e)
        {
            var folderPicker = new FolderPicker();
            folderPicker.SuggestedStartLocation = PickerLocationId.Downloads;
            folderPicker.FileTypeFilter.Add("*");

            StorageFolder folder = await folderPicker.PickSingleFolderAsync();
            if (folder != null)
            {
                SaveSetting("DownloadFolder", folder.Path);
                var dialog = new MessageDialog($"Папка загрузок изменена на: {folder.Name}");
                await dialog.ShowAsync(); // Используем await в async методе
            }
        }

        private void AskDownloadLocationToggle_Toggled(object sender, RoutedEventArgs e)
        {
            SaveSetting("AskDownloadLocation", AskDownloadLocationToggle.IsOn);
        }

        private void DoNotTrackToggle_Toggled(object sender, RoutedEventArgs e)
        {
            SaveSetting("DoNotTrack", DoNotTrackToggle.IsOn);
        }

        private void SaveCookiesToggle_Toggled(object sender, RoutedEventArgs e)
        {
            SaveSetting("SaveCookies", SaveCookiesToggle.IsOn);
        }

        private void ThemeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = ThemeComboBox.SelectedItem as ComboBoxItem;
            if (selectedItem != null)
            {
                string theme = (string)selectedItem.Tag;
                SaveSetting("Theme", theme);
                // Здесь можно добавить логику смены темы всего приложения
            }
        }

        private void ForceDarkModeToggle_Toggled(object sender, RoutedEventArgs e)
        {
            SaveSetting("ForceDarkMode", ForceDarkModeToggle.IsOn);
        }

        private void SearchEngineComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = SearchEngineComboBox.SelectedItem as ComboBoxItem;
            if (selectedItem != null)
            {
                SaveSetting("SearchEngine", (string)selectedItem.Tag);
            }
        }

        private void OfferSavePasswordsToggle_Toggled(object sender, RoutedEventArgs e)
        {
            SaveSetting("OfferSavePasswords", OfferSavePasswordsToggle.IsOn);
        }

        private void PageTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = PageTypeComboBox.SelectedItem as ComboBoxItem;
            if (selectedItem != null)
            {
                SaveSetting("PageType", (string)selectedItem.Tag);
            }
        }
    }
}