using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using AgroTool.Models;
using AgroTool.Database;

namespace AgroTool.Views
{
    public partial class MainForm : Form
    {
        private User _currentUser;
        private Panel headerPanel;
        private FlowLayoutPanel tilesPanel;
        private Label lblUserInfo;
        private Button btnLogout;
        private System.Windows.Forms.Timer clockTimer;

        private Button tileProducts;
        private Button tileAnimals;
        private Button tileAccounts;
        private Button tileReports;
        private Button tileNotifications;
        private Button tileSettings;

        private NotificationService _notificationService;
        private Label lblNotificationBadge;

        public MainForm(User user)
        {
            _currentUser = user;
            InitializeCustomComponents();
            ConfigureTilesForUser();
            SetupEventHandlers();

            _notificationService = new NotificationService();
            CheckForNotifications();
        }

        private void InitializeCustomComponents()
        {
            // Настройки формы
            this.Text = "AgroTool";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(800, 600);
            this.BackColor = Color.FromArgb(245, 245, 240);
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            this.Padding = new Padding(0);

            

        // Создаем верхнюю панель (шапку)
        CreateHeaderPanel();

            // Создаем панель для плиток
            CreateTilesPanel();

            // Добавляем панели на форму
            this.Controls.Add(headerPanel);
            this.Controls.Add(tilesPanel);
        }

        private void CheckForNotifications()
        {
            int count = _notificationService.GetExpiringCount();

            // Можно добавить значок в шапку, если есть уведомления
            if (count > 0)
            {
                // Например, изменить цвет иконки уведомлений в меню
                foreach (Control control in tilesPanel.Controls)
                {
                    if (control is Button tile && tile.Text.Contains("УВЕДОМЛЕНИЯ"))
                    {
                        tile.Text = $"🔔 УВЕДОМЛЕНИЯ ({count})";
                        tile.ForeColor = Color.FromArgb(200, 100, 100);
                        break;
                    }
                }
            }
        }

        private void CreateHeaderPanel()
        {
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(240, 248, 240)
            };

            // Левая часть - информация о пользователе с иконкой
            Panel userPanel = new Panel
            {
                Location = new Point(20, 10),
                Size = new Size(400, 40),
                Anchor = AnchorStyles.Left
            };

            // Иконка пользователя (кружок с буквой)
            Panel userIcon = new Panel
            {
                Size = new Size(40, 40),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(180, 210, 180)
            };

            userIcon.Paint += (s, e) =>
            {
                GraphicsPath path = new GraphicsPath();
                path.AddEllipse(0, 0, 39, 39);
                userIcon.Region = new Region(path);

                string initial = _currentUser.FullName.Length > 0
                    ? _currentUser.FullName[0].ToString().ToUpper()
                    : "?";

                using (Font font = new Font("Segoe UI", 16, FontStyle.Bold))
                using (SolidBrush brush = new SolidBrush(Color.White))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.DrawString(initial, font, brush, 10, 4);
                }
            };

