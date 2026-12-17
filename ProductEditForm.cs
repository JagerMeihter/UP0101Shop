namespace Shop;

public class ProductEditForm : Form
{
    readonly long? id;
    readonly TableLayoutPanel grid = new() { Dock = DockStyle.Fill, ColumnCount = 2, AutoScroll = true, Padding = new Padding(10) };
    readonly TextBox name = new(), description = new(), supplier = new(), unit = new();
    readonly ComboBox category = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    readonly ComboBox maker = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    readonly NumericUpDown price = new() { Maximum = 10000000, DecimalPlaces = 2 };
    readonly NumericUpDown quantity = new() { Maximum = 1000000 };
    readonly NumericUpDown discount = new() { Maximum = 100 };
    readonly PictureBox photo = new() { Size = new Size(300, 200), SizeMode = PictureBoxSizeMode.Zoom };
    string oldPhoto, newSource;

    public ProductEditForm(long? id)
    {
        this.id = id;
        Ui.Setup(this, id == null ? "Добавление товара" : "Редактирование товара");
        ClientSize = new Size(560, 700);
        category.Items.AddRange(Db.Items("categories"));
        maker.Items.AddRange(Db.Items("manufacturers"));
        if (id != null)
            Add("ID", new TextBox { Text = id.ToString(), ReadOnly = true });
        Add("Фото", photo);
        Add("", Ui.Button("Выбрать фото", Choose));
        Add("Наименование", name);
        Add("Категория", category);
        Add("Описание", description);
        Add("Производитель", maker);
        Add("Поставщик", supplier);
        Add("Цена", price);
        Add("Единица измерения", unit);
        Add("Количество", quantity);
        Add("Скидка, %", discount);
        Add("", Ui.Button("Сохранить", Save));
        Add("", Ui.Button("Назад", Close));
        if (id != null)
            Add("", Ui.Button("Удалить товар", Delete));
        Controls.Add(grid);
        if (id != null)
            Fill();
        photo.Image ??= Ui.LoadImage(Ui.Resource("picture.png"));
    }

    void Add(string title, Control control)
    {
        if (control is TextBox or ComboBox)
            control.Width = 300;
        grid.Controls.Add(new Label { Text = title, AutoSize = true });
        grid.Controls.Add(control);
    }

    static string FullPath(string file) => Path.Combine(AppContext.BaseDirectory, file);

    void Fill()
    {
        var r = Db.Query("SELECT p.*, s.name supplier FROM products p JOIN suppliers s ON s.id=p.supplier_id WHERE p.id=@p0", id)[0];
        name.Text = (string)r["name"];
        description.Text = r["description"].ToString();
        supplier.Text = (string)r["supplier"];
        unit.Text = (string)r["unit"];
        price.Value = Convert.ToDecimal(r["price"]);
        quantity.Value = (long)r["quantity"];
        discount.Value = (long)r["discount"];
        category.SelectedItem = category.Items.Cast<Item>().First(i => i.Id == (long)r["category_id"]);
        maker.SelectedItem = maker.Items.Cast<Item>().First(i => i.Id == (long)r["manufacturer_id"]);
        oldPhoto = r["photo"] as string;
        if (oldPhoto != null)
            photo.Image = Ui.LoadImage(FullPath(oldPhoto));
    }

    void Choose()
    {
        using var dialog = new OpenFileDialog { Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp" };
        if (dialog.ShowDialog() != DialogResult.OK)
            return;
        try
        {
            photo.Image = Ui.LoadImage(dialog.FileName);
            newSource = dialog.FileName;
        }
        catch (ArgumentException)
        {
            Ui.Error("Файл не является изображением. Выберите файл PNG, JPG или BMP.");
        }
    }

    void Save()
    {
        if (string.IsNullOrWhiteSpace(name.Text) || string.IsNullOrWhiteSpace(supplier.Text) || string.IsNullOrWhiteSpace(unit.Text)
            || category.SelectedItem is not Item c || maker.SelectedItem is not Item m)
        {
            Ui.Error("Заполните наименование, категорию, производителя, поставщика и единицу измерения.");
            return;
        }
        string file = oldPhoto;
        if (newSource != null)
        {
            Directory.CreateDirectory(FullPath("images"));
            file = Path.Combine("images", Guid.NewGuid() + ".png");
            using var source = Ui.LoadImage(newSource);
            double scale = Math.Min(1, Math.Min(300.0 / source.Width, 200.0 / source.Height));
            using var small = new Bitmap(source, Math.Max(1, (int)(source.Width * scale)), Math.Max(1, (int)(source.Height * scale)));
            small.Save(FullPath(file), System.Drawing.Imaging.ImageFormat.Png);
        }
        Db.Run("IF NOT EXISTS (SELECT 1 FROM suppliers WHERE name=@p0) INSERT INTO suppliers(name) VALUES(@p0)", supplier.Text.Trim());
        Db.Run(@"IF @p0 IS NULL
            INSERT INTO products(name,category_id,description,manufacturer_id,supplier_id,price,unit,quantity,discount,photo)
            VALUES(@p1,@p2,@p3,@p4,(SELECT id FROM suppliers WHERE name=@p5),@p6,@p7,@p8,@p9,@p10)
            ELSE
            UPDATE products SET name=@p1, category_id=@p2, description=@p3, manufacturer_id=@p4,
            supplier_id=(SELECT id FROM suppliers WHERE name=@p5), price=@p6, unit=@p7, quantity=@p8, discount=@p9, photo=@p10
            WHERE id=@p0",
            id, name.Text.Trim(), c.Id, description.Text, m.Id, supplier.Text.Trim(), (double)price.Value, unit.Text.Trim(), (int)quantity.Value, (int)discount.Value, file);
        if (newSource != null && oldPhoto != null)
            File.Delete(FullPath(oldPhoto));
        DialogResult = DialogResult.OK;
    }

    void Delete()
    {
        if (Db.Query("SELECT 1 FROM order_items WHERE product_id=@p0", id).Count > 0)
        {
            Ui.Error("Товар присутствует в заказе, удалить его нельзя. Сначала удалите связанные заказы.");
            return;
        }
        if (!Ui.Confirm("Удалить товар? Это действие нельзя отменить."))
            return;
        Db.Run("DELETE FROM products WHERE id=@p0", id);
        if (oldPhoto != null)
            File.Delete(FullPath(oldPhoto));
        DialogResult = DialogResult.OK;
    }
}
