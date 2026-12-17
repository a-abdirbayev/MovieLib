using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using VideoRentLib.Core.Data.Repositories;
using VideoRentLib.Core.Models;

namespace POS
{
    public partial class MainForm : Form
    {
        private const string ClientsQuery = @"SELECT client_id AS [№], client_name AS [Имя],
            client_phone AS [Телефон], client_address AS [Адрес]
            FROM ml.Client ORDER BY client_name, client_id";

        private const string CassettesQuery = @"SELECT c.cassette_number AS [№], m.movie_title AS [Фильм],
            c.available_copies AS [Доступно], c.total_copies AS [Всего],
            c.cassette_deposit_amount AS [Залог], c.cassette_drp AS [За сутки]
            FROM ml.Cassette AS c
            LEFT JOIN ml.CassetteContent AS cc ON cc.cassette_number = c.cassette_number
            LEFT JOIN ml.Movie AS m ON m.movie_id = cc.movie_id";

        private const string RentalsQuery = @"SELECT r.cassette_number AS [Кассета],
            r.client_id AS [№ клиента], c.client_name AS [Клиент], r.rental_date AS [Выдана],
            r.rental_duration_days AS [Дней], DATEADD(day, r.rental_duration_days, r.rental_date) AS [Срок возврата],
            r.return_date AS [Возвращена], t.rent_name AS [Тип проката],
            r.rent_id AS [TypeId], CONVERT(nvarchar(40), r.rental_date, 126) AS [IssuedKey]
            FROM ml.CassetteRental AS r
            LEFT JOIN ml.Client AS c ON c.client_id = r.client_id
            LEFT JOIN ml.RentalType AS t ON t.rent_id = r.rent_id";

        private readonly Panel content = new Panel();
        private readonly ToolStripButton refresh = new ToolStripButton("Обновить");
        private PosDatabase database;
        private Action openPage;
        private ToolStripButton activeButton;