            Label lblName = new Label
            {
                Text = _currentUser.FullName,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 80, 60),
                Location = new Point(50, 0),
                AutoSize = true
            };

            Label lblRole = new Label
            {
                Text = GetRoleDisplay(_currentUser.Role),
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.FromArgb(120, 140, 120),
                Location = new Point(50, 22),
                AutoSize = true
            };

            userPanel.Controls.Add(userIcon);
            userPanel.Controls.Add(lblName);
            userPanel.Controls.Add(lblRole);

            // Правая часть - кнопка выхода и часы
            Panel rightPanel = new Panel
            {
                Size = new Size(230, 40),
                Anchor = AnchorStyles.Right
            };

            // Часы
            Label lblClock = new Label
            {
                Text = DateTime.Now.ToString("HH:mm"),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 120, 100),
                Location = new Point(-2, 8),
                AutoSize = true
            };

            clockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            clockTimer.Tick += (s, e) => lblClock.Text = DateTime.Now.ToString("HH:mm");
            clockTimer.Start();

            // Кнопка выхода
            btnLogout = new Button
            {
                Text = "🚪 Выйти",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(80, 60, 60),
                BackColor = Color.FromArgb(255, 235, 235),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Size = new Size(100, 35),
                Location = new Point(120, 2),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };

            btnLogout.MouseEnter += (s, e) => btnLogout.BackColor = Color.FromArgb(255, 200, 200);
            btnLogout.MouseLeave += (s, e) => btnLogout.BackColor = Color.FromArgb(255, 235, 235);

            rightPanel.Controls.Add(lblClock);
            rightPanel.Controls.Add(btnLogout);

            headerPanel.Controls.Add(userPanel);
            headerPanel.Controls.Add(rightPanel);

            // Позиционирование при изменении размера
            headerPanel.Resize += (s, e) =>
            {
                rightPanel.Location = new Point(headerPanel.Width - 240, 10);
            };
        }

        private void CreateTilesPanel()
        {
            tilesPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(250, 250, 245),
                Padding = new Padding(30, 80, 30, 30),
                AutoScroll = true,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight
            };

            // добавил поверх панели, дабы надпись не двигалась
            Label lblSectionTitle = new Label
            {
                Text = "🌾 РАЗДЕЛЫ СИСТЕМЫ",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 120, 100),
                Location = new Point(40, 80),
                AutoSize = true,
                BackColor = Color.FromArgb(250, 250, 245)
            };
            this.Controls.Add(lblSectionTitle);
            lblSectionTitle.BringToFront();

            // плитки
            CreateTile("ПРОДУКЦИЯ", "Управление продукцией фермы", 
                Color.FromArgb(215, 245, 215), Color.FromArgb(80, 140, 80), 
                BtnProducts_Click, "All"); // Все могут видеть

            CreateTile("ЖИВОТНЫЕ", "Учет животных и вакцинация",
                Color.FromArgb(255, 235, 215), Color.FromArgb(200, 120, 80),
                BtnAnimals_Click, "All"); // Все могут видеть

            CreateTile("АККАУНТЫ", "Управление пользователями",
                Color.FromArgb(215, 235, 255), Color.FromArgb(60, 100, 140),
                BtnAccounts_Click, "Admin"); // Только админ

            CreateTile("ОТЧЕТЫ", "Аналитика и отчетность",
                Color.FromArgb(245, 225, 255), Color.FromArgb(120, 80, 140),
                BtnReports_Click, "Admin,Zootechnician"); // Админ и зоотехник

            CreateTile("УВЕДОМЛЕНИЯ", "Системные уведомления",
                Color.FromArgb(255, 245, 215), Color.FromArgb(180, 140, 60),
                LblNotifications_Click, "All"); // Все

            CreateTile("НАСТРОЙКИ", "Параметры системы",
                Color.FromArgb(235, 235, 235), Color.FromArgb(100, 100, 100),
                BtnSettings_Click, "All"); // Все
        }

        private void CreateTile(string title, string description, Color bgColor, Color textColor, EventHandler clickHandler, string allowedRole = "All")
        {
            Button tile = new Button
            {
                Size = new Size(280, 200),
                Margin = new Padding(20, 50, 20, 20),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                BackColor = bgColor,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = textColor,
                TextAlign = ContentAlignment.MiddleCenter,
                Tag = allowedRole
            };

            // Сохраняем оригинальные цвета для эффекта наведения
            Color originalBg = bgColor;
            Color hoverBg = LightenColor(bgColor, 20);
            Color originalFg = textColor;
            Color hoverFg = DarkenColor(textColor, 20);

            // Эффект при наведении (только изменение цвета)
            tile.MouseEnter += (s, e) =>
            {
                tile.BackColor = hoverBg;
                tile.ForeColor = hoverFg;
            };

            tile.MouseLeave += (s, e) =>
            {
                tile.BackColor = originalBg;
                tile.ForeColor = originalFg;
            };

            // Кастомная отрисовка текста
            tile.Paint += (s, e) =>
            {
                Button btn = s as Button;
                if (btn == null) return;

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

                using (Font titleFont = new Font("Segoe UI", 14, FontStyle.Bold))
                using (SolidBrush brush = new SolidBrush(btn.ForeColor))
                {
                    e.Graphics.DrawString(title, titleFont, brush, 20, 60);
                }

                // описание
                using (Font descFont = new Font("Segoe UI", 10, FontStyle.Regular))
                using (SolidBrush brush = new SolidBrush(btn.ForeColor))
                {
                    e.Graphics.DrawString(description, descFont, brush,
                        new RectangleF(20, 90, 240, 80));
                }

                // линия на плитке
                using (Pen pen = new Pen(Color.FromArgb(80, btn.ForeColor), 3))
                {
                    e.Graphics.DrawLine(pen, 20, 170, 260, 170);
                }
            };

            tile.Click += clickHandler;

            tilesPanel.Controls.Add(tile);
        }

        private Color LightenColor(Color color, int amount)
        {
            return Color.FromArgb(
                Math.Min(255, color.R + amount),
                Math.Min(255, color.G + amount),
                Math.Min(255, color.B + amount)
            );
        }

        private Color DarkenColor(Color color, int amount)
        {
            return Color.FromArgb(
                Math.Max(0, color.R - amount),
                Math.Max(0, color.G - amount),
                Math.Max(0, color.B - amount)
            );
        }

        private string GetRoleDisplay(string role)
        {
            return role switch
            {
                "Admin" => "Администратор",
                "Zootechnician" => "Зоотехник",
                "Worker" => "Рабочий",
                _ => role
            };
        }

        private void ConfigureTilesForUser()
        {
            foreach (Control control in tilesPanel.Controls)
            {
                if (control is Button tile && tile.Tag != null)
                {
                    string allowedRoles = tile.Tag.ToString();

                    if (allowedRoles == "All")
                    {
                        tile.Visible = true;
                    }
                    else
                    {
                        // Разбиваем строку с ролями через запятую и проверяем
                        string[] roles = allowedRoles.Split(',');
                        tile.Visible = Array.Exists(roles, r => r.Trim() == _currentUser.Role);
                    }
                }
            }
        }

        private void SetupEventHandlers()
        {
            btnLogout.Click += BtnLogout_Click;
        }

        // Обработчики кликов
        private void BtnProducts_Click(object sender, EventArgs e)
        {
            var productsForm = new ProductsForm(_currentUser);
            productsForm.ShowDialog();
            CheckForNotifications(); // Обновляем уведомления после закрытия формы продукции
        }

        private void BtnAnimals_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Раздел 'Животные' будет доступен в следующей версии",
                "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnAccounts_Click(object sender, EventArgs e)
        {
            var accountsForm = new AccountsForm(_currentUser);
            accountsForm.ShowDialog();
        }

        private void BtnReports_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Раздел 'Отчеты' будет доступен в следующей версии",
                "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnSettings_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Раздел 'Настройки' будет доступен в следующей версии",
                "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LblNotifications_Click(object sender, EventArgs e)
        {
            var notificationsForm = new NotificationsForm(_currentUser);
            notificationsForm.ShowDialog();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Вы действительно хотите выйти из системы?",
                "Подтверждение выхода",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                clockTimer?.Stop();
                this.Hide();
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            clockTimer?.Stop();
            base.OnFormClosed(e);
            Application.Exit();
        }
    }
}