namespace Shop;

public class OrdersForm : Form
{
    readonly string role;
    readonly FlowLayoutPanel list = new() { Dock = DockStyle.Fill, AutoScroll = true };

    public OrdersForm(string role)
    {
        this.role = role;
        Ui.Setup(this, "Заказы");
        ClientSize = new Size(800, 550);
        var top = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, BackColor = Ui.Extra };
        top.Controls.Add(Ui.Button("Назад", Close));
        if (role == "admin")
            top.Controls.Add(Ui.Button("Добавить заказ", () => Edit(null)));
        Controls.Add(list);
        Controls.Add(top);
        Render();
    }

    void Edit(long? id)
    {
        using var form = new OrderEditForm(id);
        if (form.ShowDialog() == DialogResult.OK)
            Render();
    }

    void Render()
    {
        foreach (var old in list.Controls.Cast<Control>().ToArray())
            old.Dispose();
        foreach (var r in Db.Query("SELECT o.*, s.name status FROM orders o JOIN statuses s ON s.id=o.status_id"))
        {
            var card = new Panel { Size = new Size(750, 110), BorderStyle = BorderStyle.FixedSingle };
            var info = new Label { Bounds = new Rectangle(10, 5, 550, 100), Text = $"{r["article"]}\n{r["status"]}\n{r["address"]}\n{r["order_date"]:dd.MM.yyyy}" };
            var date = new Label { Bounds = new Rectangle(580, 5, 160, 100), TextAlign = ContentAlignment.MiddleCenter, Text = $"Дата доставки\n{r["delivery_date"]:dd.MM.yyyy}" };
            card.Controls.Add(info);
            card.Controls.Add(date);
            if (role == "admin")
            {
                long id = (long)r["id"];
                foreach (var control in new Control[] { card, info, date })
                    control.Click += (s, e) => Edit(id);
            }
            list.Controls.Add(card);
        }
    }
}
