using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using EsyaBul.Core;

namespace EsyaBul.Desktop;

internal sealed partial class MainForm
{
    private readonly GridControl recordsGrid = new() { Dock = DockStyle.Fill, Margin = new Padding(0) };
    private readonly GridView recordsView = new();
    private readonly GridControl matchesGrid = new() { Dock = DockStyle.Fill, Margin = new Padding(0) };
    private readonly LabelControl countLabel = new();
    private readonly LabelControl editorHeading = Heading();
    private readonly LabelControl matchHint = new() { AutoSizeMode = LabelAutoSizeMode.Vertical };
    private readonly LabelControl feedbackLabel = new() { AutoSizeMode = LabelAutoSizeMode.Vertical };

    private readonly TextEdit searchEditor = new();
    private readonly ComboBoxEdit kindFilter = ComboBox("Tüm türler", "Kayıp", "Bulunan");
    private readonly ComboBoxEdit statusFilter = ComboBox("Tüm durumlar", "Açık", "Kapalı");
    private readonly LookUpEdit categoryFilter = CategoryLookup();

    private readonly TextEdit titleEditor = new();
    private readonly MemoEdit descriptionEditor = new();
    private readonly TextEdit locationEditor = new();
    private readonly LookUpEdit categoryEditor = CategoryLookup();
    private readonly ComboBoxEdit kindEditor = ComboBox("Kayıp", "Bulunan");
    private readonly ComboBoxEdit statusEditor = ComboBox("Açık", "Kapalı");
    private readonly DateEdit dateEditor = new();

    private readonly SimpleButton newButton = new() { Text = "Yeni kayıt" };
    private readonly SimpleButton saveButton = new() { Text = "Kaydet", Appearance = { FontStyleDelta = FontStyle.Bold } };
    private readonly SimpleButton deleteButton = new() { Text = "Sil" };
    private readonly SimpleButton matchButton = new() { Text = "Eşleşme öner" };

