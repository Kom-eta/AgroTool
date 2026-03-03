using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AgroTool.Database;
using AgroTool.Models;

namespace AgroTool.Views
{
    public partial class ProductDialogForm : Form
    {
        private Product _product;
        private User _currentUser;
        private ProductService _productService;
        private bool _isEditMode;

        private Panel headerPanel;
        private Panel contentPanel;
        private TextBox txtName;
        private ComboBox cmbCategory;
        private NumericUpDown numQuantity;
        private ComboBox cmbUnit;
        private DateTimePicker dtpProduction;
        private DateTimePicker dtpExpiry;
        private TextBox txtNotes;
        private Button btnSave;
        private Button btnCancel;

        public ProductDialogForm(User currentUser, Product product = null)
        {
            _currentUser = currentUser;
            _product = product ?? new Product();
            _isEditMode = product != null;
            _productService = new ProductService();

            InitializeCustomComponents();
            LoadData();
        }

        private void InitializeCustomComponents()
        {
            // Настройки формы
            this.Text = _isEditMode ? "Редактирование продукции" : "Добавление продукции";
            this.Size = new Size(500, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 245, 240);

            // Верхняя панель
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(240, 248, 240)
            };

            Label lblIcon = new Label
            {
                Text = _isEditMode ? "✏️" : "📦",
                Font = new Font("Segoe UI", 28),
                ForeColor = Color.FromArgb(200, 120, 80),
                Location = new Point(20, 15),
                AutoSize = true
            };

            Label lblTitle = new Label
            {
                Text = _isEditMode ? "РЕДАКТИРОВАНИЕ ПРОДУКЦИИ" : "ДОБАВЛЕНИЕ ПРОДУКЦИИ",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(200, 120, 80),
                Location = new Point(70, 20),
                AutoSize = true
            };

            Label lblSubtitle = new Label
            {
                Text = _isEditMode ? "Измените данные продукции" : "Заполните информацию о продукции",
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.FromArgb(120, 140, 120),
                Location = new Point(70, 45),
                AutoSize = true
            };

            headerPanel.Controls.AddRange(new Control[] { lblIcon, lblTitle, lblSubtitle });

            // Панель содержимого
            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(250, 250, 245),
                Padding = new Padding(30, 20, 30, 20),
                AutoScroll = true
            };

            int yPos = 10;
            int labelWidth = 100;
            int fieldWidth = 300;

            // Название
            CreateLabel("Название:", 0, yPos + 8);
            txtName = CreateTextBox(labelWidth, yPos, fieldWidth);
            yPos += 35;

            // Категория
            CreateLabel("Категория:", 0, yPos + 8);
            cmbCategory = CreateComboBox(labelWidth, yPos, fieldWidth);
            cmbCategory.Items.AddRange(_productService.GetCategories());
            yPos += 35;

            // Количество и единица измерения
            CreateLabel("Количество:", 0, yPos + 8);

            Panel quantityPanel = new Panel
            {
                Location = new Point(labelWidth, yPos),
                Size = new Size(fieldWidth, 25)
            };

