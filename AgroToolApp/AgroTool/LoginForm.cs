using AgroTool.Database;
using AgroTool.Views;

namespace AgroTool
{
    public partial class LoginForm : Form
    {
        UserService _userService = new UserService();
        public LoginForm()
        {
            InitializeComponent();
            
            linkRequest.LinkBehavior = LinkBehavior.NeverUnderline;
            btnLogin.Click += BtnLogin_Click;
            linkRequest.LinkClicked += LinkRequest_LinkClicked;

            // Обработка нажатия Enter
            txtPassword.KeyPress += TxtPassword_KeyPress;

            this.FormClosed += LoginForm_FormClosed;
        }



        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Если форма авторизации закрыта, выходим из приложения
            Application.Exit();
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, введите логин и пароль",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var user = _userService.Authenticate(username, password);

                if (user != null)
                {
                    MainForm mainForm = new MainForm(user);
                    mainForm.Show();

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль.",
                        "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при авторизации: {ex.Message}.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                BtnLogin_Click(sender, e);
            }
        }

        private void LinkRequest_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var requestForm = new RequestForm();
            requestForm.ShowDialog();
        }
    }
}
