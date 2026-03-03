using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AgroTool.Models;

namespace AgroTool.Views
{
    public partial class UserDialogForm : Form
    {
        private User _user;
        private Random _random = new Random();

        public UserDialogForm(User user = null)
        {
            InitializeComponent();

            // Добавляем роли
            cmbRole.Items.AddRange(new object[] { "Admin", "Zootechnician", "Worker" });

            // Подписываемся на события
            btnGenerate.Click += btnGenerate_Click;
            btnOk.Click += btnOk_Click;
            btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;

            if (user != null)
            {
                // Режим редактирования
                _user = user;
                LoadUserData();
                txtPassword.Enabled = false; // Нельзя менять пароль при редактировании
                btnGenerate.Enabled = false;
            }
            else
            {
                // Режим создания
                _user = new User();
                GeneratePassword(); // Сразу генерируем пароль
            }
        }

        private void LoadUserData()
        {
            txtUsername.Text = _user.Username;
            txtFullName.Text = _user.FullName;
            txtEmail.Text = _user.Email;
            txtPosition.Text = _user.Position;
            txtPhone.Text = _user.Phone;
            cmbRole.SelectedItem = _user.Role;
            txtPassword.Text = "********"; // Заглушка для пароля
        }

        private void GeneratePassword()
        {
            string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz0123456789!@#$%";
            string password = new string(Enumerable.Repeat(chars, 8)
                .Select(s => s[_random.Next(s.Length)]).ToArray());
            txtPassword.Text = password;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            GeneratePassword();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text) ||
                cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Заполните все обязательные поля", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_user.Id == 0 && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите пароль или сгенерируйте его", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _user.Username = txtUsername.Text.Trim();
            _user.FullName = txtFullName.Text.Trim();
            _user.Email = txtEmail.Text.Trim();
            _user.Position = txtPosition.Text.Trim();
            _user.Phone = txtPhone.Text.Trim();
            _user.Role = cmbRole.SelectedItem.ToString();

            DialogResult = DialogResult.OK;
        }

        public User GetUser() => _user;

        public string GetPassword() => txtPassword.Text;
    }
}
