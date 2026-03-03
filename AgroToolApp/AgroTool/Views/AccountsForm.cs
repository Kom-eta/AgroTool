using AgroTool.Database;
using AgroTool.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace AgroTool.Views
{
    public partial class AccountsForm : Form
    {
        private UserService _userService;
        private List<User> _users;
        private User _currentUser;
        private Panel headerPanel;
        private Button btnBack;
        private Label lblTitle;
        private Panel actionsPanel;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnResetPassword;
        private DataGridView dataGridViewUsers;
        private Panel searchPanel;
        private TextBox txtSearch;
        private Button btnSearch;
        private Label lblResultsCount;

        public AccountsForm(User currentUser)
        {
            _currentUser = currentUser;
            _userService = new UserService();
            InitializeCustomComponents();
            LoadUsers();
            SetupEventHandlers();
        }

        private void InitializeCustomComponents()
        {
            // Настройки формы
            this.Text = "AgroTool - Управление аккаунтами";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(900, 600);
            this.BackColor = Color.FromArgb(245, 245, 240);
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            // Верхняя панель (шапка)
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(240, 248, 240)
            };

            // Кнопка назад
            btnBack = new Button
            {
                Text = "← Назад",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(60, 80, 60),
                BackColor = Color.FromArgb(230, 240, 230),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Size = new Size(100, 35),
                Location = new Point(20, 18),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };

            btnBack.MouseEnter += (s, e) => btnBack.BackColor = Color.FromArgb(210, 230, 210);
            btnBack.MouseLeave += (s, e) => btnBack.BackColor = Color.FromArgb(230, 240, 230);

            // Заголовок
            lblTitle = new Label
            {
                Text = "👥 УПРАВЛЕНИЕ АККАУНТАМИ",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 100, 140),
                Location = new Point(140, 22),
                AutoSize = true
            };

            headerPanel.Controls.Add(btnBack);
            headerPanel.Controls.Add(lblTitle);

            // Панель действий (кнопки)
            actionsPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(250, 250, 245),
                Padding = new Padding(20, 15, 20, 15)
            };

            // Создаем стилизованные кнопки
            btnAdd = CreateActionButton("➕ Добавить", Color.FromArgb(215, 245, 215), Color.FromArgb(80, 140, 80));
            btnEdit = CreateActionButton("✏️ Редактировать", Color.FromArgb(215, 235, 255), Color.FromArgb(60, 100, 140));
            btnDelete = CreateActionButton("🗑️ Удалить", Color.FromArgb(255, 225, 225), Color.FromArgb(180, 80, 80));
            btnResetPassword = CreateActionButton("🔄 Сбросить пароль", Color.FromArgb(255, 245, 215), Color.FromArgb(180, 140, 60));

            // Располагаем кнопки
            btnAdd.Location = new Point(20, 15);
            btnEdit.Location = new Point(150, 15);
            btnDelete.Location = new Point(280, 15);
            btnResetPassword.Location = new Point(410, 15);

            actionsPanel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnResetPassword });

            // Панель поиска
            searchPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(245, 245, 240),
                Padding = new Padding(20, 10, 20, 10)
            };

            Label lblSearch = new Label
            {
                Text = "Поиск:",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(100, 120, 100),
                Location = new Point(20, 18),
                AutoSize = true
            };

            txtSearch = new TextBox
            {
                Location = new Point(80, 15),
                Size = new Size(250, 25),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };

            btnSearch = new Button
            {
                Text = "🔍 Найти",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(60, 80, 60),
                BackColor = Color.FromArgb(230, 240, 230),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Size = new Size(100, 27),
                Location = new Point(340, 14),
                Cursor = Cursors.Hand
            };

            lblResultsCount = new Label
            {
                Text = "Всего записей: 0",
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.FromArgb(120, 140, 120),
                Location = new Point(460, 18),
                AutoSize = true
            };

            searchPanel.Controls.AddRange(new Control[] { lblSearch, txtSearch, btnSearch, lblResultsCount });

            // Таблица пользователей
            dataGridViewUsers = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(250, 250, 245),
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 10)
            };

            // Стиль для DataGridView
            dataGridViewUsers.EnableHeadersVisualStyles = false;
            dataGridViewUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(215, 235, 255);
            dataGridViewUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(60, 80, 60);
            dataGridViewUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dataGridViewUsers.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewUsers.ColumnHeadersHeight = 40;

            dataGridViewUsers.DefaultCellStyle.BackColor = Color.FromArgb(250, 250, 245);
            dataGridViewUsers.DefaultCellStyle.ForeColor = Color.FromArgb(60, 60, 60);
            dataGridViewUsers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(215, 235, 255);
            dataGridViewUsers.DefaultCellStyle.SelectionForeColor = Color.FromArgb(60, 80, 60);
            dataGridViewUsers.DefaultCellStyle.Padding = new Padding(5);
            dataGridViewUsers.RowTemplate.Height = 35;
            dataGridViewUsers.GridColor = Color.FromArgb(220, 220, 220);

            // Добавляем все панели на форму
            this.Controls.Add(dataGridViewUsers);
            this.Controls.Add(searchPanel);
            this.Controls.Add(actionsPanel);
            this.Controls.Add(headerPanel);
        }

        private Button CreateActionButton(string text, Color bgColor, Color textColor)
        {
            Button btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = textColor,
                BackColor = bgColor,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Size = new Size(120, 35),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Color originalBg = bgColor;
            Color hoverBg = LightenColor(bgColor, 20);

            btn.MouseEnter += (s, e) => btn.BackColor = hoverBg;
            btn.MouseLeave += (s, e) => btn.BackColor = originalBg;

            return btn;
        }

        private Color LightenColor(Color color, int amount)
        {
            return Color.FromArgb(
                Math.Min(255, color.R + amount),
                Math.Min(255, color.G + amount),
                Math.Min(255, color.B + amount)
            );
        }

        private void SetupEventHandlers()
        {
            btnBack.Click += (s, e) => this.Close();
            btnAdd.Click += btnAdd_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;
            btnResetPassword.Click += btnResetPassword_Click;
            btnSearch.Click += BtnSearch_Click;
            txtSearch.KeyPress += (s, e) => { if (e.KeyChar == (char)Keys.Enter) BtnSearch_Click(s, e); };
        }

        private void LoadUsers()
        {
            _users = _userService.GetAllUsers();
            UpdateDataGridView(_users);
        }

        private void UpdateDataGridView(List<User> users)
        {
            dataGridViewUsers.DataSource = null;
            dataGridViewUsers.DataSource = users;

            lblResultsCount.Text = $"Всего записей: {users.Count}";

            // Настройка колонок
            if (dataGridViewUsers.Columns.Count > 0)
            {
                dataGridViewUsers.Columns["Id"].Visible = false;
                dataGridViewUsers.Columns["PasswordHash"].Visible = false;
                dataGridViewUsers.Columns["Username"].HeaderText = "Логин";
                dataGridViewUsers.Columns["FullName"].HeaderText = "ФИО";
                dataGridViewUsers.Columns["Email"].HeaderText = "Email";
                dataGridViewUsers.Columns["Position"].HeaderText = "Должность";
                dataGridViewUsers.Columns["Phone"].HeaderText = "Телефон";
                dataGridViewUsers.Columns["Role"].HeaderText = "Роль";
                dataGridViewUsers.Columns["CreatedAt"].HeaderText = "Создан";
                dataGridViewUsers.Columns["IsActive"].HeaderText = "Активен";

                // Форматирование даты
                if (dataGridViewUsers.Columns["CreatedAt"] != null)
                {
                    dataGridViewUsers.Columns["CreatedAt"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                }
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(searchText))
            {
                UpdateDataGridView(_users);
                return;
            }

            var filteredUsers = _users.Where(u =>
                (u.Username?.ToLower().Contains(searchText) ?? false) ||
                (u.FullName?.ToLower().Contains(searchText) ?? false) ||
                (u.Email?.ToLower().Contains(searchText) ?? false) ||
                (u.Position?.ToLower().Contains(searchText) ?? false) ||
                (u.Phone?.ToLower().Contains(searchText) ?? false) ||
                (u.Role?.ToLower().Contains(searchText) ?? false)
            ).ToList();

            UpdateDataGridView(filteredUsers);
        }

        // Обработчики кнопок (оставляем как есть)
        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var dialog = new UserDialogForm())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    var newUser = dialog.GetUser();
                    var password = dialog.GetPassword();
                    _userService.AddUser(newUser, password);
                    LoadUsers();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count > 0)
            {
                var selectedUser = (User)dataGridViewUsers.SelectedRows[0].DataBoundItem;
                using (var dialog = new UserDialogForm(selectedUser))
                {
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        var updatedUser = dialog.GetUser();
                        updatedUser.Id = selectedUser.Id;
                        _userService.UpdateUser(updatedUser);
                        LoadUsers();
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count > 0)
            {
                var selectedUser = (User)dataGridViewUsers.SelectedRows[0].DataBoundItem;

                if (selectedUser.Id == _currentUser.Id)
                {
                    MessageBox.Show("Нельзя удалить самого себя", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = MessageBox.Show($"Удалить пользователя {selectedUser.FullName}?",
                    "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    _userService.DeleteUser(selectedUser.Id);
                    LoadUsers();
                }
            }
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsers.SelectedRows.Count > 0)
            {
                var selectedUser = (User)dataGridViewUsers.SelectedRows[0].DataBoundItem;
                string newPassword = _userService.GenerateRandomPassword();

                var result = MessageBox.Show(
                    $"Сгенерирован пароль: {newPassword}\n\nСкопируйте его и передайте пользователю.\nСохранить этот пароль?",
                    "Сброс пароля", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (result == DialogResult.Yes)
                {
                    _userService.ResetPassword(selectedUser.Id, newPassword);
                    MessageBox.Show("Пароль успешно изменен", "Готово",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}