using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using AgroTool.Database;
using AgroTool.Models;

namespace AgroTool.Views
{
    public partial class NotificationsForm : Form
    {
        private User _currentUser;
        private RequestService _requestService;
        private List<Request> _requests;
        private Panel headerPanel;
        private Button btnBack;
        private Label lblTitle;
        private Panel statsPanel;
        private Panel filtersPanel;
        private FlowLayoutPanel requestsPanel;
        private ComboBox cmbFilter;
        private Label lblTotalCount;
        private Label lblUnreadCount;
        private Button btnRefresh;

        public NotificationsForm(User currentUser)
        {
            _currentUser = currentUser;
            _requestService = new RequestService();
            InitializeCustomComponents();
            LoadRequests();
        }

        private void InitializeCustomComponents()
        {
            // Настройки формы
            this.Text = "AgroTool - Уведомления и обращения";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(800, 600);
            this.BackColor = Color.FromArgb(245, 245, 240);
            this.Font = new Font("Segoe UI", 10);

            // Верхняя панель
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(240, 248, 240)
            };

            btnBack = new Button
            {
                Text = "← Назад",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(60, 80, 60),
                BackColor = Color.FromArgb(230, 240, 230),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Size = new Size(100, 35),
                Location = new Point(20, 18),
                Cursor = Cursors.Hand
            };

            btnBack.MouseEnter += (s, e) => btnBack.BackColor = Color.FromArgb(210, 230, 210);
            btnBack.MouseLeave += (s, e) => btnBack.BackColor = Color.FromArgb(230, 240, 230);

            lblTitle = new Label
            {
                Text = "🔔 УВЕДОМЛЕНИЯ И ОБРАЩЕНИЯ",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 140, 60),
                Location = new Point(140, 22),
                AutoSize = true
            };

            btnRefresh = new Button
            {
                Text = "🔄 Обновить",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(60, 80, 60),
                BackColor = Color.FromArgb(230, 240, 230),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Size = new Size(100, 35),
                Location = new Point(860, 18),
                Cursor = Cursors.Hand
            };

            btnRefresh.MouseEnter += (s, e) => btnRefresh.BackColor = Color.FromArgb(210, 230, 210);
            btnRefresh.MouseLeave += (s, e) => btnRefresh.BackColor = Color.FromArgb(230, 240, 230);

            headerPanel.Controls.AddRange(new Control[] { btnBack, lblTitle, btnRefresh });

