namespace Shop;

public class OrderEditForm : Form
{
    readonly long? id;
    readonly TextBox article = new() { Width = 300 };
    readonly TextBox address = new() { Width = 300 };
    readonly ComboBox status = new() { Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
    readonly DateTimePicker ordered = new() { Width = 300 };
    readonly DateTimePicker delivered = new() { Width = 300 };

    public OrderEditForm(long? id)
    {
        this.id = id;
        Ui.Setup(this, id == null ? "Добавление заказа" : "Редактирование заказа");
        ClientSize = new Size(360, 450);
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, Padding = new Padding(20), WrapContents = false, AutoScroll = true };
        void Add(string title, Control control)
        {
            panel.Controls.Add(new Label { Text = title, AutoSize = true });
            panel.Controls.Add(control);
        }
        status.Items.AddRange(Db.Items("statuses"));
        Add("Артикул", article);
        Add("Статус заказа", status);
        Add("Адрес пункта выдачи", address);
        Add("Дата заказа", ordered);
        Add("Дата выдачи", delivered);
        panel.Controls.Add(Ui.Button("Сохранить", Save));
        panel.Controls.Add(Ui.Button("Назад", Close));
        Controls.Add(panel);
        if (id == null)
            return;
        panel.Controls.Add(Ui.Button("Удалить заказ", Delete));
        var r = Db.Query("SELECT * FROM orders WHERE id=@p0", id)[0];
        article.Text = (string)r["article"];
        address.Text = (string)r["address"];
        status.SelectedItem = status.Items.Cast<Item>().First(i => i.Id == (long)r["status_id"]);
        ordered.Value = (DateTime)r["order_date"];
        delivered.Value = (DateTime)r["delivery_date"];
    }

    void Save()
    {
        if (string.IsNullOrWhiteSpace(article.Text) || string.IsNullOrWhiteSpace(address.Text) || status.SelectedItem is not Item s)
        {
            Ui.Error("Заполните артикул, статус и адрес пункта выдачи.");
            return;
        }
        if (delivered.Value.Date < ordered.Value.Date)
        {
            Ui.Error("Дата выдачи раньше даты заказа. Исправьте одну из дат.");
            return;
        }
        if (Db.Query("SELECT 1 FROM orders WHERE article=@p0 AND (@p1 IS NULL OR id<>@p1)", article.Text.Trim(), id).Count > 0)
        {
            Ui.Error("Заказ с таким артикулом уже есть. Введите другой артикул.");
            return;
        }
        Db.Run(@"IF @p0 IS NULL
            INSERT INTO orders(article,status_id,address,order_date,delivery_date) VALUES(@p1,@p2,@p3,@p4,@p5)
            ELSE
            UPDATE orders SET article=@p1, status_id=@p2, address=@p3, order_date=@p4, delivery_date=@p5 WHERE id=@p0",
            id, article.Text.Trim(), s.Id, address.Text.Trim(), ordered.Value.ToString("yyyy-MM-dd"), delivered.Value.ToString("yyyy-MM-dd"));
        DialogResult = DialogResult.OK;
    }

    void Delete()
    {
        if (!Ui.Confirm("Удалить заказ? Это действие нельзя отменить."))
            return;
        Db.Run("DELETE FROM orders WHERE id=@p0", id);
        DialogResult = DialogResult.OK;
    }
}
