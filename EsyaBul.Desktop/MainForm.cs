using System.Globalization;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using EsyaBul.Core;
using Microsoft.Data.Sqlite;

namespace EsyaBul.Desktop;

internal sealed partial class MainForm : XtraForm
{
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");
    private readonly ItemService items;
    private readonly MatchService matcher;
    private IReadOnlyList<ItemRecord> allRecords = [];
    private ItemRecord? currentRecord;
    private bool rebinding;

    public MainForm(ItemService items, MatchService matcher)
    {
        this.items = items;
        this.matcher = matcher;

        BuildLayout();

        var categories = items.ListCategories();
        categoryEditor.Properties.DataSource = categories;
        categoryFilter.Properties.DataSource = new[] { new Category(0, "Tüm kategoriler") }.Concat(categories).ToArray();
        categoryFilter.EditValue = 0L;

        searchEditor.EditValueChanged += (_, _) => RefreshList();
        kindFilter.SelectedIndexChanged += (_, _) => RefreshList();
        categoryFilter.EditValueChanged += (_, _) => RefreshList();
        statusFilter.SelectedIndexChanged += (_, _) => RefreshList();
        recordsView.FocusedRowChanged += (_, _) =>
        {
            if (!rebinding)
                ShowRecord((recordsView.GetFocusedRow() as RecordRow)?.Item);
        };
        newButton.Click += (_, _) => SelectNewRecord();
        saveButton.Click += (_, _) => SaveRecord();
        deleteButton.Click += (_, _) => DeleteRecord();
        matchButton.Click += (_, _) => FindMatches();

        ShowRecord(null);
        ReloadRecords();
    }

    private void ReloadRecords(long? selectedId = null)
    {
        allRecords = items.List();
        RefreshList(selectedId);
    }

    private void RefreshList(long? selectedId = null)
    {
        selectedId ??= currentRecord?.Id;
        var query = searchEditor.Text.Trim();
        var category = (long?)categoryFilter.EditValue ?? 0;

        var rows = allRecords.Where(item =>
            (category == 0 || item.CategoryId == category) &&
            (kindFilter.SelectedIndex == 0 || (int)item.Kind + 1 == kindFilter.SelectedIndex) &&
            (statusFilter.SelectedIndex == 0 || (int)item.Status + 1 == statusFilter.SelectedIndex) &&
            MatchesSearch(item, query)).Select(item => new RecordRow(item)).ToArray();
        var index = Array.FindIndex(rows, row => row.Item.Id == selectedId);

        rebinding = true;
        try
        {
            recordsGrid.DataSource = rows;
            recordsView.FocusedRowHandle = index >= 0 ? recordsView.GetRowHandle(index) : GridControl.InvalidRowHandle;
        }
        finally
        {
            rebinding = false;
        }

        countLabel.Text = $"{rows.Length} kayıt";
        var selected = index >= 0 ? rows[index].Item : null;
        if (currentRecord != selected)
            ShowRecord(selected);
    }

    private static bool MatchesSearch(ItemRecord item, string query)
    {
        if (query.Length == 0)
            return true;

        var comparer = Turkish.CompareInfo;
        return comparer.IndexOf(item.Title, query, CompareOptions.IgnoreCase) >= 0 ||
               comparer.IndexOf(item.Description, query, CompareOptions.IgnoreCase) >= 0 ||
               comparer.IndexOf(item.Location, query, CompareOptions.IgnoreCase) >= 0;
    }

    private void SelectNewRecord()
    {
        recordsView.FocusedRowHandle = GridControl.InvalidRowHandle;
        ShowRecord(null);
        titleEditor.Focus();
    }

