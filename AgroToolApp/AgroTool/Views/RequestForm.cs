using System;
using System.Drawing;
using System.Windows.Forms;
using AgroTool.Models;
using AgroTool.Database;

namespace AgroTool.Views
{
    public partial class RequestForm : Form
    {
        private Panel headerPanel;
        private Panel contentPanel;
        private Button btnSend;
        private Button btnCancel;
        private TextBox txtFullName;
        private TextBox txtEmail;
        private TextBox txtPosition;
        private TextBox txtMessage;
        private Label lblCharCount;

        public RequestForm()
        {
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            // Настройки формы
            this.Text = "AgroTool - Обращение к администратору";
            this.Size = new Size(500, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(245, 245, 240);

            // Верхняя панель
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(240, 248, 240)
            };

            Label lblIcon = new Label
            {
                Text = "📨",
                Font = new Font("Segoe UI", 32),
                ForeColor = Color.FromArgb(100, 120, 100),
                Location = new Point(20, 8),
                AutoSize = true
            };

            Label lblTitle = new Label
            {
                Text = "ОБРАЩЕНИЕ К АДМИНИСТРАТОРУ",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(60, 80, 60),
                Location = new Point(100, 25),
                AutoSize = true
            };

            Label lblSubtitle = new Label
            {
                Text = "Заполните форму, и мы решим Ваш вопрос",
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.FromArgb(120, 140, 120),
                Location = new Point(100, 50),
                AutoSize = true
            };

            headerPanel.Controls.AddRange(new Control[] { lblIcon, lblTitle, lblSubtitle });

            // Панель содержимого
            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(250, 250, 245),
                Padding = new Padding(30, 20, 30, 20)
            };

            // Создаем поля ввода
            int yPos = 20;
            int labelWidth = 100;
            int fieldWidth = 300;

            // ФИО
            Label lblFullName = new Label
            {
                Text = "ФИО:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 100, 80),
                Location = new Point(20, yPos + 8),
                Size = new Size(labelWidth, 20)
            };

            txtFullName = new TextBox
            {
                Location = new Point(labelWidth + 20, yPos),
                Size = new Size(fieldWidth, 30),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };

            yPos += 40;

            // Email
            Label lblEmail = new Label
            {
                Text = "Email:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 100, 80),
                Location = new Point(20, yPos + 8),
                Size = new Size(labelWidth, 20)
            };

            txtEmail = new TextBox
            {
                Location = new Point(labelWidth + 20, yPos),
                Size = new Size(fieldWidth, 30),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };

            yPos += 40;

            // Должность
            Label lblPosition = new Label
            {
                Text = "Должность:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 100, 80),
                Location = new Point(20, yPos + 8),
                Size = new Size(labelWidth, 20)
            };

            txtPosition = new TextBox
            {
                Location = new Point(labelWidth + 20, yPos),
                Size = new Size(fieldWidth, 30),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle
            };

            yPos += 40;

            // Сообщение
            Label lblMessage = new Label
            {
                Text = "Сообщение:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 100, 80),
                Location = new Point(20, yPos + 8),
                Size = new Size(labelWidth, 20)
            };

            txtMessage = new TextBox
            {
                Location = new Point(labelWidth + 20, yPos),
                Size = new Size(fieldWidth, 150),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };

            // Счетчик символов
            lblCharCount = new Label
            {
                Text = "0/500",
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                ForeColor = Color.FromArgb(150, 150, 150),
                Location = new Point(labelWidth + fieldWidth - 60, yPos + 155),
                AutoSize = true
            };

            txtMessage.TextChanged += (s, e) =>
            {
                lblCharCount.Text = $"{txtMessage.TextLength}/500";
                lblCharCount.ForeColor = txtMessage.TextLength > 450 ? Color.FromArgb(200, 100, 100) : Color.FromArgb(150, 150, 150);
            };

            // Кнопки
            btnSend = new Button
            {
                Text = "📨 Отправить",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(100, 150, 100),
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Size = new Size(150, 40),
                Location = new Point(90, yPos + 240),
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
                Size = new Size(120, 40),
                Location = new Point(270, yPos + 240),
                Cursor = Cursors.Hand
            };

            // Эффекты наведения
            btnSend.MouseEnter += (s, e) => btnSend.BackColor = Color.FromArgb(80, 130, 80);
            btnSend.MouseLeave += (s, e) => btnSend.BackColor = Color.FromArgb(100, 150, 100);

            btnCancel.MouseEnter += (s, e) => btnCancel.BackColor = Color.FromArgb(200, 200, 200);
            btnCancel.MouseLeave += (s, e) => btnCancel.BackColor = Color.FromArgb(220, 220, 220);

            // Добавляем элементы на панель
            contentPanel.Controls.AddRange(new Control[] {
                lblFullName, txtFullName,
                lblEmail, txtEmail,
                lblPosition, txtPosition,
                lblMessage, txtMessage, lblCharCount,
                btnSend, btnCancel
            });

            // Добавляем панели на форму
            this.Controls.Add(contentPanel);
            this.Controls.Add(headerPanel);

            // Подписываемся на события
            btnSend.Click += BtnSend_Click;
            btnCancel.Click += (s, e) => this.Close();
        }

        private void BtnSend_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите ФИО", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Введите email", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
            {
                MessageBox.Show("Введите корректный email", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMessage.Text))
            {
                MessageBox.Show("Введите сообщение", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMessage.Focus();
                return;
            }

            // Создаем обращение
            var request = new Request
            {
                FullName = txtFullName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Position = txtPosition.Text.Trim(),
                Message = txtMessage.Text.Trim(),
                CreatedAt = DateTime.Now,
                IsRead = false,
                Status = "New"
            };

            try
            {
                var requestService = new RequestService();
                requestService.CreateRequest(request);

                MessageBox.Show(
                    "Ваше обращение отправлено администратору!\n\nМы ответим вам в ближайшее время.",
                    "Отправлено",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при отправке: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}