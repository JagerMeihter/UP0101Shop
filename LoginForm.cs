namespace Shop;

public class LoginForm : Form
{
    readonly TextBox login = new() { Width = 260, PlaceholderText = "Логин" };
    readonly TextBox password = new() { Width = 260, PlaceholderText = "Пароль", UseSystemPasswordChar = true };

    public LoginForm()
    {
        Ui.Setup(this, "Авторизация");
        ClientSize = new Size(320, 340);
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, Padding = new Padding(25) };
        var logo = new PictureBox { Size = new Size(260, 110), SizeMode = PictureBoxSizeMode.Zoom, Image = Ui.LoadImage(Ui.Resource("logo.png")) };
        var enter = Ui.Button("Войти", SignIn);
        panel.Controls.AddRange(new Control[] { logo, login, password, enter, Ui.Button("Войти как гость", () => Open("Гость", "guest")) });
        Controls.Add(panel);
        AcceptButton = enter;
    }

    void SignIn()
    {
        var users = Db.Query("SELECT fio, role FROM users WHERE login=@p0 AND password=@p1", login.Text.Trim(), password.Text);
        if (users.Count == 0)
        {
            Ui.Error("Неверный логин или пароль. Проверьте раскладку и Caps Lock и повторите ввод.");
            return;
        }
        Open((string)users[0]["fio"], (string)users[0]["role"]);
    }

    void Open(string fio, string role)
    {
        password.Clear();
        Hide();
        using (var form = new ProductsForm(fio, role))
            form.ShowDialog();
        Show();
    }
}