    private void ShowRecord(ItemRecord? record)
    {
        currentRecord = record;
        editorHeading.Text = record is null ? "Yeni kayıt" : "Kaydı düzenle";
        titleEditor.Text = record?.Title ?? "";
        descriptionEditor.Text = record?.Description ?? "";
        locationEditor.Text = record?.Location ?? "";
        categoryEditor.EditValue = record?.CategoryId;
        kindEditor.SelectedIndex = (int)(record?.Kind ?? RecordKind.Lost);
        statusEditor.SelectedIndex = (int)(record?.Status ?? RecordStatus.Open);
        dateEditor.DateTime = record?.EventDate.ToDateTime(TimeOnly.MinValue) ?? DateTime.Today;
        deleteButton.Enabled = record is not null;
        matchButton.Enabled = record is { Kind: RecordKind.Lost, Status: RecordStatus.Open };
        matchesGrid.DataSource = Array.Empty<MatchRow>();
        matchHint.Text = matchButton.Enabled
            ? "Bu kayıt için bulunan benzer eşyaları ara."
            : "Öneri almak için açık bir kayıp kaydı seç.";
    }

    private void SaveRecord()
    {
        var record = new ItemRecord
        {
            Id = currentRecord?.Id ?? 0,
            Title = titleEditor.Text,
            Description = descriptionEditor.Text,
            Location = locationEditor.Text,
            CategoryId = (long?)categoryEditor.EditValue ?? 0,
            Kind = (RecordKind)kindEditor.SelectedIndex,
            Status = (RecordStatus)statusEditor.SelectedIndex,
            EventDate = DateOnly.FromDateTime(dateEditor.DateTime)
        };

        RunDatabaseAction(() =>
        {
            var id = items.Save(record);
            currentRecord = null;
            ReloadRecords(id);
            if (currentRecord is null)
                ShowRecord(null);
            feedbackLabel.Text = currentRecord is null
                ? "Kayıt kaydedildi. Görmek için filtreleri temizle."
                : $"“{record.Title.Trim()}” kaydedildi.";
        });
    }

    private void DeleteRecord()
    {
        if (currentRecord is not { } record)
            return;

        var answer = XtraMessageBox.Show(this, $"“{record.Title}” kaydını silmek istiyor musun?",
            "Kaydı sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes)
            return;

        RunDatabaseAction(() =>
        {
            items.Delete(record.Id);
            SelectNewRecord();
            ReloadRecords();
            feedbackLabel.Text = "Kayıt silindi.";
        });
    }

    private void FindMatches()
    {
        if (currentRecord is not { } selected)
            return;

        try
        {
            var matches = matcher.FindMatches(selected, allRecords);
            matchesGrid.DataSource = matches.Select(match => new MatchRow(match)).ToArray();
            matchHint.Text = matches.Count == 0
                ? "Bu kategori için yeterince benzer açık bir kayıt bulunamadı."
                : $"“{selected.Title}” için {matches.Count} öneri. Eşyayı teslim etmeden önce ayrıntıları kontrol et.";
        }
        catch (Exception exception) when (exception is InvalidOperationException or ArgumentException)
        {
            matchHint.Text = "Eşleştirme şu anda çalıştırılamadı. Başka bir kayıtla tekrar dene.";
        }
    }

    private void RunDatabaseAction(Action action)
    {
        try
        {
            action();
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
            feedbackLabel.Text = exception.Message;
        }
        catch (SqliteException)
        {
            feedbackLabel.Text = "Veritabanı işlemi tamamlanamadı. Biraz sonra tekrar dene.";
        }
    }

    private sealed record RecordRow(ItemRecord Item)
    {
        public string Title => Item.Title;
        public string Category => Item.CategoryName;
        public string Kind => Item.Kind == RecordKind.Lost ? "Kayıp" : "Bulunan";
        public string Status => Item.Status == RecordStatus.Open ? "Açık" : "Kapalı";
        public string Location => Item.Location;
        public DateTime Date => Item.EventDate.ToDateTime(TimeOnly.MinValue);
    }

    private sealed record MatchRow(ItemMatch Match)
    {
        public string Title => Match.Item.Title;
        public string Description => Match.Item.Description;
        public string Location => Match.Item.Location;
        public DateTime Date => Match.Item.EventDate.ToDateTime(TimeOnly.MinValue);
        public double Score => Match.Similarity;
    }
}
