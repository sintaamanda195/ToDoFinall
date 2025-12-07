using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace FamilyRecipeBook
{
    public partial class AuthForm : Form
    {
        private readonly QueryToDataBase _queryToDataBase = new QueryToDataBase();

        public AuthForm()
        {
            InitializeComponent();
            CenterToScreen();
        }

        private void AuthForm_Load(object sender, EventArgs e)
        {
            phoneTb.Text = "";
            passwordTb.Text = "";
        }

        // Кнопка "Войти"
        private void addBtn_Click(object sender, EventArgs e)
        {
            string phone = phoneTb.Text.Trim();
            string password = passwordTb.Text; // пароль лучше не триммить полностью, но можно TrimEnd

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

            string safePhone = phone.Replace("'", "''");
            string passwordHash = ComputeSha256(password);

            string query = $@"
                SELECT UserId, FullName, PasswordHash
                FROM Users
                WHERE Phone = N'{safePhone}'";

            try
            {
                DataTable table = _queryToDataBase.getTable(query);

                if (table.Rows.Count != 1)
                {
                    MessageBox.Show("Пользователь с таким телефоном не найден.", "Ошибка");
                    return;
                }

                DataRow row = table.Rows[0];
                string dbHash = row["PasswordHash"].ToString();

                if (!string.Equals(dbHash, passwordHash, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Неверный пароль.", "Ошибка");
                    return;
                }

                // Авторизация успешна
                int userId = Convert.ToInt32(row["UserId"]);

                AuthorizedUser.Id = userId;
                AuthorizedUser.Role = "user"; // пока роли нет в БД, ставим user

                Form1 mainForm = new Form1();
                mainForm.Show();
                Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при авторизации:\n" + ex.Message, "Ошибка");
            }
        }

        // Кнопка "Отмена" — переход к форме регистрации
        private void cancelBtn_Click(object sender, EventArgs e)
        {
            try
            {
                RegisterForm regForm = new RegisterForm();
                regForm.Show();
                Hide();
            }
            catch
            {
            }

            Hide();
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

        private void phoneTb_TextChanged(object sender, EventArgs e)
        {

        }

        private void passwordTb_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel11_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel10_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
