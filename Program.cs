using Microsoft.Data.SqlClient;
namespace Shop;

public record Item(long Id, string Name)
{
    public override string ToString() => Name;
}

public static class Db
{
    // Замените имя сервера, если у вас не SQL Server Express
    const string ConnectionString = @"Server=.\MSSQLSERVER01;Database=ShopDb;Integrated Security=True;TrustServerCertificate=True";
    static SqlCommand Command(string sql, object[] args)
    {
        var connection = new SqlConnection(ConnectionString);
        connection.Open();
        var command = connection.CreateCommand();
        command.CommandText = sql;
        for (int i = 0; i < args.Length; i++)
            command.Parameters.AddWithValue("@p" + i, args[i] ?? DBNull.Value);
        return command;
    }

    public static void Init() => Query("SELECT 1 AS ok FROM users");

    public static void Run(string sql, params object[] args)
    {
        using var command = Command(sql, args);
        using var connection = command.Connection;
        command.ExecuteNonQuery();
    }

    public static List<Dictionary<string, object>> Query(string sql, params object[] args)
    {
        using var command = Command(sql, args);
        using var connection = command.Connection;
        using var reader = command.ExecuteReader();
        var rows = new List<Dictionary<string, object>>();
        while (reader.Read())
        {
            var row = new Dictionary<string, object>();
            for (int i = 0; i < reader.FieldCount; i++)
                row[reader.GetName(i)] = reader.GetValue(i);
            rows.Add(row);
        }
        return rows;
    }

    public static Item[] Items(string table) =>
        Query($"SELECT id, name FROM {table} ORDER BY name")
            .Select(r => new Item((long)r["id"], (string)r["name"]))
            .ToArray();
}

public static class Ui
{
    public static readonly Color Extra = ColorTranslator.FromHtml("#7FFF00");
    public static readonly Color Accent = ColorTranslator.FromHtml("#00FA9A");

    public static string Resource(string name) => Path.Combine(AppContext.BaseDirectory, "Resources", name);

    public static void Setup(Form form, string title)
    {
        form.Text = title;
        form.Font = new Font("Times New Roman", 12);
        form.BackColor = Color.White;
        form.StartPosition = FormStartPosition.CenterScreen;
        if (File.Exists(Resource("icon.ico")))
            form.Icon = new Icon(Resource("icon.ico"));
    }

    public static Button Button(string text, Action action)
    {
        var button = new Button { Text = text, AutoSize = true, BackColor = Accent };
        button.Click += (s, e) => action();
        return button;
    }

    // Копия в памяти не блокирует файл, поэтому его можно удалить при замене фото
    public static Image LoadImage(string path)
    {
        if (!File.Exists(path))
            return null;
        using var stream = new MemoryStream(File.ReadAllBytes(path));
        using var image = Image.FromStream(stream);
        return new Bitmap(image);
    }

    public static void Error(string text) =>
        MessageBox.Show(text, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

    public static bool Confirm(string text) =>
        MessageBox.Show(text, "Предупреждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;
}

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.ThreadException += (s, e) => Ui.Error($"{e.Exception.Message}\nПовторите действие или перезапустите приложение.");
        try
        {
            Db.Init();
        }
        catch (Exception ex)
        {
            Ui.Error($"Нет подключения к базе данных: {ex.Message}\nЗапустите SQL Server, выполните database.sql и проверьте имя сервера.");
            return;
        }
        Application.Run(new LoginForm());
    }
}
