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
    public partial class ProductsForm : Form
    {
        private User _currentUser;
        private ProductService _productService;
        private List<Product> _products;

        private Panel headerPanel;
        private Button btnBack;
        private Label lblTitle;
        private Panel actionsPanel;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;
        private Panel filterPanel;
        private ComboBox cmbStatusFilter;
        private TextBox txtSearch;
        private Button btnSearch;
        private Label lblTotalCount;
        private DataGridView dataGridViewProducts;
        private NotificationService _notificationService;
        private Label lblNotificationsIndicator;

        public ProductsForm(User currentUser)
        {
            InitializeCustomComponents();
            LoadProducts();
            SetupEventHandlers();

            _currentUser = currentUser;
            _productService = new ProductService();
            _notificationService = new NotificationService();
        }

        private void InitializeCustomComponents()
        {
            // Настройки формы
            this.Text = "AgroTool - Управление продукцией";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1000, 600);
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
                Text = "📦 УПРАВЛЕНИЕ ПРОДУКЦИЕЙ",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(200, 120, 80),
                Location = new Point(140, 22),
                AutoSize = true
            };

            headerPanel.Controls.AddRange(new Control[] { btnBack, lblTitle });

            // Панель действий
            actionsPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(250, 250, 245),
                Padding = new Padding(20)
            };

            btnAdd = CreateActionButton("➕ Добавить", Color.FromArgb(215, 245, 215), Color.FromArgb(80, 140, 80));
            btnEdit = CreateActionButton("✏️ Редактировать", Color.FromArgb(215, 235, 255), Color.FromArgb(60, 100, 140));
            btnDelete = CreateActionButton("🗑️ Удалить", Color.FromArgb(255, 225, 225), Color.FromArgb(180, 80, 80));
            btnRefresh = CreateActionButton("🔄 Обновить", Color.FromArgb(235, 235, 235), Color.FromArgb(100, 100, 100));

            btnAdd.Location = new Point(20, 15);
            btnEdit.Location = new Point(150, 15);
            btnDelete.Location = new Point(280, 15);
            btnRefresh.Location = new Point(410, 15);

            actionsPanel.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnRefresh });

            // Панель фильтрации
            filterPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(245, 245, 240),
                Padding = new Padding(20)
            };

            Label lblFilter = new Label
            {
                Text = "Статус:",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(100, 120, 100),
                Location = new Point(20, 18),
                AutoSize = true
            };

            cmbStatusFilter = new ComboBox
            {
                Location = new Point(80, 15),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cmbStatusFilter.Items.AddRange(new object[] { "Все", "Свежая", "Истекает", "Просрочена" });
            cmbStatusFilter.SelectedIndex = 0;

            Label lblSearch = new Label
            {
                Text = "Поиск:",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(100, 120, 100),
                Location = new Point(250, 18),
                AutoSize = true
            };

            txtSearch = new TextBox
            {
                Location = new Point(300, 15),
                Size = new Size(200, 25),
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
                Size = new Size(80, 27),
                Location = new Point(510, 14),
                Cursor = Cursors.Hand
            };

            lblTotalCount = new Label
            {
                Text = "Всего записей: 0",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(200, 120, 80),
                Location = new Point(620, 18),
                AutoSize = true
            };

            // Индикатор уведомлений
            lblNotificationsIndicator = new Label
            {
                Text = "🔔",
                Font = new Font("Segoe UI", 14),
                ForeColor = Color.FromArgb(180, 140, 60),
                Location = new Point(800, 15),
                AutoSize = true,
                Cursor = Cursors.Hand
            };

            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(lblNotificationsIndicator, "Показать уведомления о сроках");

            lblNotificationsIndicator.Click += (s, e) => ShowExpiryNotifications();

            filterPanel.Controls.Add(lblNotificationsIndicator);

            filterPanel.Controls.AddRange(new Control[] {
                lblFilter, cmbStatusFilter, lblSearch, txtSearch, btnSearch, lblTotalCount
            });

            // Таблица продукции
            dataGridViewProducts = new DataGridView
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

            // Стиль DataGridView
            dataGridViewProducts.EnableHeadersVisualStyles = false;
            dataGridViewProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(255, 235, 215);
            dataGridViewProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(200, 120, 80);
            dataGridViewProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dataGridViewProducts.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewProducts.ColumnHeadersHeight = 40;

            dataGridViewProducts.DefaultCellStyle.BackColor = Color.FromArgb(250, 250, 245);
            dataGridViewProducts.DefaultCellStyle.ForeColor = Color.FromArgb(60, 60, 60);
            dataGridViewProducts.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 235, 215);
            dataGridViewProducts.DefaultCellStyle.SelectionForeColor = Color.FromArgb(200, 120, 80);
            dataGridViewProducts.DefaultCellStyle.Padding = new Padding(5);
            dataGridViewProducts.RowTemplate.Height = 35;
            dataGridViewProducts.GridColor = Color.FromArgb(220, 220, 220);

            // Добавляем все на форму
            this.Controls.Add(dataGridViewProducts);
            this.Controls.Add(filterPanel);
            this.Controls.Add(actionsPanel);
            this.Controls.Add(headerPanel);
        }

        private void ShowExpiryNotifications()
        {
            var notifications = _notificationService.GetProductNotifications();

            if (notifications.Count == 0)
            {
                MessageBox.Show("✅ Просроченной или истекающей продукции нет",
                    "Уведомления", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string message = "📋 УВЕДОМЛЕНИЯ О СРОКАХ:\n\n";
            message += string.Join("\n\n", notifications);

            MessageBox.Show(message, "Уведомления",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += (s, e) => LoadProducts();
            btnSearch.Click += BtnSearch_Click;
            cmbStatusFilter.SelectedIndexChanged += (s, e) => FilterProducts();
            txtSearch.KeyPress += (s, e) => { if (e.KeyChar == (char)Keys.Enter) BtnSearch_Click(s, e); };
        }

        private void LoadProducts()
        {
            _products = _productService.GetAllProducts();
            UpdateDataGridView(_products);
        }

        private void UpdateDataGridView(List<Product> products)
        {
            dataGridViewProducts.DataSource = null;
            dataGridViewProducts.DataSource = products;

            lblTotalCount.Text = $"Всего записей: {products.Count}";

            if (dataGridViewProducts.Columns.Count > 0)
            {
                dataGridViewProducts.Columns["Id"].Visible = false;
                dataGridViewProducts.Columns["ResponsibleUserId"].Visible = false;
                dataGridViewProducts.Columns["CreatedAt"].Visible = false;

                dataGridViewProducts.Columns["Name"].HeaderText = "Название";
                dataGridViewProducts.Columns["Category"].HeaderText = "Категория";
                dataGridViewProducts.Columns["Quantity"].HeaderText = "Количество";
                dataGridViewProducts.Columns["Unit"].HeaderText = "Ед.изм.";
                dataGridViewProducts.Columns["ProductionDate"].HeaderText = "Дата производства";
                dataGridViewProducts.Columns["ExpiryDate"].HeaderText = "Срок годности";
                dataGridViewProducts.Columns["ResponsibleName"].HeaderText = "Ответственный";
                dataGridViewProducts.Columns["Status"].HeaderText = "Статус";
                dataGridViewProducts.Columns["Notes"].HeaderText = "Примечание";

                // Форматирование
                dataGridViewProducts.Columns["ProductionDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
                dataGridViewProducts.Columns["ExpiryDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
                dataGridViewProducts.Columns["Quantity"].DefaultCellStyle.Format = "N2";

                // Цвет статуса
                dataGridViewProducts.CellFormatting += (s, e) =>
                {
                    if (e.ColumnIndex == dataGridViewProducts.Columns["Status"].Index && e.Value != null)
                    {
                        string status = e.Value.ToString();
                        switch (status)
                        {
                            case "Fresh":
                                e.CellStyle.ForeColor = Color.FromArgb(80, 140, 80);
                                e.CellStyle.Font = new Font(dataGridViewProducts.Font, FontStyle.Bold);
                                e.Value = "✓ Свежая";
                                break;
                            case "Expiring":
                                e.CellStyle.ForeColor = Color.FromArgb(200, 150, 50);
                                e.CellStyle.Font = new Font(dataGridViewProducts.Font, FontStyle.Bold);
                                e.Value = "⚠️ Истекает";
                                break;
                            case "Expired":
                                e.CellStyle.ForeColor = Color.FromArgb(180, 80, 80);
                                e.CellStyle.Font = new Font(dataGridViewProducts.Font, FontStyle.Bold);
                                e.Value = "✗ Просрочена";
                                break;
                        }
                    }
                };
            }
        }

        private void FilterProducts()
        {
            var filtered = _products;

            // Фильтр по статусу
            switch (cmbStatusFilter.SelectedIndex)
            {
                case 1:
                    filtered = filtered.Where(p => p.Status == "Fresh").ToList();
                    break;
                case 2:
                    filtered = filtered.Where(p => p.Status == "Expiring").ToList();
                    break;
                case 3:
                    filtered = filtered.Where(p => p.Status == "Expired").ToList();
                    break;
            }

            // Поиск по тексту
            string searchText = txtSearch.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(searchText))
            {
                filtered = filtered.Where(p =>
                    p.Name.ToLower().Contains(searchText) ||
                    p.Category.ToLower().Contains(searchText) ||
                    p.ResponsibleName.ToLower().Contains(searchText)
                ).ToList();
            }

            UpdateDataGridView(filtered);
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            FilterProducts();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var dialog = new ProductDialogForm(_currentUser))
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    var newProduct = dialog.GetProduct();
                    _productService.AddProduct(newProduct);
                    LoadProducts();
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите продукцию для редактирования", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedProduct = (Product)dataGridViewProducts.SelectedRows[0].DataBoundItem;

            using (var dialog = new ProductDialogForm(_currentUser, selectedProduct))
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    var updatedProduct = dialog.GetProduct();
                    updatedProduct.Id = selectedProduct.Id;
                    _productService.UpdateProduct(updatedProduct);
                    LoadProducts();
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_currentUser.Role != "Admin")
            {
                MessageBox.Show("Только администратор может удалять продукцию", "Доступ запрещен",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dataGridViewProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите продукцию для удаления", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedProduct = (Product)dataGridViewProducts.SelectedRows[0].DataBoundItem;

            var result = MessageBox.Show(
                $"Удалить продукцию '{selectedProduct.Name}'?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _productService.DeleteProduct(selectedProduct.Id);
                LoadProducts();
            }
        }
    }
}