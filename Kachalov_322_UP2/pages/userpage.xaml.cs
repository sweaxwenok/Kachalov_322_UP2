using System;
using System.Collections.Generic;
using System.Linq;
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
    /// Логика взаимодействия для userpage.xaml
    /// </summary>
    public partial class userpage : Page
    {
        private User currentUser;
        private Entities _context;
        public userpage(User user)
        {
            InitializeComponent();
            currentUser = user;
            _context = new Entities();
            UpdateAdts();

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

        private void UpdateAdts()
        {

            if (!IsInitialized)
            {
                return;
            }
            try
            {
                _context = new Entities();
                List<Adt> currentAds = Entities.GetContext().Adts.Where(x => x.user_id == currentUser.user_id).ToList();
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
        private void addbutton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new addeditpage(null, currentUser));
        }

        private void editbutton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new addeditpage((sender as Button).DataContext as Adt, currentUser));
        }

        private void deletebutton_Click(object sender, RoutedEventArgs e)
        {
            var adtForRemoving = listview_ads.SelectedItems.Cast<Adt>().ToList();

            if (MessageBox.Show($"Вы точно хотите удалить записи в количестве {adtForRemoving.Count()} элементов?",
                "Внимание", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    Entities.GetContext().Adts.RemoveRange(adtForRemoving);
                    Entities.GetContext().SaveChanges();
                    MessageBox.Show("Данные успешно удалены!");
                    UpdateAdts();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString());
                }
            }
        }

        private void endadsbutton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new completedpage(currentUser));
        }
    }
}
