using Resort_Forest_Park.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Resort_Forest_Park
{
    /// <summary>
    /// Логика взаимодействия для ClientEditWindow.xaml
    /// </summary>
    public partial class ClientEditWindow : Window
    {
        private Entities.Entities entities = new Entities.Entities();
        public Entities.Clients Client { get; private set; }

        public ClientEditWindow()
        {
            InitializeComponent();
            dtpBirthDate.DisplayDateEnd = DateTime.Today; // запретить даты в будущем
        }

        // Разрешить только цифры в телефоне
        private void txtPhone_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            e.Handled = !IsTextAllowed(e.Text);
        }

        private void txtPhone_Pasting(object sender, System.Windows.DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string text = (string)e.DataObject.GetData(typeof(string));
                if (!IsTextAllowed(text))
                    e.CancelCommand();
            }
            else
                e.CancelCommand();
        }

        private bool IsTextAllowed(string text)
        {
            return Regex.IsMatch(text, @"^[0-9]*$");
        }

        private void ClearErrors()
        {
            errFullName.Text = "";
            errEmail.Text = "";
            errPassport.Text = "";
            errBirthDate.Text = "";
            errAddress.Text = "";
            errPhone.Text = "";
            errPassword.Text = "";
            lblError.Text = "";
        }

        private bool ValidateInput(out string errorMessage)
        {
            ClearErrors();
            errorMessage = "";

            bool isValid = true;

            // ФИО
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                errFullName.Text = "ФИО обязательно.";
                isValid = false;
            }

            // Email
            string email = txtEmail.Text.Trim();
            if (string.IsNullOrWhiteSpace(email))
            {
                errEmail.Text = "Email обязателен.";
                isValid = false;
            }
            else if (!IsValidEmail(email))
            {
                errEmail.Text = "Неверный формат email.";
                isValid = false;
            }

            // Паспорт
            if (string.IsNullOrWhiteSpace(txtPassport.Text))
            {
                errPassport.Text = "Паспорт обязателен.";
                isValid = false;
            }
            else
            {
                // Пример: разрешаем только "1234 567890" или "1234567890"
                if (!Regex.IsMatch(txtPassport.Text, @"^(\d{4}\s?\d{6}|\d{10})$"))
                {
                    errPassport.Text = "Формат: 1234 567890 или 1234567890";
                    isValid = false;
                }
            }

            // Дата рождения
            if (dtpBirthDate.SelectedDate == null)
            {
                errBirthDate.Text = "Укажите дату рождения.";
                isValid = false;
            }
            else if (dtpBirthDate.SelectedDate > DateTime.Today)
            {
                errBirthDate.Text = "Дата не может быть в будущем.";
                isValid = false;
            }

            // Адрес
            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                errAddress.Text = "Адрес обязателен.";
                isValid = false;
            }

            // Телефон (если указан — только цифры, мин. 10)
            if (!string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                if (txtPhone.Text.Length < 11)
                {
                    errPhone.Text = "Минимум 11 цифр.";
                    isValid = false;
                }
            }

            // Email уникальность
            if (!string.IsNullOrWhiteSpace(email) && entities.Clients.Any(c => c.email == email))
            {
                errEmail.Text = "Клиент с таким email уже существует.";
                isValid = false;
            }

            // Паспорт уникальность
            if (!string.IsNullOrWhiteSpace(txtPassport.Text))
            {
                string passport = Regex.Replace(txtPassport.Text, @"\s+", "");
                if (entities.Clients.Any(c => Regex.Replace(c.passport_data, @"\s+", "") == passport))
                {
                    errPassport.Text = "Клиент с таким паспортом уже существует.";
                    isValid = false;
                }
            }

            return isValid;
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

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput(out string errorMsg))
            {
                lblError.Text = "Исправьте ошибки в форме.";
                return;
            }

            try
            {
                int newId = entities.Clients.Any() ? entities.Clients.Max(c => c.id) + 1 : 45462597;

                var client = new Entities.Clients
                {
                    id = newId,
                    full_name = txtFullName.Text.Trim(),
                    email = txtEmail.Text.Trim(),
                    passport_data = txtPassport.Text.Trim(),
                    birth_date = dtpBirthDate.SelectedDate.Value,
                    address = txtAddress.Text.Trim(),
                    phone = txtPhone.Text.Trim(),
                    password = string.IsNullOrEmpty(txtPassword.Password) ? "-" : txtPassword.Password
                };

                entities.Clients.Add(client);
                entities.SaveChanges();

                Client = client;
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                lblError.Text = "Ошибка сохранения: " + ex.Message;
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}