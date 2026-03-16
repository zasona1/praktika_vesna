using NovitskyPartnersLib.Models;
using NovitskyPartnersLib.Services;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace NovitskyPartnersApp
{
    public partial class MainWindow : Window
    {
        private PartnerService _partnerService;
        private Partner _selectedPartner;

        public MainWindow()
        {
            InitializeComponent();
            _partnerService = new PartnerService();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!_partnerService.TestConnection())
                {
                    MessageBox.Show("Не удалось подключиться к базе данных",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                LoadPartners();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadPartners()
        {
            PartnersPanel.Children.Clear();

            var partners = _partnerService.GetAllPartners();

            foreach (var partner in partners)
            {
                PartnersPanel.Children.Add(CreatePartnerCard(partner));
            }
        }

        private Border CreatePartnerCard(Partner partner)
        {
            var card = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(248, 249, 250)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(221, 221, 221)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(5),
                Margin = new Thickness(0, 0, 0, 8),
                Padding = new Thickness(8),
                Tag = partner,
                Cursor = System.Windows.Input.Cursors.Hand
            };

            var contextMenu = new ContextMenu();

            var editMenuItem = new MenuItem { Header = "Редактировать" };
            editMenuItem.Click += (s, e) => EditPartner(partner);

            var deleteMenuItem = new MenuItem { Header = "Удалить" };
            deleteMenuItem.Click += (s, e) => DeletePartner(partner);

            contextMenu.Items.Add(editMenuItem);
            contextMenu.Items.Add(new Separator());
            contextMenu.Items.Add(deleteMenuItem);

            card.ContextMenu = contextMenu;

            card.MouseLeftButtonUp += (s, e) => {
                foreach (var child in PartnersPanel.Children)
                {
                    if (child is Border border)
                        border.Background = new SolidColorBrush(Color.FromRgb(248, 249, 250));
                }

                card.Background = new SolidColorBrush(Color.FromRgb(230, 242, 255));
                SelectPartner(partner);
            };

            var stackPanel = new StackPanel();

            var topPanel = new StackPanel { Orientation = Orientation.Horizontal };
            topPanel.Children.Add(new TextBlock
            {
                Text = partner.PartnerType?.Name ?? "Тип",
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(52, 152, 219)),
                FontSize = 11
            });
            topPanel.Children.Add(new TextBlock
            {
                Text = " | ",
                FontWeight = FontWeights.Bold,
                FontSize = 11
            });
            topPanel.Children.Add(new TextBlock
            {
                Text = partner.Name,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(44, 62, 80)),
                FontSize = 11
            });
            stackPanel.Children.Add(topPanel);

            stackPanel.Children.Add(new TextBlock
            {
                Text = partner.DirectorName,
                Margin = new Thickness(0, 3, 0, 0),
                Foreground = new SolidColorBrush(Color.FromRgb(127, 140, 141)),
                FontSize = 10
            });

            stackPanel.Children.Add(new TextBlock
            {
                Text = partner.Phone,
                Margin = new Thickness(0, 1, 0, 0),
                FontSize = 10
            });

            stackPanel.Children.Add(new TextBlock
            {
                Text = $"Рейтинг: {partner.Rating}",
                Margin = new Thickness(0, 3, 0, 0),
                Foreground = new SolidColorBrush(Color.FromRgb(241, 196, 15)),
                FontSize = 10
            });

            var discountPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 3, 0, 0)
            };

            var discountText = new TextBlock
            {
                Text = $"{partner.DiscountPercent}%",
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(46, 204, 113))
            };

            discountPanel.Children.Add(discountText);

            stackPanel.Children.Add(discountPanel);
            card.Child = stackPanel;

            return card;
        }

        private void SelectPartner(Partner partner)
        {
            _selectedPartner = partner;

            LoadPartnerOrders(partner.Id);

            OrdersGrid.Visibility = Visibility.Visible;
            NoPartnerMessage.Visibility = Visibility.Collapsed;

            OrdersHeaderText.Text = $"Заказы: {partner.Name}";
        }

        private void LoadPartnerOrders(int partnerId)
        {
            var sales = _partnerService.GetPartnerSales(partnerId);
            OrdersGrid.ItemsSource = sales;
        }

        private void AddPartner_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new PartnerEditDialog(_partnerService);
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _partnerService.AddPartner(dialog.Partner);
                    LoadPartners();

                    _selectedPartner = null;
                    OrdersGrid.Visibility = Visibility.Collapsed;
                    NoPartnerMessage.Visibility = Visibility.Visible;
                    OrdersHeaderText.Text = "Список заказов выбранного партнера";

                    MessageBox.Show("Партнер добавлен", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void EditPartner_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPartner == null)
            {
                MessageBox.Show("Выберите партнера из списка",
                    "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var partner = _partnerService.GetPartnerById(_selectedPartner.Id);
            if (partner == null) return;

            var dialog = new PartnerEditDialog(_partnerService, partner);
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _partnerService.UpdatePartner(partner);
                    LoadPartners();

                    if (_selectedPartner != null)
                    {
                        SelectPartner(_selectedPartner);
                    }

                    MessageBox.Show("Данные обновлены", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DeletePartner_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedPartner == null)
            {
                MessageBox.Show("Выберите партнера из списка",
                    "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Удалить партнера '{_selectedPartner.Name}'?\n\n" +
                "Все связанные записи о продажах будут также удалены.\n" +
                "Это действие нельзя отменить!",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _partnerService.DeletePartner(_selectedPartner.Id);

                    LoadPartners();

                    _selectedPartner = null;
                    OrdersGrid.Visibility = Visibility.Collapsed;
                    NoPartnerMessage.Visibility = Visibility.Visible;
                    OrdersHeaderText.Text = "Список заказов выбранного партнера";

                    MessageBox.Show("Партнер успешно удален", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void EditPartner(Partner partner)
        {
            _selectedPartner = partner;
            EditPartner_Click(null, null);
        }

        private void DeletePartner(Partner partner)
        {
            _selectedPartner = partner;
            DeletePartner_Click(null, null);
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Программа для управления партнерами\nВерсия 1.0\n\nРазработано в рамках производственной практики",
                "О программе", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        protected override void OnClosed(EventArgs e)
        {
            _partnerService?.Dispose();
            base.OnClosed(e);
        }
    }
}