using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace FamilyRecipeBook
{
    public partial class RegisterForm : Form
    {
        private readonly QueryToDataBase _queryToDataBase = new QueryToDataBase();

        public RegisterForm()
        {
            InitializeComponent();
            CenterToScreen();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            fullNameTb.Text = "";
            phoneTb.Text = "";
            passwordTb.Text = "";
        }

        // Кнопка "Зарегистрироваться"
        private void addBtn_Click(object sender, EventArgs e)
        {
            string fullName = fullNameTb.Text.Trim();
            string phone = phoneTb.Text.Trim();
            string password = passwordTb.Text;

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Введите ФИО.", "Ошибка");
                return;
            }

            if (string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("Введите телефон.", "Ошибка");
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите пароль.", "Ошибка");
                return;
            }

            string safeFullName = fullName.Replace("'", "''");
            string safePhone = phone.Replace("'", "''");
            string passwordHash = ComputeSha256(password);

            // Проверяем, что телефон ещё не занят
            string checkQuery = $@"
                SELECT UserId
                FROM Users
                WHERE Phone = N'{safePhone}'";

            try
            {
                DataTable table = _queryToDataBase.getTable(checkQuery);

                if (table.Rows.Count > 0)
                {
                    MessageBox.Show("Пользователь с таким телефоном уже зарегистрирован.", "Ошибка");
                    return;
                }

                string insertQuery = $@"
                    INSERT INTO Users (FullName, Phone, PasswordHash)
                    VALUES (N'{safeFullName}', N'{safePhone}', '{passwordHash}')";

                _queryToDataBase.giveQuery(insertQuery);

                MessageBox.Show("Регистрация прошла успешно! Теперь вы можете войти.", "Готово");

                // Переход на форму авторизации
                AuthForm authForm = new AuthForm();
                authForm.Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при регистрации:\n" + ex.Message, "Ошибка");
            }
        }

        // Кнопка "Отмена" — назад на авторизацию
        private void cancelBtn_Click(object sender, EventArgs e)
        {
            AuthForm authForm = new AuthForm();
            authForm.Show();
            Close();
        }

        private string ComputeSha256(string raw)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(raw);
                byte[] hash = sha256.ComputeHash(bytes);

                StringBuilder sb = new StringBuilder();
                foreach (byte b in hash)
                    sb.Append(b.ToString("x2"));

                return sb.ToString();
            }
        }
    }
}