            // Панель статистики
            statsPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(250, 250, 245),
                Padding = new Padding(20)
            };

            lblTotalCount = new Label
            {
                Text = "Всего: 0",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 80, 80),
                Location = new Point(20, 18),
                AutoSize = true
            };

            lblUnreadCount = new Label
            {
                Text = "Непрочитано: 0",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(200, 100, 100),
                Location = new Point(150, 18),
                AutoSize = true
            };

            statsPanel.Controls.AddRange(new Control[] { lblTotalCount, lblUnreadCount });

            // Панель фильтров
            filtersPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.FromArgb(245, 245, 240),
                Padding = new Padding(20)
            };

            Label lblFilter = new Label
            {
                Text = "Показать:",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(100, 120, 100),
                Location = new Point(20, 13),
                AutoSize = true
            };

            cmbFilter = new ComboBox
            {
                Location = new Point(90, 10),
                Size = new Size(200, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.White
            };
            cmbFilter.Items.AddRange(new object[] { "Все обращения", "Непрочитанные", "Новые", "В работе", "Решенные" });
            cmbFilter.SelectedIndex = 0;
            cmbFilter.SelectedIndexChanged += (s, e) => FilterRequests();

            filtersPanel.Controls.AddRange(new Control[] { lblFilter, cmbFilter });

            // Панель с обращениями
            requestsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(250, 250, 245),
                AutoScroll = true,
                Padding = new Padding(20),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };

            // Добавляем панели на форму
            this.Controls.Add(requestsPanel);
            this.Controls.Add(filtersPanel);
            this.Controls.Add(statsPanel);
            this.Controls.Add(headerPanel);

            // Подписываемся на события
            btnBack.Click += (s, e) => this.Close();
            btnRefresh.Click += (s, e) => LoadRequests();
        }

        private void LoadRequests()
        {
            _requests = _requestService.GetAllRequests();
            UpdateStats();
            DisplayRequests();
        }

        private void UpdateStats()
        {
            lblTotalCount.Text = $"Всего: {_requests.Count}";
            int unreadCount = _requests.Count(r => !r.IsRead);
            lblUnreadCount.Text = $"Непрочитано: {unreadCount}";
        }

        private void FilterRequests()
        {
            DisplayRequests();
        }

        private void DisplayRequests()
        {
            requestsPanel.Controls.Clear();

            var filteredRequests = GetFilteredRequests();

            if (filteredRequests.Count == 0)
            {
                Label lblEmpty = new Label
                {
                    Text = "✨ Нет обращений",
                    Font = new Font("Segoe UI", 14, FontStyle.Italic),
                    ForeColor = Color.FromArgb(150, 150, 150),
                    AutoSize = true,
                    Padding = new Padding(20)
                };
                requestsPanel.Controls.Add(lblEmpty);
                return;
            }

            foreach (var request in filteredRequests)
            {
                requestsPanel.Controls.Add(CreateRequestCard(request));
            }
        }

        private List<Request> GetFilteredRequests()
        {
            return cmbFilter.SelectedIndex switch
            {
                1 => _requests.Where(r => !r.IsRead).ToList(),
                2 => _requests.Where(r => r.Status == "New").ToList(),
                3 => _requests.Where(r => r.Status == "InProgress").ToList(),
                4 => _requests.Where(r => r.Status == "Resolved").ToList(),
                _ => _requests
            };
        }

        private Panel CreateRequestCard(Request request)
        {
            Panel card = new Panel
            {
                Size = new Size(920, 180),
                Margin = new Padding(0, 0, 0, 15),
                BackColor = request.IsRead ? Color.FromArgb(250, 250, 250) : Color.FromArgb(255, 255, 240),
                BorderStyle = BorderStyle.None
            };

            // Скругленные углы
            card.Paint += (s, e) =>
            {
                GraphicsPath path = new GraphicsPath();
                path.AddArc(0, 0, 20, 20, 180, 90);
                path.AddArc(card.Width - 20, 0, 20, 20, 270, 90);
                path.AddArc(card.Width - 20, card.Height - 20, 20, 20, 0, 90);
                path.AddArc(0, card.Height - 20, 20, 20, 90, 90);
                path.CloseFigure();
                card.Region = new Region(path);

                // Рамка
                using (Pen pen = new Pen(request.IsRead ? Color.FromArgb(220, 220, 220) : Color.FromArgb(180, 140, 60), 1))
                {
                    e.Graphics.DrawPath(pen, path);
                }
            };

            // Статус-индикатор
            Panel statusIndicator = new Panel
            {
                Size = new Size(10, 180),
                Location = new Point(0, 0),
                BackColor = request.Status switch
                {
                    "New" => Color.FromArgb(100, 150, 200),
                    "InProgress" => Color.FromArgb(200, 150, 50),
                    "Resolved" => Color.FromArgb(100, 150, 100),
                    _ => Color.FromArgb(150, 150, 150)
                }
            };

            // Иконка
            Label lblIcon = new Label
            {
                Text = request.IsRead ? "📧" : "📨",
                Font = new Font("Segoe UI", 24),
                ForeColor = request.IsRead ? Color.FromArgb(150, 150, 150) : Color.FromArgb(180, 140, 60),
                Location = new Point(20, 20),
                AutoSize = true
            };

            // Заголовок (ФИО)
            Label lblName = new Label
            {
                Text = request.FullName,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 80, 60),
                Location = new Point(80, 20),
                AutoSize = true
            };

            // Должность и email
            Label lblPosition = new Label
            {
                Text = $"{request.Position} • {request.Email}",
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.FromArgb(120, 140, 120),
                Location = new Point(80, 45),
                AutoSize = true
            };

            // Дата
            Label lblDate = new Label
            {
                Text = request.CreatedAt.ToString("dd.MM.yyyy HH:mm"),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(150, 150, 150),
                Location = new Point(750, 25),
                AutoSize = true
            };

            // Статус
            Label lblStatus = new Label
            {
                Text = request.Status switch
                {
                    "New" => "🆕 Новое",
                    "InProgress" => "⏳ В работе",
                    "Resolved" => "✅ Решено",
                    _ => request.Status
                },
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = request.Status switch
                {
                    "New" => Color.FromArgb(100, 150, 200),
                    "InProgress" => Color.FromArgb(200, 150, 50),
                    "Resolved" => Color.FromArgb(100, 150, 100),
                    _ => Color.FromArgb(150, 150, 150)
                },
                Location = new Point(750, 50),
                AutoSize = true
            };

            // Текст сообщения
            TextBox txtMessage = new TextBox
            {
                Text = request.Message,
                Location = new Point(80, 75),
                Size = new Size(700, 60),
                Multiline = true,
                ReadOnly = true,
                BackColor = request.IsRead ? Color.FromArgb(250, 250, 250) : Color.FromArgb(255, 255, 240),
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(80, 80, 80),
            };

            // Кнопки действий
            Button btnMarkRead = new Button
            {
                Text = request.IsRead ? "✓ Прочитано" : "◯ Отметить прочитанным",
                Font = new Font("Segoe UI", 9),
                ForeColor = request.IsRead ? Color.FromArgb(150, 150, 150) : Color.FromArgb(60, 80, 60),
                BackColor = request.IsRead ? Color.FromArgb(240, 240, 240) : Color.FromArgb(230, 240, 230),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Size = new Size(150, 30),
                Location = new Point(80, 140),
                Cursor = Cursors.Hand,
                Enabled = !request.IsRead
            };

            ComboBox cmbStatus = new ComboBox
            {
                Location = new Point(240, 140),
                Size = new Size(120, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9),
                BackColor = Color.White,
                Tag = request.Id
            };
            cmbStatus.Items.AddRange(new object[] { "Новое", "В работе", "Решено" });
            cmbStatus.SelectedItem = request.Status switch
            {
                "New" => "Новое",
                "InProgress" => "В работе",
                "Resolved" => "Решено",
                _ => "Новое"
            };

            Button btnSave = new Button
            {
                Text = "💾",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(60, 80, 60),
                BackColor = Color.FromArgb(230, 240, 230),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Size = new Size(30, 30),
                Location = new Point(370, 140),
                Cursor = Cursors.Hand
            };

            // Обработчики
            btnMarkRead.Click += (s, e) =>
            {
                _requestService.MarkAsRead(request.Id);
                LoadRequests();
            };

            btnSave.Click += (s, e) =>
            {
                string newStatus = cmbStatus.SelectedItem.ToString() switch
                {
                    "Новое" => "New",
                    "В работе" => "InProgress",
                    "Решено" => "Resolved",
                    _ => "New"
                };
                _requestService.UpdateStatus(request.Id, newStatus);
                LoadRequests();
            };

            card.Controls.AddRange(new Control[] {
                statusIndicator, lblIcon, lblName, lblPosition, lblDate, lblStatus,
                txtMessage, btnMarkRead, cmbStatus, btnSave
            });

            return card;
        }
    }
}