using NovitskyPartnersLib.Models;
using NovitskyPartnersLib.Services;
using System;
using System.Linq;
using System.Windows;

namespace NovitskyPartnersApp
{
    public partial class PartnerEditDialog : Window
    {
        private PartnerService _partnerService;
        public Partner Partner { get; private set; }

        public PartnerEditDialog(PartnerService service, Partner partner = null)
        {
            InitializeComponent();
            _partnerService = service;
            Partner = partner ?? new Partner();

            TitleText.Text = partner == null ? "Добавление партнера" : "Редактирование партнера";
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadPartnerTypes();
            LoadData();
        }

        private void LoadPartnerTypes()
        {
            var types = _partnerService.GetPartnerTypes();
            PartnerTypeComboBox.ItemsSource = types;
            PartnerTypeComboBox.SelectedValuePath = "Id";
            PartnerTypeComboBox.DisplayMemberPath = "Name";
        }

        private void LoadData()
        {
            if (Partner.Id > 0)
            {
                PartnerTypeComboBox.SelectedValue = Partner.PartnerTypeId;
                NameTextBox.Text = Partner.Name;
                DirectorNameTextBox.Text = Partner.DirectorName;
                EmailTextBox.Text = Partner.Email;
                PhoneTextBox.Text = Partner.Phone;
                AddressTextBox.Text = Partner.Address;
                RatingTextBox.Text = Partner.Rating.ToString();
            }
            else
            {
                if (PartnerTypeComboBox.Items.Count > 0)
                    PartnerTypeComboBox.SelectedIndex = 0;
                RatingTextBox.Text = "5";
            }
        }

        private bool ValidateForm()
        {
            if (PartnerTypeComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите тип партнера", "Ошибка");
                return false;
            }

            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите наименование", "Ошибка");
                NameTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(DirectorNameTextBox.Text))
            {
                MessageBox.Show("Введите ФИО директора", "Ошибка");
                DirectorNameTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(EmailTextBox.Text))
            {
                MessageBox.Show("Введите email", "Ошибка");
                EmailTextBox.Focus();
                return false;
            }

            if (!IsValidEmail(EmailTextBox.Text))
            {
                MessageBox.Show("Введите корректный email", "Ошибка");
                EmailTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(PhoneTextBox.Text))
            {
                MessageBox.Show("Введите телефон", "Ошибка");
                PhoneTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(AddressTextBox.Text))
            {
                MessageBox.Show("Введите адрес", "Ошибка");
                AddressTextBox.Focus();
                return false;
            }

            if (!int.TryParse(RatingTextBox.Text, out int rating) || rating < 0 || rating > 10)
            {
                MessageBox.Show("Рейтинг должен быть от 0 до 10", "Ошибка");
                RatingTextBox.Focus();
                return false;
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm()) return;

            Partner.PartnerTypeId = (int)PartnerTypeComboBox.SelectedValue;
            Partner.Name = NameTextBox.Text.Trim();
            Partner.DirectorName = DirectorNameTextBox.Text.Trim();
            Partner.Email = EmailTextBox.Text.Trim();
            Partner.Phone = PhoneTextBox.Text.Trim();
            Partner.Address = AddressTextBox.Text.Trim();
            Partner.Rating = int.Parse(RatingTextBox.Text);

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}