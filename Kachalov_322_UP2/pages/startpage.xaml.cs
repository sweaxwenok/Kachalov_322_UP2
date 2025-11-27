using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Kachalov_322_UP2.pages
{
    /// <summary>
    /// Логика взаимодействия для startpage.xaml
    /// </summary>
    public partial class startpage : Page
    {
        public startpage()
        {
            InitializeComponent();
            var currentAds = Entities.GetContext().Adts.ToList();
            listview_ads.ItemsSource = currentAds;
        }
        private void clearFilterButton_Click(object sender, RoutedEventArgs e)
        {
            titlefilter.Text = "";
            sortcombobox.SelectedIndex = 0;
        }

        private void titlefilter_textchanged(object sender, TextChangedEventArgs e)
        {
            UpdateAdts();
        }
        private void sortcombobox_selectionchanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateAdts();
        }

        private void authButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new pages.authpage());
        }

        private void UpdateAdts()
        {
            if (!IsInitialized)
            {
                return;
            }
            try
            {
                List<Adt> currentAds = Entities.GetContext().Adts.ToList();
                //Фильтрация
                if (!string.IsNullOrWhiteSpace(titlefilter.Text))
                {
                    currentAds = currentAds.Where(x => x.ad_title.ToLower().Contains(titlefilter.Text.ToLower())).ToList();
                }
                switch (sortcombobox.SelectedIndex)
                {
                    case 0: // По городу
                        currentAds = currentAds.OrderBy(x => x.City1?.city1 ?? "").ToList();
                        break;
                    case 1: // По категории
                        currentAds = currentAds.OrderBy(x => x.Category1?.category1 ?? "").ToList();
                        break;
                    case 2: // По типу
                        currentAds = currentAds.OrderBy(x => x.ad_type).ToList();
                        break;
                    case 3: // По статусу
                        currentAds = currentAds.OrderBy(x => x.ad_status).ToList();
                        break;
                    default:
                        currentAds = currentAds.OrderBy(x => x.City1?.city1 ?? "").ToList();
                        break;
                }

                listview_ads.ItemsSource = currentAds;
            }
            catch (Exception ex)
            {

            }
        }
    }
}
