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
    /// Логика взаимодействия для completedpage.xaml
    /// </summary>
    public partial class completedpage : Page
    {
        private User currentUser;
        private Entities _context;
        public completedpage(User user)
        {
            InitializeComponent();
            currentUser = user;
            _context = new Entities();
            LoadCompletedAds();
        }

        private void LoadCompletedAds()
        {
            try
            {
                List<Adt> completedAds = _context.Adts
                    .Where(x => x.user_id == currentUser.user_id && x.ad_status == 2)
                    .ToList();

                // Расчет общей прибыли
                decimal totalProfit = completedAds.Sum(a => a.price);
                totalProfitText.Text = $"{totalProfit} руб";

                // Количество завершенных объявлений
                totalCountText.Text = completedAds.Count.ToString();

                // Устанавливаем источник данных для ListView
                listview_completed_ads.ItemsSource = completedAds;

                if (!completedAds.Any())
                {
                    MessageBox.Show("У вас нет завершенных объявлений.", "Информация",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки завершенных объявлений: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