            numQuantity = new NumericUpDown
            {
                Location = new Point(0, 0),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 10),
                DecimalPlaces = 2,
                Minimum = 0,
                Maximum = 999999
            };

            cmbUnit = new ComboBox
            {
                Location = new Point(160, 0),
                Size = new Size(140, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cmbUnit.Items.AddRange(_productService.GetUnits());

            quantityPanel.Controls.Add(numQuantity);
            quantityPanel.Controls.Add(cmbUnit);
            contentPanel.Controls.Add(quantityPanel);
            yPos += 35;

            // Дата производства
            CreateLabel("Дата производства:", 0, yPos + 8);
            dtpProduction = CreateDateTimePicker(labelWidth, yPos, fieldWidth);
            yPos += 35;

            // Срок годности
            CreateLabel("Срок годности:", 0, yPos + 8);
            dtpExpiry = CreateDateTimePicker(labelWidth, yPos, fieldWidth);
            yPos += 35;

            // Ответственный (автоматически)
            CreateLabel("Ответственный:", 0, yPos + 8);
            Label lblResponsible = new Label
            {
                Text = _currentUser.FullName,
                Location = new Point(labelWidth, yPos + 3),
                Size = new Size(fieldWidth, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 80, 60)
            };
            contentPanel.Controls.Add(lblResponsible);
            yPos += 35;

            // Примечание
            CreateLabel("Примечание:", 0, yPos + 8);
            txtNotes = new TextBox
            {
                Location = new Point(labelWidth, yPos),
                Size = new Size(fieldWidth, 60),
                Font = new Font("Segoe UI", 10),
                Multiline = true,
                BorderStyle = BorderStyle.FixedSingle
            };
            contentPanel.Controls.Add(txtNotes);
            yPos += 70;

            // Кнопки
            btnSave = new Button
            {
                Text = _isEditMode ? "💾 Сохранить" : "📦 Добавить",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(200, 120, 80),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Size = new Size(150, 40),
                Location = new Point(130, yPos + 10),
                Cursor = Cursors.Hand
            };

            btnCancel = new Button
            {
                Text = "Отмена",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(80, 80, 80),
                BackColor = Color.FromArgb(220, 220, 220),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Size = new Size(100, 40),
                Location = new Point(300, yPos + 10),
                Cursor = Cursors.Hand
            };

            // Эффекты наведения
            btnSave.MouseEnter += (s, e) => btnSave.BackColor = Color.FromArgb(180, 100, 60);
            btnSave.MouseLeave += (s, e) => btnSave.BackColor = Color.FromArgb(200, 120, 80);

            btnCancel.MouseEnter += (s, e) => btnCancel.BackColor = Color.FromArgb(200, 200, 200);
            btnCancel.MouseLeave += (s, e) => btnCancel.BackColor = Color.FromArgb(220, 220, 220);

            contentPanel.Controls.Add(btnSave);
            contentPanel.Controls.Add(btnCancel);

            // Добавляем панели на форму
            this.Controls.Add(contentPanel);
            this.Controls.Add(headerPanel);

            // Подписываемся на события
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
        }

        private void CreateLabel(string text, int x, int y)
        {
            Label lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 100, 80),
                Location = new Point(x, y),
                Size = new Size(100, 20)
            };
            contentPanel.Controls.Add(lbl);
        }

        private TextBox CreateTextBox(int x, int y, int width)
        {
            TextBox txt = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 25),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };
            contentPanel.Controls.Add(txt);
            return txt;
        }

        private ComboBox CreateComboBox(int x, int y, int width)
        {
            ComboBox cmb = new ComboBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            contentPanel.Controls.Add(cmb);
            return cmb;
        }

        private DateTimePicker CreateDateTimePicker(int x, int y, int width)
        {
            DateTimePicker dtp = new DateTimePicker
            {
                Location = new Point(x, y),
                Size = new Size(width, 25),
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 10)
            };
            contentPanel.Controls.Add(dtp);
            return dtp;
        }

        private void LoadData()
        {
            if (_isEditMode)
            {
                txtName.Text = _product.Name;
                cmbCategory.SelectedItem = _product.Category;
                numQuantity.Value = _product.Quantity;
                cmbUnit.SelectedItem = _product.Unit;
                dtpProduction.Value = _product.ProductionDate;
                dtpExpiry.Value = _product.ExpiryDate;
                txtNotes.Text = _product.Notes;
            }
            else
            {
                dtpProduction.Value = DateTime.Now;
                dtpExpiry.Value = DateTime.Now.AddDays(7);
                if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
                if (cmbUnit.Items.Count > 0) cmbUnit.SelectedIndex = 0;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название продукции", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategory.Focus();
                return;
            }

            if (numQuantity.Value <= 0)
            {
                MessageBox.Show("Введите корректное количество", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numQuantity.Focus();
                return;
            }

            if (cmbUnit.SelectedItem == null)
            {
                MessageBox.Show("Выберите единицу измерения", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbUnit.Focus();
                return;
            }

            if (dtpExpiry.Value < dtpProduction.Value)
            {
                MessageBox.Show("Срок годности не может быть раньше даты производства", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Заполняем объект
            _product.Name = txtName.Text.Trim();
            _product.Category = cmbCategory.SelectedItem.ToString();
            _product.Quantity = numQuantity.Value;
            _product.Unit = cmbUnit.SelectedItem.ToString();
            _product.ProductionDate = dtpProduction.Value;
            _product.ExpiryDate = dtpExpiry.Value;
            _product.ResponsibleUserId = _currentUser.Id;
            _product.ResponsibleName = _currentUser.FullName;
            _product.Status = _productService.DetermineStatus(dtpExpiry.Value);
            _product.Notes = txtNotes.Text.Trim();

            this.DialogResult = DialogResult.OK;
        }

        public Product GetProduct() => _product;
    }
}