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
    /// Логика взаимодействия для addeditpage.xaml
    /// </summary>
    public partial class addeditpage : Page
    {
        private Adt _currentAdt = new Adt();
        private Entities _context = new Entities();
        private User _currentUser;
        public addeditpage(Adt selectedAdt, User currentUser)
        {
            InitializeComponent();
            if (selectedAdt != null)
            {
                _currentAdt = selectedAdt;
            }
            else
            {
                _currentAdt.user_id = currentUser?.user_id ?? 0;
            }
            DataContext = _currentAdt;
            LoadComboBoxData();
            _currentUser = currentUser;
        }

        private void LoadComboBoxData()
        {
            try
            {
                comboboxcity.ItemsSource = _context.Cities.ToList();
                comboboxcategory.ItemsSource = _context.Categories.ToList();
                comboboxtype.ItemsSource = _context.Types.ToList();
                comboboxstatus.ItemsSource = _context.Status.ToList();

                comboboxcity.SelectedValuePath = "city_id";
                comboboxcategory.SelectedValuePath = "category_id";
                comboboxtype.SelectedValuePath = "type_id";
                comboboxstatus.SelectedValuePath = "status_id";

                if (_currentAdt.adt_id != 0)
                {
                    comboboxcity.SelectedValue = _currentAdt.city;
                    comboboxcategory.SelectedValue = _currentAdt.category;
                    comboboxtype.SelectedValue = _currentAdt.ad_type;
                    comboboxstatus.SelectedValue = _currentAdt.ad_status;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void savebutton_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (_currentUser == null)
            {
                errors.AppendLine("Ошибка: пользователь не авторизован!");
            }

            if (string.IsNullOrWhiteSpace(_currentAdt.ad_title))
                errors.AppendLine("Укажите название объявления!");
            if (string.IsNullOrWhiteSpace(_currentAdt.ad_description))
                errors.AppendLine("Укажите описание объявления!");
            if (string.IsNullOrWhiteSpace(_currentAdt.photo))
                errors.AppendLine("Укажите фото объявления!");
            if (_currentAdt.ad_post_date == null || _currentAdt.ad_post_date == DateTime.MinValue)
                errors.AppendLine("Укажите корректную дату!");
            if (string.IsNullOrWhiteSpace(pricetextbox.Text) || !decimal.TryParse(pricetextbox.Text, out decimal priceValue) || priceValue <= 0)
                errors.AppendLine("Укажите корректную цену!");
            else
                _currentAdt.price = priceValue;

            if (comboboxcity.SelectedItem == null)
                errors.AppendLine("Укажите город!");
            else
                _currentAdt.city = (int)comboboxcity.SelectedValue;

            if (comboboxcategory.SelectedItem == null)
                errors.AppendLine("Укажите категорию!");
            else
                _currentAdt.category = (int)comboboxcategory.SelectedValue;

            if (comboboxtype.SelectedItem == null)
                errors.AppendLine("Укажите тип!");
            else
                _currentAdt.ad_type = (int)comboboxtype.SelectedValue;

            if (comboboxstatus.SelectedItem == null)
                errors.AppendLine("Укажите статус!");
            else
                _currentAdt.ad_status = (int)comboboxstatus.SelectedValue;

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString(), "Проверьте введенные данные",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (_currentAdt.user_id == 0 && _currentUser != null)
                {
                    _currentAdt.user_id = _currentUser.user_id;
                }

                if (_currentAdt.adt_id == 0)
                {
                    _context.Adts.Add(_currentAdt);
                }
                else
                {
                    var existingAdt = _context.Adts.Find(_currentAdt.adt_id);
                    if (existingAdt != null)
                    {
                        _context.Entry(existingAdt).CurrentValues.SetValues(_currentAdt);
                    }
                }

                _context.SaveChanges();
                MessageBox.Show("Данные успешно сохранены!", "Успех",
                              MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService?.Navigate(new userpage(_currentUser));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ButtonClean_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите очистить все поля?", "Подтверждение очистки",
                                       MessageBoxButton.YesNo, MessageBoxImage.Question);

            _currentAdt = new Adt();
            DataContext = _currentAdt;
            comboboxcity.SelectedIndex = -1;
            comboboxcategory.SelectedIndex = -1;
            comboboxtype.SelectedIndex = -1;
            comboboxstatus.SelectedIndex = -1;

            MessageBox.Show("Все поля очищены", "Информация",
                              MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