        public MainForm()
        {
            InitializeComponent();
            Text = "MovieLib POS — Видеопрокат";
            content.Dock = DockStyle.Fill;
            content.Padding = new Padding(12, 8, 12, 8);
            Controls.Add(content);
            content.BringToFront();

            fileToolStripMenuItem.DropDownItems.Add("Обновить", null, delegate { Reload(); });
            fileToolStripMenuItem.DropDownItems.Add("Выход", null, delegate { Close(); });
            AddSection(операцииToolStripMenuItem, toolStripButton1, "Выдача", ShowIssue);
            AddSection(операцииToolStripMenuItem, toolStripButton2, "Возврат", ShowReturn);
            AddSection(базаДанныхToolStripMenuItem, toolStripButton3, "Клиенты", ShowClients);
            AddSection(базаДанныхToolStripMenuItem, toolStripButton4, "Фильмы", ShowMovies);
            AddSection(базаДанныхToolStripMenuItem, toolStripButton5, "Кассеты", ShowCassettes);
            AddSection(операцииToolStripMenuItem, toolStripButton6, "Платежи", ShowPayments);
            помощьToolStripMenuItem.DropDownItems.Add("О программе", null, delegate
            {
                MessageBox.Show(this, "MovieLib POS\nРабочее место кассира видеопроката.\nF5 — обновить текущий раздел.",
                    "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
            toolStrip1.Items.Add(new ToolStripSeparator());
            toolStrip1.Items.Add(refresh);
            refresh.Click += delegate { Reload(); };
            toolStripStatusLabel1.TextAlign = ContentAlignment.MiddleLeft;
            toolStripStatusLabel1.Spring = true;
            toolStripStatusLabel2.AutoSize = true;
            toolStripStatusLabel2.Text = "MovieLib";
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData != Keys.F5)
                return base.ProcessCmdKey(ref msg, keyData);
            Reload();
            return true;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            BeginInvoke((MethodInvoker)delegate { toolStripButton1.PerformClick(); });
        }

        private void AddSection(ToolStripMenuItem menu, ToolStripButton button, string name, Action show)
        {
            button.Text = name;
            EventHandler open = delegate
            {
                if (activeButton != null)
                    activeButton.Checked = false;
                activeButton = button;
                button.Checked = true;
                openPage = show;
                Reload();
            };
            button.Click += open;
            menu.DropDownItems.Add(name, null, open);
        }

        private void Reload()
        {
            Reload(null);
        }

        private void Reload(string completed)
        {
            if (openPage == null)
                return;
            ClearContent();
            try
            {
                UseWaitCursor = true;
                toolStripStatusLabel1.Text = "Загрузка…";
                statusStrip1.Refresh();
                if (database == null)
                    database = new PosDatabase();
                openPage();
                toolStripStatusLabel1.Text = completed ?? "Готово";
            }
            catch (Exception error)
            {
                ClearContent();
                Label message = new Label();
                message.Dock = DockStyle.Fill;
                message.TextAlign = ContentAlignment.MiddleCenter;
                message.Text = "Не удалось открыть раздел.\n\n" + error.Message +
                    "\n\nНажмите «Обновить» или F5, чтобы повторить.";
                content.Controls.Add(message);
                toolStripStatusLabel1.Text = completed == null
                    ? "Раздел недоступен" : completed + " Список не обновился.";
                database = null;
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private void ClearContent()
        {
            while (content.Controls.Count != 0)
                content.Controls[0].Dispose();
        }

        private void Save(Action operation, string completed)
        {
            try
            {
                UseWaitCursor = true;
                operation();
            }
            catch (Exception error)
            {
                toolStripStatusLabel1.Text = "Ошибка операции. Обновите список перед повтором.";
                MessageBox.Show(this, error.Message, "Ошибка операции",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            finally
            {
                UseWaitCursor = false;
            }
            Reload(completed);
        }

        private void ShowIssue()
        {
            DataTable clientRows = database.Read(ClientsQuery);
            DataTable cassetteRows = database.Read(CassettesQuery +
                " WHERE c.available_copies > 0 ORDER BY m.movie_title, c.cassette_number");
            List<RentalType> types = new RentalTypeRepository(database.Connection).GetAll();

            TableLayoutPanel page = CreatePage(2);
            DataGridView clients = AddGrid(page, "1. Выберите клиента", clientRows);
            DataGridView cassettes = AddGrid(page, "2. Выберите доступную кассету", cassetteRows);
            ComboBox rentalType = new ComboBox();
            rentalType.Width = 175;
            rentalType.DropDownStyle = ComboBoxStyle.DropDownList;
            rentalType.DisplayMember = "Name";
            rentalType.DataSource = types;
            NumericUpDown days = new NumericUpDown();
            days.Minimum = 1;
            days.Maximum = 365;
            days.Width = 58;
            FlowLayoutPanel footer = AddFooter(page);
            AddField(footer, "Тип проката", rentalType);
            AddField(footer, "Дней", days);
            Button issue = AddButton(footer, "Выдать кассету", delegate
            {
                DataRowView client = Selection(clients);
                DataRowView cassette = Selection(cassettes);
                RentalType type = rentalType.SelectedItem as RentalType;
                if (client == null || cassette == null || type == null)
                    return;
                int number = Convert.ToInt32(cassette["№"]);
                int clientId = Convert.ToInt32(client["№"]);
                int duration = (int)days.Value;
                if (Confirm(String.Format("Выдать кассету №{0} клиенту «{1}» на {2} дн.?",
                    number, client["Имя"], duration)))
                    Save(delegate { database.Issue(number, clientId, type.RentId, duration); }, "Кассета выдана.");
            });
            BindEnabled(issue, delegate
            {
                return Selection(clients) != null && Selection(cassettes) != null && rentalType.SelectedItem != null;
            }, clients, cassettes);
            rentalType.SelectedIndexChanged += delegate
            {
                issue.Enabled = Selection(clients) != null && Selection(cassettes) != null && rentalType.SelectedItem != null;
            };
        }

        private void ShowReturn()
        {
            DataTable rows = database.Read(RentalsQuery +
                " WHERE r.return_date IS NULL ORDER BY r.rental_date DESC");
            TableLayoutPanel page = CreatePage(1);
            DataGridView rentals = AddGrid(page, "Открытые выдачи", rows, "TypeId", "IssuedKey", "Возвращена");
            FlowLayoutPanel footer = AddFooter(page);
            Button accept = AddButton(footer, "Принять возврат", delegate
            {
                DataRowView rental = Selection(rentals);
                if (rental == null || rental["Кассета"] == DBNull.Value)
                    return;
                int cassette = Convert.ToInt32(rental["Кассета"]);
                object client = rental["№ клиента"];
                object type = rental["TypeId"];
                object issued = rental["IssuedKey"];
                if (Confirm(String.Format("Принять кассету №{0} по выбранной выдаче?", cassette)))
                    Save(delegate { database.Return(cassette, client, type, issued); }, "Возврат проведён.");
            });
            BindEnabled(accept, delegate
            {
                DataRowView selected = Selection(rentals);
                return selected != null && selected["Кассета"] != DBNull.Value;
            }, rentals);
            AddButton(footer, "История проката", ShowHistoryWindow);
        }

        private void ShowHistoryWindow()
        {
            try
            {
                DataTable rows = database.Read(RentalsQuery + " ORDER BY r.rental_date DESC");
                using (Form dialog = CreateDialog("История проката"))
                {
                    dialog.ClientSize = new Size(840, 420);
                    dialog.Controls.Add(CreateGridPanel("Все выдачи", rows, "TypeId", "IssuedKey"));
                    dialog.ShowDialog(this);
                }
            }
            catch (Exception error)
            {
                MessageBox.Show(this, error.Message, "История недоступна", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ShowClients()
        {
            DataTable rows = database.Read(ClientsQuery);
            TableLayoutPanel page = CreatePage(1);
            AddGrid(page, "Клиенты", rows);
            AddButton(AddFooter(page), "Добавить клиента", delegate
            {
                TextBox name = new TextBox();
                TextBox phone = new TextBox();
                TextBox address = new TextBox();
                if (Edit("Новый клиент", new string[] { "Имя *", "Телефон", "Адрес" },
                    new Control[] { name, phone, address },
                    delegate { return name.Text.Trim().Length != 0; }))
                {
                    Save(delegate { database.AddClient(name.Text.Trim(), phone.Text.Trim(), address.Text.Trim()); },
                        "Клиент добавлен.");
                }
                name.Dispose();
                phone.Dispose();
                address.Dispose();
            });
        }

        private void ShowMovies()
        {
            DataTable rows = database.Read(@"SELECT movie_id AS [№], movie_title AS [Название],
                movie_release_date AS [Дата выпуска], movie_length AS [Минут],
                country_id AS [Страна] FROM ml.Movie ORDER BY movie_title");
            AddGrid(CreatePage(1), "Фильмы", rows);
        }

        private void ShowCassettes()
        {
            DataTable rows = database.Read(CassettesQuery + " ORDER BY c.cassette_number, m.movie_title");
            AddGrid(CreatePage(1), "Кассеты и остатки", rows);
        }

        private void ShowPayments()
        {
            DataTable clients = database.Read(ClientsQuery);
            DataTable payments = database.Read(@"SELECT p.payment_id AS [№], p.payment_date AS [Дата],
                p.client_id AS [№ клиента], c.client_name AS [Клиент], p.cassette_count AS [Кассет],
                p.deposit AS [Залог], p.service_cost AS [Прокат], p.additional_pay AS [Доплата],
                ISNULL(p.deposit, 0) + ISNULL(p.service_cost, 0) + ISNULL(p.additional_pay, 0) AS [Итого]
                FROM ml.Payment AS p LEFT JOIN ml.Client AS c ON c.client_id = p.client_id
                ORDER BY p.payment_date DESC, p.payment_id DESC");
            TableLayoutPanel page = CreatePage(2);
            DataGridView people = AddGrid(page, "Клиенты", clients);
            AddGrid(page, "Журнал платежей", payments);
            Button pay = AddButton(AddFooter(page), "Записать платёж", delegate
            {
                DataRowView person = Selection(people);
                if (person == null)
                    return;
                int client = Convert.ToInt32(person["№"]);
                NumericUpDown count = Amount(0, 1000, 1);
                NumericUpDown deposit = Amount(2, 10000000, 0);
                NumericUpDown service = Amount(2, 10000000, 0);
                NumericUpDown extra = Amount(2, 10000000, 0);
                if (Edit("Платёж — " + person["Имя"],
                    new string[] { "Кассет", "Залог", "Прокат", "Доплата" },
                    new Control[] { count, deposit, service, extra },
                    delegate { return deposit.Value + service.Value + extra.Value > 0; }))
                {
                    Save(delegate { database.AddPayment(client, (int)count.Value, deposit.Value, service.Value, extra.Value); },
                        "Платёж записан.");
                }
                count.Dispose();
                deposit.Dispose();
                service.Dispose();
                extra.Dispose();
            });
            BindEnabled(pay, delegate { return Selection(people) != null; }, people);
        }

        private bool Confirm(string message)
        {
            return MessageBox.Show(this, message, "Подтверждение", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        private static NumericUpDown Amount(int decimals, int maximum, int value)
        {
            NumericUpDown input = new NumericUpDown();
            input.DecimalPlaces = decimals;
            input.Maximum = maximum;
            input.Value = value;
            input.ThousandsSeparator = true;
            return input;
        }

        private static Form CreateDialog(string title)
        {
            Form dialog = new Form();
            dialog.Text = title;
            dialog.StartPosition = FormStartPosition.CenterParent;
            dialog.ShowInTaskbar = false;
            dialog.MinimizeBox = false;
            return dialog;
        }

        private bool Edit(string title, string[] labels, Control[] fields, Func<bool> valid)
        {
            using (Form dialog = CreateDialog(title))
            {
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.AutoSize = true;
                dialog.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                TableLayoutPanel layout = new TableLayoutPanel();
                layout.AutoSize = true;
                layout.Padding = new Padding(12);
                layout.ColumnCount = 2;
                dialog.Controls.Add(layout);
                for (int i = 0; i < fields.Length; i++)
                {
                    Label label = new Label();
                    label.Text = labels[i];
                    label.AutoSize = true;
                    label.Anchor = AnchorStyles.Left;
                    fields[i].Width = 250;
                    layout.Controls.Add(label, 0, i);
                    layout.Controls.Add(fields[i], 1, i);
                }
                FlowLayoutPanel buttons = new FlowLayoutPanel();
                buttons.AutoSize = true;
                layout.Controls.Add(buttons, 1, fields.Length);
                dialog.AcceptButton = AddButton(buttons, "Сохранить", delegate
                {
                    if (valid())
                        dialog.DialogResult = DialogResult.OK;
                    else
                        MessageBox.Show(dialog, "Заполните обязательные поля или укажите сумму платежа.",
                            "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Information);
                });
                Button cancel = AddButton(buttons, "Отмена", delegate { });
                cancel.DialogResult = DialogResult.Cancel;
                dialog.CancelButton = cancel;
                bool accepted = dialog.ShowDialog(this) == DialogResult.OK;
                foreach (Control field in fields)
                    layout.Controls.Remove(field);
                return accepted;
            }
        }

        private TableLayoutPanel CreatePage(int sections)
        {
            TableLayoutPanel page = new TableLayoutPanel();
            page.Dock = DockStyle.Fill;
            page.ColumnCount = 1;
            for (int i = 0; i < sections; i++)
                page.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / sections));
            page.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            page.RowCount = sections + 1;
            content.Controls.Add(page);
            return page;
        }

        private static FlowLayoutPanel AddFooter(TableLayoutPanel page)
        {
            FlowLayoutPanel footer = new FlowLayoutPanel();
            footer.Dock = DockStyle.Fill;
            footer.AutoSize = true;
            page.Controls.Add(footer, 0, page.RowCount - 1);
            return footer;
        }

        private static void AddField(FlowLayoutPanel row, string labelText, Control field)
        {
            Label label = new Label();
            label.AutoSize = true;
            label.Margin = new Padding(8, 8, 4, 0);
            label.Text = labelText;
            row.Controls.Add(label);
            row.Controls.Add(field);
        }

        private static Button AddButton(FlowLayoutPanel row, string text, Action click)
        {
            Button button = new Button();
            button.Text = text;
            button.AutoSize = true;
            button.MinimumSize = new Size(82, 26);
            button.Click += delegate { click(); };
            row.Controls.Add(button);
            return button;
        }

        private static DataRowView Selection(DataGridView grid)
        {
            return grid.SelectedRows.Count == 1 ? grid.SelectedRows[0].DataBoundItem as DataRowView : null;
        }

        private static void BindEnabled(Button button, Func<bool> available, params DataGridView[] grids)
        {
            foreach (DataGridView grid in grids)
                grid.SelectionChanged += delegate { button.Enabled = available(); };
            button.Enabled = available();
        }

        private static DataGridView AddGrid(TableLayoutPanel page, string title, DataTable data, params string[] hidden)
        {
            Panel panel = CreateGridPanel(title, data, hidden);
            page.Controls.Add(panel);
            return (DataGridView)panel.Controls["grid"];
        }

        private static Panel CreateGridPanel(string title, DataTable data, params string[] hidden)
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            FlowLayoutPanel header = new FlowLayoutPanel();
            header.Dock = DockStyle.Top;
            header.Height = 30;
            Label caption = new Label();
            caption.Text = title;
            caption.AutoSize = true;
            caption.Font = SystemFonts.CaptionFont;
            caption.Margin = new Padding(2, 7, 18, 0);
            header.Controls.Add(caption);
            TextBox search = new TextBox();
            search.Width = 235;
            AddField(header, "Поиск", search);

            DataGridView grid = new DataGridView();
            grid.Name = "grid";
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.RowHeadersVisible = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = SystemColors.Window;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(242, 246, 250);
            foreach (DataColumn column in data.Columns)
            {
                DataGridViewTextBoxColumn field = new DataGridViewTextBoxColumn();
                field.DataPropertyName = column.ColumnName;
                field.HeaderText = column.ColumnName;
                field.Visible = Array.IndexOf(hidden, column.ColumnName) < 0;
                if (column.DataType == typeof(decimal))
                    field.DefaultCellStyle.Format = "N2";
                grid.Columns.Add(field);
            }
            grid.AutoGenerateColumns = false;
            grid.DataSource = data.DefaultView;
            search.TextChanged += delegate
            {
                string value = EscapeFilter(search.Text.Trim());
                List<string> terms = new List<string>();
                foreach (DataGridViewColumn column in grid.Columns)
                {
                    if (column.Visible)
                        terms.Add("Convert([" + column.DataPropertyName + "], 'System.String') LIKE '%" + value + "%'");
                }
                data.DefaultView.RowFilter = value.Length == 0 ? "" : String.Join(" OR ", terms.ToArray());
            };
            panel.Controls.Add(grid);
            panel.Controls.Add(header);
            return panel;
        }

        private static string EscapeFilter(string value)
        {
            StringBuilder escaped = new StringBuilder();
            foreach (char character in value)
            {
                if (character == '\'')
                    escaped.Append("''");
                else if (character == '[' || character == ']' || character == '%' || character == '*')
                    escaped.Append('[').Append(character).Append(']');
                else
                    escaped.Append(character);
            }
            return escaped.ToString();
        }

    }
}