    private void BuildLayout()
    {
        Text = "EşyaBul";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1180, 764);
        MinimumSize = new Size(940, 650);
        AutoScaleMode = AutoScaleMode.Dpi;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(24, 17, 24, 20)
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 86));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(root);

        var header = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Margin = new Padding(0) };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        header.RowStyles.Add(new RowStyle(SizeType.Absolute, 39));
        header.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));
        header.Controls.Add(Heading("EşyaBul", 24), 0, 0);
        header.Controls.Add(new LabelControl { Text = "Okul için kayıp ve bulunan eşya takibi", Anchor = AnchorStyles.Left }, 0, 1);
        newButton.Dock = DockStyle.Fill;
        header.Controls.Add(newButton, 1, 0);
        root.Controls.Add(header, 0, 0);

        var body = new TableLayoutPanel { Dock = DockStyle.Fill, Margin = new Padding(0), ColumnCount = 2, RowCount = 1 };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 328));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        body.Controls.Add(BuildRecordArea(), 0, 0);
        body.Controls.Add(BuildEditor(), 1, 0);
        root.Controls.Add(body, 0, 1);
    }

    private Control BuildRecordArea()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6, Margin = new Padding(0, 0, 20, 0)
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 70));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 30));

        var filters = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 1, ColumnCount = 4, Margin = new Padding(0) };
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 98));
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 136));
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 106));

        searchEditor.Properties.NullValuePrompt = "Eşya, açıklama veya yer ara";
        searchEditor.AccessibleName = "Kayıtlarda ara";
        kindFilter.AccessibleName = "Türe göre filtrele";
        categoryFilter.AccessibleName = "Kategoriye göre filtrele";
        statusFilter.AccessibleName = "Duruma göre filtrele";

        foreach (var editor in new BaseEdit[] { searchEditor, kindFilter, categoryFilter, statusFilter })
        {
            editor.Dock = DockStyle.Fill;
            editor.Margin = new Padding(0, 0, editor == statusFilter ? 0 : 6, 0);
            filters.Controls.Add(editor);
        }

        countLabel.Anchor = AnchorStyles.Left;
        panel.Controls.Add(filters, 0, 0);
        panel.Controls.Add(countLabel, 0, 1);
        ConfigureGrid(recordsGrid, recordsView);
        AddColumn(recordsView, nameof(RecordRow.Title), "Eşya", 170);
        AddColumn(recordsView, nameof(RecordRow.Kind), "Tür", 74);
        AddColumn(recordsView, nameof(RecordRow.Category), "Kategori", 116);
        AddColumn(recordsView, nameof(RecordRow.Location), "Yer", 100);
        AddColumn(recordsView, nameof(RecordRow.Date), "Tarih", 96, FormatType.DateTime, "dd.MM.yyyy");
        AddColumn(recordsView, nameof(RecordRow.Status), "Durum", 63);
        panel.Controls.Add(recordsGrid, 0, 2);

        var matchHeader = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 1, ColumnCount = 2, Margin = new Padding(0) };
        matchHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        matchHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        matchHeader.Controls.Add(Heading("Eşleşme önerileri"), 0, 0);
        matchButton.Dock = DockStyle.Fill;
        matchButton.Margin = new Padding(0, 8, 0, 4);
        matchHeader.Controls.Add(matchButton, 1, 0);
        panel.Controls.Add(matchHeader, 0, 3);

        matchHint.Dock = DockStyle.Top;
        matchHint.Margin = new Padding(0, 3, 0, 6);
        panel.Controls.Add(matchHint, 0, 4);
        var matchesView = new GridView();
        ConfigureGrid(matchesGrid, matchesView);
        matchesView.OptionsSelection.EnableAppearanceFocusedRow = false;
        AddColumn(matchesView, nameof(MatchRow.Title), "Bulunan eşya", 150);
        AddColumn(matchesView, nameof(MatchRow.Description), "Açıklama", 220);
        AddColumn(matchesView, nameof(MatchRow.Location), "Yer", 108);
        AddColumn(matchesView, nameof(MatchRow.Date), "Tarih", 84, FormatType.DateTime, "dd.MM.yyyy");
        AddColumn(matchesView, nameof(MatchRow.Score), "Benzerlik", 80, FormatType.Numeric, "P0");
        panel.Controls.Add(matchesGrid, 0, 5);
        return panel;
    }

    private Control BuildEditor()
    {
        var scroll = new XtraScrollableControl { Dock = DockStyle.Fill, Margin = new Padding(0) };
        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1,
            Padding = new Padding(14, 0, 5, 0), Margin = new Padding(0)
        };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        fields.Controls.Add(editorHeading);
        editorHeading.Margin = new Padding(0, 0, 0, 10);

        titleEditor.Properties.MaxLength = 100;
        descriptionEditor.Properties.MaxLength = 500;
        locationEditor.Properties.MaxLength = 100;
        dateEditor.Properties.AllowNullInput = DefaultBoolean.False;
        dateEditor.Properties.MaxValue = DateTime.Today;
        dateEditor.Properties.DisplayFormat.FormatType = FormatType.DateTime;
        dateEditor.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";

        AddField(fields, "Eşya adı", titleEditor);
        AddField(fields, "Tür", kindEditor);
        AddField(fields, "Kategori", categoryEditor);
        AddField(fields, "Açıklama", descriptionEditor, 75);
        AddField(fields, "Yer", locationEditor);
        AddField(fields, "Tarih", dateEditor);
        AddField(fields, "Durum", statusEditor);

        var actions = new TableLayoutPanel { Dock = DockStyle.Top, Height = 37, ColumnCount = 2, RowCount = 1, Margin = new Padding(0, 6, 0, 7) };
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 67));
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
        saveButton.Dock = DockStyle.Fill;
        saveButton.Margin = new Padding(0, 0, 8, 0);
        deleteButton.Dock = DockStyle.Fill;
        deleteButton.Margin = new Padding(0);
        actions.Controls.Add(saveButton, 0, 0);
        actions.Controls.Add(deleteButton, 1, 0);
        fields.Controls.Add(actions);

        feedbackLabel.Dock = DockStyle.Top;
        feedbackLabel.Margin = new Padding(0, 1, 0, 0);
        fields.Controls.Add(feedbackLabel);
        scroll.Controls.Add(fields);
        return scroll;
    }

    private static void ConfigureGrid(GridControl grid, GridView view)
    {
        grid.ViewCollection.Add(view);
        grid.MainView = view;
        view.OptionsView.ShowGroupPanel = false;
        view.OptionsView.ShowIndicator = false;
        view.OptionsView.ColumnAutoWidth = true;
        view.OptionsBehavior.Editable = false;
        view.OptionsBehavior.AutoPopulateColumns = false;
        view.OptionsCustomization.AllowGroup = false;
        view.FocusRectStyle = DrawFocusRectStyle.RowFocus;
        view.RowHeight = 29;
    }

    private static void AddColumn(GridView view, string field, string caption, int width,
        FormatType formatType = FormatType.None, string? format = null)
    {
        var column = view.Columns.AddVisible(field, caption);
        column.Width = width;
        if (format is not null)
        {
            column.DisplayFormat.FormatType = formatType;
            column.DisplayFormat.FormatString = format;
        }
    }

    private static LabelControl Heading(string text = "", int size = 14)
    {
        var label = new LabelControl { Text = text, Anchor = AnchorStyles.Left };
        label.Appearance.FontSizeDelta = size - 9;
        label.Appearance.FontStyleDelta = FontStyle.Bold;
        return label;
    }

    private static void AddField(TableLayoutPanel panel, string name, BaseEdit editor, int height = 27)
    {
        panel.Controls.Add(new LabelControl { Text = name, Margin = new Padding(0, 0, 0, 3) });
        editor.AccessibleName = name;
        editor.Dock = DockStyle.Top;
        editor.Height = height;
        editor.Margin = new Padding(0, 0, 0, 10);
        panel.Controls.Add(editor);
    }

    private static ComboBoxEdit ComboBox(params string[] values)
    {
        var editor = new ComboBoxEdit();
        editor.Properties.Items.AddRange(values);
        editor.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        editor.SelectedIndex = 0;
        return editor;
    }

    private static LookUpEdit CategoryLookup()
    {
        var editor = new LookUpEdit();
        editor.Properties.ValueMember = nameof(Category.Id);
        editor.Properties.DisplayMember = nameof(Category.Name);
        editor.Properties.Columns.Add(new LookUpColumnInfo(nameof(Category.Name), "Kategori"));
        editor.Properties.ShowHeader = false;
        editor.Properties.NullText = "Kategori seç";
        return editor;
    }
}
