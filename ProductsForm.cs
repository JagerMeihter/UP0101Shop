namespace Shop;

public class ProductsForm : Form
{
    readonly string role;
    readonly FlowLayoutPanel list = new() { Dock = DockStyle.Fill, AutoScroll = true };
    readonly TextBox search = new() { Width = 220, PlaceholderText = "Поиск" };
    readonly ComboBox supplier = new() { Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
    readonly ComboBox sort = new() { Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };

    public ProductsForm(string fio, string role)
    {
        this.role = role;
        Ui.Setup(this, "Список товаров");
        ClientSize = new Size(900, 650);
        var top = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, BackColor = Ui.Extra };
        top.Controls.Add(Ui.Button("Назад", Close));
        if (role is "admin" or "manager")
        {
            sort.Items.AddRange(new object[] { "Без сортировки", "Количество по возрастанию", "Количество по убыванию" });
            sort.SelectedIndex = 0;
            LoadSuppliers();
            search.TextChanged += (s, e) => Render();
            sort.SelectedIndexChanged += (s, e) => Render();
            supplier.SelectedIndexChanged += (s, e) => Render();
            top.Controls.AddRange(new Control[] { search, supplier, sort });
            top.Controls.Add(Ui.Button("Заказы", () =>
            {
                using var orders = new OrdersForm(role);
                orders.ShowDialog();
            }));
        }
        if (role == "admin")
            top.Controls.Add(Ui.Button("Добавить товар", () => Edit(null)));
        var name = new Label { Text = fio, Dock = DockStyle.Top, TextAlign = ContentAlignment.MiddleRight, Height = 26 };
        Controls.Add(list);
        Controls.Add(top);
        Controls.Add(name);
        Render();
    }

    void LoadSuppliers()
    {
        string selected = supplier.Text;
        supplier.Items.Clear();
        supplier.Items.Add("Все поставщики");
        supplier.Items.AddRange(Db.Items("suppliers"));
        supplier.SelectedIndex = Math.Max(0, supplier.FindStringExact(selected));
    }

    // Модальное окно не позволяет открыть второе окно редактирования
    void Edit(long? id)
    {
        using var form = new ProductEditForm(id);
        if (form.ShowDialog() != DialogResult.OK)
            return;
        LoadSuppliers();
        Render();
    }

    void Render()
    {
        IEnumerable<Dictionary<string, object>> rows = Db.Query(@"SELECT p.*, c.name category, m.name maker, s.name supplier FROM products p
            JOIN categories c ON c.id=p.category_id JOIN manufacturers m ON m.id=p.manufacturer_id JOIN suppliers s ON s.id=p.supplier_id");
        // Фильтрация в C#: SQLite не умеет сравнивать кириллицу без учёта регистра
        string[] words = search.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string[] fields = { "name", "category", "description", "maker", "supplier", "unit" };
        rows = rows.Where(r => words.All(w => fields.Any(f => r[f].ToString().Contains(w, StringComparison.CurrentCultureIgnoreCase))));
        if (supplier.SelectedItem is Item chosen)
            rows = rows.Where(r => (long)r["supplier_id"] == chosen.Id);
        if (sort.SelectedIndex == 1)
            rows = rows.OrderBy(r => (long)r["quantity"]);
        if (sort.SelectedIndex == 2)
            rows = rows.OrderByDescending(r => (long)r["quantity"]);

        foreach (var old in list.Controls.Cast<Control>().ToArray())
            old.Dispose();
        foreach (var row in rows.ToList())
            list.Controls.Add(Card(row));
    }

    Panel Card(Dictionary<string, object> r)
    {
        long discount = (long)r["discount"];
        double price = Convert.ToDouble(r["price"]);
        var card = new Panel { Size = new Size(850, 200), BorderStyle = BorderStyle.FixedSingle };
        if ((long)r["quantity"] == 0)
            card.BackColor = Color.LightBlue;
        else if (discount > 15)
            card.BackColor = ColorTranslator.FromHtml("#2E8B57");

        string file = r["photo"] as string;
        var photo = new PictureBox { Bounds = new Rectangle(10, 25, 180, 140), SizeMode = PictureBoxSizeMode.Zoom };
        photo.Image = Ui.LoadImage(Path.Combine(AppContext.BaseDirectory, file ?? "")) ?? Ui.LoadImage(Ui.Resource("picture.png"));
        photo.Disposed += (s, e) => photo.Image?.Dispose();
        var info = new FlowLayoutPanel { Bounds = new Rectangle(200, 5, 500, 188), FlowDirection = FlowDirection.TopDown, WrapContents = false };
        void Line(string text) => info.Controls.Add(new Label { Text = text, AutoSize = true, MaximumSize = new Size(490, 22), AutoEllipsis = true });
        Line($"{r["category"]} | {r["name"]}");
        Line($"Описание товара: {r["description"]}");
        Line($"Производитель: {r["maker"]}");
        Line($"Поставщик: {r["supplier"]}");

        var prices = new FlowLayoutPanel { AutoSize = true, Margin = Padding.Empty };
        var basePrice = new Label { Text = $"Цена: {price:F2}", AutoSize = true };
        prices.Controls.Add(basePrice);
        if (discount > 0)
        {
            basePrice.ForeColor = Color.Red;
            basePrice.Font = new Font("Times New Roman", 12, FontStyle.Strikeout);
            prices.Controls.Add(new Label { Text = $"{price * (100 - discount) / 100:F2}", AutoSize = true, ForeColor = Color.Black });
        }
        info.Controls.Add(prices);
        Line($"Единица измерения: {r["unit"]}");
        Line($"Количество на складе: {r["quantity"]}");
        var sale = new Label { Text = $"Скидка\n{discount}%", Bounds = new Rectangle(715, 25, 120, 140), TextAlign = ContentAlignment.MiddleCenter };
        card.Controls.AddRange(new Control[] { photo, info, sale });
        if (role == "admin")
            OnClick(card, () => Edit((long)r["id"]));
        return card;
    }

    static void OnClick(Control control, Action action)
    {
        control.Click += (s, e) => action();
        foreach (Control child in control.Controls)
            OnClick(child, action);
    }
}
