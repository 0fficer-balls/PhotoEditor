namespace PhotoEditor.WinForms;

/// <summary>
/// Простые модальные диалоги ввода (в WinForms нет встроенного InputBox).
/// Возвращают null, если пользователь нажал «Отмена».
/// </summary>
internal static class InputDialog
{
    /// <summary>Спросить целое число.</summary>
    public static int? AskInt(string title, string label, int min, int max, int initial)
    {
        using var form = MakeForm(title, out TableLayoutPanel table);
        var input = new NumericUpDown { Minimum = min, Maximum = max, Value = Math.Clamp(initial, min, max), Dock = DockStyle.Fill };
        return RunDialog(form, table, label, input) == DialogResult.OK ? (int)input.Value : null;
    }

    /// <summary>Спросить строку.</summary>
    public static string? AskText(string title, string label, string initial = "")
    {
        using var form = MakeForm(title, out TableLayoutPanel table);
        var input = new TextBox { Text = initial, Dock = DockStyle.Fill };
        return RunDialog(form, table, label, input) == DialogResult.OK && !string.IsNullOrWhiteSpace(input.Text)
            ? input.Text
            : null;
    }

    /// <summary>Выбрать один вариант из списка. Возвращает номер выбранного варианта или null.</summary>
    public static int? AskChoice(string title, string label, IReadOnlyList<string> options, int initial = 0)
    {
        if (options.Count == 0)
            return null;

        using var form = MakeForm(title, out TableLayoutPanel table);
        form.Width = 420;
        var input = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
        foreach (string option in options)
            input.Items.Add(option);
        input.SelectedIndex = Math.Clamp(initial, 0, options.Count - 1);
        return RunDialog(form, table, label, input) == DialogResult.OK ? input.SelectedIndex : null;
    }

    private static Form MakeForm(string title, out TableLayoutPanel table)
    {
        table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(10) };
        table.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // подпись
        table.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // поле ввода
        table.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // кнопки

        var form = new Form
        {
            Text = title,
            Width = 340,
            Height = 160,
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
        };
        form.Controls.Add(table);
        return form;
    }

    private static DialogResult RunDialog(Form form, TableLayoutPanel table, string label, Control input)
    {
        table.Controls.Add(new Label { Text = label, AutoSize = true }, 0, 0);
        table.Controls.Add(input, 0, 1);

        var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill, AutoSize = true };
        var ok = new Button { Text = "OK", DialogResult = DialogResult.OK, Width = 80 };
        var cancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Width = 80 };
        buttons.Controls.Add(ok);
        buttons.Controls.Add(cancel);
        table.Controls.Add(buttons, 0, 2);

        form.AcceptButton = ok;
        form.CancelButton = cancel;
        return form.ShowDialog();
    }
}
